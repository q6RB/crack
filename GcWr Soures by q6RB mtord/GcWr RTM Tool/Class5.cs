using System;
using System.Management;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;

// Token: 0x02000009 RID: 9
internal class Class5
{
	// Token: 0x0600008A RID: 138 RVA: 0x000042BB File Offset: 0x000024BB
	public static bool smethod_0(string string_6)
	{
		return Class5.smethod_6(string_6, "^([0-9]{1,3}\\.){3}[0-9]{1,3}$");
	}

	// Token: 0x0600008B RID: 139 RVA: 0x000042C8 File Offset: 0x000024C8
	public static bool smethod_1(string string_6)
	{
		return Class5.smethod_6(string_6, "^[0-9A-Za-z-_]{3,16}$");
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00008FBC File Offset: 0x000071BC
	public static string smethod_2()
	{
		if (Class5.string_4 == null)
		{
			string string_ = "";
			string[][] array = new string[][]
			{
				new string[]
				{
					"Win32_Processor",
					"Name",
					"MaxClockSpeed",
					"ProcessorID",
					"UniqueID"
				},
				new string[]
				{
					"Win32_BIOS",
					"SMBIOSBIOSVersion",
					"SerialNumber",
					"ReleaseDate",
					"Version"
				},
				new string[]
				{
					"Win32_DiskDrive",
					"Model",
					"Signature",
					"SerialNumber"
				},
				new string[]
				{
					"Win32_BaseBoard",
					"Model",
					"Name",
					"SerialNumber"
				},
				new string[]
				{
					"Win32_VideoController",
					"Name",
					"DriverVersion"
				},
				new string[]
				{
					"Win32_LogicalDisk",
					"VolumeSerialNumber"
				}
			};
			foreach (string[] array3 in array)
			{
				if (array3.Length > 1)
				{
					ManagementObjectCollection managementObjectCollection = Class5.smethod_8(Class5.smethod_7(array3[0]));
					try
					{
						ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = Class5.smethod_9(managementObjectCollection);
						try
						{
							if (Class5.smethod_10(managementObjectEnumerator))
							{
								ManagementObject managementBaseObject_ = (ManagementObject)Class5.smethod_11(managementObjectEnumerator);
								for (int j = 1; j < array3.Length; j++)
								{
									try
									{
										string_ = Class5.smethod_14(string_, Class5.smethod_13(Class5.smethod_12(managementBaseObject_, array3[j])));
									}
									catch
									{
									}
								}
							}
						}
						finally
						{
							if (managementObjectEnumerator != null)
							{
								Class5.smethod_15(managementObjectEnumerator);
							}
						}
					}
					finally
					{
						if (managementObjectCollection != null)
						{
							Class5.smethod_15(managementObjectCollection);
						}
					}
				}
			}
			Class5.string_4 = Class1.smethod_2(Class5.smethod_17(Class5.smethod_16(), Class4.smethod_2(string_)));
		}
		return Class5.string_4;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000091BC File Offset: 0x000073BC
	public static string smethod_3()
	{
		Class5.string_5 = string.Empty;
		ManagementObjectSearcher managementObjectSearcher_ = Class5.smethod_18("Select * From Win32_BaseBoard");
		ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = Class5.smethod_9(Class5.smethod_19(managementObjectSearcher_));
		try
		{
			while (Class5.smethod_10(managementObjectEnumerator))
			{
				ManagementObject managementBaseObject_ = (ManagementObject)Class5.smethod_11(managementObjectEnumerator);
				Class5.string_5 = Class5.smethod_14(Class5.string_5, Class5.smethod_13(Class5.smethod_12(managementBaseObject_, "SerialNumber")));
			}
		}
		finally
		{
			if (managementObjectEnumerator != null)
			{
				Class5.smethod_15(managementObjectEnumerator);
			}
		}
		return Class5.string_5;
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00009244 File Offset: 0x00007444
	public static void smethod_4()
	{
		using (XmlWriter xmlWriter = Class21.smethod_13(Class5.smethod_14(Class21.string_2, "Global")))
		{
			Class5.smethod_20(xmlWriter, "Global");
			xmlWriter.WriteAttributeString("IsRequested", Class5.bool_0.ToString());
			xmlWriter.WriteStartElement("Username");
			xmlWriter.WriteString(Class5.string_0);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("Connection");
			xmlWriter.WriteAttributeString("API", Class5.api_0.ToString());
			xmlWriter.WriteString(Class5.string_3);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000092FC File Offset: 0x000074FC
	public static void smethod_5()
	{
		XmlReader xmlReader = Class21.smethod_15(Class5.smethod_14(Class21.string_2, "Global"));
		try
		{
			while (Class5.smethod_26(xmlReader))
			{
				if (Class5.smethod_21(xmlReader) == XmlNodeType.Element)
				{
					string string_ = Class5.smethod_22(xmlReader);
					if (!Class5.smethod_23(string_, "Global"))
					{
						if (Class5.smethod_23(string_, "Username"))
						{
							while (Class5.smethod_26(xmlReader) && (!Class5.smethod_23(Class5.smethod_22(xmlReader), "Username") || Class5.smethod_21(xmlReader) != XmlNodeType.EndElement))
							{
								if (Class5.smethod_21(xmlReader) == XmlNodeType.Text)
								{
									Class5.string_0 = Class5.smethod_28(Class5.smethod_27(xmlReader));
									break;
								}
							}
						}
						else if (Class5.smethod_23(string_, "Connection"))
						{
							Class5.api_0 = (API)Class5.smethod_30(Class5.smethod_29(typeof(API).TypeHandle), Class5.smethod_24(xmlReader, "API"), true);
							while (Class5.smethod_26(xmlReader) && (!Class5.smethod_23(Class5.smethod_22(xmlReader), "Connection") || Class5.smethod_21(xmlReader) != XmlNodeType.EndElement))
							{
								if (Class5.smethod_21(xmlReader) == XmlNodeType.Text)
								{
									Class5.string_3 = Class5.smethod_28(Class5.smethod_27(xmlReader));
									break;
								}
							}
						}
					}
					else
					{
						Class5.bool_0 = Class5.smethod_25(Class5.smethod_24(xmlReader, "IsRequested"));
					}
				}
			}
		}
		finally
		{
			if (xmlReader != null)
			{
				Class5.smethod_15(xmlReader);
			}
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x000040C1 File Offset: 0x000022C1
	static bool smethod_6(string string_6, string string_7)
	{
		return Regex.IsMatch(string_6, string_7);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x000042D5 File Offset: 0x000024D5
	static ManagementClass smethod_7(string string_6)
	{
		return new ManagementClass(string_6);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x000042DD File Offset: 0x000024DD
	static ManagementObjectCollection smethod_8(ManagementClass managementClass_0)
	{
		return managementClass_0.GetInstances();
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000042E5 File Offset: 0x000024E5
	static ManagementObjectCollection.ManagementObjectEnumerator smethod_9(ManagementObjectCollection managementObjectCollection_0)
	{
		return managementObjectCollection_0.GetEnumerator();
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000042ED File Offset: 0x000024ED
	static bool smethod_10(ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator_0)
	{
		return managementObjectEnumerator_0.MoveNext();
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000042F5 File Offset: 0x000024F5
	static ManagementBaseObject smethod_11(ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator_0)
	{
		return managementObjectEnumerator_0.Current;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000042FD File Offset: 0x000024FD
	static object smethod_12(ManagementBaseObject managementBaseObject_0, string string_6)
	{
		return managementBaseObject_0[string_6];
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00004306 File Offset: 0x00002506
	static string smethod_13(object object_0)
	{
		return object_0.ToString();
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_14(string string_6, string string_7)
	{
		return string_6 + string_7;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_15(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00004316 File Offset: 0x00002516
	static SHA512CryptoServiceProvider smethod_16()
	{
		return new SHA512CryptoServiceProvider();
	}

	// Token: 0x0600009D RID: 157 RVA: 0x0000431D File Offset: 0x0000251D
	static byte[] smethod_17(HashAlgorithm hashAlgorithm_0, byte[] byte_0)
	{
		return hashAlgorithm_0.ComputeHash(byte_0);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00004326 File Offset: 0x00002526
	static ManagementObjectSearcher smethod_18(string string_6)
	{
		return new ManagementObjectSearcher(string_6);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x0000432E File Offset: 0x0000252E
	static ManagementObjectCollection smethod_19(ManagementObjectSearcher managementObjectSearcher_0)
	{
		return managementObjectSearcher_0.Get();
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00004336 File Offset: 0x00002536
	static void smethod_20(XmlWriter xmlWriter_0, string string_6)
	{
		xmlWriter_0.WriteStartElement(string_6);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0000433F File Offset: 0x0000253F
	static XmlNodeType smethod_21(XmlReader xmlReader_0)
	{
		return xmlReader_0.NodeType;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00004347 File Offset: 0x00002547
	static string smethod_22(XmlReader xmlReader_0)
	{
		return xmlReader_0.Name;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x0000434F File Offset: 0x0000254F
	static bool smethod_23(string string_6, string string_7)
	{
		return string_6 == string_7;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00004358 File Offset: 0x00002558
	static string smethod_24(XmlReader xmlReader_0, string string_6)
	{
		return xmlReader_0[string_6];
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00004361 File Offset: 0x00002561
	static bool smethod_25(string string_6)
	{
		return Convert.ToBoolean(string_6);
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00004369 File Offset: 0x00002569
	static bool smethod_26(XmlReader xmlReader_0)
	{
		return xmlReader_0.Read();
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00004371 File Offset: 0x00002571
	static string smethod_27(XmlReader xmlReader_0)
	{
		return xmlReader_0.Value;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00004379 File Offset: 0x00002579
	static string smethod_28(string string_6)
	{
		return string_6.Trim();
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_29(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00004381 File Offset: 0x00002581
	static object smethod_30(Type type_0, string string_6, bool bool_2)
	{
		return Enum.Parse(type_0, string_6, bool_2);
	}

	// Token: 0x0400000D RID: 13
	public static string string_0 = "";

	// Token: 0x0400000E RID: 14
	public static string string_1 = "0x0000000";

	// Token: 0x0400000F RID: 15
	public static API api_0;

	// Token: 0x04000010 RID: 16
	public static Class16 class16_0;

	// Token: 0x04000011 RID: 17
	public static string string_2 = "^5%i";

	// Token: 0x04000012 RID: 18
	public static string string_3 = "0.0.0.0";

	// Token: 0x04000013 RID: 19
	public static string string_4 = null;

	// Token: 0x04000014 RID: 20
	public static string string_5 = null;

	// Token: 0x04000015 RID: 21
	public static bool bool_0 = false;

	// Token: 0x04000016 RID: 22
	public static bool bool_1 = false;

	// Token: 0x04000017 RID: 23
	public static Thread thread_0;
}
