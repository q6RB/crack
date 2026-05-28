// Token: 0x02000025 RID: 37
internal partial class ReportBugUI : global::System.Windows.Forms.Form
{
	// Token: 0x06000151 RID: 337 RVA: 0x0000A8F0 File Offset: 0x00008AF0
	private void InitializeComponent()
	{
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = global::ReportBugUI.smethod_17(global::ReportBugUI.smethod_2(typeof(global::ReportBugUI).TypeHandle));
		this.SendBtn = global::ReportBugUI.smethod_18();
		this.ClientMessageText = global::ReportBugUI.smethod_19();
		this.ClientMessageLabel = global::ReportBugUI.smethod_20();
		this.ExStackTraceText = global::ReportBugUI.smethod_19();
		this.ExStackTraceLabel = global::ReportBugUI.smethod_20();
		this.ExMessageText = global::ReportBugUI.smethod_19();
		this.ExMessageLabel = global::ReportBugUI.smethod_20();
		this.ExNameText = global::ReportBugUI.smethod_19();
		this.ExNameLabel = global::ReportBugUI.smethod_20();
		this.ExplainLabel = global::ReportBugUI.smethod_20();
		global::ReportBugUI.smethod_21(this);
		global::ReportBugUI.smethod_23(this.SendBtn, global::ReportBugUI.smethod_22("Segoe UI", 9f));
		this.SendBtn.Location = new global::System.Drawing.Point(530, 315);
		this.SendBtn.Name = "SendBtn";
		this.SendBtn.Size = new global::System.Drawing.Size(98, 23);
		this.SendBtn.TabIndex = 8;
		this.SendBtn.Text = "Send Report";
		this.SendBtn.UseVisualStyleBackColor = true;
		this.SendBtn.Click += new global::System.EventHandler(this.SendBtn_Click);
		this.ClientMessageText.AcceptsTab = true;
		this.ClientMessageText.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.ClientMessageText.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ClientMessageText.Location = new global::System.Drawing.Point(362, 27);
		this.ClientMessageText.Multiline = true;
		this.ClientMessageText.Name = "ClientMessageText";
		this.ClientMessageText.Size = new global::System.Drawing.Size(266, 90);
		this.ClientMessageText.TabIndex = 7;
		this.ClientMessageLabel.AutoSize = true;
		this.ClientMessageLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ClientMessageLabel.Location = new global::System.Drawing.Point(359, 9);
		this.ClientMessageLabel.Name = "ClientMessageLabel";
		this.ClientMessageLabel.Size = new global::System.Drawing.Size(177, 15);
		this.ClientMessageLabel.TabIndex = 6;
		this.ClientMessageLabel.Text = "How did the exception occured?";
		this.ExStackTraceText.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.ExStackTraceText.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExStackTraceText.Location = new global::System.Drawing.Point(12, 138);
		this.ExStackTraceText.Multiline = true;
		this.ExStackTraceText.Name = "ExStackTraceText";
		this.ExStackTraceText.ReadOnly = true;
		this.ExStackTraceText.Size = new global::System.Drawing.Size(616, 171);
		this.ExStackTraceText.TabIndex = 5;
		this.ExStackTraceLabel.AutoSize = true;
		this.ExStackTraceLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExStackTraceLabel.Location = new global::System.Drawing.Point(9, 120);
		this.ExStackTraceLabel.Name = "ExStackTraceLabel";
		this.ExStackTraceLabel.Size = new global::System.Drawing.Size(70, 15);
		this.ExStackTraceLabel.TabIndex = 4;
		this.ExStackTraceLabel.Text = "Stack Trace:";
		this.ExMessageText.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.ExMessageText.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExMessageText.Location = new global::System.Drawing.Point(12, 71);
		this.ExMessageText.Multiline = true;
		this.ExMessageText.Name = "ExMessageText";
		this.ExMessageText.ReadOnly = true;
		this.ExMessageText.Size = new global::System.Drawing.Size(344, 46);
		this.ExMessageText.TabIndex = 3;
		this.ExMessageLabel.AutoSize = true;
		this.ExMessageLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExMessageLabel.Location = new global::System.Drawing.Point(9, 53);
		this.ExMessageLabel.Name = "ExMessageLabel";
		this.ExMessageLabel.Size = new global::System.Drawing.Size(110, 15);
		this.ExMessageLabel.TabIndex = 2;
		this.ExMessageLabel.Text = "Exception Message:";
		this.ExNameText.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.ExNameText.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExNameText.Location = new global::System.Drawing.Point(12, 27);
		this.ExNameText.Name = "ExNameText";
		this.ExNameText.ReadOnly = true;
		this.ExNameText.Size = new global::System.Drawing.Size(344, 23);
		this.ExNameText.TabIndex = 1;
		this.ExNameLabel.AutoSize = true;
		this.ExNameLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExNameLabel.Location = new global::System.Drawing.Point(9, 9);
		this.ExNameLabel.Name = "ExNameLabel";
		this.ExNameLabel.Size = new global::System.Drawing.Size(61, 15);
		this.ExNameLabel.TabIndex = 0;
		this.ExNameLabel.Text = "Exception:";
		this.ExplainLabel.AutoSize = true;
		this.ExplainLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExplainLabel.Location = new global::System.Drawing.Point(9, 319);
		this.ExplainLabel.Name = "ExplainLabel";
		this.ExplainLabel.Size = new global::System.Drawing.Size(198, 15);
		this.ExplainLabel.TabIndex = 9;
		this.ExplainLabel.Text = "The report will be sent to the creator";
		this.BackColor = global::System.Drawing.Color.White;
		base.ClientSize = new global::System.Drawing.Size(640, 347);
		base.Controls.Add(this.ExplainLabel);
		base.Controls.Add(this.SendBtn);
		base.Controls.Add(this.ClientMessageText);
		base.Controls.Add(this.ClientMessageLabel);
		base.Controls.Add(this.ExStackTraceText);
		base.Controls.Add(this.ExStackTraceLabel);
		base.Controls.Add(this.ExMessageText);
		base.Controls.Add(this.ExMessageLabel);
		base.Controls.Add(this.ExNameText);
		base.Controls.Add(this.ExNameLabel);
		this.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		this.MaximumSize = new global::System.Drawing.Size(656, 386);
		base.MinimizeBox = false;
		this.MinimumSize = new global::System.Drawing.Size(656, 386);
		base.Name = "ReportBugUI";
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Report Bug";
		base.TopMost = true;
		base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.ReportBugUI_FormClosed);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x04000066 RID: 102
	private global::System.Windows.Forms.Label ExNameLabel;

	// Token: 0x04000067 RID: 103
	private global::System.Windows.Forms.TextBox ExNameText;

	// Token: 0x04000068 RID: 104
	private global::System.Windows.Forms.TextBox ExMessageText;

	// Token: 0x04000069 RID: 105
	private global::System.Windows.Forms.Label ExMessageLabel;

	// Token: 0x0400006A RID: 106
	private global::System.Windows.Forms.TextBox ExStackTraceText;

	// Token: 0x0400006B RID: 107
	private global::System.Windows.Forms.Label ExStackTraceLabel;

	// Token: 0x0400006C RID: 108
	private global::System.Windows.Forms.Label ClientMessageLabel;

	// Token: 0x0400006D RID: 109
	private global::System.Windows.Forms.TextBox ClientMessageText;

	// Token: 0x0400006E RID: 110
	private global::System.Windows.Forms.Button SendBtn;

	// Token: 0x0400006F RID: 111
	private global::System.Windows.Forms.Label ExplainLabel;
}
