using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Text;
using System.Windows.Forms;

// Token: 0x02000036 RID: 54
internal partial class FeedbackUI : Form
{
	// Token: 0x060002B9 RID: 697 RVA: 0x00005342 File Offset: 0x00003542
	public FeedbackUI()
	{
		this.InitializeComponent();
	}

	// Token: 0x060002BA RID: 698 RVA: 0x000117E4 File Offset: 0x0000F9E4
	private void SendBtn_Click(object sender, EventArgs e)
	{
		try
		{
			string text = FeedbackUI.smethod_1(FeedbackUI.smethod_0(this.FeedbackSUBText));
			string string_ = FeedbackUI.smethod_1(FeedbackUI.smethod_0(this.FeedbackMSGText));
			if (FeedbackUI.smethod_2(text, "") || FeedbackUI.smethod_2(string_, "") || FeedbackUI.smethod_3(text) < 5 || FeedbackUI.smethod_3(string_) < 5)
			{
				Class21.smethod_11("Please fill the empty boxes", 3000);
			}
			else
			{
				string string_2 = FeedbackUI.smethod_6(FeedbackUI.smethod_6(FeedbackUI.smethod_6(FeedbackUI.smethod_6(Class4.smethod_1(Class21.smethod_9("HTML.FeedbackReport.html"), FeedbackUI.smethod_4()), "%FB_SUBJECT%", FeedbackUI.smethod_6(FeedbackUI.smethod_5(text), "\n", "</br>")), "%FB_MESSAGE%", FeedbackUI.smethod_6(FeedbackUI.smethod_5(string_), "\n", "</br>")), "%CLIENT_NAME%", FeedbackUI.smethod_5(Class5.string_0)), "%CLIENT_HWID%", FeedbackUI.smethod_5(Class5.string_4));
				Class21.smethod_6(FeedbackUI.smethod_7("[Feedback] ", text), string_2);
				this.bool_0 = true;
				FeedbackUI.smethod_8(this);
			}
		}
		catch (WebException)
		{
			Class21.smethod_11("No internet connection", 3000);
		}
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00005357 File Offset: 0x00003557
	protected virtual void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			FeedbackUI.smethod_9(this.icontainer_0);
		}
		base.Dispose(disposing);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0000471F File Offset: 0x0000291F
	static string smethod_0(Control control_0)
	{
		return control_0.Text;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00004379 File Offset: 0x00002579
	static string smethod_1(string string_0)
	{
		return string_0.Trim();
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0000434F File Offset: 0x0000254F
	static bool smethod_2(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x000040B9 File Offset: 0x000022B9
	static int smethod_3(string string_0)
	{
		return string_0.Length;
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x000041B0 File Offset: 0x000023B0
	static Encoding smethod_4()
	{
		return Encoding.UTF8;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x000041B7 File Offset: 0x000023B7
	static string smethod_5(string string_0)
	{
		return WebUtility.HtmlEncode(string_0);
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x000041BF File Offset: 0x000023BF
	static string smethod_6(string string_0, string string_1, string string_2)
	{
		return string_0.Replace(string_1, string_2);
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_7(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00004730 File Offset: 0x00002930
	static void smethod_8(Form form_0)
	{
		form_0.Close();
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_9(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_10(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00004740 File Offset: 0x00002940
	static ComponentResourceManager smethod_11(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0000474F File Offset: 0x0000294F
	static TextBox smethod_12()
	{
		return new TextBox();
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00004756 File Offset: 0x00002956
	static Label smethod_13()
	{
		return new Label();
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00004748 File Offset: 0x00002948
	static Button smethod_14()
	{
		return new Button();
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0000475D File Offset: 0x0000295D
	static void smethod_15(Control control_0)
	{
		control_0.SuspendLayout();
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0000537C File Offset: 0x0000357C
	static void smethod_16(TextBoxBase textBoxBase_0, BorderStyle borderStyle_0)
	{
		textBoxBase_0.BorderStyle = borderStyle_0;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00004765 File Offset: 0x00002965
	static Font smethod_17(string string_0, float float_0)
	{
		return new Font(string_0, float_0);
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0000476E File Offset: 0x0000296E
	static void smethod_18(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	// Token: 0x04000125 RID: 293
	public bool bool_0;

	// Token: 0x04000126 RID: 294
	private IContainer icontainer_0 = null;
}
