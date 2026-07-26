namespace PicoBatteryWatcher
{
    partial class MainForm
    {
        /// <summary>
        /// デザイナーで必要な変数。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースを破棄します。
        /// </summary>
        /// <param name="disposing">true の場合は管理リソースを破棄します。それ以外は false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// デザイナー用の初期化メソッド。コードエディターで内容を変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnToggle = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            numInterval = new NumericUpDown();
            numStep = new NumericUpDown();
            numAlert = new NumericUpDown();
            toolTip1 = new ToolTip(components);
            label4 = new Label();
            numAlert_k = new NumericUpDown();
            checkBox1 = new CheckBox();
            lblBattery = new Label();
            lblStatus = new Label();
            groupBox1 = new GroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            label5 = new Label();
            checkBox2 = new CheckBox();
            tableLayoutPanel5 = new TableLayoutPanel();
            notifyIcon1 = new NotifyIcon(components);
            ((System.ComponentModel.ISupportInitialize)numInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAlert).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAlert_k).BeginInit();
            groupBox1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            SuspendLayout();
            // 
            // btnToggle
            // 
            btnToggle.Anchor = AnchorStyles.Top;
            btnToggle.BackColor = Color.FromArgb(82, 137, 247);
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.Font = new Font("BIZ UDゴシック", 18F, FontStyle.Bold, GraphicsUnit.Point, 128);
            btnToggle.ForeColor = SystemColors.ControlLightLight;
            btnToggle.Location = new Point(15, 0);
            btnToggle.Margin = new Padding(0);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(420, 112);
            btnToggle.TabIndex = 0;
            btnToggle.Text = "監視開始";
            toolTip1.SetToolTip(btnToggle, "バッテリーの監視を開始/停止します");
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += BtnToggle_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("BIZ UDゴシック", 14F);
            label1.Location = new Point(98, 16);
            label1.Name = "label1";
            label1.Size = new Size(214, 24);
            label1.TabIndex = 2;
            label1.Text = "ログ監視間隔 (秒)";
            toolTip1.SetToolTip(label1, "何秒ごとにPICO Connectのログをチェックするかを指定します（秒）\n通常は60秒で十分です");
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("BIZ UDPゴシック", 14F);
            label2.Location = new Point(150, 73);
            label2.Name = "label2";
            label2.Size = new Size(162, 24);
            label2.TabIndex = 3;
            label2.Text = "通知間隔 (%)";
            toolTip1.SetToolTip(label2, "PICOのバッテリーが何%減少したら通知するかを指定します\n例えば1%にすると減る度に通知し、100%にすると通知を行いません");
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("BIZ UDPゴシック", 14F);
            label3.Location = new Point(40, 130);
            label3.Name = "label3";
            label3.Size = new Size(272, 24);
            label3.TabIndex = 4;
            label3.Text = "バッテリー低下警告 (%)";
            toolTip1.SetToolTip(label3, "PICOのバッテリーが設定値を下回ったときにバッテリー残量低下の警告を行います\n充電して設定値を上回れば、下回ったときに再度通知します");
            // 
            // numInterval
            // 
            numInterval.Anchor = AnchorStyles.Left;
            numInterval.BackColor = Color.FromArgb(57, 57, 57);
            numInterval.Font = new Font("Segoe UI", 16F);
            numInterval.ForeColor = SystemColors.ControlLightLight;
            numInterval.Location = new Point(318, 7);
            numInterval.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            numInterval.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            numInterval.Name = "numInterval";
            numInterval.Size = new Size(127, 43);
            numInterval.TabIndex = 5;
            numInterval.TextAlign = HorizontalAlignment.Center;
            toolTip1.SetToolTip(numInterval, "最小15秒、最大3600秒（デフォルト60秒）");
            numInterval.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // numStep
            // 
            numStep.Anchor = AnchorStyles.Left;
            numStep.BackColor = Color.FromArgb(57, 57, 57);
            numStep.Font = new Font("Segoe UI", 16F);
            numStep.ForeColor = SystemColors.ControlLightLight;
            numStep.Location = new Point(318, 64);
            numStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numStep.Name = "numStep";
            numStep.Size = new Size(127, 43);
            numStep.TabIndex = 6;
            numStep.TextAlign = HorizontalAlignment.Center;
            toolTip1.SetToolTip(numStep, "最小1%、最大100%（デフォルト10%）");
            numStep.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // numAlert
            // 
            numAlert.Anchor = AnchorStyles.Left;
            numAlert.BackColor = Color.FromArgb(57, 57, 57);
            numAlert.Font = new Font("Segoe UI", 16F);
            numAlert.ForeColor = SystemColors.ControlLightLight;
            numAlert.Location = new Point(318, 121);
            numAlert.Maximum = new decimal(new int[] { 95, 0, 0, 0 });
            numAlert.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numAlert.Name = "numAlert";
            numAlert.Size = new Size(127, 43);
            numAlert.TabIndex = 7;
            numAlert.TextAlign = HorizontalAlignment.Center;
            toolTip1.SetToolTip(numAlert, "最小5%、最大95%（デフォルト20%）");
            numAlert.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 500;
            toolTip1.ReshowDelay = 100;
            toolTip1.ShowAlways = true;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("BIZ UDPゴシック", 14F);
            label4.Location = new Point(46, 189);
            label4.Name = "label4";
            label4.Size = new Size(266, 24);
            label4.TabIndex = 9;
            label4.Text = "コントローラー通知 (%)";
            toolTip1.SetToolTip(label4, "コントローラーのバッテリーが設定値を下回ったときにバッテリー残量低下の警告を行います");
            // 
            // numAlert_k
            // 
            numAlert_k.Anchor = AnchorStyles.Left;
            numAlert_k.BackColor = Color.FromArgb(57, 57, 57);
            numAlert_k.Font = new Font("Segoe UI", 16F);
            numAlert_k.ForeColor = SystemColors.ControlLightLight;
            numAlert_k.Location = new Point(318, 179);
            numAlert_k.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numAlert_k.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numAlert_k.Name = "numAlert_k";
            numAlert_k.Size = new Size(127, 43);
            numAlert_k.TabIndex = 10;
            numAlert_k.TextAlign = HorizontalAlignment.Center;
            toolTip1.SetToolTip(numAlert_k, "最小10%、最大50%（デフォルト20%）");
            numAlert_k.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // checkBox1
            // 
            checkBox1.Anchor = AnchorStyles.None;
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Font = new Font("BIZ UDゴシック", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            checkBox1.Location = new Point(45, 6);
            checkBox1.Margin = new Padding(3, 3, 3, 0);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(111, 24);
            checkBox1.TabIndex = 11;
            checkBox1.Text = "自動開始";
            toolTip1.SetToolTip(checkBox1, "XSOverlayの起動後に自動で監視を開始します");
            checkBox1.UseVisualStyleBackColor = false;
            // 
            // lblBattery
            // 
            lblBattery.Anchor = AnchorStyles.Left;
            lblBattery.AutoSize = true;
            lblBattery.BackColor = Color.Transparent;
            lblBattery.Font = new Font("BIZ UDゴシック", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            lblBattery.Location = new Point(205, 6);
            lblBattery.Name = "lblBattery";
            lblBattery.Size = new Size(219, 20);
            lblBattery.TabIndex = 8;
            lblBattery.Text = "現在のバッテリー: --%";
            lblBattery.TextAlign = ContentAlignment.MiddleLeft;
            toolTip1.SetToolTip(lblBattery, "最後に検出したバッテリー残量を表示します");
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("BIZ UDゴシック", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblStatus.Location = new Point(269, 7);
            lblStatus.Margin = new Padding(0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(69, 20);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "停止中";
            toolTip1.SetToolTip(lblStatus, "現在の監視状態を表示します (停止中/監視中)");
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top;
            groupBox1.BackColor = Color.FromArgb(40, 40, 40);
            groupBox1.Controls.Add(tableLayoutPanel1);
            groupBox1.Font = new Font("BIZ UDゴシック", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            groupBox1.ForeColor = SystemColors.ControlLightLight;
            groupBox1.Location = new Point(16, 220);
            groupBox1.Margin = new Padding(16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(488, 271);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "通知設定";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.Controls.Add(numAlert_k, 1, 3);
            tableLayoutPanel1.Controls.Add(numAlert, 1, 2);
            tableLayoutPanel1.Controls.Add(numInterval, 1, 0);
            tableLayoutPanel1.Controls.Add(numStep, 1, 1);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Location = new Point(19, 23);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(450, 231);
            tableLayoutPanel1.TabIndex = 13;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top;
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 2);
            tableLayoutPanel2.Controls.Add(btnToggle, 0, 0);
            tableLayoutPanel2.Location = new Point(35, 16);
            tableLayoutPanel2.Margin = new Padding(0, 16, 0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
            tableLayoutPanel2.Size = new Size(450, 188);
            tableLayoutPanel2.TabIndex = 13;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tableLayoutPanel3.Controls.Add(checkBox1, 0, 0);
            tableLayoutPanel3.Controls.Add(lblBattery, 1, 0);
            tableLayoutPanel3.Location = new Point(0, 120);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(450, 33);
            tableLayoutPanel3.TabIndex = 1;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel4.Controls.Add(label5, 1, 0);
            tableLayoutPanel4.Controls.Add(lblStatus, 2, 0);
            tableLayoutPanel4.Controls.Add(checkBox2, 0, 0);
            tableLayoutPanel4.Location = new Point(0, 153);
            tableLayoutPanel4.Margin = new Padding(0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(450, 35);
            tableLayoutPanel4.TabIndex = 2;
            tableLayoutPanel4.Paint += tableLayoutPanel4_Paint;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("BIZ UDゴシック", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label5.Location = new Point(205, 7);
            label5.Name = "label5";
            label5.Size = new Size(59, 20);
            label5.TabIndex = 2;
            label5.Text = "状態:";
            // 
            // checkBox2
            // 
            checkBox2.Anchor = AnchorStyles.None;
            checkBox2.AutoSize = true;
            checkBox2.BackColor = Color.Transparent;
            checkBox2.Font = new Font("BIZ UDゴシック", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            checkBox2.Location = new Point(20, 7);
            checkBox2.Margin = new Padding(3, 3, 3, 0);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(161, 24);
            checkBox2.TabIndex = 3;
            checkBox2.Text = "Windowsで通知";
            checkBox2.UseVisualStyleBackColor = false;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.BackColor = Color.Transparent;
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel5.Controls.Add(groupBox1, 0, 1);
            tableLayoutPanel5.ForeColor = SystemColors.ControlLightLight;
            tableLayoutPanel5.Location = new Point(1, 0);
            tableLayoutPanel5.Margin = new Padding(0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel5.Size = new Size(520, 512);
            tableLayoutPanel5.TabIndex = 14;
            // 
            // notifyIcon1
            // 
            notifyIcon1.BalloonTipTitle = "PICO Battery Watcher";
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "PICO Battery Watcher";
            notifyIcon1.Visible = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 24);
            ClientSize = new Size(522, 513);
            Controls.Add(tableLayoutPanel5);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(540, 560);
            MinimumSize = new Size(540, 560);
            Name = "MainForm";
            Padding = new Padding(20);
            Text = "PICO Battery Watcher";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)numInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStep).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAlert).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAlert_k).EndInit();
            groupBox1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnToggle;
        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown numInterval;
        private NumericUpDown numStep;
        private NumericUpDown numAlert;
        private ToolTip toolTip1;
        private Label label4;
        private NumericUpDown numAlert_k;
        private CheckBox checkBox1;
        private GroupBox groupBox1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblBattery;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Label lblStatus;
        private Label label5;
        private TableLayoutPanel tableLayoutPanel5;
        private CheckBox checkBox2;
        private NotifyIcon notifyIcon1;
    }
}