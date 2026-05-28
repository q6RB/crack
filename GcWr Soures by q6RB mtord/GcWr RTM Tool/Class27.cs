using System;
using Microsoft.Win32;

// Token: 0x0200002F RID: 47
internal static class Class27
{
	// Token: 0x060001E3 RID: 483 RVA: 0x0000BF74 File Offset: 0x0000A174
	public static string smethod_0(string string_3)
	{
		RegistryKey registryKey = Class27.smethod_2(Registry.CurrentUser, "Software\\System Explorer");
		string result;
		try
		{
			result = (string)Class27.smethod_3(registryKey, string_3, null);
		}
		finally
		{
			if (registryKey != null)
			{
				Class27.smethod_4(registryKey);
			}
		}
		return result;
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000BFBC File Offset: 0x0000A1BC
	public static void smethod_1(string string_3, string string_4)
	{
		RegistryKey registryKey = Class27.smethod_2(Registry.CurrentUser, "Software\\System Explorer");
		try
		{
			Class27.smethod_5(registryKey, string_3, string_4);
		}
		finally
		{
			if (registryKey != null)
			{
				Class27.smethod_4(registryKey);
			}
		}
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00004B0B File Offset: 0x00002D0B
	static RegistryKey smethod_2(RegistryKey registryKey_0, string string_3)
	{
		return registryKey_0.CreateSubKey(string_3);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00004B14 File Offset: 0x00002D14
	static object smethod_3(RegistryKey registryKey_0, string string_3, object object_0)
	{
		return registryKey_0.GetValue(string_3, object_0);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_4(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00004B1E File Offset: 0x00002D1E
	static void smethod_5(RegistryKey registryKey_0, string string_3, object object_0)
	{
		registryKey_0.SetValue(string_3, object_0);
	}

	// Token: 0x040000C1 RID: 193
	public static string string_0 = "http://pastebin.com/raw.php?i=cPuedtDQ";

	// Token: 0x040000C2 RID: 194
	public static string string_1 = "http://pastebin.com/raw.php?i=PvyqrQjR";

	// Token: 0x040000C3 RID: 195
	public static string string_2 = "https://github.com/GcWr/iGcWr/raw/master/GcWr%20RTM%20Tool.exe";
}
