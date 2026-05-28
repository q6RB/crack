using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Token: 0x02000031 RID: 49
internal static class Class28
{
	// Token: 0x060001FD RID: 509
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SendMessage(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x060001FE RID: 510 RVA: 0x00004BCA File Offset: 0x00002DCA
	internal static void smethod_0(this ProgressBar progressBar_0, int int_0)
	{
		Class28.SendMessage(Class28.smethod_1(progressBar_0), 1040U, (IntPtr)int_0, IntPtr.Zero);
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00004BE8 File Offset: 0x00002DE8
	static IntPtr smethod_1(Control control_0)
	{
		return control_0.Handle;
	}
}
