using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

// Token: 0x02000030 RID: 48
internal partial class DownloadUI : Form
{
	// Token: 0x060001EA RID: 490 RVA: 0x00004B28 File Offset: 0x00002D28
	public DownloadUI()
	{
		this.InitializeComponent();
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000C000 File Offset: 0x0000A200
	private void DownloadUI_Shown(object sender, EventArgs e)
	{
		WebClient webClient = DownloadUI.smethod_0();
		try
		{
			DownloadUI.smethod_1(webClient, new AsyncCompletedEventHandler(this.method_0));
			DownloadUI.smethod_2(webClient, new DownloadProgressChangedEventHandler(this.method_1));
			DownloadUI.smethod_4(webClient, DownloadUI.smethod_3(this.string_0), this.string_1);
			this.DownloadBar.smethod_0(2);
		}
		finally
		{
			if (webClient != null)
			{
				DownloadUI.smethod_5(webClient);
			}
		}
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00004B53 File Offset: 0x00002D53
	private void DownloadUI_Load(object sender, EventArgs e)
	{
	}

	// Token: 0x060001ED RID: 493 RVA: 0x00004B55 File Offset: 0x00002D55
	protected virtual void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			DownloadUI.smethod_5(this.icontainer_0);
		}
		base.Dispose(disposing);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00004B7A File Offset: 0x00002D7A
	[CompilerGenerated]
	private void method_0(object sender, AsyncCompletedEventArgs e)
	{
		DownloadUI.smethod_9(this);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00004B82 File Offset: 0x00002D82
	[CompilerGenerated]
	private void method_1(object sender, DownloadProgressChangedEventArgs e)
	{
		DownloadUI.smethod_11(this.DownloadBar, DownloadUI.smethod_10(e));
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000048C4 File Offset: 0x00002AC4
	static WebClient smethod_0()
	{
		return new WebClient();
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00004B95 File Offset: 0x00002D95
	static void smethod_1(WebClient webClient_0, AsyncCompletedEventHandler asyncCompletedEventHandler_0)
	{
		webClient_0.DownloadFileCompleted += asyncCompletedEventHandler_0;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00004B9E File Offset: 0x00002D9E
	static void smethod_2(WebClient webClient_0, DownloadProgressChangedEventHandler downloadProgressChangedEventHandler_0)
	{
		webClient_0.DownloadProgressChanged += downloadProgressChangedEventHandler_0;
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00004BA7 File Offset: 0x00002DA7
	static Uri smethod_3(string string_2)
	{
		return new Uri(string_2);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00004BAF File Offset: 0x00002DAF
	static void smethod_4(WebClient webClient_0, Uri uri_0, string string_2)
	{
		webClient_0.DownloadFileAsync(uri_0, string_2);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_5(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_6(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00004740 File Offset: 0x00002940
	static ComponentResourceManager smethod_7(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000475D File Offset: 0x0000295D
	static void smethod_8(Control control_0)
	{
		control_0.SuspendLayout();
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00004730 File Offset: 0x00002930
	static void smethod_9(Form form_0)
	{
		form_0.Close();
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00004BB9 File Offset: 0x00002DB9
	static int smethod_10(ProgressChangedEventArgs progressChangedEventArgs_0)
	{
		return progressChangedEventArgs_0.ProgressPercentage;
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00004BC1 File Offset: 0x00002DC1
	static void smethod_11(ProgressBar progressBar_0, int int_0)
	{
		progressBar_0.Value = int_0;
	}

	// Token: 0x040000C4 RID: 196
	public string string_0 = "";

	// Token: 0x040000C5 RID: 197
	public string string_1 = "";

	// Token: 0x040000C6 RID: 198
	private IContainer icontainer_0 = null;
}
