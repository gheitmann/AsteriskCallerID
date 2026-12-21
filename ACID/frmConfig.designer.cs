namespace AsteriskCID
{
  partial class frmConfig
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.label5 = new System.Windows.Forms.Label();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnOK = new System.Windows.Forms.Button();
      this.label7 = new System.Windows.Forms.Label();
      this.chkStop = new System.Windows.Forms.CheckBox();
      this.chkResume = new System.Windows.Forms.CheckBox();
      this.dbgLevel = new System.Windows.Forms.NumericUpDown();
      this.label6 = new System.Windows.Forms.Label();
      this.label8 = new System.Windows.Forms.Label();
      this.notTimeout = new System.Windows.Forms.NumericUpDown();
      this.label9 = new System.Windows.Forms.Label();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.button1 = new System.Windows.Forms.Button();
      this.label4 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.txSecret = new System.Windows.Forms.TextBox();
      this.txUsername = new System.Windows.Forms.TextBox();
      this.txPort = new System.Windows.Forms.TextBox();
      this.txAddress = new System.Windows.Forms.TextBox();
      this.label10 = new System.Windows.Forms.Label();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.chkResumeReleased = new System.Windows.Forms.CheckBox();
      this.chkRemove = new System.Windows.Forms.CheckBox();
      this.label12 = new System.Windows.Forms.Label();
      this.RemoveLeading = new System.Windows.Forms.NumericUpDown();
      this.groupBox3 = new System.Windows.Forms.GroupBox();
      this.textBox3 = new System.Windows.Forms.TextBox();
      this.txExtensions = new System.Windows.Forms.TextBox();
      this.txChannels = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.groupBox4 = new System.Windows.Forms.GroupBox();
      this.pictureBox1 = new System.Windows.Forms.PictureBox();
      ((System.ComponentModel.ISupportInitialize)(this.dbgLevel)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.notTimeout)).BeginInit();
      this.groupBox1.SuspendLayout();
      this.groupBox2.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.RemoveLeading)).BeginInit();
      this.groupBox3.SuspendLayout();
      this.groupBox4.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
      this.SuspendLayout();
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(6, 16);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(123, 13);
      this.label5.TabIndex = 99;
      this.label5.Text = "Incoming channel/trunk:";
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(119, 218);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(100, 23);
      this.btnCancel.TabIndex = 16;
      this.btnCancel.Text = "&Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // btnOK
      // 
      this.btnOK.Location = new System.Drawing.Point(11, 218);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(100, 23);
      this.btnOK.TabIndex = 15;
      this.btnOK.Text = "&Ok";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point(11, 179);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(0, 13);
      this.label7.TabIndex = 1;
      // 
      // chkStop
      // 
      this.chkStop.AutoSize = true;
      this.chkStop.Checked = true;
      this.chkStop.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkStop.Location = new System.Drawing.Point(8, 20);
      this.chkStop.Name = "chkStop";
      this.chkStop.Size = new System.Drawing.Size(172, 17);
      this.chkStop.TabIndex = 7;
      this.chkStop.Text = "Stop media when call detected";
      this.chkStop.UseVisualStyleBackColor = true;
      this.chkStop.CheckedChanged += new System.EventHandler(this.chkStop_CheckedChanged);
      // 
      // chkResume
      // 
      this.chkResume.AutoSize = true;
      this.chkResume.Checked = true;
      this.chkResume.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkResume.Location = new System.Drawing.Point(8, 39);
      this.chkResume.Name = "chkResume";
      this.chkResume.Size = new System.Drawing.Size(199, 17);
      this.chkResume.TabIndex = 8;
      this.chkResume.Text = "Resume media after message closed";
      this.chkResume.UseVisualStyleBackColor = true;
      this.chkResume.CheckedChanged += new System.EventHandler(this.chkResume_CheckedChanged);
      // 
      // dbgLevel
      // 
      this.dbgLevel.Location = new System.Drawing.Point(104, 96);
      this.dbgLevel.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
      this.dbgLevel.Name = "dbgLevel";
      this.dbgLevel.Size = new System.Drawing.Size(38, 20);
      this.dbgLevel.TabIndex = 5;
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Location = new System.Drawing.Point(6, 99);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(71, 13);
      this.label6.TabIndex = 99;
      this.label6.Text = "Debug Level:";
      // 
      // label8
      // 
      this.label8.AutoSize = true;
      this.label8.Location = new System.Drawing.Point(8, 109);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(74, 13);
      this.label8.TabIndex = 99;
      this.label8.Text = "Notify timeout:";
      // 
      // notTimeout
      // 
      this.notTimeout.Location = new System.Drawing.Point(104, 107);
      this.notTimeout.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
      this.notTimeout.Name = "notTimeout";
      this.notTimeout.Size = new System.Drawing.Size(46, 20);
      this.notTimeout.TabIndex = 12;
      // 
      // label9
      // 
      this.label9.AutoSize = true;
      this.label9.Location = new System.Drawing.Point(155, 109);
      this.label9.Name = "label9";
      this.label9.Size = new System.Drawing.Size(47, 13);
      this.label9.TabIndex = 99;
      this.label9.Text = "seconds";
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.button1);
      this.groupBox1.Controls.Add(this.label4);
      this.groupBox1.Controls.Add(this.dbgLevel);
      this.groupBox1.Controls.Add(this.label3);
      this.groupBox1.Controls.Add(this.label1);
      this.groupBox1.Controls.Add(this.txSecret);
      this.groupBox1.Controls.Add(this.txUsername);
      this.groupBox1.Controls.Add(this.txPort);
      this.groupBox1.Controls.Add(this.label6);
      this.groupBox1.Controls.Add(this.txAddress);
      this.groupBox1.Controls.Add(this.label10);
      this.groupBox1.Location = new System.Drawing.Point(11, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(287, 133);
      this.groupBox1.TabIndex = 9;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Asterisk Manager Interface";
      // 
      // button1
      // 
      this.button1.Location = new System.Drawing.Point(172, 95);
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(101, 23);
      this.button1.TabIndex = 6;
      this.button1.Text = "&Test Connection";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new System.EventHandler(this.button1_Click_1);
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(6, 74);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(41, 13);
      this.label4.TabIndex = 99;
      this.label4.Text = "Secret:";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(6, 49);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(58, 13);
      this.label3.TabIndex = 99;
      this.label3.Text = "Username:";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(6, 23);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(92, 13);
      this.label1.TabIndex = 99;
      this.label1.Text = "Asterisk server IP:";
      // 
      // txSecret
      // 
      this.txSecret.Location = new System.Drawing.Point(104, 71);
      this.txSecret.Name = "txSecret";
      this.txSecret.Size = new System.Drawing.Size(169, 20);
      this.txSecret.TabIndex = 4;
      this.txSecret.UseSystemPasswordChar = true;
      // 
      // txUsername
      // 
      this.txUsername.Location = new System.Drawing.Point(104, 46);
      this.txUsername.Name = "txUsername";
      this.txUsername.Size = new System.Drawing.Size(169, 20);
      this.txUsername.TabIndex = 3;
      // 
      // txPort
      // 
      this.txPort.Location = new System.Drawing.Point(235, 20);
      this.txPort.MaxLength = 5;
      this.txPort.Name = "txPort";
      this.txPort.Size = new System.Drawing.Size(38, 20);
      this.txPort.TabIndex = 2;
      this.txPort.Text = "5038";
      this.txPort.Validating += new System.ComponentModel.CancelEventHandler(this.txPort_Validating);
      // 
      // txAddress
      // 
      this.txAddress.Location = new System.Drawing.Point(104, 20);
      this.txAddress.Name = "txAddress";
      this.txAddress.Size = new System.Drawing.Size(119, 20);
      this.txAddress.TabIndex = 1;
      this.txAddress.Text = "255.255.255.255";
      // 
      // label10
      // 
      this.label10.AutoSize = true;
      this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
      this.label10.Location = new System.Drawing.Point(224, 23);
      this.label10.Name = "label10";
      this.label10.Size = new System.Drawing.Size(11, 13);
      this.label10.TabIndex = 8;
      this.label10.Text = ":";
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.chkResumeReleased);
      this.groupBox2.Controls.Add(this.chkRemove);
      this.groupBox2.Controls.Add(this.label12);
      this.groupBox2.Controls.Add(this.RemoveLeading);
      this.groupBox2.Controls.Add(this.notTimeout);
      this.groupBox2.Controls.Add(this.chkStop);
      this.groupBox2.Controls.Add(this.chkResume);
      this.groupBox2.Controls.Add(this.label9);
      this.groupBox2.Controls.Add(this.label8);
      this.groupBox2.Location = new System.Drawing.Point(311, 12);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(226, 133);
      this.groupBox2.TabIndex = 99;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "Notification options";
      // 
      // chkResumeReleased
      // 
      this.chkResumeReleased.AutoSize = true;
      this.chkResumeReleased.Checked = true;
      this.chkResumeReleased.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkResumeReleased.Location = new System.Drawing.Point(8, 58);
      this.chkResumeReleased.Name = "chkResumeReleased";
      this.chkResumeReleased.Size = new System.Drawing.Size(182, 17);
      this.chkResumeReleased.TabIndex = 9;
      this.chkResumeReleased.Text = "Resume media after call released";
      this.chkResumeReleased.UseVisualStyleBackColor = true;
      this.chkResumeReleased.CheckedChanged += new System.EventHandler(this.chkResumeReleased_CheckedChanged);
      // 
      // chkRemove
      // 
      this.chkRemove.AutoSize = true;
      this.chkRemove.Checked = true;
      this.chkRemove.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkRemove.Location = new System.Drawing.Point(8, 84);
      this.chkRemove.Name = "chkRemove";
      this.chkRemove.Size = new System.Drawing.Size(103, 17);
      this.chkRemove.TabIndex = 10;
      this.chkRemove.Text = "Remove leading";
      this.chkRemove.UseVisualStyleBackColor = true;
      this.chkRemove.CheckedChanged += new System.EventHandler(this.chkRemoveCheckedChanged);
      // 
      // label12
      // 
      this.label12.AutoSize = true;
      this.label12.Location = new System.Drawing.Point(154, 85);
      this.label12.Name = "label12";
      this.label12.Size = new System.Drawing.Size(48, 13);
      this.label12.TabIndex = 99;
      this.label12.Text = "from CID";
      // 
      // RemoveLeading
      // 
      this.RemoveLeading.Increment = new decimal(new int[] {
            9,
            0,
            0,
            0});
      this.RemoveLeading.Location = new System.Drawing.Point(119, 81);
      this.RemoveLeading.Maximum = new decimal(new int[] {
            9,
            0,
            0,
            0});
      this.RemoveLeading.Name = "RemoveLeading";
      this.RemoveLeading.Size = new System.Drawing.Size(31, 20);
      this.RemoveLeading.TabIndex = 11;
      // 
      // groupBox3
      // 
      this.groupBox3.Controls.Add(this.textBox3);
      this.groupBox3.Controls.Add(this.txExtensions);
      this.groupBox3.Controls.Add(this.txChannels);
      this.groupBox3.Controls.Add(this.label2);
      this.groupBox3.Controls.Add(this.label5);
      this.groupBox3.Location = new System.Drawing.Point(11, 151);
      this.groupBox3.Name = "groupBox3";
      this.groupBox3.Size = new System.Drawing.Size(287, 253);
      this.groupBox3.TabIndex = 99;
      this.groupBox3.TabStop = false;
      this.groupBox3.Text = "Filters";
      // 
      // textBox3
      // 
      this.textBox3.BackColor = System.Drawing.SystemColors.Control;
      this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
      this.textBox3.Location = new System.Drawing.Point(9, 208);
      this.textBox3.Multiline = true;
      this.textBox3.Name = "textBox3";
      this.textBox3.ReadOnly = true;
      this.textBox3.Size = new System.Drawing.Size(264, 37);
      this.textBox3.TabIndex = 99;
      this.textBox3.Text = "Filter strings are regular expressions.\r\nYou can enter multiple expressions in ea" +
          "ch row.";
      this.textBox3.WordWrap = false;
      // 
      // txExtensions
      // 
      this.txExtensions.AcceptsReturn = true;
      this.txExtensions.Location = new System.Drawing.Point(9, 127);
      this.txExtensions.Multiline = true;
      this.txExtensions.Name = "txExtensions";
      this.txExtensions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.txExtensions.Size = new System.Drawing.Size(265, 75);
      this.txExtensions.TabIndex = 14;
      this.txExtensions.WordWrap = false;
      // 
      // txChannels
      // 
      this.txChannels.AcceptsReturn = true;
      this.txChannels.Location = new System.Drawing.Point(9, 32);
      this.txChannels.Multiline = true;
      this.txChannels.Name = "txChannels";
      this.txChannels.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.txChannels.Size = new System.Drawing.Size(265, 75);
      this.txChannels.TabIndex = 13;
      this.txChannels.WordWrap = false;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(6, 111);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(216, 13);
      this.label2.TabIndex = 99;
      this.label2.Text = "Internal extensions (to ignore outgoing calls):";
      // 
      // groupBox4
      // 
      this.groupBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
      this.groupBox4.Controls.Add(this.pictureBox1);
      this.groupBox4.Controls.Add(this.btnOK);
      this.groupBox4.Controls.Add(this.btnCancel);
      this.groupBox4.Location = new System.Drawing.Point(311, 151);
      this.groupBox4.Name = "groupBox4";
      this.groupBox4.Size = new System.Drawing.Size(226, 253);
      this.groupBox4.TabIndex = 99;
      this.groupBox4.TabStop = false;
      // 
      // pictureBox1
      // 
      this.pictureBox1.Image = global::AsteriskCID.Properties.Resources.asterisk_logo;
      this.pictureBox1.Location = new System.Drawing.Point(0, 8);
      this.pictureBox1.Name = "pictureBox1";
      this.pictureBox1.Size = new System.Drawing.Size(225, 204);
      this.pictureBox1.TabIndex = 17;
      this.pictureBox1.TabStop = false;
      // 
      // frmConfig
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(548, 414);
      this.Controls.Add(this.groupBox4);
      this.Controls.Add(this.groupBox3);
      this.Controls.Add(this.groupBox2);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.label7);
      this.Name = "frmConfig";
      this.Text = "Astersik CallerID";
      this.Load += new System.EventHandler(this.frmConfig_Load);
      ((System.ComponentModel.ISupportInitialize)(this.dbgLevel)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.notTimeout)).EndInit();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.RemoveLeading)).EndInit();
      this.groupBox3.ResumeLayout(false);
      this.groupBox3.PerformLayout();
      this.groupBox4.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();

    }
    private System.Windows.Forms.CheckBox chkRemove;
    private System.Windows.Forms.NumericUpDown RemoveLeading;
    private System.Windows.Forms.Label label12;

    #endregion

    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.CheckBox chkStop;
    private System.Windows.Forms.CheckBox chkResume;
    private System.Windows.Forms.NumericUpDown dbgLevel;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.NumericUpDown notTimeout;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox txSecret;
    private System.Windows.Forms.TextBox txUsername;
    private System.Windows.Forms.TextBox txPort;
    private System.Windows.Forms.TextBox txAddress;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.GroupBox groupBox3;
    private System.Windows.Forms.TextBox textBox3;
    private System.Windows.Forms.TextBox txExtensions;
    private System.Windows.Forms.TextBox txChannels;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.GroupBox groupBox4;
    private System.Windows.Forms.PictureBox pictureBox1;
    private System.Windows.Forms.CheckBox chkResumeReleased;
    
    
  }
}
