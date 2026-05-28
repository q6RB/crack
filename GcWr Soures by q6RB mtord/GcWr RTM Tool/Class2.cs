using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

// Token: 0x02000005 RID: 5
internal static class Class2
{
	// Token: 0x06000045 RID: 69 RVA: 0x000040CA File Offset: 0x000022CA
	public static void smethod_0(uint uint_1, uint uint_2, bool bool_1)
	{
		Class17.smethod_38(uint_2, 1207959552U + (uint_1 - uint_2) + (bool_1 ? 1U : 0U), true);
	}

	// Token: 0x06000046 RID: 70 RVA: 0x000062E4 File Offset: 0x000044E4
	public static uint smethod_1(uint[] uint_1)
	{
		Class2.uint_0 -= (uint)(uint_1.Length * 4);
		Class17.smethod_46(Class2.uint_0, uint_1, true);
		return Class2.uint_0;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000040E5 File Offset: 0x000022E5
	public static bool smethod_2()
	{
		return Class17.smethod_12(27967579U);
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000040F1 File Offset: 0x000022F1
	public static void smethod_3(string string_0)
	{
		Class17.smethod_9(40633944U, Class2.smethod_27(string_0, "\0"));
		Class17.smethod_9(40633983U, Class2.smethod_27(string_0, "\0"));
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0000411F File Offset: 0x0000231F
	public static void smethod_4(ulong ulong_0, byte[] byte_0)
	{
		Class17.smethod_39(32538896U, ulong_0, true);
		Class17.smethod_5(32538904U, byte_0);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0000413A File Offset: 0x0000233A
	public static void smethod_5(string string_0)
	{
		Class17.smethod_17(40634143U, 4);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00006318 File Offset: 0x00004518
	public static string smethod_6()
	{
		return Class17.smethod_11(40633944U);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00006334 File Offset: 0x00004534
	public static long smethod_7()
	{
		return Class17.smethod_20(40634080U, true);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00006350 File Offset: 0x00004550
	public static ulong smethod_8()
	{
		return Class17.smethod_23(40634080U, true);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x0000636C File Offset: 0x0000456C
	public static string smethod_9()
	{
		return Class17.smethod_11(40633983U);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00004148 File Offset: 0x00002348
	public static void smethod_10(ulong ulong_0)
	{
		Class17.smethod_39(40634080U, ulong_0, true);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00004157 File Offset: 0x00002357
	public static void smethod_11(int int_0, string string_0)
	{
		Class20.smethod_1(3448684U, new object[]
		{
			int_0,
			1,
			string_0
		});
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00006388 File Offset: 0x00004588
	public static void smethod_12(uint uint_1)
	{
		Class17.smethod_5(24666955U + 22536U * uint_1, new byte[1]);
		uint num = 24645416U + 22536U * uint_1 + 1064U;
		byte[] array = new byte[4];
		Class2.smethod_28(array, fieldof(Class33.int_13).FieldHandle);
		Class17.smethod_5(num, array);
		byte[] byte_ = new byte[]
		{
			0,
			0,
			0,
			100
		};
		Class17.smethod_5(24645416U + 22536U * uint_1 + 584U, byte_);
		uint num2 = 24645416U + 22536U * uint_1;
		byte[] array2 = new byte[75];
		Class2.smethod_28(array2, fieldof(Class33.struct16_4).FieldHandle);
		Class17.smethod_5(num2, array2);
		uint num3 = 24645416U + 22536U * uint_1;
		byte[] array3 = new byte[75];
		Class2.smethod_28(array3, fieldof(Class33.struct16_0).FieldHandle);
		Class17.smethod_5(num3, array3);
		uint num4 = 24645416U + 22536U * uint_1;
		byte[] array4 = new byte[75];
		Class2.smethod_28(array4, fieldof(Class33.struct16_3).FieldHandle);
		Class17.smethod_5(num4, array4);
		uint num5 = 24645416U + 22536U * uint_1;
		byte[] array5 = new byte[75];
		Class2.smethod_28(array5, fieldof(Class33.struct16_2).FieldHandle);
		Class17.smethod_5(num5, array5);
		uint num6 = 24645416U + 22536U * uint_1;
		byte[] array6 = new byte[75];
		Class2.smethod_28(array6, fieldof(Class33.struct16_1).FieldHandle);
		Class17.smethod_5(num6, array6);
		uint num7 = 24646936U + 22536U * uint_1;
		byte[] array7 = new byte[75];
		Class2.smethod_28(array7, fieldof(Class33.struct16_3).FieldHandle);
		Class17.smethod_5(num7, array7);
		uint num8 = 24646936U + 22536U * uint_1;
		byte[] array8 = new byte[64];
		Class2.smethod_28(array8, fieldof(Class33.struct15_0).FieldHandle);
		Class17.smethod_5(num8, array8);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00006504 File Offset: 0x00004704
	public static void smethod_13(uint uint_1)
	{
		string[] array = new string[]
		{
			"D 08",
			"^ 6 90 ",
			"Y  99999999  ",
			"\\  9999999",
			"H 9999999",
			"D 9999999",
			"0 0nu290nufc209y",
			"7 ana0daud9u91 12193u1c0n9",
			": 1[03fcb19y[q90ad 130n1aa",
			"? a-8127391ny31298yasbda9",
			"V 1c3[129 n2392n13012nuc",
			"X 1-cnu1093 13 n1319n",
			"\\ 9999999",
			"^ 1c38219n q 1 vn1",
			"_ 1-39n i0iowew_#O",
			"c 103812n3 1031 1",
			"e 13128301u3131",
			"h 2c0m321JWSS",
			"i 9999999",
			"m 13111131321",
			"o 9999999",
			"r 999asdias0d-isa9999"
		};
		uint num = 24645416U + uint_1 * 22536U;
		Class17.smethod_35(num + 21536U, 0, true);
		Class2.smethod_29(20);
		uint num2 = 0U;
		while ((ulong)num2 < (ulong)((long)array.Length))
		{
			Class20.smethod_4((int)uint_1, array[(int)num2]);
			Class20.smethod_9(uint_1, "xKvex-^HÏ\u0010\u0001\0xKvex-^H00\u0006holo_9\0");
			Class20.smethod_8(uint_1, "^H\u0010\u0010ù");
			num2 += 1U;
		}
		byte[] byte_ = new byte[]
		{
			0,
			0,
			0,
			100
		};
		uint num3 = 24645648U + 22536U * uint_1;
		byte[] array2 = new byte[8];
		Class2.smethod_28(array2, fieldof(Class33.long_1).FieldHandle);
		Class17.smethod_5(num3, array2);
		Class2.smethod_29(50);
		Class17.smethod_5(24645640U + 22536U * uint_1, byte_);
		Class17.smethod_5(24646618U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		uint num4 = 24645768U + 22536U * uint_1;
		byte[] array3 = new byte[64];
		Class2.smethod_28(array3, fieldof(Class33.struct15_1).FieldHandle);
		Class17.smethod_5(num4, array3);
		Class2.smethod_29(100);
		Class17.smethod_5(24645671U + 22536U * uint_1, new byte[4]);
		Class17.smethod_5(24646112U + 22536U * uint_1, new byte[]
		{
			byte.MaxValue,
			0,
			0,
			89
		});
		Class17.smethod_5(24667044U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		Class17.smethod_5(24667620U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		Class17.smethod_5(24645456U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		Class17.smethod_5(24646618U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		Class17.smethod_5(24646503U + 22536U * uint_1, new byte[4]);
		Class17.smethod_5(39660288U + 22536U * uint_1, new byte[4]);
		Class17.smethod_5(24645416U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		Class2.smethod_29(100);
		Class17.smethod_5(24645411U + 22536U * uint_1, new byte[]
		{
			byte.MaxValue
		});
		Class17.smethod_5(24645455U + 22536U * uint_1, new byte[]
		{
			0,
			0,
			0,
			101
		});
		uint num5 = 23830304U + 22536U * uint_1 + 1064U;
		byte[] array4 = new byte[4];
		Class2.smethod_28(array4, fieldof(Class33.int_13).FieldHandle);
		Class17.smethod_5(num5, array4);
		Class2.smethod_29(100);
		Class17.smethod_5(25694737U + 22536U * uint_1, Class17.smethod_6(24646804U + 22536U * uint_1, 4));
		Class17.smethod_5(24646804U + 22536U * uint_1, Class17.smethod_6(24646768U + 22536U * uint_1, 4));
		Class17.smethod_5(24645416U + 22536U * uint_1 + 1064U, new byte[4]);
		byte[] byte_2 = Class17.smethod_6(24645416U + 22536U * uint_1 + 584U, 4);
		byte[] byte_3 = Class17.smethod_6(24646776U + 22536U * uint_1, 36);
		byte[] byte_4 = Class17.smethod_6(24646768U + 22536U * uint_1, 25);
		uint num6 = 24645416U + 22536U * uint_1 + 1064U;
		byte[] array5 = new byte[4];
		Class2.smethod_28(array5, fieldof(Class33.int_13).FieldHandle);
		Class17.smethod_5(num6, array5);
		Class17.smethod_5(24645416U + 22536U * uint_1 + 584U, new byte[]
		{
			100
		});
		uint num7 = 24646776U + 22536U * uint_1;
		byte[] array6 = new byte[36];
		Class2.smethod_28(array6, fieldof(Class33.struct14_0).FieldHandle);
		Class17.smethod_5(num7, array6);
		uint num8 = 24646768U + 22536U * uint_1;
		byte[] array7 = new byte[25];
		Class2.smethod_28(array7, fieldof(Class33.struct12_0).FieldHandle);
		Class17.smethod_5(num8, array7);
		Class2.smethod_29(100);
		Class17.smethod_5(24645416U + 22536U * uint_1 + 584U, new byte[]
		{
			101
		});
		Class2.smethod_29(100);
		Class17.smethod_5(24646768U + 22536U * uint_1 + 584U, byte_2);
		Class17.smethod_5(24646768U + 22536U * uint_1 + 584U, new byte[4]);
		Class17.smethod_5(24645416U + 22536U * uint_1 + 584U, byte_2);
		Class17.smethod_5(24645416U + 22536U * uint_1 + 584U, new byte[4]);
		Class17.smethod_5(24646776U + 22536U * uint_1, byte_3);
		Class17.smethod_5(24646768U + 22536U * uint_1, byte_4);
		Class17.smethod_5(24646496U + 22536U * uint_1, byte_3);
		Class17.smethod_5(24646776U + 22536U * uint_1, byte_3);
		Class17.smethod_35(num + 440U, -1, true);
		Class17.smethod_35(num + 1392U, -1, true);
		Class17.smethod_35(num + 584U, 101, true);
		Class17.smethod_35(num + 584U + 28U, 101, true);
		Class17.smethod_35(num + 584U + 28U, 100, true);
		Class17.smethod_35(num + 584U + 28U, 150, true);
		for (uint num9 = 0U; num9 < 15U; num9 += 1U)
		{
			if (num9 > 1U)
			{
				int num10 = (int)(num + 584U + 28U * num9);
				byte[] byte_5;
				if (num9 % 2U != 0U)
				{
					byte[] array8 = new byte[4];
					Class2.smethod_28(array8, fieldof(Class33.int_13).FieldHandle);
					byte_5 = array8;
				}
				else
				{
					byte[] array9 = new byte[3];
					Class2.smethod_28(array9, fieldof(Class33.struct0_2).FieldHandle);
					byte_5 = array9;
				}
				Class17.smethod_5((uint)num10, byte_5);
			}
			Class17.smethod_35(num + 1004U + num9 * 4U, -1, true);
			Class17.smethod_35(num + 1064U + num9 * 4U, -1, true);
		}
		Class17.smethod_35(num + 584U + 28U, 100, true);
		for (uint num11 = 0U; num11 < 4U; num11 += 1U)
		{
			Class17.smethod_35(num + 1360U + num11 * 4U, 1, true);
			Class17.smethod_35(num + 1376U + num11 * 4U, -1, true);
		}
		Class17.smethod_35(num + 584U + 28U, 100, true);
		for (uint num12 = 0U; num12 < 15U; num12 += 1U)
		{
			Class17.smethod_35(num + 1004U + num12 * 4U, -1, true);
			Class17.smethod_35(num + 1064U + num12 * 4U, -1, true);
		}
		for (uint num13 = 0U; num13 < 25U; num13 += 1U)
		{
			Class20.smethod_4((int)uint_1, "\\ 999");
			Class20.smethod_4((int)uint_1, "i 9999999");
		}
		for (uint num14 = 0U; num14 < 4U; num14 += 1U)
		{
			Class17.smethod_35(num + 1360U + num14 * 4U, 1, true);
			Class17.smethod_35(num + 1376U + num14 * 4U, -1, true);
		}
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00006C70 File Offset: 0x00004E70
	public static void smethod_14(uint uint_1)
	{
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			Class2.smethod_30("clientkick ", uint_1)
		});
		Class20.smethod_4((int)uint_1, "5");
		Class20.smethod_4((int)uint_1, "\\ 999");
		Class20.smethod_4((int)uint_1, "i 9999999");
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00006CCC File Offset: 0x00004ECC
	public static void smethod_15(uint uint_1)
	{
		Class17.smethod_5(16423272U + 328U * uint_1, new byte[]
		{
			byte.MaxValue
		});
		Class17.smethod_5(16377440U + 328U * uint_1, new byte[]
		{
			byte.MaxValue
		});
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00006D1C File Offset: 0x00004F1C
	public static void smethod_16()
	{
		byte[] array = new byte[4];
		array[0] = 56;
		array[1] = 96;
		uint num = 4307152U;
		byte[] array2 = new byte[4];
		array2[0] = 56;
		array2[1] = 96;
		Class17.smethod_5(num, array2);
		uint num2 = 111388U;
		byte[] array3 = new byte[4];
		array3[0] = 56;
		array3[1] = 96;
		Class17.smethod_5(num2, array3);
		uint num3 = 7746652U;
		byte[] array4 = new byte[4];
		array4[0] = 56;
		array4[1] = 96;
		Class17.smethod_5(num3, array4);
		uint num4 = 7894432U;
		byte[] array5 = new byte[4];
		array5[0] = 56;
		array5[1] = 96;
		Class17.smethod_5(num4, array5);
		uint num5 = 4307128U;
		byte[] array6 = new byte[4];
		array6[0] = 56;
		array6[1] = 96;
		Class17.smethod_5(num5, array6);
		uint num6 = 4307164U;
		byte[] array7 = new byte[4];
		array7[0] = 56;
		array7[1] = 96;
		Class17.smethod_5(num6, array7);
		uint num7 = 7894432U;
		byte[] array8 = new byte[4];
		array8[0] = 56;
		array8[1] = 96;
		Class17.smethod_5(num7, array8);
		uint num8 = 4307152U;
		byte[] array9 = new byte[4];
		array9[0] = 56;
		array9[1] = 96;
		Class17.smethod_5(num8, array9);
		uint num9 = 7740788U;
		byte[] array10 = new byte[4];
		array10[0] = 56;
		array10[1] = 96;
		Class17.smethod_5(num9, array10);
		uint num10 = 7740768U;
		byte[] array11 = new byte[4];
		array11[0] = 56;
		array11[1] = 96;
		Class17.smethod_5(num10, array11);
		uint num11 = 7740756U;
		byte[] array12 = new byte[4];
		array12[0] = 56;
		array12[1] = 96;
		Class17.smethod_5(num11, array12);
		uint num12 = 7607508U;
		byte[] array13 = new byte[4];
		array13[0] = 56;
		array13[1] = 96;
		Class17.smethod_5(num12, array13);
		uint num13 = 7743252U;
		byte[] array14 = new byte[4];
		array14[0] = 56;
		array14[1] = 96;
		Class17.smethod_5(num13, array14);
		uint num14 = 7743220U;
		byte[] array15 = new byte[4];
		array15[0] = 56;
		array15[1] = 96;
		Class17.smethod_5(num14, array15);
		uint num15 = 762714U;
		byte[] array16 = new byte[4];
		array16[0] = 56;
		array16[1] = 96;
		Class17.smethod_5(num15, array16);
		uint num16 = 7743232U;
		byte[] array17 = new byte[4];
		array17[0] = 56;
		array17[1] = 96;
		Class17.smethod_5(num16, array17);
		uint num17 = 7743176U;
		byte[] array18 = new byte[4];
		array18[0] = 56;
		array18[1] = 96;
		Class17.smethod_5(num17, array18);
		uint num18 = 3397704U;
		byte[] array19 = new byte[4];
		array19[0] = 56;
		array19[1] = 96;
		Class17.smethod_5(num18, array19);
		uint num19 = 4301148U;
		byte[] array20 = new byte[4];
		array20[0] = 56;
		array20[1] = 96;
		Class17.smethod_5(num19, array20);
		uint num20 = 4301156U;
		byte[] array21 = new byte[4];
		array21[0] = 56;
		array21[1] = 96;
		Class17.smethod_5(num20, array21);
		uint num21 = 4301252U;
		byte[] array22 = new byte[4];
		array22[0] = 56;
		array22[1] = 96;
		Class17.smethod_5(num21, array22);
		uint num22 = 4301272U;
		byte[] array23 = new byte[4];
		array23[0] = 56;
		array23[1] = 96;
		Class17.smethod_5(num22, array23);
		uint num23 = 4301288U;
		byte[] array24 = new byte[4];
		array24[0] = 56;
		array24[1] = 96;
		Class17.smethod_5(num23, array24);
		uint num24 = 4301312U;
		byte[] array25 = new byte[4];
		array25[0] = 56;
		array25[1] = 96;
		Class17.smethod_5(num24, array25);
		uint num25 = 4301332U;
		byte[] array26 = new byte[4];
		array26[0] = 56;
		array26[1] = 96;
		Class17.smethod_5(num25, array26);
		uint num26 = 4301356U;
		byte[] array27 = new byte[4];
		array27[0] = 56;
		array27[1] = 96;
		Class17.smethod_5(num26, array27);
		uint num27 = 4301380U;
		byte[] array28 = new byte[4];
		array28[0] = 56;
		array28[1] = 96;
		Class17.smethod_5(num27, array28);
		uint num28 = 4301432U;
		byte[] array29 = new byte[4];
		array29[0] = 56;
		array29[1] = 96;
		Class17.smethod_5(num28, array29);
		uint num29 = 4301436U;
		byte[] array30 = new byte[4];
		array30[0] = 56;
		array30[1] = 96;
		Class17.smethod_5(num29, array30);
		uint num30 = 4301828U;
		byte[] array31 = new byte[4];
		array31[0] = 56;
		array31[1] = 96;
		Class17.smethod_5(num30, array31);
		uint num31 = 4301960U;
		byte[] array32 = new byte[4];
		array32[0] = 56;
		array32[1] = 96;
		Class17.smethod_5(num31, array32);
		uint num32 = 7740752U;
		byte[] array33 = new byte[4];
		Class2.smethod_28(array33, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num32, array33);
		uint num33 = 3341524U;
		byte[] array34 = new byte[4];
		Class2.smethod_28(array34, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num33, array34);
		uint num34 = 7743212U;
		byte[] array35 = new byte[4];
		Class2.smethod_28(array35, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num34, array35);
		uint num35 = 4599916U;
		byte[] array36 = new byte[4];
		array36[0] = 96;
		Class17.smethod_5(num35, array36);
		uint num36 = 762700U;
		byte[] array37 = new byte[4];
		array37[0] = 96;
		Class17.smethod_5(num36, array37);
		Class17.smethod_5(2948476U, new byte[]
		{
			96
		});
		array = new byte[2];
		array[0] = 96;
		array = new byte[3];
		array[0] = 96;
		Class17.smethod_5(6797208U, array);
		uint num37 = 6797232U;
		byte[] array38 = new byte[4];
		Class2.smethod_28(array38, fieldof(Class33.int_7).FieldHandle);
		Class17.smethod_5(num37, array38);
		array = new byte[4];
		array[0] = 56;
		array[1] = 96;
		Class17.smethod_5(6976232U, array);
		array = new byte[4];
		array[0] = 56;
		array[1] = 96;
		Class17.smethod_5(6976224U, array);
		uint num38 = 779924U;
		byte[] array39 = new byte[4];
		array39[0] = 60;
		array39[1] = 96;
		Class17.smethod_5(num38, array39);
		uint num39 = 779932U;
		byte[] array40 = new byte[4];
		array40[0] = 60;
		array40[1] = 96;
		Class17.smethod_5(num39, array40);
		uint num40 = 779908U;
		byte[] array41 = new byte[4];
		array41[0] = 60;
		array41[1] = 128;
		Class17.smethod_5(num40, array41);
		uint num41 = 779936U;
		byte[] array42 = new byte[4];
		array42[0] = 60;
		array42[1] = 128;
		Class17.smethod_5(num41, array42);
		uint num42 = 779944U;
		byte[] array43 = new byte[4];
		array43[0] = 60;
		array43[1] = 128;
		Class17.smethod_5(num42, array43);
		uint num43 = 779896U;
		byte[] array44 = new byte[4];
		array44[0] = 60;
		array44[1] = 128;
		Class17.smethod_5(num43, array44);
		uint num44 = 8682960U;
		byte[] array45 = new byte[4];
		array45[0] = 60;
		array45[1] = 128;
		Class17.smethod_5(num44, array45);
		uint num45 = 779860U;
		byte[] array46 = new byte[4];
		array46[0] = 60;
		array46[1] = 128;
		Class17.smethod_5(num45, array46);
		uint num46 = 7710772U;
		byte[] array47 = new byte[4];
		array47[0] = 96;
		Class17.smethod_5(num46, array47);
		uint num47 = 7710800U;
		byte[] array48 = new byte[4];
		array48[0] = 96;
		Class17.smethod_5(num47, array48);
		uint num48 = 6320096U;
		byte[] array49 = new byte[4];
		array49[0] = 60;
		array49[1] = 96;
		Class17.smethod_5(num48, array49);
		uint num49 = 1115872U;
		byte[] array50 = new byte[4];
		array50[0] = 56;
		array50[1] = 96;
		Class17.smethod_5(num49, array50);
		uint num50 = 1116644U;
		byte[] array51 = new byte[4];
		array51[0] = 56;
		array51[1] = 96;
		Class17.smethod_5(num50, array51);
		uint num51 = 1116592U;
		byte[] array52 = new byte[4];
		array52[0] = 56;
		array52[1] = 96;
		Class17.smethod_5(num51, array52);
		uint num52 = 1115804U;
		byte[] array53 = new byte[4];
		array53[0] = 56;
		array53[1] = 96;
		Class17.smethod_5(num52, array53);
		uint num53 = 1115908U;
		byte[] array54 = new byte[4];
		array54[0] = 56;
		array54[1] = 96;
		Class17.smethod_5(num53, array54);
		uint num54 = 1115728U;
		byte[] array55 = new byte[4];
		array55[0] = 56;
		array55[1] = 96;
		Class17.smethod_5(num54, array55);
		uint num55 = 1115728U;
		byte[] array56 = new byte[4];
		array56[0] = 56;
		array56[1] = 96;
		Class17.smethod_5(num55, array56);
		uint num56 = 6976224U;
		byte[] array57 = new byte[4];
		Class2.smethod_28(array57, fieldof(Class33.int_5).FieldHandle);
		Class17.smethod_5(num56, array57);
		uint num57 = 6982636U;
		byte[] array58 = new byte[4];
		array58[0] = 56;
		array58[1] = 96;
		Class17.smethod_5(num57, array58);
		uint num58 = 6975448U;
		byte[] array59 = new byte[4];
		array59[0] = 56;
		array59[1] = 96;
		Class17.smethod_5(num58, array59);
		uint num59 = 6975392U;
		byte[] array60 = new byte[4];
		array60[0] = 56;
		array60[1] = 96;
		Class17.smethod_5(num59, array60);
		uint num60 = 6974288U;
		byte[] array61 = new byte[4];
		array61[0] = 56;
		array61[1] = 96;
		Class17.smethod_5(num60, array61);
		Class2.smethod_29(500);
		Class17.smethod_5(7895168U, new byte[]
		{
			96
		});
		Class17.smethod_5(4173260U, new byte[]
		{
			96
		});
	}

	// Token: 0x06000056 RID: 86 RVA: 0x0000743C File Offset: 0x0000563C
	public static void smethod_17()
	{
		uint num = 779068U;
		byte[] array = new byte[4];
		array[0] = 96;
		Class17.smethod_5(num, array);
		uint num2 = 1241292U;
		byte[] array2 = new byte[4];
		array2[0] = 96;
		Class17.smethod_5(num2, array2);
		uint num3 = 1673568U;
		byte[] array3 = new byte[8];
		Class2.smethod_28(array3, fieldof(Class33.long_2).FieldHandle);
		Class17.smethod_5(num3, array3);
		uint num4 = 7978164U;
		byte[] array4 = new byte[2];
		array4[0] = 72;
		Class17.smethod_5(num4, array4);
		uint num5 = 8016436U;
		byte[] array5 = new byte[2];
		array5[0] = 72;
		Class17.smethod_5(num5, array5);
		uint num6 = 7973032U;
		byte[] array6 = new byte[4];
		Class2.smethod_28(array6, fieldof(Class33.int_4).FieldHandle);
		Class17.smethod_5(num6, array6);
		uint num7 = 6797208U;
		byte[] array7 = new byte[4];
		Class2.smethod_28(array7, fieldof(Class33.int_12).FieldHandle);
		Class17.smethod_5(num7, array7);
		uint num8 = 6797344U;
		byte[] array8 = new byte[20];
		Class2.smethod_28(array8, fieldof(Class33.struct9_5).FieldHandle);
		Class17.smethod_5(num8, array8);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00007514 File Offset: 0x00005714
	public static void smethod_18()
	{
		Class17.smethod_5(9319056U, new byte[18]);
		uint num = 7076696U;
		byte[] array = new byte[2];
		array[0] = 72;
		Class17.smethod_5(num, array);
		uint num2 = 7895024U;
		byte[] array2 = new byte[4];
		Class2.smethod_28(array2, fieldof(Class33.int_9).FieldHandle);
		Class17.smethod_5(num2, array2);
		uint num3 = 212064U;
		byte[] array3 = new byte[4];
		array3[0] = 96;
		Class17.smethod_5(num3, array3);
		uint num4 = 5456560U;
		byte[] array4 = new byte[4];
		array4[0] = 56;
		array4[1] = 96;
		Class17.smethod_5(num4, array4);
		uint num5 = 1023572U;
		byte[] array5 = new byte[4];
		array5[0] = 96;
		Class17.smethod_5(num5, array5);
		uint num6 = 492512U;
		byte[] array6 = new byte[4];
		Class2.smethod_28(array6, fieldof(Class33.int_2).FieldHandle);
		Class17.smethod_5(num6, array6);
		uint num7 = 493060U;
		byte[] array7 = new byte[4];
		array7[0] = 96;
		Class17.smethod_5(num7, array7);
		uint num8 = 4595788U;
		byte[] array8 = new byte[4];
		array8[0] = 96;
		Class17.smethod_5(num8, array8);
		uint num9 = 6380444U;
		byte[] array9 = new byte[4];
		array9[0] = 56;
		array9[1] = 96;
		Class17.smethod_5(num9, array9);
		uint num10 = 5462508U;
		byte[] array10 = new byte[4];
		array10[0] = 96;
		Class17.smethod_5(num10, array10);
		uint num11 = 5401400U;
		byte[] array11 = new byte[4];
		Class2.smethod_28(array11, fieldof(Class33.int_9).FieldHandle);
		Class17.smethod_5(num11, array11);
		uint num12 = 13935724U;
		uint[] array12 = new uint[5];
		Class2.smethod_28(array12, fieldof(Class33.struct9_1).FieldHandle);
		Class17.smethod_46(num12, array12, true);
		uint num13 = 5418876U;
		uint[] array13 = new uint[3];
		Class2.smethod_28(array13, fieldof(Class33.struct5_2).FieldHandle);
		Class17.smethod_46(num13, array13, true);
		for (uint num14 = 0U; num14 < 256U; num14 += 1U)
		{
			uint num15 = 43456932U + num14 * 4U;
			if (Class17.smethod_22(num15, true) == 0U)
			{
				Class17.smethod_38(num15, 20420492U, true);
			}
			uint num16 = 231728U;
			byte[] array14 = new byte[4];
			Class2.smethod_28(array14, fieldof(Class33.int_10).FieldHandle);
			Class17.smethod_5(num16, array14);
		}
		uint num17 = 9890924U;
		byte[] array15 = new byte[25];
		Class2.smethod_28(array15, fieldof(Class33.struct12_1).FieldHandle);
		Class17.smethod_5(num17, array15);
		Class17.smethod_5(5462524U, new byte[]
		{
			96
		});
		Class17.smethod_5(9482484U, new byte[2]);
		Class17.smethod_5(9482500U, new byte[2]);
		uint num18 = 24666981U;
		byte[] array16 = new byte[3];
		Class2.smethod_28(array16, fieldof(Class33.struct0_3).FieldHandle);
		Class17.smethod_5(num18, array16);
		uint num19 = 24667041U;
		byte[] array17 = new byte[3];
		Class2.smethod_28(array17, fieldof(Class33.struct0_0).FieldHandle);
		Class17.smethod_5(num19, array17);
		uint num20 = 24667585U;
		byte[] array18 = new byte[3];
		Class2.smethod_28(array18, fieldof(Class33.struct0_1).FieldHandle);
		Class17.smethod_5(num20, array18);
		uint num21 = 4599916U;
		byte[] array19 = new byte[4];
		array19[0] = 96;
		Class17.smethod_5(num21, array19);
		uint num22 = 2948476U;
		byte[] array20 = new byte[4];
		array20[0] = 96;
		Class17.smethod_5(num22, array20);
		uint num23 = 7740756U;
		byte[] array21 = new byte[4];
		array21[0] = 96;
		array21[1] = 56;
		Class17.smethod_5(num23, array21);
		uint num24 = 7740768U;
		byte[] array22 = new byte[4];
		array22[0] = 56;
		array22[1] = 96;
		Class17.smethod_5(num24, array22);
		uint num25 = 7607508U;
		byte[] array23 = new byte[4];
		array23[0] = 56;
		array23[1] = 96;
		Class17.smethod_5(num25, array23);
		uint num26 = 7743252U;
		byte[] array24 = new byte[4];
		array24[0] = 56;
		array24[1] = 96;
		Class17.smethod_5(num26, array24);
		uint num27 = 7743220U;
		byte[] array25 = new byte[4];
		array25[0] = 56;
		array25[1] = 96;
		Class17.smethod_5(num27, array25);
		uint num28 = 7710772U;
		byte[] array26 = new byte[4];
		array26[0] = 96;
		array26[1] = 56;
		Class17.smethod_5(num28, array26);
		uint num29 = 7740788U;
		byte[] array27 = new byte[4];
		array27[0] = 56;
		array27[1] = 96;
		Class17.smethod_5(num29, array27);
		uint num30 = 7743232U;
		byte[] array28 = new byte[4];
		array28[0] = 56;
		array28[1] = 96;
		Class17.smethod_5(num30, array28);
		uint num31 = 7743176U;
		byte[] array29 = new byte[4];
		array29[0] = 56;
		array29[1] = 96;
		Class17.smethod_5(num31, array29);
		uint num32 = 7740752U;
		byte[] array30 = new byte[4];
		Class2.smethod_28(array30, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num32, array30);
		uint num33 = 7743212U;
		byte[] array31 = new byte[4];
		Class2.smethod_28(array31, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num33, array31);
		uint num34 = 3341524U;
		byte[] array32 = new byte[4];
		Class2.smethod_28(array32, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num34, array32);
		uint num35 = 3397704U;
		byte[] array33 = new byte[4];
		array33[0] = 56;
		array33[1] = 96;
		Class17.smethod_5(num35, array33);
		uint num36 = 4301148U;
		byte[] array34 = new byte[4];
		array34[0] = 56;
		array34[1] = 96;
		Class17.smethod_5(num36, array34);
		uint num37 = 4301156U;
		byte[] array35 = new byte[4];
		array35[0] = 56;
		array35[1] = 96;
		Class17.smethod_5(num37, array35);
		uint num38 = 4301252U;
		byte[] array36 = new byte[4];
		array36[0] = 56;
		array36[1] = 96;
		Class17.smethod_5(num38, array36);
		uint num39 = 4301272U;
		byte[] array37 = new byte[4];
		array37[0] = 56;
		array37[1] = 96;
		Class17.smethod_5(num39, array37);
		uint num40 = 4301288U;
		byte[] array38 = new byte[4];
		array38[0] = 56;
		array38[1] = 96;
		Class17.smethod_5(num40, array38);
		uint num41 = 4301312U;
		byte[] array39 = new byte[4];
		array39[0] = 56;
		array39[1] = 96;
		Class17.smethod_5(num41, array39);
		uint num42 = 4301332U;
		byte[] array40 = new byte[4];
		array40[0] = 56;
		array40[1] = 96;
		Class17.smethod_5(num42, array40);
		uint num43 = 4301356U;
		byte[] array41 = new byte[4];
		array41[0] = 56;
		array41[1] = 96;
		Class17.smethod_5(num43, array41);
		uint num44 = 4301380U;
		byte[] array42 = new byte[4];
		array42[0] = 56;
		array42[1] = 96;
		Class17.smethod_5(num44, array42);
		uint num45 = 4301432U;
		byte[] array43 = new byte[4];
		array43[0] = 56;
		array43[1] = 96;
		Class17.smethod_5(num45, array43);
		uint num46 = 4301436U;
		byte[] array44 = new byte[4];
		array44[0] = 56;
		array44[1] = 96;
		Class17.smethod_5(num46, array44);
		uint num47 = 4301828U;
		byte[] array45 = new byte[4];
		array45[0] = 56;
		array45[1] = 96;
		Class17.smethod_5(num47, array45);
		uint num48 = 4301960U;
		byte[] array46 = new byte[4];
		array46[0] = 56;
		array46[1] = 96;
		Class17.smethod_5(num48, array46);
		uint num49 = 6797208U;
		byte[] array47 = new byte[4];
		array47[0] = 96;
		array47[1] = 56;
		Class17.smethod_5(num49, array47);
		uint num50 = 6797232U;
		byte[] array48 = new byte[4];
		Class2.smethod_28(array48, fieldof(Class33.int_7).FieldHandle);
		Class17.smethod_5(num50, array48);
		uint num51 = 6976232U;
		byte[] array49 = new byte[4];
		array49[0] = 56;
		array49[1] = 96;
		Class17.smethod_5(num51, array49);
		uint num52 = 6976224U;
		byte[] array50 = new byte[4];
		array50[0] = 56;
		array50[1] = 96;
		Class17.smethod_5(num52, array50);
		uint num53 = 6320096U;
		byte[] array51 = new byte[4];
		array51[0] = 60;
		array51[1] = 96;
		Class17.smethod_5(num53, array51);
		uint num54 = 1115872U;
		byte[] array52 = new byte[4];
		array52[0] = 56;
		array52[1] = 96;
		Class17.smethod_5(num54, array52);
		uint num55 = 1116644U;
		byte[] array53 = new byte[4];
		array53[0] = 56;
		array53[1] = 96;
		Class17.smethod_5(num55, array53);
		uint num56 = 1116592U;
		byte[] array54 = new byte[4];
		array54[0] = 56;
		array54[1] = 96;
		Class17.smethod_5(num56, array54);
		uint num57 = 1115804U;
		byte[] array55 = new byte[4];
		array55[0] = 56;
		array55[1] = 96;
		Class17.smethod_5(num57, array55);
		uint num58 = 1115908U;
		byte[] array56 = new byte[4];
		array56[0] = 56;
		array56[1] = 96;
		Class17.smethod_5(num58, array56);
		uint num59 = 1115728U;
		byte[] array57 = new byte[4];
		array57[0] = 56;
		array57[1] = 96;
		Class17.smethod_5(num59, array57);
		uint num60 = 779908U;
		byte[] array58 = new byte[4];
		array58[0] = 60;
		array58[1] = 128;
		Class17.smethod_5(num60, array58);
		uint num61 = 779936U;
		byte[] array59 = new byte[4];
		array59[0] = 60;
		array59[1] = 128;
		Class17.smethod_5(num61, array59);
		uint num62 = 779944U;
		byte[] array60 = new byte[4];
		array60[0] = 60;
		array60[1] = 128;
		Class17.smethod_5(num62, array60);
		uint num63 = 779896U;
		byte[] array61 = new byte[4];
		array61[0] = 60;
		array61[1] = 128;
		Class17.smethod_5(num63, array61);
		uint num64 = 8682960U;
		byte[] array62 = new byte[4];
		array62[0] = 60;
		array62[1] = 128;
		Class17.smethod_5(num64, array62);
		uint num65 = 779860U;
		byte[] array63 = new byte[4];
		array63[0] = 60;
		array63[1] = 128;
		Class17.smethod_5(num65, array63);
		uint num66 = 342224U;
		byte[] array64 = new byte[16];
		Class2.smethod_28(array64, fieldof(Class33.struct7_0).FieldHandle);
		Class17.smethod_5(num66, array64);
		uint num67 = 773492U;
		byte[] array65 = new byte[4];
		array65[0] = 44;
		array65[1] = 3;
		Class17.smethod_5(num67, array65);
		uint num68 = 342332U;
		byte[] array66 = new byte[4];
		array66[0] = 44;
		array66[1] = 7;
		Class17.smethod_5(num68, array66);
		uint num69 = 342320U;
		byte[] array67 = new byte[4];
		array67[0] = 44;
		array67[1] = 4;
		Class17.smethod_5(num69, array67);
		uint num70 = 342316U;
		byte[] array68 = new byte[4];
		array68[0] = 44;
		array68[1] = 3;
		Class17.smethod_5(num70, array68);
		uint num71 = 4620020U;
		byte[] array69 = new byte[4];
		array69[0] = 56;
		array69[1] = 128;
		Class17.smethod_5(num71, array69);
		uint num72 = 4045732U;
		byte[] array70 = new byte[4];
		array70[0] = 44;
		array70[1] = 3;
		Class17.smethod_5(num72, array70);
		Class17.smethod_5(10058206U, new byte[32]);
		Class17.smethod_5(10058218U, new byte[13]);
		Class17.smethod_5(10058231U, new byte[7]);
		Class17.smethod_5(10058180U, new byte[26]);
		uint num73 = 328652U;
		byte[] array71 = new byte[4];
		array71[0] = 96;
		Class17.smethod_5(num73, array71);
		uint num74 = 342224U;
		byte[] array72 = new byte[4];
		Class2.smethod_28(array72, fieldof(Class33.int_0).FieldHandle);
		Class17.smethod_5(num74, array72);
		uint num75 = 342228U;
		byte[] array73 = new byte[4];
		Class2.smethod_28(array73, fieldof(Class33.int_8).FieldHandle);
		Class17.smethod_5(num75, array73);
		uint num76 = 342232U;
		byte[] array74 = new byte[4];
		Class2.smethod_28(array74, fieldof(Class33.int_6).FieldHandle);
		Class17.smethod_5(num76, array74);
		uint num77 = 342236U;
		byte[] array75 = new byte[4];
		Class2.smethod_28(array75, fieldof(Class33.int_11).FieldHandle);
		Class17.smethod_5(num77, array75);
		uint num78 = 342332U;
		byte[] array76 = new byte[4];
		array76[0] = 44;
		array76[1] = 7;
		Class17.smethod_5(num78, array76);
		uint num79 = 342320U;
		byte[] array77 = new byte[4];
		array77[0] = 44;
		array77[1] = 4;
		Class17.smethod_5(num79, array77);
		uint num80 = 342316U;
		byte[] array78 = new byte[4];
		array78[0] = 44;
		array78[1] = 3;
		Class17.smethod_5(num80, array78);
		uint num81 = 4013320U;
		byte[] array79 = new byte[4];
		array79[0] = 96;
		Class17.smethod_5(num81, array79);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00007E30 File Offset: 0x00006030
	public static void smethod_19()
	{
		Class17.smethod_5(9319056U, new byte[18]);
		uint num = 7076696U;
		byte[] array = new byte[2];
		array[0] = 72;
		Class17.smethod_5(num, array);
		uint num2 = 7895024U;
		byte[] array2 = new byte[4];
		Class2.smethod_28(array2, fieldof(Class33.int_9).FieldHandle);
		Class17.smethod_5(num2, array2);
		uint num3 = 212064U;
		byte[] array3 = new byte[4];
		array3[0] = 96;
		Class17.smethod_5(num3, array3);
		uint num4 = 5456560U;
		byte[] array4 = new byte[4];
		array4[0] = 56;
		array4[1] = 96;
		Class17.smethod_5(num4, array4);
		uint num5 = 1023572U;
		byte[] array5 = new byte[4];
		array5[0] = 96;
		Class17.smethod_5(num5, array5);
		uint num6 = 492512U;
		byte[] array6 = new byte[4];
		Class2.smethod_28(array6, fieldof(Class33.int_2).FieldHandle);
		Class17.smethod_5(num6, array6);
		uint num7 = 493060U;
		byte[] array7 = new byte[4];
		array7[0] = 96;
		Class17.smethod_5(num7, array7);
		uint num8 = 111388U;
		byte[] array8 = new byte[4];
		array8[0] = 96;
		Class17.smethod_5(num8, array8);
		uint num9 = 4595788U;
		byte[] array9 = new byte[4];
		array9[0] = 96;
		Class17.smethod_5(num9, array9);
		uint num10 = 6380444U;
		byte[] array10 = new byte[4];
		array10[0] = 56;
		array10[1] = 96;
		Class17.smethod_5(num10, array10);
		uint num11 = 5462508U;
		byte[] array11 = new byte[4];
		array11[0] = 96;
		Class17.smethod_5(num11, array11);
		uint num12 = 5401400U;
		byte[] array12 = new byte[4];
		Class2.smethod_28(array12, fieldof(Class33.int_9).FieldHandle);
		Class17.smethod_5(num12, array12);
		uint num13 = 9055052U;
		byte[] array13 = new byte[4];
		Class2.smethod_28(array13, fieldof(Class33.int_1).FieldHandle);
		Class17.smethod_5(num13, array13);
		uint num14 = 53743076U;
		byte[] array14 = new byte[4];
		Class2.smethod_28(array14, fieldof(Class33.int_2).FieldHandle);
		Class17.smethod_5(num14, array14);
		uint num15 = 2948476U;
		byte[] array15 = new byte[4];
		array15[0] = 96;
		Class17.smethod_5(num15, array15);
		uint num16 = 13935724U;
		uint[] array16 = new uint[5];
		Class2.smethod_28(array16, fieldof(Class33.struct9_1).FieldHandle);
		Class17.smethod_46(num16, array16, true);
		uint num17 = 5418876U;
		uint[] array17 = new uint[3];
		Class2.smethod_28(array17, fieldof(Class33.struct5_2).FieldHandle);
		Class17.smethod_46(num17, array17, true);
		Class17.smethod_46(1327440U, new uint[]
		{
			945815552U,
			945815552U
		}, true);
		for (uint num18 = 0U; num18 < 256U; num18 += 1U)
		{
			uint num19 = 43456932U + num18 * 4U;
			if (Class17.smethod_22(num19, true) == 0U)
			{
				Class17.smethod_38(num19, 20420492U, true);
			}
			uint num20 = 231728U;
			byte[] array18 = new byte[4];
			Class2.smethod_28(array18, fieldof(Class33.int_10).FieldHandle);
			Class17.smethod_5(num20, array18);
			uint num21 = 778216U;
			byte[] array19 = new byte[2];
			array19[0] = 72;
			Class17.smethod_5(num21, array19);
		}
		Class17.smethod_5(5462524U, new byte[]
		{
			96
		});
		Class17.smethod_5(9482484U, new byte[2]);
		Class17.smethod_5(9482500U, new byte[2]);
		uint num22 = 5454151U;
		uint[] array20 = new uint[5];
		Class2.smethod_28(array20, fieldof(Class33.struct9_3).FieldHandle);
		Class17.smethod_46(num22, array20, true);
		Class17.smethod_46(5381176U, new uint[]
		{
			1617100801U
		}, true);
		Class17.smethod_46(24666981U, new uint[]
		{
			54892544U
		}, true);
		Class17.smethod_46(24667041U, new uint[]
		{
			54884864U
		}, true);
		Class17.smethod_46(24667585U, new uint[]
		{
			55692800U
		}, true);
		uint num23 = 4599916U;
		byte[] array21 = new byte[4];
		array21[0] = 96;
		Class17.smethod_5(num23, array21);
		uint num24 = 2948476U;
		byte[] array22 = new byte[4];
		array22[0] = 96;
		Class17.smethod_5(num24, array22);
		uint num25 = 3341524U;
		byte[] array23 = new byte[4];
		Class2.smethod_28(array23, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num25, array23);
		uint num26 = 7740756U;
		byte[] array24 = new byte[4];
		array24[0] = 96;
		array24[1] = 56;
		Class17.smethod_5(num26, array24);
		uint num27 = 7740768U;
		byte[] array25 = new byte[4];
		array25[0] = 56;
		array25[1] = 96;
		Class17.smethod_5(num27, array25);
		uint num28 = 7607508U;
		byte[] array26 = new byte[4];
		array26[0] = 56;
		array26[1] = 96;
		Class17.smethod_5(num28, array26);
		uint num29 = 7743252U;
		byte[] array27 = new byte[4];
		array27[0] = 56;
		array27[1] = 96;
		Class17.smethod_5(num29, array27);
		uint num30 = 7740788U;
		byte[] array28 = new byte[4];
		array28[0] = 56;
		array28[1] = 96;
		Class17.smethod_5(num30, array28);
		uint num31 = 7743220U;
		byte[] array29 = new byte[4];
		array29[0] = 56;
		array29[1] = 96;
		Class17.smethod_5(num31, array29);
		uint num32 = 7743232U;
		byte[] array30 = new byte[4];
		array30[0] = 56;
		array30[1] = 96;
		Class17.smethod_5(num32, array30);
		uint num33 = 7710772U;
		byte[] array31 = new byte[4];
		array31[0] = 96;
		array31[1] = 56;
		Class17.smethod_5(num33, array31);
		uint num34 = 7743176U;
		byte[] array32 = new byte[4];
		array32[0] = 56;
		array32[1] = 96;
		Class17.smethod_5(num34, array32);
		uint num35 = 7740752U;
		byte[] array33 = new byte[4];
		Class2.smethod_28(array33, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num35, array33);
		uint num36 = 7743212U;
		byte[] array34 = new byte[4];
		Class2.smethod_28(array34, fieldof(Class33.int_14).FieldHandle);
		Class17.smethod_5(num36, array34);
		uint num37 = 4599916U;
		byte[] array35 = new byte[4];
		array35[0] = 96;
		Class17.smethod_5(num37, array35);
		uint num38 = 4301148U;
		byte[] array36 = new byte[4];
		array36[0] = 56;
		array36[1] = 96;
		Class17.smethod_5(num38, array36);
		uint num39 = 4301156U;
		byte[] array37 = new byte[4];
		array37[0] = 56;
		array37[1] = 96;
		Class17.smethod_5(num39, array37);
		uint num40 = 4301252U;
		byte[] array38 = new byte[4];
		array38[0] = 56;
		array38[1] = 96;
		Class17.smethod_5(num40, array38);
		uint num41 = 4301272U;
		byte[] array39 = new byte[4];
		array39[0] = 56;
		array39[1] = 96;
		Class17.smethod_5(num41, array39);
		uint num42 = 4301288U;
		byte[] array40 = new byte[4];
		array40[0] = 56;
		array40[1] = 96;
		Class17.smethod_5(num42, array40);
		uint num43 = 4301312U;
		byte[] array41 = new byte[4];
		array41[0] = 56;
		array41[1] = 96;
		Class17.smethod_5(num43, array41);
		uint num44 = 4301332U;
		byte[] array42 = new byte[4];
		array42[0] = 56;
		array42[1] = 96;
		Class17.smethod_5(num44, array42);
		uint num45 = 4301356U;
		byte[] array43 = new byte[4];
		array43[0] = 56;
		array43[1] = 96;
		Class17.smethod_5(num45, array43);
		uint num46 = 4301380U;
		byte[] array44 = new byte[4];
		array44[0] = 56;
		array44[1] = 96;
		Class17.smethod_5(num46, array44);
		uint num47 = 4301432U;
		byte[] array45 = new byte[4];
		array45[0] = 56;
		array45[1] = 96;
		Class17.smethod_5(num47, array45);
		uint num48 = 4301436U;
		byte[] array46 = new byte[4];
		array46[0] = 56;
		array46[1] = 96;
		Class17.smethod_5(num48, array46);
		uint num49 = 4301828U;
		byte[] array47 = new byte[4];
		array47[0] = 56;
		array47[1] = 96;
		Class17.smethod_5(num49, array47);
		uint num50 = 4301960U;
		byte[] array48 = new byte[4];
		array48[0] = 56;
		array48[1] = 96;
		Class17.smethod_5(num50, array48);
		uint num51 = 6797208U;
		byte[] array49 = new byte[4];
		array49[0] = 96;
		array49[1] = 56;
		Class17.smethod_5(num51, array49);
		uint num52 = 6797232U;
		byte[] array50 = new byte[4];
		Class2.smethod_28(array50, fieldof(Class33.int_7).FieldHandle);
		Class17.smethod_5(num52, array50);
		uint num53 = 6976224U;
		byte[] array51 = new byte[4];
		array51[0] = 56;
		array51[1] = 96;
		Class17.smethod_5(num53, array51);
		uint num54 = 6976232U;
		byte[] array52 = new byte[4];
		array52[0] = 56;
		array52[1] = 96;
		Class17.smethod_5(num54, array52);
		uint num55 = 6320096U;
		byte[] array53 = new byte[4];
		array53[0] = 60;
		array53[1] = 96;
		Class17.smethod_5(num55, array53);
		uint num56 = 1056332U;
		byte[] array54 = new byte[4];
		array54[0] = 56;
		array54[1] = 96;
		Class17.smethod_5(num56, array54);
		Class17.smethod_46(1115872U, new uint[]
		{
			945815552U,
			945815552U
		}, true);
		Class17.smethod_38(1116592U, 945815552U, true);
		Class17.smethod_38(1115804U, 945815552U, true);
		Class17.smethod_38(1115908U, 945815552U, true);
		Class17.smethod_38(1115728U, 945815552U, true);
		uint num57 = 779908U;
		byte[] array55 = new byte[4];
		array55[0] = 60;
		array55[1] = 128;
		Class17.smethod_5(num57, array55);
		uint num58 = 779944U;
		byte[] array56 = new byte[4];
		array56[0] = 60;
		array56[1] = 128;
		Class17.smethod_5(num58, array56);
		uint num59 = 779896U;
		byte[] array57 = new byte[4];
		array57[0] = 60;
		array57[1] = 128;
		Class17.smethod_5(num59, array57);
		uint num60 = 779936U;
		byte[] array58 = new byte[4];
		array58[0] = 60;
		array58[1] = 128;
		Class17.smethod_5(num60, array58);
		uint num61 = 8682960U;
		byte[] array59 = new byte[4];
		array59[0] = 60;
		array59[1] = 128;
		Class17.smethod_5(num61, array59);
		uint num62 = 779860U;
		byte[] array60 = new byte[4];
		array60[0] = 60;
		array60[1] = 128;
		Class17.smethod_5(num62, array60);
		uint num63 = 779924U;
		byte[] array61 = new byte[4];
		array61[0] = 60;
		array61[1] = 96;
		Class17.smethod_5(num63, array61);
		uint num64 = 779932U;
		byte[] array62 = new byte[4];
		array62[0] = 60;
		array62[1] = 96;
		Class17.smethod_5(num64, array62);
		uint num65 = 779908U;
		byte[] array63 = new byte[4];
		array63[0] = 60;
		array63[1] = 128;
		Class17.smethod_5(num65, array63);
		uint num66 = 762700U;
		byte[] array64 = new byte[4];
		array64[0] = 96;
		Class17.smethod_5(num66, array64);
		uint num67 = 773492U;
		byte[] array65 = new byte[4];
		array65[0] = 44;
		array65[1] = 3;
		Class17.smethod_5(num67, array65);
		uint num68 = 779068U;
		byte[] array66 = new byte[4];
		array66[0] = 96;
		Class17.smethod_5(num68, array66);
		uint num69 = 762700U;
		byte[] array67 = new byte[4];
		array67[0] = 96;
		array67[1] = 56;
		Class17.smethod_5(num69, array67);
		uint num70 = 762714U;
		byte[] array68 = new byte[4];
		array68[0] = 56;
		array68[1] = 96;
		Class17.smethod_5(num70, array68);
		uint num71 = 780200U;
		byte[] array69 = new byte[4];
		array69[0] = 56;
		array69[1] = 96;
		Class17.smethod_5(num71, array69);
		uint num72 = 773492U;
		byte[] array70 = new byte[4];
		array70[0] = 44;
		array70[1] = 3;
		Class17.smethod_5(num72, array70);
		uint num73 = 762714U;
		byte[] array71 = new byte[4];
		array71[0] = 56;
		array71[1] = 96;
		Class17.smethod_5(num73, array71);
		uint num74 = 342224U;
		uint[] array72 = new uint[5];
		Class2.smethod_28(array72, fieldof(Class33.struct9_0).FieldHandle);
		Class17.smethod_46(num74, array72, true);
		uint num75 = 342316U;
		uint[] array73 = new uint[5];
		Class2.smethod_28(array73, fieldof(Class33.struct9_7).FieldHandle);
		Class17.smethod_46(num75, array73, true);
		uint num76 = 6236596U;
		uint[] array74 = new uint[6];
		Class2.smethod_28(array74, fieldof(Class33.struct11_0).FieldHandle);
		Class17.smethod_46(num76, array74, true);
		uint num77 = 6226192U;
		uint[] array75 = new uint[5];
		Class2.smethod_28(array75, fieldof(Class33.struct9_4).FieldHandle);
		Class17.smethod_46(num77, array75, true);
		Class17.smethod_38(6236696U, 945815552U, true);
		Class17.smethod_38(6236748U, 945815552U, true);
		Class17.smethod_38(6226228U, 945815552U, true);
		uint num78 = 342224U;
		uint[] array76 = new uint[6];
		Class2.smethod_28(array76, fieldof(Class33.struct11_1).FieldHandle);
		Class17.smethod_46(num78, array76, true);
		uint num79 = 342316U;
		uint[] array77 = new uint[5];
		Class2.smethod_28(array77, fieldof(Class33.struct9_7).FieldHandle);
		Class17.smethod_46(num79, array77, true);
		Class17.smethod_38(4013320U, 1610612736U, true);
		Class17.smethod_5(10058206U, new byte[32]);
		Class17.smethod_5(10058218U, new byte[13]);
		Class17.smethod_5(10058231U, new byte[7]);
		Class17.smethod_5(10058180U, new byte[26]);
		uint num80 = 6239624U;
		byte[] array78 = new byte[2];
		array78[0] = 72;
		Class17.smethod_5(num80, array78);
		uint num81 = 6239664U;
		byte[] array79 = new byte[2];
		array79[0] = 72;
		Class17.smethod_5(num81, array79);
		uint num82 = 6239704U;
		byte[] array80 = new byte[2];
		array80[0] = 72;
		Class17.smethod_5(num82, array80);
		Class17.smethod_46(6797348U, new uint[]
		{
			1610612736U,
			6184542U
		}, true);
		uint num83 = 6336816U;
		byte[] array81 = new byte[4];
		array81[0] = 56;
		array81[1] = 96;
		Class17.smethod_5(num83, array81);
		uint num84 = 6334100U;
		uint[] array82 = new uint[5];
		Class2.smethod_28(array82, fieldof(Class33.struct9_2).FieldHandle);
		Class17.smethod_46(num84, array82, true);
		uint num85 = 6239640U;
		byte[] array83 = new byte[4];
		array83[0] = 96;
		Class17.smethod_5(num85, array83);
		uint num86 = 6239680U;
		byte[] array84 = new byte[4];
		array84[0] = 96;
		Class17.smethod_5(num86, array84);
		uint num87 = 6239720U;
		byte[] array85 = new byte[4];
		array85[0] = 96;
		Class17.smethod_5(num87, array85);
		uint num88 = 5799864U;
		byte[] array86 = new byte[4];
		array86[0] = 96;
		Class17.smethod_5(num88, array86);
		uint num89 = 5799828U;
		byte[] array87 = new byte[4];
		array87[0] = 96;
		Class17.smethod_5(num89, array87);
		uint num90 = 5799804U;
		byte[] array88 = new byte[4];
		array88[0] = 96;
		Class17.smethod_5(num90, array88);
		uint num91 = 5799848U;
		byte[] array89 = new byte[4];
		array89[0] = 96;
		Class17.smethod_5(num91, array89);
		uint num92 = 5799832U;
		byte[] array90 = new byte[4];
		array90[0] = 96;
		Class17.smethod_5(num92, array90);
		uint num93 = 5799852U;
		byte[] array91 = new byte[4];
		array91[0] = 96;
		Class17.smethod_5(num93, array91);
		uint num94 = 5799844U;
		byte[] array92 = new byte[4];
		array92[0] = 96;
		Class17.smethod_5(num94, array92);
		Class17.smethod_5(9700096U, new byte[16]);
		Class17.smethod_5(9700112U, new byte[16]);
		Class17.smethod_5(9700128U, new byte[16]);
		Class17.smethod_5(9700144U, new byte[16]);
		Class17.smethod_5(9700160U, new byte[16]);
		Class17.smethod_5(9700176U, new byte[16]);
		Class17.smethod_5(9700080U, new byte[16]);
		Class17.smethod_5(9481976U, new byte[16]);
		Class17.smethod_5(9481992U, new byte[16]);
		Class17.smethod_5(9482008U, new byte[16]);
		Class17.smethod_5(9482024U, new byte[16]);
		Class17.smethod_5(9482040U, new byte[16]);
		Class17.smethod_5(9482056U, new byte[16]);
		Class17.smethod_5(9482072U, new byte[16]);
		Class17.smethod_5(9482088U, new byte[16]);
		Class17.smethod_5(9482104U, new byte[16]);
		Class17.smethod_5(9482120U, new byte[16]);
		Class17.smethod_5(9482136U, new byte[16]);
		Class17.smethod_5(9482152U, new byte[16]);
		Class17.smethod_5(9482168U, new byte[16]);
		Class17.smethod_5(9482184U, new byte[16]);
		Class17.smethod_5(9482200U, new byte[16]);
		Class17.smethod_5(9481800U, new byte[16]);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00008B58 File Offset: 0x00006D58
	public static void smethod_20()
	{
		try
		{
			Class21.smethod_6(Class2.smethod_27("[Requested] ", Class2.smethod_6()), Class2.smethod_33(Class2.smethod_33(Class4.smethod_1(Class21.smethod_9("HTML.RequestedClient.html"), Class2.smethod_31()), "%CLIENT_NAME%", Class2.smethod_32(Class5.string_0)), "%CLIENT_HWID%", Class2.smethod_32(Class5.string_4)));
		}
		catch
		{
		}
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00008BCC File Offset: 0x00006DCC
	public static int smethod_21()
	{
		int result = -1;
		uint num = 0U;
		uint num2 = Class2.smethod_25() + 520U;
		for (uint num3 = 0U; num3 < 18U; num3 += 1U)
		{
			uint num4 = Class17.smethod_22(num2 + 308U, true);
			if (num4 > num)
			{
				num = num4;
				result = (int)num3;
			}
			if (Class17.smethod_12(num2 + 36U))
			{
				result = (int)num3;
				break;
			}
			num2 += 328U;
		}
		return result;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00004180 File Offset: 0x00002380
	public static bool smethod_22()
	{
		return Class17.smethod_12(30107864U);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00008C30 File Offset: 0x00006E30
	public static byte[] smethod_23()
	{
		return Class17.smethod_6(Class17.smethod_22(Class2.smethod_25(), true) + 9U, 61);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00008C54 File Offset: 0x00006E54
	public static uint smethod_24()
	{
		return (!Class17.smethod_12(Class17.smethod_22(2692707U, true) + 328U)) ? 26927072U : 26927072U;
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00008C88 File Offset: 0x00006E88
	public static uint smethod_25()
	{
		return (!Class17.smethod_12(Class17.smethod_22(16376912U, true) + 8U)) ? 16422744U : 16376912U;
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00008CB8 File Offset: 0x00006EB8
	private static string smethod_26(byte[] byte_0)
	{
		return Class2.smethod_34(new object[]
		{
			byte_0[0],
			".",
			byte_0[1],
			".",
			byte_0[2],
			".",
			byte_0[3]
		});
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_27(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0000419E File Offset: 0x0000239E
	static void smethod_28(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	// Token: 0x06000063 RID: 99 RVA: 0x0000405F File Offset: 0x0000225F
	static void smethod_29(int int_0)
	{
		Thread.Sleep(int_0);
	}

	// Token: 0x06000064 RID: 100 RVA: 0x000041A7 File Offset: 0x000023A7
	static string smethod_30(object object_0, object object_1)
	{
		return object_0 + object_1;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000041B0 File Offset: 0x000023B0
	static Encoding smethod_31()
	{
		return Encoding.UTF8;
	}

	// Token: 0x06000066 RID: 102 RVA: 0x000041B7 File Offset: 0x000023B7
	static string smethod_32(string string_0)
	{
		return WebUtility.HtmlEncode(string_0);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x000041BF File Offset: 0x000023BF
	static string smethod_33(string string_0, string string_1, string string_2)
	{
		return string_0.Replace(string_1, string_2);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000041C9 File Offset: 0x000023C9
	static string smethod_34(object[] object_0)
	{
		return string.Concat(object_0);
	}

	// Token: 0x04000005 RID: 5
	private static uint uint_0 = 13959168U;

	// Token: 0x04000006 RID: 6
	public static bool bool_0 = false;

	// Token: 0x02000006 RID: 6
	public static class Class3
	{
		// Token: 0x06000069 RID: 105 RVA: 0x000041D1 File Offset: 0x000023D1
		public static bool smethod_0(uint uint_0)
		{
			return Class17.smethod_16(Class2.smethod_25() + 520U + 328U * uint_0) > 0;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00008D18 File Offset: 0x00006F18
		public static ulong smethod_1(uint uint_0)
		{
			return Class17.smethod_23(Class2.smethod_25() + 520U + 328U * uint_0 + 56U, true);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00008D44 File Offset: 0x00006F44
		public static string smethod_2(uint uint_0)
		{
			return Class17.smethod_11(Class2.smethod_25() + 520U + 328U * uint_0 + 64U);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00008D70 File Offset: 0x00006F70
		public static string smethod_3(uint uint_0)
		{
			return Class17.smethod_11(Class2.smethod_24() + 80U * uint_0);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00008D90 File Offset: 0x00006F90
		public static string smethod_4(uint uint_0)
		{
			return Class2.smethod_26(Class17.smethod_6(Class2.smethod_25() + 520U + 328U * uint_0 + 206U, 4));
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00008DC4 File Offset: 0x00006FC4
		public static ushort smethod_5(uint uint_0)
		{
			return Class17.smethod_21(Class2.smethod_25() + 520U + uint_0 * 328U + 210U, true);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00008DF4 File Offset: 0x00006FF4
		public static int smethod_6(uint uint_0)
		{
			return (int)Class17.smethod_16(Class2.smethod_25() + 520U + 328U * uint_0 + 135U);
		}
	}
}
