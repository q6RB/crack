using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;

// Token: 0x02000016 RID: 22
internal static class Class17
{
	// Token: 0x17000004 RID: 4
	// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000991C File Offset: 0x00007B1C
	public static API API_0
	{
		get
		{
			return Class17.api_0;
		}
	}

	// Token: 0x060000CA RID: 202
	[DllImport("kernel32.dll")]
	private static extern IntPtr LoadLibrary(string string_0);

	// Token: 0x060000CB RID: 203
	[DllImport("kernel32.dll")]
	private static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

	// Token: 0x060000CC RID: 204 RVA: 0x00004478 File Offset: 0x00002678
	public static bool smethod_0()
	{
		if (Class17.Class18.smethod_0())
		{
			Class17.api_0 |= API.TMAPI;
		}
		if (Class17.Class19.smethod_0())
		{
			Class17.api_0 |= API.CCAPI;
		}
		return Class17.api_0 > API.NONE;
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00009930 File Offset: 0x00007B30
	public static bool smethod_1(string string_0)
	{
		return string_0 != null && Class17.smethod_50(string_0, "^([0-9]{1,3}\\.){3}[0-9]{1,3}$");
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00009954 File Offset: 0x00007B54
	public static bool smethod_2(string string_0)
	{
		API api = Class17.api_1;
		if (api != API.TMAPI)
		{
			if (api == API.CCAPI)
			{
				if (!(Class17.Class19.intptr_0 == IntPtr.Zero) && Class17.smethod_1(string_0))
				{
					return Class17.Class19.smethod_1(string_0);
				}
			}
		}
		else if (!(Class17.Class18.intptr_0 == IntPtr.Zero))
		{
			return Class17.Class18.smethod_1();
		}
		return false;
	}

	// Token: 0x060000CF RID: 207 RVA: 0x000099B8 File Offset: 0x00007BB8
	public static bool smethod_3()
	{
		API api = Class17.api_1;
		if (api == API.TMAPI)
		{
			if (!(Class17.Class18.intptr_0 == IntPtr.Zero))
			{
				return Class17.Class18.smethod_2();
			}
		}
		else if (api == API.CCAPI && !(Class17.Class19.intptr_0 == IntPtr.Zero))
		{
			return Class17.Class19.smethod_2();
		}
		return false;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00009A10 File Offset: 0x00007C10
	public static bool smethod_4()
	{
		API api = Class17.api_1;
		if (api == API.TMAPI)
		{
			if (!(Class17.Class18.intptr_0 == IntPtr.Zero))
			{
				return Class17.Class18.smethod_3();
			}
		}
		else if (api == API.CCAPI && !(Class17.Class19.intptr_0 == IntPtr.Zero))
		{
			return Class17.Class19.smethod_3();
		}
		return false;
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00009A68 File Offset: 0x00007C68
	public static bool smethod_5(uint uint_0, byte[] byte_0)
	{
		API api = Class17.api_1;
		if (api != API.TMAPI)
		{
			if (api == API.CCAPI)
			{
				if (!(Class17.Class19.intptr_0 == IntPtr.Zero))
				{
					return Class17.Class19.smethod_5(uint_0, byte_0);
				}
			}
		}
		else if (!(Class17.Class18.intptr_0 == IntPtr.Zero))
		{
			return Class17.Class18.smethod_5(uint_0, byte_0);
		}
		return false;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00009AC4 File Offset: 0x00007CC4
	public static byte[] smethod_6(uint uint_0, int int_0)
	{
		API api = Class17.api_1;
		if (api != API.TMAPI)
		{
			if (api == API.CCAPI && !(Class17.Class19.intptr_0 == IntPtr.Zero))
			{
				return Class17.Class19.smethod_6(uint_0, int_0);
			}
		}
		else if (!(Class17.Class18.intptr_0 == IntPtr.Zero))
		{
			return Class17.Class18.smethod_6(uint_0, int_0);
		}
		return null;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00009B20 File Offset: 0x00007D20
	public static bool smethod_7(uint uint_0, int int_0)
	{
		API api = Class17.api_1;
		if (api == API.TMAPI)
		{
			if (!(Class17.Class18.intptr_0 == IntPtr.Zero))
			{
				return Class17.Class18.smethod_4(uint_0, int_0);
			}
		}
		else if (api == API.CCAPI && !(Class17.Class19.intptr_0 == IntPtr.Zero))
		{
			return Class17.Class19.smethod_4(uint_0, int_0);
		}
		return false;
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000044A8 File Offset: 0x000026A8
	public static bool smethod_8()
	{
		return Class17.smethod_7(65536U, 1);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000044B5 File Offset: 0x000026B5
	public static bool smethod_9(uint uint_0, string string_0)
	{
		return Class17.smethod_5(uint_0, Class4.smethod_2(string_0));
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00009B7C File Offset: 0x00007D7C
	public static string smethod_10(uint uint_0, int int_0)
	{
		string text = Class4.smethod_0(Class17.smethod_6(uint_0, int_0));
		string result;
		if (!Class17.smethod_51(text, "\0"))
		{
			result = text;
		}
		else
		{
			result = Class17.smethod_53(text, Class17.smethod_52(text, "\0"));
		}
		return result;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00009BC0 File Offset: 0x00007DC0
	public static string smethod_11(uint uint_0)
	{
		int num = 0;
		int num2 = 80;
		string string_ = "";
		while (!Class17.smethod_51(string_, "\0"))
		{
			string_ = Class17.smethod_54(string_, Class4.smethod_0(Class17.smethod_6((uint)((ulong)uint_0 + (ulong)((long)(num2 * num))), num2)));
			num++;
		}
		return Class17.smethod_53(string_, Class17.smethod_52(string_, "\0"));
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000044C3 File Offset: 0x000026C3
	public static bool smethod_12(uint uint_0)
	{
		return Class17.smethod_6(uint_0, 1)[0] > 0;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00009C1C File Offset: 0x00007E1C
	public static bool[] smethod_13(uint uint_0, int int_0)
	{
		bool[] array = new bool[int_0];
		byte[] array2 = Class17.smethod_6(uint_0, int_0);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (array2[i] > 0);
		}
		return array;
	}

	// Token: 0x060000DA RID: 218 RVA: 0x000044D1 File Offset: 0x000026D1
	public static bool smethod_14(uint uint_0, bool bool_0)
	{
		return Class17.smethod_5(uint_0, new byte[]
		{
			bool_0 ? 1 : 0
		});
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00009C54 File Offset: 0x00007E54
	public static bool smethod_15(uint uint_0, bool[] bool_0)
	{
		byte[] array = new byte[bool_0.Length];
		for (int i = 0; i < bool_0.Length; i++)
		{
			array[i] = (bool_0[i] ? 1 : 0);
		}
		return Class17.smethod_5(uint_0, array);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00009C90 File Offset: 0x00007E90
	public static byte smethod_16(uint uint_0)
	{
		return Class17.smethod_6(uint_0, 1)[0];
	}

	// Token: 0x060000DD RID: 221 RVA: 0x000044E9 File Offset: 0x000026E9
	public static bool smethod_17(uint uint_0, byte byte_0)
	{
		return Class17.smethod_5(uint_0, new byte[]
		{
			byte_0
		});
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00009CA8 File Offset: 0x00007EA8
	public static short smethod_18(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_13(Class17.smethod_6(uint_0, 2), 0, bool_0);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00009CC8 File Offset: 0x00007EC8
	public static int smethod_19(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_14(Class17.smethod_6(uint_0, 4), 0, bool_0);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00009CE8 File Offset: 0x00007EE8
	public static long smethod_20(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_15(Class17.smethod_6(uint_0, 8), 0, bool_0);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00009D08 File Offset: 0x00007F08
	public static ushort smethod_21(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_16(Class17.smethod_6(uint_0, 2), 0, bool_0);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00009D28 File Offset: 0x00007F28
	public static uint smethod_22(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_17(Class17.smethod_6(uint_0, 4), 0, bool_0);
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00009D48 File Offset: 0x00007F48
	public static ulong smethod_23(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_18(Class17.smethod_6(uint_0, 8), 0, bool_0);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00009D68 File Offset: 0x00007F68
	public static float smethod_24(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_19(Class17.smethod_6(uint_0, 4), 0, bool_0);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00009D88 File Offset: 0x00007F88
	public static double smethod_25(uint uint_0, bool bool_0 = true)
	{
		return Class1.smethod_20(Class17.smethod_6(uint_0, 8), 0, bool_0);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00009DA8 File Offset: 0x00007FA8
	public static short[] smethod_26(uint uint_0, int int_0, bool bool_0 = true)
	{
		short[] array = new short[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 2);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_13(byte_, i * 2, bool_0);
		}
		return array;
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00009DE8 File Offset: 0x00007FE8
	public static int[] smethod_27(uint uint_0, int int_0, bool bool_0 = true)
	{
		int[] array = new int[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 4);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_14(byte_, i * 4, bool_0);
		}
		return array;
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00009E28 File Offset: 0x00008028
	public static long[] smethod_28(uint uint_0, int int_0, bool bool_0 = true)
	{
		long[] array = new long[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 8);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_15(byte_, i * 8, bool_0);
		}
		return array;
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00009E68 File Offset: 0x00008068
	public static ushort[] smethod_29(uint uint_0, int int_0, bool bool_0 = true)
	{
		ushort[] array = new ushort[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 2);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_16(byte_, i * 2, bool_0);
		}
		return array;
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00009EA8 File Offset: 0x000080A8
	public static uint[] smethod_30(uint uint_0, int int_0, bool bool_0 = true)
	{
		uint[] array = new uint[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 4);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_17(byte_, i * 4, bool_0);
		}
		return array;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00009EE8 File Offset: 0x000080E8
	public static ulong[] smethod_31(uint uint_0, int int_0, bool bool_0 = true)
	{
		ulong[] array = new ulong[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 8);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_18(byte_, i * 8, bool_0);
		}
		return array;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00009F28 File Offset: 0x00008128
	public static float[] smethod_32(uint uint_0, int int_0, bool bool_0 = true)
	{
		float[] array = new float[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 4);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_19(byte_, i * 4, bool_0);
		}
		return array;
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00009F68 File Offset: 0x00008168
	public static double[] smethod_33(uint uint_0, int int_0, bool bool_0 = true)
	{
		double[] array = new double[int_0];
		byte[] byte_ = Class17.smethod_6(uint_0, int_0 * 8);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Class1.smethod_20(byte_, i * 8, bool_0);
		}
		return array;
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000044FB File Offset: 0x000026FB
	public static bool smethod_34(uint uint_0, short short_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_21(new byte[2], short_0, 0, bool_0));
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00004511 File Offset: 0x00002711
	public static bool smethod_35(uint uint_0, int int_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_22(new byte[4], int_0, 0, bool_0));
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00004527 File Offset: 0x00002727
	public static bool smethod_36(uint uint_0, long long_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_23(new byte[8], long_0, 0, bool_0));
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x0000453D File Offset: 0x0000273D
	public static bool smethod_37(uint uint_0, ushort ushort_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_24(new byte[2], ushort_0, 0, bool_0));
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00004553 File Offset: 0x00002753
	public static bool smethod_38(uint uint_0, uint uint_1, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_25(new byte[4], uint_1, 0, bool_0));
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00004569 File Offset: 0x00002769
	public static bool smethod_39(uint uint_0, ulong ulong_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_26(new byte[8], ulong_0, 0, bool_0));
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x0000457F File Offset: 0x0000277F
	public static bool smethod_40(uint uint_0, float float_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_27(new byte[4], float_0, 0, bool_0));
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00004595 File Offset: 0x00002795
	public static bool smethod_41(uint uint_0, double double_0, bool bool_0 = true)
	{
		return Class17.smethod_5(uint_0, Class1.smethod_28(new byte[8], double_0, 0, bool_0));
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00009FA8 File Offset: 0x000081A8
	public static bool smethod_42(uint uint_0, short[] short_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[short_0.Length * 2];
		for (int i = 0; i < short_0.Length; i++)
		{
			Class1.smethod_21(byte_, short_0[i], i * 2, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00009FE8 File Offset: 0x000081E8
	public static bool smethod_43(uint uint_0, int[] int_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[int_0.Length * 4];
		for (int i = 0; i < int_0.Length; i++)
		{
			Class1.smethod_22(byte_, int_0[i], i * 4, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x0000A028 File Offset: 0x00008228
	public static bool smethod_44(uint uint_0, long[] long_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[long_0.Length * 8];
		for (int i = 0; i < long_0.Length; i++)
		{
			Class1.smethod_23(byte_, long_0[i], i * 8, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x0000A068 File Offset: 0x00008268
	public static bool smethod_45(uint uint_0, ushort[] ushort_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[ushort_0.Length * 2];
		for (int i = 0; i < ushort_0.Length; i++)
		{
			Class1.smethod_24(byte_, ushort_0[i], i * 2, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000A0A8 File Offset: 0x000082A8
	public static bool smethod_46(uint uint_0, uint[] uint_1, bool bool_0 = true)
	{
		byte[] byte_ = new byte[uint_1.Length * 4];
		for (int i = 0; i < uint_1.Length; i++)
		{
			Class1.smethod_25(byte_, uint_1[i], i * 4, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000A0E8 File Offset: 0x000082E8
	public static bool smethod_47(uint uint_0, ulong[] ulong_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[ulong_0.Length * 8];
		for (int i = 0; i < ulong_0.Length; i++)
		{
			Class1.smethod_26(byte_, ulong_0[i], i * 8, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0000A128 File Offset: 0x00008328
	public static bool smethod_48(uint uint_0, float[] float_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[float_0.Length * 4];
		for (int i = 0; i < float_0.Length; i++)
		{
			Class1.smethod_27(byte_, float_0[i], i * 4, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000A168 File Offset: 0x00008368
	public static bool smethod_49(uint uint_0, double[] double_0, bool bool_0 = true)
	{
		byte[] byte_ = new byte[double_0.Length * 8];
		for (int i = 0; i < double_0.Length; i++)
		{
			Class1.smethod_28(byte_, double_0[i], i * 8, bool_0);
		}
		return Class17.smethod_5(uint_0, byte_);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x000040C1 File Offset: 0x000022C1
	static bool smethod_50(string string_0, string string_1)
	{
		return Regex.IsMatch(string_0, string_1);
	}

	// Token: 0x060000FF RID: 255 RVA: 0x000045AB File Offset: 0x000027AB
	static bool smethod_51(string string_0, string string_1)
	{
		return string_0.Contains(string_1);
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000045B4 File Offset: 0x000027B4
	static int smethod_52(string string_0, string string_1)
	{
		return string_0.IndexOf(string_1);
	}

	// Token: 0x06000101 RID: 257 RVA: 0x000045BD File Offset: 0x000027BD
	static string smethod_53(string string_0, int int_0)
	{
		return string_0.Remove(int_0);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_54(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x04000052 RID: 82
	private static API api_0;

	// Token: 0x04000053 RID: 83
	public static API api_1;

	// Token: 0x02000017 RID: 23
	private static class Class18
	{
		// Token: 0x06000103 RID: 259 RVA: 0x0000A1A8 File Offset: 0x000083A8
		public static bool smethod_0()
		{
			try
			{
				string string_ = Class17.Class18.smethod_9(Class17.Class18.smethod_8("SN_PS3_PATH", EnvironmentVariableTarget.Machine), "\\bin\\ps3tmapi.dll");
				if (Class17.Class18.smethod_10(string_))
				{
					Class17.Class18.intptr_0 = Class17.LoadLibrary(string_);
				}
			}
			catch
			{
			}
			bool result;
			if (Class17.Class18.intptr_0 == IntPtr.Zero)
			{
				result = false;
			}
			else
			{
				Class17.Class18.delegate0_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate0>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3InitTargetComms"));
				Class17.Class18.delegate1_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate1>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3Connect"));
				Class17.Class18.delegate2_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate2>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3ProcessList"));
				Class17.Class18.delegate3_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate3>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3ProcessContinue"));
				Class17.Class18.delegate4_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate4>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3ProcessAttach"));
				Class17.Class18.delegate5_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate5>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3ProcessSetMemory"));
				Class17.Class18.delegate5_1 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate5>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3ProcessGetMemory"));
				Class17.Class18.delegate6_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class18.Delegate6>(Class17.GetProcAddress(Class17.Class18.intptr_0, "SNPS3Disconnect"));
				result = true;
			}
			return result;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000A2D8 File Offset: 0x000084D8
		public static bool smethod_1()
		{
			return Class17.Class18.smethod_7(Class17.Class18.delegate0_0()) && Class17.Class18.smethod_7(Class17.Class18.delegate1_0(-2, null));
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000A310 File Offset: 0x00008510
		public static bool smethod_2()
		{
			bool result = false;
			uint num = 0U;
			if (Class17.Class18.smethod_7(Class17.Class18.delegate2_0(0, ref num, IntPtr.Zero)))
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = Class17.Class18.smethod_11((int)(num * 4U));
				}
				catch
				{
				}
				if (intPtr != IntPtr.Zero && Class17.Class18.smethod_7(Class17.Class18.delegate2_0(0, ref num, intPtr)))
				{
					uint[] array = new uint[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						array[(int)num2] = (uint)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt64() + (long)Marshal.SizeOf<uint>(array[0]) * (long)((ulong)num2)), typeof(uint));
					}
					if (array.Length != 0 && Class17.Class18.smethod_7(Class17.Class18.delegate4_0(0, 0U, array[0])) && Class17.Class18.smethod_7(Class17.Class18.delegate3_0(0, array[0])))
					{
						Class17.Class18.uint_0 = array[0];
						result = true;
					}
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return result;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000045C6 File Offset: 0x000027C6
		public static bool smethod_3()
		{
			return Class17.Class18.smethod_7(Class17.Class18.delegate6_0(0));
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000045D8 File Offset: 0x000027D8
		public static bool smethod_4(uint uint_1, int int_0)
		{
			return Class17.Class18.smethod_7(Class17.Class18.delegate5_1(0, 0U, Class17.Class18.uint_0, 0UL, (ulong)uint_1, int_0, new byte[int_0]));
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00004602 File Offset: 0x00002802
		public static bool smethod_5(uint uint_1, byte[] byte_0)
		{
			return Class17.Class18.smethod_7(Class17.Class18.delegate5_0(0, 0U, Class17.Class18.uint_0, 0UL, (ulong)uint_1, byte_0.Length, byte_0));
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000A424 File Offset: 0x00008624
		public static byte[] smethod_6(uint uint_1, int int_0)
		{
			byte[] array = new byte[int_0];
			Class17.Class18.delegate5_1(0, 0U, Class17.Class18.uint_0, 0UL, (ulong)uint_1, int_0, array);
			return array;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00004629 File Offset: 0x00002829
		private static bool smethod_7(int int_0)
		{
			return int_0 >= 0;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00004644 File Offset: 0x00002844
		static string smethod_8(string string_0, EnvironmentVariableTarget environmentVariableTarget_0)
		{
			return Environment.GetEnvironmentVariable(string_0, environmentVariableTarget_0);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004023 File Offset: 0x00002223
		static string smethod_9(string string_0, string string_1)
		{
			return string_0 + string_1;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000464D File Offset: 0x0000284D
		static bool smethod_10(string string_0)
		{
			return File.Exists(string_0);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00004655 File Offset: 0x00002855
		static IntPtr smethod_11(int int_0)
		{
			return Marshal.AllocHGlobal(int_0);
		}

		// Token: 0x04000054 RID: 84
		private static uint uint_0 = 0U;

		// Token: 0x04000055 RID: 85
		public static IntPtr intptr_0 = IntPtr.Zero;

		// Token: 0x04000056 RID: 86
		private static Class17.Class18.Delegate0 delegate0_0;

		// Token: 0x04000057 RID: 87
		private static Class17.Class18.Delegate1 delegate1_0;

		// Token: 0x04000058 RID: 88
		private static Class17.Class18.Delegate2 delegate2_0;

		// Token: 0x04000059 RID: 89
		private static Class17.Class18.Delegate3 delegate3_0;

		// Token: 0x0400005A RID: 90
		private static Class17.Class18.Delegate4 delegate4_0;

		// Token: 0x0400005B RID: 91
		private static Class17.Class18.Delegate5 delegate5_0;

		// Token: 0x0400005C RID: 92
		private static Class17.Class18.Delegate5 delegate5_1;

		// Token: 0x0400005D RID: 93
		private static Class17.Class18.Delegate6 delegate6_0;

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000111 RID: 273
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate0();

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000115 RID: 277
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate1(int target, string application);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000119 RID: 281
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate2(int target, ref uint count, IntPtr pids);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600011D RID: 285
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate3(int target, uint processID);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000121 RID: 289
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate4(int target, uint unit, uint pid);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000125 RID: 293
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate5(int target, uint unit, uint pid, ulong thread, ulong address, int count, byte[] buffer);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000129 RID: 297
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate6(int target);
	}

	// Token: 0x0200001F RID: 31
	private static class Class19
	{
		// Token: 0x0600012C RID: 300 RVA: 0x0000A45C File Offset: 0x0000865C
		public static bool smethod_0()
		{
			try
			{
				string string_ = (string)Class17.Class19.smethod_8("HKEY_CURRENT_USER\\Software\\FrenchModdingTeam\\CCAPI\\ConsoleManager", "version", null);
				if (Class17.Class19.smethod_9(string_, "2.60") || Class17.Class19.smethod_9(string_, "2.70"))
				{
					string text = (string)Class17.Class19.smethod_8("HKEY_CURRENT_USER\\Software\\FrenchModdingTeam\\CCAPI\\InstallFolder", "path", null);
					if (text != null)
					{
						string string_2 = Class17.Class19.smethod_10(text, "\\CCAPI.dll");
						if (Class17.Class19.smethod_11(string_2))
						{
							Class17.Class19.intptr_0 = Class17.LoadLibrary(string_2);
						}
					}
				}
			}
			catch
			{
			}
			bool result;
			if (!(Class17.Class19.intptr_0 == IntPtr.Zero))
			{
				Class17.Class19.delegate7_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class19.Delegate7>(Class17.GetProcAddress(Class17.Class19.intptr_0, "CCAPIConnectConsole"));
				Class17.Class19.delegate8_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class19.Delegate8>(Class17.GetProcAddress(Class17.Class19.intptr_0, "CCAPIGetProcessList"));
				Class17.Class19.delegate9_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class19.Delegate9>(Class17.GetProcAddress(Class17.Class19.intptr_0, "CCAPIGetProcessName"));
				Class17.Class19.delegate10_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class19.Delegate10>(Class17.GetProcAddress(Class17.Class19.intptr_0, "CCAPISetMemory"));
				Class17.Class19.delegate10_1 = Marshal.GetDelegateForFunctionPointer<Class17.Class19.Delegate10>(Class17.GetProcAddress(Class17.Class19.intptr_0, "CCAPIGetMemory"));
				Class17.Class19.delegate11_0 = Marshal.GetDelegateForFunctionPointer<Class17.Class19.Delegate11>(Class17.GetProcAddress(Class17.Class19.intptr_0, "CCAPIDisconnectConsole"));
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000465D File Offset: 0x0000285D
		public static bool smethod_1(string string_0)
		{
			return Class17.Class19.smethod_7(Class17.Class19.delegate7_0(string_0));
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000A59C File Offset: 0x0000879C
		public static bool smethod_2()
		{
			bool result = false;
			uint num = 0U;
			if (Class17.Class19.smethod_7(Class17.Class19.delegate8_0(ref num, IntPtr.Zero)))
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = Class17.Class19.smethod_12((int)(num * 4U));
				}
				catch
				{
				}
				if (intPtr != IntPtr.Zero && Class17.Class19.smethod_7(Class17.Class19.delegate8_0(ref num, intPtr)))
				{
					uint[] array = new uint[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						array[(int)num2] = (uint)Marshal.PtrToStructure(new IntPtr(intPtr.ToInt64() + (long)Marshal.SizeOf<uint>(array[0]) * (long)((ulong)num2)), typeof(uint));
					}
					if (array.Length != 0)
					{
						for (int i = 0; i < array.Length; i++)
						{
							byte[] array2 = new byte[513];
							if (!Class17.Class19.smethod_7(Class17.Class19.delegate9_0(array[i], array2)))
							{
								break;
							}
							if (!Class4.smethod_0(array2).Contains("flash"))
							{
								Class17.Class19.uint_0 = array[i];
								result = true;
								break;
							}
						}
					}
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return result;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000466F File Offset: 0x0000286F
		public static bool smethod_3()
		{
			return Class17.Class19.smethod_7(Class17.Class19.delegate11_0());
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004680 File Offset: 0x00002880
		public static bool smethod_4(uint uint_1, int int_0)
		{
			return Class17.Class19.smethod_7(Class17.Class19.delegate10_1(Class17.Class19.uint_0, (ulong)uint_1, (uint)int_0, new byte[int_0]));
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000469F File Offset: 0x0000289F
		public static bool smethod_5(uint uint_1, byte[] byte_0)
		{
			return Class17.Class19.smethod_7(Class17.Class19.delegate10_0(Class17.Class19.uint_0, (ulong)uint_1, (uint)byte_0.Length, byte_0));
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000A6D4 File Offset: 0x000088D4
		public static byte[] smethod_6(uint uint_1, int int_0)
		{
			byte[] array = new byte[int_0];
			Class17.Class19.delegate10_1(Class17.Class19.uint_0, (ulong)uint_1, (uint)int_0, array);
			return array;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000046BB File Offset: 0x000028BB
		private static bool smethod_7(int int_0)
		{
			return int_0 == 0;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000046D3 File Offset: 0x000028D3
		static object smethod_8(string string_0, string string_1, object object_0)
		{
			return Registry.GetValue(string_0, string_1, object_0);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000434F File Offset: 0x0000254F
		static bool smethod_9(string string_0, string string_1)
		{
			return string_0 == string_1;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004023 File Offset: 0x00002223
		static string smethod_10(string string_0, string string_1)
		{
			return string_0 + string_1;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000464D File Offset: 0x0000284D
		static bool smethod_11(string string_0)
		{
			return File.Exists(string_0);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00004655 File Offset: 0x00002855
		static IntPtr smethod_12(int int_0)
		{
			return Marshal.AllocHGlobal(int_0);
		}

		// Token: 0x0400005E RID: 94
		private static uint uint_0 = 0U;

		// Token: 0x0400005F RID: 95
		public static IntPtr intptr_0 = IntPtr.Zero;

		// Token: 0x04000060 RID: 96
		private static Class17.Class19.Delegate7 delegate7_0;

		// Token: 0x04000061 RID: 97
		private static Class17.Class19.Delegate8 delegate8_0;

		// Token: 0x04000062 RID: 98
		private static Class17.Class19.Delegate9 delegate9_0;

		// Token: 0x04000063 RID: 99
		private static Class17.Class19.Delegate10 delegate10_0;

		// Token: 0x04000064 RID: 100
		private static Class17.Class19.Delegate10 delegate10_1;

		// Token: 0x04000065 RID: 101
		private static Class17.Class19.Delegate11 delegate11_0;

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x0600013B RID: 315
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate7(string ipaddress);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x0600013F RID: 319
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate8(ref uint count, IntPtr pids);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x06000143 RID: 323
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate9(uint pid, byte[] pname);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x06000147 RID: 327
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate10(uint pid, ulong address, uint size, byte[] buffer);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x0600014B RID: 331
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int Delegate11();
	}
}
