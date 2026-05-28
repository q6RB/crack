using System;
using System.Text;

// Token: 0x02000008 RID: 8
internal static class Class4
{
	// Token: 0x06000082 RID: 130 RVA: 0x00008F54 File Offset: 0x00007154
	public static string smethod_0(byte[] byte_0)
	{
		return Class4.smethod_1(byte_0, Class4.encoding_0);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00008F70 File Offset: 0x00007170
	public static string smethod_1(byte[] byte_0, Encoding encoding_1)
	{
		return Class4.smethod_4(encoding_1, byte_0);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00008F88 File Offset: 0x00007188
	public static byte[] smethod_2(string string_0)
	{
		return Class4.smethod_3(string_0, Class4.encoding_0);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00008FA4 File Offset: 0x000071A4
	public static byte[] smethod_3(string string_0, Encoding encoding_1)
	{
		return Class4.smethod_5(encoding_1, string_0);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000042A1 File Offset: 0x000024A1
	static string smethod_4(Encoding encoding_1, byte[] byte_0)
	{
		return encoding_1.GetString(byte_0);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000042AA File Offset: 0x000024AA
	static byte[] smethod_5(Encoding encoding_1, string string_0)
	{
		return encoding_1.GetBytes(string_0);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x000042B3 File Offset: 0x000024B3
	static Encoding smethod_6(string string_0)
	{
		return Encoding.GetEncoding(string_0);
	}

	// Token: 0x0400000C RID: 12
	public static Encoding encoding_0 = Class4.smethod_6("iso-8859-1");
}
