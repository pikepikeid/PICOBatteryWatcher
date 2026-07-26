using System;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection.Metadata.Ecma335;

namespace PicoBatteryWatcher
{

    public partial class MainForm : Form
    {
        // 設定ファイルのパス
        private readonly string configFilePath;
        // 監視状態
        private bool monitoring = false;
        private bool waiting = false;
        private bool alertSent = false;
        private int? lastBattery = null;
        // 最後に通知を送ったときのバッテリー残量（%）
        private int? lastNotifiedBattery = null;
        // 監視中の重複チェック防止
        private bool isChecking = false;
        private ClientWebSocket? ws;
        private System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        // WebSocket送信の排他制御
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        // コントローラー用
        private int? lastLeftBattery = null;
        private int? lastRightBattery = null;
        private bool leftAlertSent = false;
        private bool rightAlertSent = false;
        // 自動開始
        private System.Windows.Forms.Timer overlayTimer = new System.Windows.Forms.Timer();

        public MainForm()
        {
            InitializeComponent();
            timer.Tick += Timer_Tick;
            var exeDir = AppContext.BaseDirectory;
            configFilePath = Path.Combine(exeDir, "config.ini");
            //　自動開始のチェックボックスのイベントハンドラーを設定
            checkBox1.CheckedChanged += CheckBox1_CheckedChanged;
            // フォームのロードとクローズイベントのハンドラーを設定
            this.FormClosing += MainForm_FormClosing;
        }
        // 自動開始の確認と開始
        private void MainForm_Load(object? sender, EventArgs e)
        {
            LoadConfig();
            // タイマーのセットアップ
            overlayTimer = new System.Windows.Forms.Timer();
            overlayTimer.Interval = 5000; // 5秒
            overlayTimer.Tick += OverlayTimer_Tick;

            if (checkBox1.Checked)
            {
                StartWaitingMode();
            }
            else
            {
                lblStatus.Text = "監視停止中";
                lblStatus.ForeColor = Color.FromArgb(237, 141, 59);
            }
        }

        // 設定ファイルを読み込む。存在しないか読み込み失敗した場合は既存のコントロール値で生成する
        private void LoadConfig()
        {
            try
            {
                if (!File.Exists(configFilePath))
                {
                    SaveConfig();
                    return;
                }

                var lines = File.ReadAllLines(configFilePath);
                foreach (var raw in lines)
                {
                    var line = raw.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;
                    var idx = line.IndexOf('=');
                    if (idx <= 0) continue;
                    var key = line.Substring(0, idx).Trim();
                    var val = line.Substring(idx + 1).Trim();
                    if (string.Equals(key, "interval", StringComparison.OrdinalIgnoreCase))
                    {
                        if (int.TryParse(val, out var v))
                        {
                            v = (int)Math.Max((decimal)numInterval.Minimum, Math.Min((decimal)numInterval.Maximum, v));
                            numInterval.Value = v;
                        }
                    }
                    else if (string.Equals(key, "step", StringComparison.OrdinalIgnoreCase))
                    {
                        if (int.TryParse(val, out var v))
                        {
                            v = (int)Math.Max((decimal)numStep.Minimum, Math.Min((decimal)numStep.Maximum, v));
                            numStep.Value = v;
                        }
                    }
                    else if (string.Equals(key, "alert", StringComparison.OrdinalIgnoreCase))
                    {
                        if (int.TryParse(val, out var v))
                        {
                            v = (int)Math.Max((decimal)numAlert.Minimum, Math.Min((decimal)numAlert.Maximum, v));
                            numAlert.Value = v;
                        }
                    }
                    else if (string.Equals(key, "alert_k", StringComparison.OrdinalIgnoreCase))
                    {
                        if (int.TryParse(val, out var v))
                        {
                            v = (int)Math.Max((decimal)numAlert_k.Minimum,
                                              Math.Min((decimal)numAlert_k.Maximum, v));
                            numAlert_k.Value = v;
                        }
                    }
                    else if (string.Equals(key, "auto_start", StringComparison.OrdinalIgnoreCase))
                    {
                        if (bool.TryParse(val, out var b))
                        {
                            checkBox1.Checked = b;
                        }
                    }
                    else if (string.Equals(key, "windows_notify", StringComparison.OrdinalIgnoreCase))
                    {
                        if (bool.TryParse(val, out var b))
                            checkBox2.Checked = b;
                        else
                            checkBox2.Checked = false;
                    }
                }
            }
            catch
            {
                try { SaveConfig(); } catch { }
            }
        }

