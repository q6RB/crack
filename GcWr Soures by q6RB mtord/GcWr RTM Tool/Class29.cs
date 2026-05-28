using System;
using System.Windows.Forms;

// Token: 0x02000032 RID: 50
internal class Class29 : ProgressBar
{
	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000200 RID: 512 RVA: 0x0000C1AC File Offset: 0x0000A3AC
	protected virtual CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			CreateParams createParams_ = createParams;
			Class29.smethod_1(createParams_, Class29.smethod_0(createParams_) | 3);
			return createParams;
		}
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00004BF8 File Offset: 0x00002DF8
	static int smethod_0(CreateParams createParams_0)
	{
		return createParams_0.Style;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00004C00 File Offset: 0x00002E00
	static void smethod_1(CreateParams createParams_0, int int_0)
	{
		createParams_0.Style = int_0;
	}
}
