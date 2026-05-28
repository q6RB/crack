using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000026 RID: 38
internal static class Class20
{
	// Token: 0x0600016A RID: 362 RVA: 0x0000B010 File Offset: 0x00009210
	public static void smethod_0()
	{
		uint num = 8036432U;
		byte[] array = new byte[4];
		Class20.smethod_10(array, fieldof(Class33.int_9).FieldHandle);
		Class17.smethod_5(num, array);
		Class17.smethod_5(268566528U, new byte[10324]);
		byte[] array2 = new byte[136];
		Class20.smethod_10(array2, fieldof(Class33.struct17_0).FieldHandle);
		byte[] byte_ = array2;
		Class17.smethod_5(8036436U, byte_);
		uint num2 = 8036432U;
		byte[] array3 = new byte[4];
		Class20.smethod_10(array3, fieldof(Class33.int_3).FieldHandle);
		Class17.smethod_5(num2, array3);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000B08C File Offset: 0x0000928C
	public static ulong smethod_1(uint uint_1, params object[] object_0)
	{
		int num = object_0.Length;
		int i = 0;
		uint num2 = 0U;
		uint num3 = 0U;
		uint num4 = 0U;
		uint num5 = 0U;
		while (i < num)
		{
			if (!(object_0[i] is int))
			{
				if (!(object_0[i] is uint))
				{
					if (!(object_0[i] is string))
					{
						if (object_0[i] is float)
						{
							Class17.smethod_40(268566564U + num4 * 4U, (float)object_0[i], true);
							num4 += 1U;
						}
						else if (object_0[i] is float[])
						{
							float[] array = (float[])object_0[i];
							uint uint_2 = 268570624U + num5 * 4U;
							Class17.smethod_48(uint_2, array, true);
							Class17.smethod_38(268566528U + num2 * 4U, uint_2, true);
							num2 += 1U;
							num5 += (uint)array.Length;
						}
					}
					else
					{
						uint uint_3 = 268574720U + num3 * 1024U;
						Class17.smethod_9(uint_3, Class20.smethod_12(Class20.smethod_11(object_0[i]), "\0"));
						Class17.smethod_38(268566528U + num2 * 4U, uint_3, true);
						num2 += 1U;
						num3 += 1U;
					}
				}
				else
				{
					Class17.smethod_38(268566528U + num2 * 4U, (uint)object_0[i], true);
					num2 += 1U;
				}
			}
			else
			{
				Class17.smethod_35(268566528U + num2 * 4U, (int)object_0[i], true);
				num2 += 1U;
			}
			i++;
		}
		Class17.smethod_38(268566604U, uint_1, true);
		Class20.smethod_13(20);
		return Class17.smethod_23(268566608U, true);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00004777 File Offset: 0x00002977
	public static void smethod_2(string string_0)
	{
		Class17.smethod_9(268763136U, string_0);
		Class20.smethod_13(50);
		Class17.smethod_9(268763136U, "\0");
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000479C File Offset: 0x0000299C
	public static void smethod_3(string string_0)
	{
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			string_0
		});
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00004157 File Offset: 0x00002357
	public static void smethod_4(int int_0, string string_0)
	{
		Class20.smethod_1(3448684U, new object[]
		{
			int_0,
			1,
			string_0
		});
	}

	// Token: 0x0600016F RID: 367 RVA: 0x000047BC File Offset: 0x000029BC
	public static void smethod_5(int int_0, string string_0)
	{
		Class20.smethod_4(int_0, Class20.smethod_14("2 1060 \"", string_0, "\""));
	}

	// Token: 0x06000170 RID: 368 RVA: 0x000047D4 File Offset: 0x000029D4
	public static void smethod_6(int int_0, string string_0, int int_1 = 0)
	{
		Class20.smethod_1(3448684U, new object[]
		{
			int_0,
			0,
			string_0
		});
	}

	// Token: 0x06000171 RID: 369 RVA: 0x000047D4 File Offset: 0x000029D4
	public static void smethod_7(int int_0, string string_0)
	{
		Class20.smethod_1(3448684U, new object[]
		{
			int_0,
			0,
			string_0
		});
	}

	// Token: 0x06000172 RID: 370 RVA: 0x000047FD File Offset: 0x000029FD
	public static void smethod_8(uint uint_1, string string_0)
	{
		Class20.smethod_4((int)uint_1, Class20.smethod_14("O \"", string_0, "\""));
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00004815 File Offset: 0x00002A15
	public static void smethod_9(uint uint_1, string string_0)
	{
		Class20.smethod_4((int)uint_1, Class20.smethod_14("< \"", string_0, "\""));
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000419E File Offset: 0x0000239E
	static void smethod_10(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00004306 File Offset: 0x00002506
	static string smethod_11(object object_0)
	{
		return object_0.ToString();
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_12(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000405F File Offset: 0x0000225F
	static void smethod_13(int int_0)
	{
		Thread.Sleep(int_0);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00004842 File Offset: 0x00002A42
	static string smethod_14(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	// Token: 0x04000070 RID: 112
	public static uint[] uint_0 = new uint[]
	{
		8036432U
	};
}
