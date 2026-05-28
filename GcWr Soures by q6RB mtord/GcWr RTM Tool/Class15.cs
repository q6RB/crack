using System;
using System.Runtime.CompilerServices;

// Token: 0x02000014 RID: 20
internal static class Class15
{
	// Token: 0x060000BB RID: 187 RVA: 0x000043E7 File Offset: 0x000025E7
	// Note: this type is marked as 'beforefieldinit'.
	static Class15()
	{
		byte[] array_ = new byte[2260];
		Class15.smethod_0(array_, fieldof(Class33.struct19_0).FieldHandle);
		Class15.byte_0 = array_;
		byte[] array_2 = new byte[3924];
		Class15.smethod_0(array_2, fieldof(Class33.struct20_0).FieldHandle);
		Class15.byte_1 = array_2;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0000419E File Offset: 0x0000239E
	static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	// Token: 0x0400004A RID: 74
	public static byte[] byte_0;

	// Token: 0x0400004B RID: 75
	public static byte[] byte_1;
}
