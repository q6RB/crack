// Token: 0x02000036 RID: 54
internal partial class FeedbackUI : global::System.Windows.Forms.Form
{
	// Token: 0x060002BC RID: 700 RVA: 0x00011928 File Offset: 0x0000FB28
	private void InitializeComponent()
	{
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = global::FeedbackUI.smethod_11(global::FeedbackUI.smethod_10(typeof(global::FeedbackUI).TypeHandle));
		this.FeedbackSUBText = global::FeedbackUI.smethod_12();
		this.FeedbackSubLabel = global::FeedbackUI.smethod_13();
		this.ExplainLabel = global::FeedbackUI.smethod_13();
		this.SendBtn = global::FeedbackUI.smethod_14();
		this.FeedbackMSGText = global::FeedbackUI.smethod_12();
		this.FeedbackMsgLabel = global::FeedbackUI.smethod_13();
		global::FeedbackUI.smethod_15(this);
		global::FeedbackUI.smethod_16(this.FeedbackSUBText, global::System.Windows.Forms.BorderStyle.FixedSingle);
		global::FeedbackUI.smethod_18(this.FeedbackSUBText, global::FeedbackUI.smethod_17("Segoe UI", 9f));
		this.FeedbackSUBText.Location = new global::System.Drawing.Point(15, 27);
		this.FeedbackSUBText.MaxLength = 64;
		this.FeedbackSUBText.Name = "FeedbackSUBText";
		this.FeedbackSUBText.Size = new global::System.Drawing.Size(381, 23);
		this.FeedbackSUBText.TabIndex = 19;
		this.FeedbackSubLabel.AutoSize = true;
		this.FeedbackSubLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.FeedbackSubLabel.Location = new global::System.Drawing.Point(12, 9);
		this.FeedbackSubLabel.Name = "FeedbackSubLabel";
		this.FeedbackSubLabel.Size = new global::System.Drawing.Size(49, 15);
		this.FeedbackSubLabel.TabIndex = 22;
		this.FeedbackSubLabel.Text = "Subject:";
		this.ExplainLabel.AutoSize = true;
		this.ExplainLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ExplainLabel.Location = new global::System.Drawing.Point(12, 249);
		this.ExplainLabel.Name = "ExplainLabel";
		this.ExplainLabel.Size = new global::System.Drawing.Size(214, 15);
		this.ExplainLabel.TabIndex = 21;
		this.ExplainLabel.Text = "The feedback will be sent to the creator";
		this.SendBtn.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.SendBtn.Location = new global::System.Drawing.Point(290, 245);
		this.SendBtn.Name = "SendBtn";
		this.SendBtn.Size = new global::System.Drawing.Size(106, 23);
		this.SendBtn.TabIndex = 20;
		this.SendBtn.Text = "Send Feedback";
		this.SendBtn.UseVisualStyleBackColor = true;
		this.SendBtn.Click += new global::System.EventHandler(this.SendBtn_Click);
		this.FeedbackMSGText.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.FeedbackMSGText.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.FeedbackMSGText.Location = new global::System.Drawing.Point(15, 71);
		this.FeedbackMSGText.MaxLength = 2000;
		this.FeedbackMSGText.Multiline = true;
		this.FeedbackMSGText.Name = "FeedbackMSGText";
		this.FeedbackMSGText.Size = new global::System.Drawing.Size(381, 168);
		this.FeedbackMSGText.TabIndex = 23;
		this.FeedbackMsgLabel.AutoSize = true;
		this.FeedbackMsgLabel.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.FeedbackMsgLabel.Location = new global::System.Drawing.Point(12, 53);
		this.FeedbackMsgLabel.Name = "FeedbackMsgLabel";
		this.FeedbackMsgLabel.Size = new global::System.Drawing.Size(56, 15);
		this.FeedbackMsgLabel.TabIndex = 18;
		this.FeedbackMsgLabel.Text = "Message:";
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = global::System.Drawing.Color.White;
		base.ClientSize = new global::System.Drawing.Size(405, 280);
		base.Controls.Add(this.FeedbackSUBText);
		base.Controls.Add(this.FeedbackSubLabel);
		base.Controls.Add(this.ExplainLabel);
		base.Controls.Add(this.SendBtn);
		base.Controls.Add(this.FeedbackMSGText);
		base.Controls.Add(this.FeedbackMsgLabel);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.Location = new global::System.Drawing.Point(421, 319);
		base.MaximizeBox = false;
		this.MaximumSize = new global::System.Drawing.Size(421, 319);
		base.MinimizeBox = false;
		this.MinimumSize = new global::System.Drawing.Size(421, 319);
		base.Name = "FeedbackUI";
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Freedback";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x04000127 RID: 295
	private global::System.Windows.Forms.TextBox FeedbackSUBText;

	// Token: 0x04000128 RID: 296
	private global::System.Windows.Forms.Label FeedbackSubLabel;

	// Token: 0x04000129 RID: 297
	private global::System.Windows.Forms.Label ExplainLabel;

	// Token: 0x0400012A RID: 298
	private global::System.Windows.Forms.Button SendBtn;

	// Token: 0x0400012B RID: 299
	private global::System.Windows.Forms.TextBox FeedbackMSGText;

	// Token: 0x0400012C RID: 300
	private global::System.Windows.Forms.Label FeedbackMsgLabel;
}
