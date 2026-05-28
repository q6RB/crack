using System;
using System.Text.RegularExpressions;

// Token: 0x02000004 RID: 4
internal static class Class1
{
	// Token: 0x06000023 RID: 35 RVA: 0x00005C44 File Offset: 0x00003E44
	public static char smethod_0(byte byte_0)
	{
		int num = 0;
		if (byte_0 < 0 || byte_0 > 9)
		{
			if (byte_0 >= 10 && byte_0 <= 15)
			{
				num = (int)(byte_0 + 65 - 10);
			}
		}
		else
		{
			num = (int)(byte_0 + 48);
		}
		return (char)num;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00005C8C File Offset: 0x00003E8C
	public static byte smethod_1(char char_0)
	{
		int num = 0;
		if (char_0 >= '0' && char_0 <= '9')
		{
			num = (int)(char_0 - '0');
		}
		else if (char_0 >= 'A' && char_0 <= 'F')
		{
			num = (int)(char_0 - 'A' + '\n');
		}
		else if (char_0 >= 'a' && char_0 <= 'f')
		{
			num = (int)(char_0 - 'a' + '\n');
		}
		return (byte)num;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00005CF0 File Offset: 0x00003EF0
	public static string smethod_2(byte[] byte_0)
	{
		string result;
		if (byte_0 == null || byte_0.Length == 0)
		{
			result = null;
		}
		else
		{
			string text = "";
			for (int i = 0; i < byte_0.Length; i++)
			{
				text = Class1.smethod_30(text, Class1.smethod_29(new char[]
				{
					Class1.smethod_0((byte)((uint)byte_0[i] >> 4)),
					Class1.smethod_0(byte_0[i] & 15)
				}));
			}
			result = text;
		}
		return result;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00005D58 File Offset: 0x00003F58
	public static byte[] smethod_3(string string_0)
	{
		if (string_0 != null && Class1.smethod_31(string_0) != 0)
		{
			string_0 = Class1.smethod_30((Class1.smethod_31(string_0) % 2 == 1) ? "0" : "", string_0);
			if (Class1.smethod_32(string_0, "^[a-fA-F0-9]+$"))
			{
				byte[] array = new byte[Class1.smethod_31(string_0) / 2];
				int i = 0;
				int num = 0;
				while (i < Class1.smethod_31(string_0))
				{
					array[num] = (byte)(((int)Class1.smethod_1(Class1.smethod_33(string_0, i)) << 4) + (int)Class1.smethod_1(Class1.smethod_33(string_0, i + 1)));
					i += 2;
					num++;
				}
				return array;
			}
		}
		return null;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00005DF4 File Offset: 0x00003FF4
	public unsafe static byte* smethod_4(byte* pByte_0, int int_0)
	{
		byte[] array;
		byte* ptr;
		if ((array = new byte[int_0]) != null && array.Length != 0)
		{
			fixed (byte* ptr = &array[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		int i = 0;
		int num = int_0;
		while (i < int_0)
		{
			ptr[i++] = pByte_0[--num];
		}
		return ptr;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00005E40 File Offset: 0x00004040
	public unsafe static short smethod_5(short short_0)
	{
		return *(short*)Class1.smethod_4((byte*)(&short_0), 2);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00005E5C File Offset: 0x0000405C
	public unsafe static int smethod_6(int int_0)
	{
		return *(int*)Class1.smethod_4((byte*)(&int_0), 4);
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00005E78 File Offset: 0x00004078
	public unsafe static long smethod_7(long long_0)
	{
		return *(long*)Class1.smethod_4((byte*)(&long_0), 8);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00005E94 File Offset: 0x00004094
	public unsafe static ushort smethod_8(ushort ushort_0)
	{
		return *(ushort*)Class1.smethod_4((byte*)(&ushort_0), 2);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00005EB0 File Offset: 0x000040B0
	public unsafe static uint smethod_9(uint uint_0)
	{
		return *(uint*)Class1.smethod_4((byte*)(&uint_0), 4);
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00005ECC File Offset: 0x000040CC
	public unsafe static ulong smethod_10(ulong ulong_0)
	{
		return (ulong)(*(long*)Class1.smethod_4((byte*)(&ulong_0), 8));
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00005EE8 File Offset: 0x000040E8
	public unsafe static float smethod_11(float float_0)
	{
		return *(float*)Class1.smethod_4((byte*)(&float_0), 4);
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00005F04 File Offset: 0x00004104
	public unsafe static double smethod_12(double double_0)
	{
		return *(double*)Class1.smethod_4((byte*)(&double_0), 8);
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00005F20 File Offset: 0x00004120
	public unsafe static short smethod_13(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		short num = ((short*)ptr)[int_0 / 2];
		ptr = null;
		return bool_0 ? Class1.smethod_5(num) : num;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00005F5C File Offset: 0x0000415C
	public unsafe static int smethod_14(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		int num;
		fixed (byte* ptr = byte_0)
		{
			num = ((int*)ptr)[int_0 / 4];
		}
		return bool_0 ? Class1.smethod_6(num) : num;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00005F98 File Offset: 0x00004198
	public unsafe static long smethod_15(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		long num;
		fixed (byte* ptr = byte_0)
		{
			num = ((long*)ptr)[int_0 / 8];
		}
		return bool_0 ? Class1.smethod_7(num) : num;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00005FD4 File Offset: 0x000041D4
	public unsafe static ushort smethod_16(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		ushort num = ((ushort*)ptr)[int_0 / 2];
		ptr = null;
		return bool_0 ? Class1.smethod_8(num) : num;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00006010 File Offset: 0x00004210
	public unsafe static uint smethod_17(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		uint num;
		fixed (byte* ptr = byte_0)
		{
			num = ((uint*)ptr)[int_0 / 4];
		}
		return bool_0 ? Class1.smethod_9(num) : num;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0000604C File Offset: 0x0000424C
	public unsafe static ulong smethod_18(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		ulong num = (ulong)((long*)ptr)[int_0 / 8];
		ptr = null;
		return bool_0 ? Class1.smethod_10(num) : num;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00006088 File Offset: 0x00004288
	public unsafe static float smethod_19(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		float num = ((float*)ptr)[int_0 / 4];
		ptr = null;
		return bool_0 ? Class1.smethod_11(num) : num;
	}

	// Token: 0x06000037 RID: 55 RVA: 0x000060C4 File Offset: 0x000042C4
	public unsafe static double smethod_20(byte[] byte_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		double num = ((double*)ptr)[int_0 / 8];
		ptr = null;
		return bool_0 ? Class1.smethod_12(num) : num;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00006100 File Offset: 0x00004300
	public unsafe static byte[] smethod_21(byte[] byte_0, short short_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		((short*)ptr)[int_0] = (bool_0 ? Class1.smethod_5(short_0) : short_0);
		ptr = null;
		return byte_0;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x0000613C File Offset: 0x0000433C
	public unsafe static byte[] smethod_22(byte[] byte_0, int int_0, int int_1 = 0, bool bool_0 = true)
	{
		fixed (byte* ptr = byte_0)
		{
			((int*)ptr)[int_1] = (bool_0 ? Class1.smethod_6(int_0) : int_0);
		}
		return byte_0;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00006178 File Offset: 0x00004378
	public unsafe static byte[] smethod_23(byte[] byte_0, long long_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		((long*)ptr)[int_0] = (bool_0 ? Class1.smethod_7(long_0) : long_0);
		ptr = null;
		return byte_0;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x000061B4 File Offset: 0x000043B4
	public unsafe static byte[] smethod_24(byte[] byte_0, ushort ushort_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		((short*)ptr)[int_0] = (bool_0 ? ((short)Class1.smethod_8(ushort_0)) : ((short)ushort_0));
		ptr = null;
		return byte_0;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x000061F4 File Offset: 0x000043F4
	public unsafe static byte[] smethod_25(byte[] byte_0, uint uint_0, int int_0 = 0, bool bool_0 = true)
	{
		fixed (byte* ptr = byte_0)
		{
			((int*)ptr)[int_0] = (int)(bool_0 ? Class1.smethod_9(uint_0) : uint_0);
		}
		return byte_0;
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00006230 File Offset: 0x00004430
	public unsafe static byte[] smethod_26(byte[] byte_0, ulong ulong_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		((long*)ptr)[int_0] = (long)(bool_0 ? Class1.smethod_10(ulong_0) : ulong_0);
		ptr = null;
		return byte_0;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0000626C File Offset: 0x0000446C
	public unsafe static byte[] smethod_27(byte[] byte_0, float float_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		((float*)ptr)[int_0] = (bool_0 ? Class1.smethod_11(float_0) : float_0);
		ptr = null;
		return byte_0;
	}

	// Token: 0x0600003F RID: 63 RVA: 0x000062A8 File Offset: 0x000044A8
	public unsafe static byte[] smethod_28(byte[] byte_0, double double_0, int int_0 = 0, bool bool_0 = true)
	{
		byte* ptr;
		if (byte_0 != null && byte_0.Length != 0)
		{
			fixed (byte* ptr = &byte_0[0])
			{
			}
		}
		else
		{
			ptr = null;
		}
		((double*)ptr)[int_0] = (bool_0 ? Class1.smethod_12(double_0) : double_0);
		ptr = null;
		return byte_0;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x000040B1 File Offset: 0x000022B1
	static string smethod_29(char[] char_0)
	{
		return new string(char_0);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_30(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x000040B9 File Offset: 0x000022B9
	static int smethod_31(string string_0)
	{
		return string_0.Length;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x000040C1 File Offset: 0x000022C1
	static bool smethod_32(string string_0, string string_1)
	{
		return Regex.IsMatch(string_0, string_1);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x0000409D File Offset: 0x0000229D
	static char smethod_33(string string_0, int int_0)
	{
		return string_0[int_0];
	}
}