        // 現在の UI 設定を設定ファイルに保存する
        private void SaveConfig()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("# PicoBatteryWatcher 設定ファイル");
                sb.AppendLine("# interval: 監視間隔（秒）");
                sb.AppendLine($"interval={((int)numInterval.Value)}");
                sb.AppendLine("# step: 通知刻み（%）");
                sb.AppendLine($"step={((int)numStep.Value)}");
                sb.AppendLine("# alert: 追加警告しきい値（%）");
                sb.AppendLine($"alert={((int)numAlert.Value)}");
                sb.AppendLine("# コントローラー警告しきい値 (%)");
                sb.AppendLine($"alert_k={((int)numAlert_k.Value)}");
                sb.AppendLine("# 起動時自動開始 (true / false)");
                sb.AppendLine($"auto_start={checkBox1.Checked}");
                sb.AppendLine("# Windows通知 (true / false)");
                sb.AppendLine($"windows_notify={checkBox2.Checked}");

                File.WriteAllText(configFilePath, sb.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("SaveConfig failed: " + ex.Message);
                throw;
            }
        }

        private async Task<bool> TryConnectAsync()
        {
            try
            {
                if (ws != null && ws.State == WebSocketState.Open)
                    return true;

                ws?.Dispose();
                ws = new ClientWebSocket();

                var url = new Uri("ws://127.0.0.1:42070/?client=PicoBatteryWatcher");
                await ws.ConnectAsync(url, CancellationToken.None);

                _ = Task.Run(ReceiveLoop); // 受信ループ開始

                return true;
            }
            catch (WebSocketException)
            {
                ws?.Dispose();
                ws = null;
                return false;
            }
            catch
            {
                ws?.Dispose();
                ws = null;
                return false;
            }
        }
        // WebSocketからのメッセージ受信ループ
        private async Task ReceiveLoop()
        {
            var socket = ws;
            if (socket == null)
                return;

            var buffer = new byte[4096];

            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(
                        new ArraySegment<byte>(buffer),
                        CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        if (socket.State == WebSocketState.Open)
                        {
                            await socket.CloseAsync(
                                WebSocketCloseStatus.NormalClosure,
                                "ack close",
                                CancellationToken.None);
                        }
                        break;
                    }

                    // 受信処理
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("ws_log.txt", $"ReceiveLoop失敗: {ex}\n");
            }
        }
        // XSOverlayの起動を待機するモードを開始
        private async void StartWaitingMode()
        {
            waiting = true;
            monitoring = false;

            btnToggle.Text = "待機中止";

            if (checkBox2.Checked)
            {
                // Windows通知モード
                lblStatus.Text = "Windows通知モード";
                lblStatus.ForeColor = Color.FromArgb(97, 210, 112);

                // Windows通知モードでは XSOverlay を待つ必要がないのでタイマー停止
                overlayTimer.Stop();

                // 監視開始
                await StartMonitoringAsync();
            }
            else
            {
                lblStatus.Text = "XSOverlay待機中";
                lblStatus.ForeColor = Color.FromArgb(82, 137, 247);

                overlayTimer.Stop();
                overlayTimer.Start();
            }
        }
        //  XSOverlayの起動待機モードを停止
        private void StopWaitingMode()
        {
            waiting = false;

            overlayTimer.Stop();

            btnToggle.Text = "監視開始";

            lblStatus.Text = "監視停止中";
            lblStatus.ForeColor = Color.FromArgb(237, 141, 59);
        }
        // 自動開始のチェックボックスが変更されたときの処理
        private void CheckBox1_CheckedChanged(object? sender, EventArgs e)
        {
            if (monitoring)
                return;

            if (checkBox1.Checked)
            {
                StartWaitingMode();
            }
            else
            {
                StopWaitingMode();
            }
        }

        private async void Timer_Tick(object? sender, EventArgs e)
        {
            if (!monitoring || isChecking) return;

            try
            {
                isChecking = true;
                await CheckBattery();
            }
            finally
            {
                isChecking = false;
            }
        }

        // XSOverlayの起動後、10秒待ってから監視を開始する（通知を見逃すことがあるので）
        private async void OverlayTimer_Tick(object? sender, EventArgs e)
        {
            bool connected = await TryConnectAsync();

            if (connected)
            {
                overlayTimer.Stop();

                btnToggle.Enabled = false; // 接続成功後はボタンを一時的に無効化して二重起動を防止
                btnToggle.Text = "お待ちください"; // 状態通知じゃないのにボタン側を変える暫定対応（あんまよくない）
                btnToggle.BackColor = Color.FromArgb(203, 203, 203);
                lblStatus.Text = "10秒後に接続...";
                await Task.Delay(10000); // 10秒待機
                btnToggle.Enabled = true; // ボタンを再度有効化
                await StartMonitoringAsync();
            }
        }

        // 監視開始処理
        private async Task StartMonitoringAsync()
        {
            waiting = false;
            monitoring = true;
            // タイマー停止
            overlayTimer?.Stop();
            // 設定保存
            try { SaveConfig(); } catch { }
            if (!checkBox2.Checked)
            {
                // XSOverlayへの接続を確立する
                if (!await TryConnectAsync())
                {
                    await StopMonitoringAsync();
                    return;
                }
            }
            // コントローラー監視状態リセット
            leftAlertSent = false;
            rightAlertSent = false;
            lastLeftBattery = null;
            lastRightBattery = null;

            alertSent = false;
            lastBattery = null;
            lastNotifiedBattery = null;

            await CheckBattery();

            try
            {
                var result = await Task.Run(() => ReadBatteryFromLog());

                if (result is { } battery)
                {
                    var lines = new List<string>();

                    // HMD
                    if (battery.Head is int head)
                        lines.Add($"現在のバッテリー PICO: {head}%");
                    else
                        lines.Add("現在のバッテリー PICO: 取得不可");

                    // 左コントローラー
                    if (battery.Left is int left)
                        lines.Add($"コントローラー L: {left}%");
                    else
                        lines.Add("コントローラー L: 未接続");

                    // 右コントローラー
                    if (battery.Right is int right)
                        lines.Add($"コントローラー R: {right}%");
                    else
                        lines.Add("コントローラー R: 未接続");

                    string message = string.Join(Environment.NewLine, lines);

                    await Notify(message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("初回通知エラー: " + ex.Message);
            }

            timer.Interval = (int)numInterval.Value * 1000;
            timer.Start();

            numInterval.Enabled = false;
            numStep.Enabled = false;
            numAlert.Enabled = false;
            numAlert_k.Enabled = false;
            checkBox1.Enabled = false;
            checkBox2.Enabled = false;

            btnToggle.Text = "監視停止";
            btnToggle.BackColor = Color.FromArgb(237, 141, 59);
            lblStatus.Text = "バッテリー監視中";
            lblStatus.ForeColor = Color.FromArgb(97, 210, 112);

            await CheckBattery();
        }
        // 監視停止処理
        private async Task StopMonitoringAsync()
        {
            monitoring = false;
            waiting = false;
            timer.Stop();

            var socket = ws;
            ws = null;

            if (socket != null)
            {
                try
                {
                    if (socket.State == WebSocketState.Open)
                    {
                        await socket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "stop monitoring",
                            CancellationToken.None);
                    }
                }
                catch { }

                socket.Dispose();
            }

            numInterval.Enabled = true;
            numStep.Enabled = true;
            numAlert.Enabled = true;
            numAlert_k.Enabled = true;
            checkBox1.Enabled = true;
            checkBox2.Enabled = true;
            btnToggle.Text = "監視開始";
            btnToggle.BackColor = Color.FromArgb(82, 137, 247);
            lblStatus.Text = "監視停止中";
            lblStatus.ForeColor = Color.FromArgb(237, 141, 59);
        }

        // 監視開始/停止の切り替えボタン

        private async void BtnToggle_Click(object? sender, EventArgs e)
        {
            // 監視中なら停止
            if (monitoring)
            {
                await StopMonitoringAsync();
                return;
            }
            // 待機中ならキャンセル
            if (waiting)
            {
                StopWaitingMode();
                return;
            }
            // ここから監視開始処理
            if (checkBox2.Checked)
            {
                await StartMonitoringAsync();
                return;
            }
            bool connected = await TryConnectAsync();

            if (connected)
            {
                await StartMonitoringAsync();
            }
            else
            {
                StartWaitingMode();
            }
        }
        // バッテリー残量のチェックと通知判定
        private async Task CheckBattery()
        {
            Console.WriteLine("CheckBattery called: " + DateTime.Now);

            var result = await Task.Run(() => ReadBatteryFromLog());

            if (result == null)
            {
                lblBattery.Text = "イベント未検出";
                return;
            }

            // HMDのバッテリー残量の処理
            if (result.Value.Head.HasValue)
            {
                int head = result.Value.Head.Value;
                lblBattery.Text = $"現在のバッテリー: {head}%";
                await HandleBattery(head);
            }

            bool notifyLeft = false;
            bool notifyRight = false;
            int leftValue = 0;
            int rightValue = 0;

            if (result.Value.Left.HasValue)
            {
                var leftResult = CheckControllerBattery(
                    result.Value.Left.Value,
                    true);

                notifyLeft = leftResult.shouldNotify;
                leftValue = leftResult.battery;
            }

            if (result.Value.Right.HasValue)
            {
                var rightResult = CheckControllerBattery(
                    result.Value.Right.Value,
                    false);

                notifyRight = rightResult.shouldNotify;
                rightValue = rightResult.battery;
            }

            // コントローラーの通知はまとめて行う
            if (notifyLeft && notifyRight)
            {
                await Notify(
                    $"⚠ コントローラー電池残量低下 L:{leftValue}% R:{rightValue}%", warning: true);
            }
            else if (notifyLeft)
            {
                await Notify(
                    $"⚠ 左コントローラー電池残量低下 L:{leftValue}%", warning: true);
            }
            else if (notifyRight)
            {
                await Notify(
                    $"⚠ 右コントローラー電池残量低下 R:{rightValue}%", warning: true);
            }
        }
        // PICO Connectのログから最新のバッテリー残量イベントを読み取り、取得できない場合はnullを返す
        private (int? Head, int? Left, int? Right)? ReadBatteryFromLog()
        {
            string logPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                @"PICO Connect\logs\pico_connect_sdk.log");

            if (!File.Exists(logPath))
                return null;

            try
            {
                using var fs = new FileStream(
                    logPath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite);

                const int charCount = 4096;
                int byteCount = charCount * 4;
                long startPos = Math.Max(0, fs.Length - byteCount);
                fs.Seek(startPos, SeekOrigin.Begin);

                using var sr = new StreamReader(fs);
                string content = sr.ReadToEnd();

                var lines = content.Split('\n').Reverse();

                foreach (var line in lines)
                {
                    if (!line.Contains("DeviceBatteryVolumesEvent"))
                        continue;

                    int jsonStart = line.IndexOf("json_str=");
                    if (jsonStart == -1) continue;

                    jsonStart += 9;
                    int jsonEnd = line.LastIndexOf("}, this=");
                    if (jsonEnd == -1) continue;

                    string json = line.Substring(jsonStart, jsonEnd - jsonStart + 1);

                    using var doc = JsonDocument.Parse(json);
                    var devices = doc.RootElement.GetProperty("device_battery_volume");

                    int? head = null;
                    int? left = null;
                    int? right = null;

                    foreach (var device in devices.EnumerateArray())
                    {
                        if (!device.TryGetProperty("active", out var activeProp) ||
                            !activeProp.GetBoolean())
                            continue;

                        var type = device.GetProperty("device_type").GetString();
                        int percent = device.GetProperty("battery_percent").GetInt32();

                        if (type == "kDeviceTypeHead")
                        {
                            head = percent;
                        }
                        else if (type == "kDeviceTypeHandController")
                        {
                            var side = device.GetProperty("hand_side").GetString();
                            if (side == "kSideLeft") left = percent;
                            if (side == "kSideRight") right = percent;
                        }
                    }

                    return (head, left, right);
                }
            }
            catch { }

            return null;
        }
        // HMDのバッテリー残量の通知判定と通知送信
        private async Task HandleBattery(int battery)
        {
            if (!monitoring) return;

            int step = (int)numStep.Value;
            int alertLevel = (int)numAlert.Value;

            Console.WriteLine($"HandleBattery: previousObservation={lastBattery?.ToString() ?? "(null)"}, lastNotified={lastNotifiedBattery?.ToString() ?? "(null)"}, current={battery}, step={step}, alertSent={alertSent}");

            // 前回の観測値（nullの場合は現在値を基準にする）
            int previousObservation = lastBattery ?? battery;

            if (lastNotifiedBattery == null)
            {
                // 基準を設定する
                lastNotifiedBattery = battery;
                lastBattery = battery;
            }
            else
            {
                // 前回通知した値より増加していたら、通知基準を更新する（充電されたケースの考慮）
                if (battery > lastNotifiedBattery.Value)
                {
                    Console.WriteLine($"通知基準を更新（増加検出）: old={lastNotifiedBattery}, new={battery}");
                    lastNotifiedBattery = battery;
                }
                else if (lastNotifiedBattery.Value - battery >= step)
                {
                    // 前回通知した値から step 以上減少していたら通知する
                    Console.WriteLine($"Step notify condition met: previousNotified={lastNotifiedBattery}, current={battery}, step={step}");
                    await Notify($"PICO バッテリー: {battery}%");
                    lastNotifiedBattery = battery;
                }
            }

            // アラート判定（前回の観測値を基準に、しきい値を下回ったタイミングで通知する）
            bool crossedDown = lastBattery != null && lastBattery > alertLevel && battery <= alertLevel;
            Console.WriteLine($"Alert check: previous={lastBattery}, current={battery}, alertLevel={alertLevel}, alertSent={alertSent}, crossedDown={crossedDown}");
            if (!alertSent && crossedDown)
            {
                alertSent = true;
                Console.WriteLine($"Alert notify condition met: previous={previousObservation}, current={battery}, alertLevel={alertLevel}");
                await Notify($"⚠ PICO バッテリー残量低下 {battery}%", warning: true);
                // アラートも通知として記録する
                lastNotifiedBattery = battery;
            }

            // しきい値を上回って再充電されたらアラート状態をリセットする
            if (alertSent && battery > alertLevel)
            {
                alertSent = false;
                Console.WriteLine($"Alert reset: battery={battery} > alertLevel={alertLevel}");
            }

            // 最新値を保存する（増加したケースでも previous を次回判定に使えるようにする）
            lastBattery = battery;
        }
        // コントローラーのバッテリー残量の通知判定
        private (bool shouldNotify, int battery) CheckControllerBattery(
    int battery,
    bool isLeft)
        {
            int alertLevel = (int)numAlert_k.Value;

            if (isLeft)
            {
                if (!leftAlertSent && battery <= alertLevel)
                {
                    leftAlertSent = true;
                    lastLeftBattery = battery;
                    return (true, battery);
                }

                if (leftAlertSent && battery > alertLevel)
                    leftAlertSent = false;

                lastLeftBattery = battery;
                return (false, battery);
            }
            else
            {
                if (!rightAlertSent && battery <= alertLevel)
                {
                    rightAlertSent = true;
                    lastRightBattery = battery;
                    return (true, battery);
                }

                if (rightAlertSent && battery > alertLevel)
                    rightAlertSent = false;

                lastRightBattery = battery;
                return (false, battery);
            }
        }
        // XSOverlayに通知を送る（通常時）
        private async Task SendNotification(string message)
        {
            if (ws == null || ws.State != WebSocketState.Open)
                return;

            await _sendLock.WaitAsync();

            try
            {
                var notif = new
                {
                    title = "PICO Battery Watcher",
                    type = 1,
                    content = message,
                    timeout = 5
                };

                var apiObj = new
                {
                    sender = "PicoBatteryWatcher",
                    target = "xsoverlay",
                    command = "SendNotification",
                    jsonData = JsonSerializer.Serialize(notif),
                    rawData = (string?)null
                };

                string json = JsonSerializer.Serialize(apiObj);
                var bytes = Encoding.UTF8.GetBytes(json);

                await ws.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                File.AppendAllText("ws_log.txt", $"送信失敗: {ex}\n");
            }
            finally
            {
                _sendLock.Release();
            }
        }
        // XSOverlayに通知を送る（警告時）
        private async Task SendNotificationWarning(string message)
        {
            if (ws == null || ws.State != WebSocketState.Open)
                return;

            await _sendLock.WaitAsync();

            try
            {
                var notif = new
                {
                    title = "PICO Battery Watcher",
                    type = 1,
                    audioPath = "warning",
                    icon = "warning",
                    content = message,
                    timeout = 5
                };

                var apiObj = new
                {
                    sender = "PicoBatteryWatcher",
                    target = "xsoverlay",
                    command = "SendNotification",
                    jsonData = JsonSerializer.Serialize(notif),
                    rawData = (string?)null
                };

                string json = JsonSerializer.Serialize(apiObj);
                var bytes = Encoding.UTF8.GetBytes(json);

                await ws.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                File.AppendAllText("ws_log.txt", $"送信失敗: {ex}\n");
            }
            finally
            {
                _sendLock.Release();
            }
        }

        // フォームが閉じられるときにタイマーを停止し、設定を保存する
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                timer?.Stop();
                overlayTimer?.Stop();
                SaveConfig();
            }
            catch { }
            notifyIcon1.Visible = false;
            notifyIcon1.Dispose();
        }

        // Windowsに通知を送る
        private void SendWindowsNotification(string title, string message)
        {
            notifyIcon1.BalloonTipTitle = title;
            notifyIcon1.BalloonTipText = message;
            notifyIcon1.ShowBalloonTip(3000);
        }
        // 通知の分岐用
        private async Task Notify(string message, bool warning = false)
        {
            bool windowsNotify = checkBox2.Checked;
            bool xsConnected = (ws != null && ws.State == WebSocketState.Open);

            // Windows通知がON → XSOverlayには送らず Windowsのみ
            if (windowsNotify)
            {
                SendWindowsNotification("PICO Battery Watcher", message);
                return;
            }

            // Windows通知OFF & XSOverlay接続 → XSOverlayへ送る
            if (!windowsNotify && xsConnected)
            {
                if (warning)
                    await SendNotificationWarning(message);
                else
                    await SendNotification(message);

                return;
            }

            // Windows通知OFF & XSOverlay未接続 → 何もしない
        }


        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            // 監視中は切り替え不可（安全のため）
            if (monitoring)
                return;

            // Windows通知モードに切り替えた場合
            if (checkBox2.Checked)
            {
                // すでに XSOverlay待機中なら Windows通知モードへ切り替える
                if (waiting)
                {
                    lblStatus.Text = "Windows通知モード";
                    lblStatus.ForeColor = Color.FromArgb(97, 210, 112);
                    overlayTimer.Stop(); // XSOverlay待機を停止
                    await StartMonitoringAsync(); // Windows通知モードで監視開始
                }
            }
            else
            {
                // Windows通知モード → XSOverlay待機モードへ戻す
                if (waiting)
                {
                    lblStatus.Text = "XSOverlay待機中";
                    lblStatus.ForeColor = Color.FromArgb(82, 137, 247);
                    overlayTimer.Stop();
                    overlayTimer.Start(); // XSOverlay待機を再開
                }
            }
        }
    }
}