using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000037 RID: 55
internal partial class NameUI : Form
{
	// Token: 0x060002D0 RID: 720 RVA: 0x00005385 File Offset: 0x00003585
	public NameUI()
	{
		this.InitializeComponent();
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x0000539A File Offset: 0x0000359A
	private void SubmitBnt_Click(object sender, EventArgs e)
	{
		if (!Class5.smethod_1(NameUI.smethod_0(this.NameText)))
		{
			Class21.smethod_11("Invalid Name", 3000);
		}
		else
		{
			Class5.string_0 = NameUI.smethod_0(this.NameText);
			NameUI.smethod_1(this);
		}
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x000053D8 File Offset: 0x000035D8
	private void NameText_TextChanged(object sender, EventArgs e)
	{
		this.NameIsValid.Boolean_0 = Class5.smethod_1(NameUI.smethod_0(this.NameText));
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x000053F5 File Offset: 0x000035F5
	protected virtual void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			NameUI.smethod_2(this.icontainer_0);
		}
		base.Dispose(disposing);
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x0000471F File Offset: 0x0000291F
	static string smethod_0(Control control_0)
	{
		return control_0.Text;
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00004730 File Offset: 0x00002930
	static void smethod_1(Form form_0)
	{
		form_0.Close();
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_2(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_3(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00004740 File Offset: 0x00002940
	static ComponentResourceManager smethod_4(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	// Token: 0x060002DA RID: 730 RVA: 0x0000474F File Offset: 0x0000294F
	static TextBox smethod_5()
	{
		return new TextBox();
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00004748 File Offset: 0x00002948
	static Button smethod_6()
	{
		return new Button();
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0000475D File Offset: 0x0000295D
	static void smethod_7(Control control_0)
	{
		control_0.SuspendLayout();
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0000537C File Offset: 0x0000357C
	static void smethod_8(TextBoxBase textBoxBase_0, BorderStyle borderStyle_0)
	{
		textBoxBase_0.BorderStyle = borderStyle_0;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0000541A File Offset: 0x0000361A
	static Font smethod_9(string string_0, float float_0, FontStyle fontStyle_0, GraphicsUnit graphicsUnit_0, byte byte_0)
	{
		return new Font(string_0, float_0, fontStyle_0, graphicsUnit_0, byte_0);
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0000476E File Offset: 0x0000296E
	static void smethod_10(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	// Token: 0x0400012D RID: 301
	private IContainer icontainer_0 = null;
}
