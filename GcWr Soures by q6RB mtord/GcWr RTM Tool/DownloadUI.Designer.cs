// Token: 0x02000030 RID: 48
internal partial class DownloadUI : global::System.Windows.Forms.Form
{
	// Token: 0x060001EE RID: 494 RVA: 0x0000C078 File Offset: 0x0000A278
	private void InitializeComponent()
	{
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = global::DownloadUI.smethod_7(global::DownloadUI.smethod_6(typeof(global::DownloadUI).TypeHandle));
		this.DownloadBar = new global::Class29();
		global::DownloadUI.smethod_8(this);
		this.DownloadBar.Location = new global::System.Drawing.Point(5, 8);
		this.DownloadBar.Name = "DownloadBar";
		this.DownloadBar.Size = new global::System.Drawing.Size(260, 34);
		this.DownloadBar.TabIndex = 9;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new global::System.Drawing.Size(270, 49);
		base.Controls.Add(this.DownloadBar);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DownloadUI";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "DownloadUI";
		base.Load += new global::System.EventHandler(this.DownloadUI_Load);
		base.Shown += new global::System.EventHandler(this.DownloadUI_Shown);
		base.ResumeLayout(false);
	}

	// Token: 0x040000C7 RID: 199
	private global::Class29 DownloadBar;
}
