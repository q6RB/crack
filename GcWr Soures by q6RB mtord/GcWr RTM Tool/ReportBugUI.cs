using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

// Token: 0x02000025 RID: 37
internal partial class ReportBugUI : Form
{
	// Token: 0x0600014E RID: 334 RVA: 0x0000A700 File Offset: 0x00008900
	public ReportBugUI(Exception ex)
	{
		this.InitializeComponent();
		if (ReportBugUI.smethod_0(ex) != null)
		{
			ex = ReportBugUI.smethod_0(ex);
		}
		while (ReportBugUI.smethod_3(ReportBugUI.smethod_1(ex), ReportBugUI.smethod_2(typeof(TargetInvocationException).TypeHandle)) && ReportBugUI.smethod_0(ex) != null)
		{
			ex = ReportBugUI.smethod_0(ex);
		}
		ReportBugUI.smethod_5(this.ExNameText, ReportBugUI.smethod_4(ReportBugUI.smethod_1(ex)));
		ReportBugUI.smethod_5(this.ExMessageText, ReportBugUI.smethod_6(ex));
		ReportBugUI.smethod_5(this.ExStackTraceText, ReportBugUI.smethod_7(ex));
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0000A798 File Offset: 0x00008998
	private void SendBtn_Click(object sender, EventArgs e)
	{
		try
		{
			string string_ = ReportBugUI.smethod_9(ReportBugUI.smethod_8(this.ClientMessageText));
			string text = ReportBugUI.smethod_12(ReportBugUI.smethod_12(ReportBugUI.smethod_12(ReportBugUI.smethod_12(ReportBugUI.smethod_12(ReportBugUI.smethod_12(Class4.smethod_1(Class21.smethod_9("HTML.ExceptionReport.html"), ReportBugUI.smethod_10()), "%EX_NAME%", ReportBugUI.smethod_11(ReportBugUI.smethod_8(this.ExNameText))), "%EX_MESSAGE%", ReportBugUI.smethod_12(ReportBugUI.smethod_11(ReportBugUI.smethod_8(this.ExMessageText)), "\n", "</br>")), "%EX_STACKTRACE%", ReportBugUI.smethod_12(ReportBugUI.smethod_11(ReportBugUI.smethod_8(this.ExStackTraceText)), "\n", "</br>")), "%CLIENT_NAME%", ReportBugUI.smethod_11(Class5.string_0)), "%CLIENT_HWID%", ReportBugUI.smethod_11(Class5.string_4)), "%CLIENT_MESSAGE%", ReportBugUI.smethod_12(ReportBugUI.smethod_11(string_), "\n", "</br>"));
			if (ReportBugUI.smethod_13(string_, ""))
			{
				text = ReportBugUI.smethod_12(text, "style=\"display: none;\"", "");
			}
			Class21.smethod_6(ReportBugUI.smethod_14("[Bug] ", ReportBugUI.smethod_8(this.ExNameText)), text);
			ReportBugUI.smethod_15(this);
		}
		catch (WebException)
		{
			Class21.smethod_11("No internet connection", 3000);
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x000046DD File Offset: 0x000028DD
	private void ReportBugUI_FormClosed(object sender, FormClosedEventArgs e)
	{
		ReportBugUI.smethod_16(0);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x000046E5 File Offset: 0x000028E5
	static Exception smethod_0(Exception exception_0)
	{
		return exception_0.InnerException;
	}

	// Token: 0x06000153 RID: 339 RVA: 0x000046ED File Offset: 0x000028ED
	static Type smethod_1(Exception exception_0)
	{
		return exception_0.GetType();
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x000046F5 File Offset: 0x000028F5
	static bool smethod_3(Type type_0, Type type_1)
	{
		return type_0 == type_1;
	}

	// Token: 0x06000156 RID: 342 RVA: 0x000046FE File Offset: 0x000028FE
	static string smethod_4(Type type_0)
	{
		return type_0.FullName;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00004706 File Offset: 0x00002906
	static void smethod_5(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000470F File Offset: 0x0000290F
	static string smethod_6(Exception exception_0)
	{
		return exception_0.Message;
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00004717 File Offset: 0x00002917
	static string smethod_7(Exception exception_0)
	{
		return exception_0.StackTrace;
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0000471F File Offset: 0x0000291F
	static string smethod_8(Control control_0)
	{
		return control_0.Text;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00004379 File Offset: 0x00002579
	static string smethod_9(string string_0)
	{
		return string_0.Trim();
	}

	// Token: 0x0600015C RID: 348 RVA: 0x000041B0 File Offset: 0x000023B0
	static Encoding smethod_10()
	{
		return Encoding.UTF8;
	}

	// Token: 0x0600015D RID: 349 RVA: 0x000041B7 File Offset: 0x000023B7
	static string smethod_11(string string_0)
	{
		return WebUtility.HtmlEncode(string_0);
	}

	// Token: 0x0600015E RID: 350 RVA: 0x000041BF File Offset: 0x000023BF
	static string smethod_12(string string_0, string string_1, string string_2)
	{
		return string_0.Replace(string_1, string_2);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00004727 File Offset: 0x00002927
	static bool smethod_13(string string_0, string string_1)
	{
		return string_0 != string_1;
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_14(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00004730 File Offset: 0x00002930
	static void smethod_15(Form form_0)
	{
		form_0.Close();
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00004738 File Offset: 0x00002938
	static void smethod_16(int int_0)
	{
		Environment.Exit(int_0);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00004740 File Offset: 0x00002940
	static ComponentResourceManager smethod_17(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00004748 File Offset: 0x00002948
	static Button smethod_18()
	{
		return new Button();
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0000474F File Offset: 0x0000294F
	static TextBox smethod_19()
	{
		return new TextBox();
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00004756 File Offset: 0x00002956
	static Label smethod_20()
	{
		return new Label();
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000475D File Offset: 0x0000295D
	static void smethod_21(Control control_0)
	{
		control_0.SuspendLayout();
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00004765 File Offset: 0x00002965
	static Font smethod_22(string string_0, float float_0)
	{
		return new Font(string_0, float_0);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000476E File Offset: 0x0000296E
	static void smethod_23(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}
}
