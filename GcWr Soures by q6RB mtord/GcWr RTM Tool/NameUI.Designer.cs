// Token: 0x02000037 RID: 55
internal partial class NameUI : global::System.Windows.Forms.Form
{
	// Token: 0x060002D4 RID: 724 RVA: 0x00011DD4 File Offset: 0x0000FFD4
	private void InitializeComponent()
	{
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = global::NameUI.smethod_4(global::NameUI.smethod_3(typeof(global::NameUI).TypeHandle));
		this.NameText = global::NameUI.smethod_5();
		this.SubmitBnt = global::NameUI.smethod_6();
		this.NameIsValid = new global::Control0();
		global::NameUI.smethod_7(this);
		global::NameUI.smethod_8(this.NameText, global::System.Windows.Forms.BorderStyle.FixedSingle);
		global::NameUI.smethod_10(this.NameText, global::NameUI.smethod_9("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0));
		this.NameText.Location = new global::System.Drawing.Point(7, 7);
		this.NameText.Name = "NameText";
		this.NameText.Size = new global::System.Drawing.Size(172, 23);
		this.NameText.TabIndex = 7;
		this.NameText.Text = "Your Username?";
		this.NameText.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		this.NameText.TextChanged += new global::System.EventHandler(this.NameText_TextChanged);
		this.SubmitBnt.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.SubmitBnt.Location = new global::System.Drawing.Point(7, 33);
		this.SubmitBnt.Name = "SubmitBnt";
		this.SubmitBnt.Size = new global::System.Drawing.Size(172, 23);
		this.SubmitBnt.TabIndex = 6;
		this.SubmitBnt.Text = "Submit";
		this.SubmitBnt.UseVisualStyleBackColor = true;
		this.SubmitBnt.Click += new global::System.EventHandler(this.SubmitBnt_Click);
		this.NameIsValid.Boolean_0 = false;
		this.NameIsValid.Location = new global::System.Drawing.Point(5, 6);
		this.NameIsValid.Name = "NameIsValid";
		this.NameIsValid.Size = new global::System.Drawing.Size(3, 23);
		this.NameIsValid.TabIndex = 8;
		this.NameIsValid.Text = "colorUI1";
		this.NameIsValid.Boolean_1 = true;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = global::System.Drawing.Color.White;
		base.ClientSize = new global::System.Drawing.Size(187, 64);
		base.Controls.Add(this.NameIsValid);
		base.Controls.Add(this.NameText);
		base.Controls.Add(this.SubmitBnt);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "NameUI";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "NameUI";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x0400012E RID: 302
	private global::System.Windows.Forms.TextBox NameText;

	// Token: 0x0400012F RID: 303
	private global::System.Windows.Forms.Button SubmitBnt;

	// Token: 0x04000130 RID: 304
	private global::Control0 NameIsValid;
}
