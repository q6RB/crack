using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02000027 RID: 39
internal static class Class21
{
	// Token: 0x0600017A RID: 378 RVA: 0x0000B210 File Offset: 0x00009410
	public static DialogResult smethod_0(object object_0, MessageBoxIcon messageBoxIcon_0, bool bool_0 = false)
	{
		return Class21.smethod_18(Class21.smethod_17(object_0), "Message", bool_0 ? MessageBoxButtons.OK : MessageBoxButtons.YesNo, messageBoxIcon_0);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000B238 File Offset: 0x00009438
	[STAThread]
	private static void Main()
	{
		try
		{
			Application.EnableVisualStyles();
			Class21.notifyIcon_0.Visible = true;
			Class21.smethod_11("Loading...", 3000);
			CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
			CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
			AppDomain.CurrentDomain.UnhandledException += Class21.Class23.<>9.method_0;
			Application.ThreadException += Class21.Class23.<>9.method_1;
			Directory.CreateDirectory(Class21.string_2);
			Class5.smethod_2();
			Class5.smethod_3();
			bool flag;
			if (flag = File.Exists(Class21.string_2 + "Global"))
			{
				try
				{
					new XDocument();
					XDocument.Load(Class21.string_2 + "Global");
				}
				catch (XmlException)
				{
					flag = false;
					Class21.smethod_11("The settings file have been corrupted", 3000);
				}
			}
			if (!flag)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Class21.string_2);
				foreach (FileInfo fileInfo in directoryInfo.GetFiles())
				{
					try
					{
						fileInfo.Delete();
					}
					catch
					{
					}
				}
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
				{
					try
					{
						directoryInfo2.Delete(true);
					}
					catch
					{
					}
				}
				Class5.smethod_4();
			}
			Class5.smethod_5();
			if (Class5.string_0 == "")
			{
				new NameUI().ShowDialog();
			}
			if (!Class5.smethod_0(Class5.string_3))
			{
				Class5.string_3 = "0.0.0.0";
			}
			Class5.smethod_4();
			try
			{
				if (!Class5.bool_0)
				{
					Class21.smethod_1();
					Class5.smethod_4();
					Class21.smethod_11("Please wait for your request to be accepted", 3000);
					Thread.Sleep(5000);
					Class21.notifyIcon_0.Visible = false;
					Class21.notifyIcon_0.Dispose();
					Environment.Exit(0);
				}
				Class21.smethod_2();
			}
			catch (WebException)
			{
				Class21.smethod_11("Possible reasons why this showed up:\n1: The server is down\n2: Your internet connection is down", 3000);
				Thread.Sleep(5000);
				return;
			}
			Class17.smethod_0();
			Class21.smethod_11("Welcome: " + Class5.string_0, 3000);
			Class0.smethod_0();
			Application.Run(new MainUI());
			Class5.smethod_4();
			Thread.Sleep(200);
		}
		finally
		{
			Class21.notifyIcon_0.Visible = false;
			Class21.notifyIcon_0.Dispose();
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000B518 File Offset: 0x00009718
	private static void smethod_1()
	{
		string text = Class4.smethod_1(Class21.smethod_9("HTML.RequestAccess.html"), Class21.smethod_25());
		text = Class21.smethod_27(text, "%CLIENT_NAME%", Class21.smethod_26(Class5.string_0));
		text = Class21.smethod_27(text, "%CLIENT_HWID%", Class21.smethod_26(Class21.smethod_28(Class5.string_4, " %CLIENT_MTID% : ", Class5.string_5)));
		Class21.smethod_6(Class21.smethod_21("[Sign Up] ", Class5.string_0), text);
		Class5.bool_0 = true;
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000B590 File Offset: 0x00009790
	public static void smethod_2()
	{
		List<Class21.Class22> list = new List<Class21.Class22>();
		List<Class21.Class22> list2 = new List<Class21.Class22>();
		WebClient webClient = Class21.smethod_29();
		try
		{
			bool flag = false;
			Version version = null;
			XmlReader xmlReader = Class21.smethod_16(Class21.smethod_30(webClient, Class27.string_1));
			try
			{
				while (Class21.smethod_36(xmlReader))
				{
					if (Class21.smethod_31(xmlReader) == XmlNodeType.Element)
					{
						string string_ = Class21.smethod_32(xmlReader);
						if (Class21.smethod_22(string_, "Server"))
						{
							version = Class21.smethod_34(Class21.smethod_33(xmlReader, "Version"));
							flag = Class21.smethod_35(Class21.smethod_33(xmlReader, "IsAlive"));
						}
						else if (Class21.smethod_22(string_, "WantedList"))
						{
							while (Class21.smethod_36(xmlReader) && (!Class21.smethod_22(Class21.smethod_32(xmlReader), "WantedList") || Class21.smethod_31(xmlReader) != XmlNodeType.EndElement))
							{
								if (Class21.smethod_22(Class21.smethod_32(xmlReader), "Client") && Class21.smethod_31(xmlReader) == XmlNodeType.Element)
								{
									Class21.Class22 @class = new Class21.Class22();
									@class.string_0 = Class21.smethod_37(Class21.smethod_33(xmlReader, "Username"));
									while (Class21.smethod_36(xmlReader) && (!Class21.smethod_22(Class21.smethod_32(xmlReader), "Client") || Class21.smethod_31(xmlReader) != XmlNodeType.EndElement))
									{
										if (Class21.smethod_31(xmlReader) == XmlNodeType.Text)
										{
											@class.string_1 = Class21.smethod_37(Class21.smethod_38(xmlReader));
											break;
										}
									}
									Class21.list_0.Add(@class);
								}
							}
						}
						else if (Class21.smethod_22(string_, "BlackList"))
						{
							while (Class21.smethod_36(xmlReader) && (!Class21.smethod_22(Class21.smethod_32(xmlReader), "BlackList") || Class21.smethod_31(xmlReader) != XmlNodeType.EndElement))
							{
								if (Class21.smethod_22(Class21.smethod_32(xmlReader), "Client") && Class21.smethod_31(xmlReader) == XmlNodeType.Element)
								{
									Class21.Class22 class2 = new Class21.Class22();
									class2.string_0 = Class21.smethod_37(Class21.smethod_33(xmlReader, "Username"));
									while (Class21.smethod_36(xmlReader) && (!Class21.smethod_22(Class21.smethod_32(xmlReader), "Client") || Class21.smethod_31(xmlReader) != XmlNodeType.EndElement))
									{
										if (Class21.smethod_31(xmlReader) == XmlNodeType.Text)
										{
											class2.string_1 = Class21.smethod_37(Class21.smethod_38(xmlReader));
											break;
										}
									}
									list2.Add(class2);
								}
							}
						}
						else if (Class21.smethod_22(string_, "WhiteList"))
						{
							while (Class21.smethod_36(xmlReader) && (!Class21.smethod_22(Class21.smethod_32(xmlReader), "WhiteList") || Class21.smethod_31(xmlReader) != XmlNodeType.EndElement))
							{
								if (Class21.smethod_22(Class21.smethod_32(xmlReader), "Client") && Class21.smethod_31(xmlReader) == XmlNodeType.Element)
								{
									Class21.Class22 class3 = new Class21.Class22();
									class3.string_0 = Class21.smethod_37(Class21.smethod_33(xmlReader, "Username"));
									while (Class21.smethod_36(xmlReader) && (!Class21.smethod_22(Class21.smethod_32(xmlReader), "Client") || Class21.smethod_31(xmlReader) != XmlNodeType.EndElement))
									{
										if (Class21.smethod_31(xmlReader) == XmlNodeType.Text)
										{
											class3.string_1 = Class21.smethod_37(Class21.smethod_38(xmlReader));
											break;
										}
									}
									list.Add(class3);
								}
							}
						}
					}
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					Class21.smethod_39(xmlReader);
				}
			}
			for (int i = 0; i < list2.Count; i++)
			{
				if (Class21.smethod_22(Class5.string_4, list2[i].string_1))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (Class21.smethod_22(Class5.string_4, list[j].string_1))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				Class21.smethod_5();
			}
			if (Class21.smethod_40(version, Class21.version_0))
			{
				DownloadUI downloadUI = new DownloadUI();
				try
				{
					downloadUI.string_0 = Class27.string_2;
					downloadUI.string_1 = Class21.smethod_41(Class21.string_1, "GcWr RTM Tool Private v", Class21.smethod_17(version), ".exe");
					Class21.smethod_42(downloadUI);
					Class21.smethod_5();
				}
				finally
				{
					if (downloadUI != null)
					{
						Class21.smethod_39(downloadUI);
					}
				}
			}
		}
		finally
		{
			if (webClient != null)
			{
				Class21.smethod_39(webClient);
			}
		}
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000484C File Offset: 0x00002A4C
	private static void smethod_3()
	{
		Class21.smethod_44(Class21.smethod_43());
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000BA60 File Offset: 0x00009C60
	public static void smethod_4(long long_0)
	{
		for (int i = 0; i < Class21.list_0.Count; i++)
		{
			if (long_0 == Class21.smethod_45(Class21.list_0[i].string_1, 16))
			{
				Class2.smethod_20();
				break;
			}
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000BAA8 File Offset: 0x00009CA8
	public static void smethod_5()
	{
		Class21.smethod_19(Class21.notifyIcon_0, false);
		Class21.smethod_23(Class21.notifyIcon_0);
		Process process = Class21.smethod_46();
		try
		{
			Class21.smethod_48(Class21.smethod_47(process), ProcessWindowStyle.Hidden);
			Class21.smethod_49(Class21.smethod_47(process), "cmd");
			Class21.smethod_50(Class21.smethod_47(process), "/C ping 1.1.1.1 -n 1 -w 2000");
			ProcessStartInfo processStartInfo_ = Class21.smethod_47(process);
			string string_ = Class21.smethod_53(new object[]
			{
				Class21.smethod_51(processStartInfo_),
				" &taskkill /PID \"",
				Class21.smethod_52(Class21.smethod_43()),
				"\""
			});
			Class21.smethod_50(processStartInfo_, string_);
			ProcessStartInfo processStartInfo_2 = Class21.smethod_47(process);
			string string_2 = Class21.smethod_41(Class21.smethod_51(processStartInfo_2), " &del /Q \"", Class21.string_0, "\"");
			Class21.smethod_50(processStartInfo_2, string_2);
			Class21.smethod_54(process);
		}
		finally
		{
			if (process != null)
			{
				Class21.smethod_39(process);
			}
		}
		Class21.smethod_24(0);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000BB98 File Offset: 0x00009D98
	public static void smethod_6(string string_6, string string_7)
	{
		try
		{
			SmtpClient smtpClient = Class21.smethod_55("smtp.mailgun.org", 587);
			try
			{
				MailMessage mailMessage = Class21.smethod_56();
				try
				{
					Class21.smethod_58(mailMessage, Class21.smethod_57("xKvexReportSender@gmail.com", Class21.string_3));
					Class21.smethod_59(mailMessage).Add(Class21.smethod_60("xKvexReport@gmail.com"));
					Class21.smethod_61(mailMessage, true);
					Class21.smethod_62(mailMessage, string_6);
					Class21.smethod_63(mailMessage, string_7);
					Class21.smethod_64(smtpClient, SmtpDeliveryMethod.Network);
					Class21.smethod_65(smtpClient, false);
					Class21.smethod_66(smtpClient, false);
					Class21.smethod_68(smtpClient, Class21.smethod_67("postmaster@sandboxfddf018213df4f55b0750e51328f3a16.mailgun.org", "bcbe6a848b868ca2ff41f9e188bdf391"));
					Class21.smethod_69(smtpClient, mailMessage);
				}
				finally
				{
					if (mailMessage != null)
					{
						Class21.smethod_39(mailMessage);
					}
				}
			}
			finally
			{
				if (smtpClient != null)
				{
					Class21.smethod_39(smtpClient);
				}
			}
		}
		catch (WebException)
		{
		}
	}

	// Token: 0x06000182 RID: 386 RVA: 0x00004858 File Offset: 0x00002A58
	public static void smethod_7(string string_6, string string_7)
	{
		Class21.smethod_8(Class21.assembly_0, string_6, Class21.smethod_21("GcWr_RTM_Tool.PS3API.", string_7));
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000BC74 File Offset: 0x00009E74
	public static void smethod_8(Assembly assembly_2, string string_6, string string_7)
	{
		byte[] byte_ = Class21.smethod_10(assembly_2, string_7);
		if (Class21.smethod_70(string_6, "\\"))
		{
			Class21.smethod_20(Class21.smethod_71(string_6));
		}
		Class21.smethod_72(string_6, byte_);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000BCAC File Offset: 0x00009EAC
	public static byte[] smethod_9(string string_6)
	{
		return Class21.smethod_10(Class21.assembly_0, Class21.smethod_21("GcWr_RTM_Tool.PS3API.", string_6));
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000BCD0 File Offset: 0x00009ED0
	public static byte[] smethod_10(Assembly assembly_2, string string_6)
	{
		Stream stream = Class21.smethod_73(assembly_2, string_6);
		byte[] result;
		try
		{
			MemoryStream memoryStream = Class21.smethod_74();
			try
			{
				Class21.smethod_75(stream, memoryStream);
				result = Class21.smethod_76(memoryStream);
			}
			finally
			{
				if (memoryStream != null)
				{
					Class21.smethod_39(memoryStream);
				}
			}
		}
		finally
		{
			if (stream != null)
			{
				Class21.smethod_39(stream);
			}
		}
		return result;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00004870 File Offset: 0x00002A70
	public static void smethod_11(string string_6, int int_0 = 3000)
	{
		Class21.smethod_77(Class21.notifyIcon_0, string_6);
		Class21.smethod_78(Class21.notifyIcon_0, int_0);
	}

	// Token: 0x06000187 RID: 391 RVA: 0x00004888 File Offset: 0x00002A88
	public static void smethod_12(string string_6, string string_7, int int_0 = 3000)
	{
		Class21.smethod_77(Class21.notifyIcon_0, string_6);
		Class21.smethod_78(Class21.notifyIcon_0, int_0);
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000BD2C File Offset: 0x00009F2C
	public static XmlWriter smethod_13(string string_6)
	{
		XmlWriterSettings xmlWriterSettings_ = Class21.smethod_79();
		Class21.smethod_80(xmlWriterSettings_, true);
		Class21.smethod_81(xmlWriterSettings_, " ");
		Class21.smethod_83(xmlWriterSettings_, Class21.smethod_82());
		return Class21.smethod_84(string_6, xmlWriterSettings_);
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000BD64 File Offset: 0x00009F64
	public static XmlWriter smethod_14(string string_6, StringWriter stringWriter_0)
	{
		XmlWriterSettings xmlWriterSettings_ = Class21.smethod_79();
		Class21.smethod_80(xmlWriterSettings_, true);
		Class21.smethod_81(xmlWriterSettings_, " ");
		Class21.smethod_83(xmlWriterSettings_, Class21.smethod_82());
		return Class21.smethod_85(stringWriter_0, xmlWriterSettings_);
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000BD9C File Offset: 0x00009F9C
	public static XmlReader smethod_15(string string_6)
	{
		XmlReaderSettings xmlReaderSettings_ = Class21.smethod_86();
		Class21.smethod_87(xmlReaderSettings_, true);
		return Class21.smethod_88(string_6, xmlReaderSettings_);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000BDC0 File Offset: 0x00009FC0
	public static XmlReader smethod_16(string string_6)
	{
		TextReader textReader_ = Class21.smethod_89(string_6);
		XmlReaderSettings xmlReaderSettings_ = Class21.smethod_86();
		Class21.smethod_87(xmlReaderSettings_, true);
		return Class21.smethod_90(textReader_, xmlReaderSettings_);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00004306 File Offset: 0x00002506
	static string smethod_17(object object_0)
	{
		return object_0.ToString();
	}

	// Token: 0x0600018E RID: 398 RVA: 0x000048A0 File Offset: 0x00002AA0
	static DialogResult smethod_18(string string_6, string string_7, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_6, string_7, messageBoxButtons_0, messageBoxIcon_0);
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000048AB File Offset: 0x00002AAB
	static void smethod_19(NotifyIcon notifyIcon_1, bool bool_0)
	{
		notifyIcon_1.Visible = bool_0;
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000048B4 File Offset: 0x00002AB4
	static DirectoryInfo smethod_20(string string_6)
	{
		return Directory.CreateDirectory(string_6);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_21(string string_6, string string_7)
	{
		return string_6 + string_7;
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000434F File Offset: 0x0000254F
	static bool smethod_22(string string_6, string string_7)
	{
		return string_6 == string_7;
	}

	// Token: 0x06000193 RID: 403 RVA: 0x000048BC File Offset: 0x00002ABC
	static void smethod_23(Component component_0)
	{
		component_0.Dispose();
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00004738 File Offset: 0x00002938
	static void smethod_24(int int_0)
	{
		Environment.Exit(int_0);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x000041B0 File Offset: 0x000023B0
	static Encoding smethod_25()
	{
		return Encoding.UTF8;
	}

	// Token: 0x06000196 RID: 406 RVA: 0x000041B7 File Offset: 0x000023B7
	static string smethod_26(string string_6)
	{
		return WebUtility.HtmlEncode(string_6);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x000041BF File Offset: 0x000023BF
	static string smethod_27(string string_6, string string_7, string string_8)
	{
		return string_6.Replace(string_7, string_8);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00004842 File Offset: 0x00002A42
	static string smethod_28(string string_6, string string_7, string string_8)
	{
		return string_6 + string_7 + string_8;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x000048C4 File Offset: 0x00002AC4
	static WebClient smethod_29()
	{
		return new WebClient();
	}

	// Token: 0x0600019A RID: 410 RVA: 0x000048CB File Offset: 0x00002ACB
	static string smethod_30(WebClient webClient_0, string string_6)
	{
		return webClient_0.DownloadString(string_6);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000433F File Offset: 0x0000253F
	static XmlNodeType smethod_31(XmlReader xmlReader_0)
	{
		return xmlReader_0.NodeType;
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00004347 File Offset: 0x00002547
	static string smethod_32(XmlReader xmlReader_0)
	{
		return xmlReader_0.Name;
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00004358 File Offset: 0x00002558
	static string smethod_33(XmlReader xmlReader_0, string string_6)
	{
		return xmlReader_0[string_6];
	}

	// Token: 0x0600019E RID: 414 RVA: 0x000048D4 File Offset: 0x00002AD4
	static Version smethod_34(string string_6)
	{
		return new Version(string_6);
	}

	// Token: 0x0600019F RID: 415 RVA: 0x00004361 File Offset: 0x00002561
	static bool smethod_35(string string_6)
	{
		return Convert.ToBoolean(string_6);
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00004369 File Offset: 0x00002569
	static bool smethod_36(XmlReader xmlReader_0)
	{
		return xmlReader_0.Read();
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00004379 File Offset: 0x00002579
	static string smethod_37(string string_6)
	{
		return string_6.Trim();
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00004371 File Offset: 0x00002571
	static string smethod_38(XmlReader xmlReader_0)
	{
		return xmlReader_0.Value;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_39(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000048DC File Offset: 0x00002ADC
	static bool smethod_40(Version version_1, Version version_2)
	{
		return version_1 > version_2;
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x000048E5 File Offset: 0x00002AE5
	static string smethod_41(string string_6, string string_7, string string_8, string string_9)
	{
		return string_6 + string_7 + string_8 + string_9;
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000048F0 File Offset: 0x00002AF0
	static DialogResult smethod_42(Form form_0)
	{
		return form_0.ShowDialog();
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000048F8 File Offset: 0x00002AF8
	static Process smethod_43()
	{
		return Process.GetCurrentProcess();
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000048FF File Offset: 0x00002AFF
	static void smethod_44(Process process_0)
	{
		process_0.Kill();
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x00004907 File Offset: 0x00002B07
	static long smethod_45(string string_6, int int_0)
	{
		return Convert.ToInt64(string_6, int_0);
	}

	// Token: 0x060001AA RID: 426 RVA: 0x00004910 File Offset: 0x00002B10
	static Process smethod_46()
	{
		return new Process();
	}

	// Token: 0x060001AB RID: 427 RVA: 0x00004917 File Offset: 0x00002B17
	static ProcessStartInfo smethod_47(Process process_0)
	{
		return process_0.StartInfo;
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000491F File Offset: 0x00002B1F
	static void smethod_48(ProcessStartInfo processStartInfo_0, ProcessWindowStyle processWindowStyle_0)
	{
		processStartInfo_0.WindowStyle = processWindowStyle_0;
	}

	// Token: 0x060001AD RID: 429 RVA: 0x00004928 File Offset: 0x00002B28
	static void smethod_49(ProcessStartInfo processStartInfo_0, string string_6)
	{
		processStartInfo_0.FileName = string_6;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x00004931 File Offset: 0x00002B31
	static void smethod_50(ProcessStartInfo processStartInfo_0, string string_6)
	{
		processStartInfo_0.Arguments = string_6;
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000493A File Offset: 0x00002B3A
	static string smethod_51(ProcessStartInfo processStartInfo_0)
	{
		return processStartInfo_0.Arguments;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x00004942 File Offset: 0x00002B42
	static int smethod_52(Process process_0)
	{
		return process_0.Id;
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000041C9 File Offset: 0x000023C9
	static string smethod_53(object[] object_0)
	{
		return string.Concat(object_0);
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000494A File Offset: 0x00002B4A
	static bool smethod_54(Process process_0)
	{
		return process_0.Start();
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00004952 File Offset: 0x00002B52
	static SmtpClient smethod_55(string string_6, int int_0)
	{
		return new SmtpClient(string_6, int_0);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000495B File Offset: 0x00002B5B
	static MailMessage smethod_56()
	{
		return new MailMessage();
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00004962 File Offset: 0x00002B62
	static MailAddress smethod_57(string string_6, string string_7)
	{
		return new MailAddress(string_6, string_7);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000496B File Offset: 0x00002B6B
	static void smethod_58(MailMessage mailMessage_0, MailAddress mailAddress_0)
	{
		mailMessage_0.From = mailAddress_0;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00004974 File Offset: 0x00002B74
	static MailAddressCollection smethod_59(MailMessage mailMessage_0)
	{
		return mailMessage_0.To;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000497C File Offset: 0x00002B7C
	static MailAddress smethod_60(string string_6)
	{
		return new MailAddress(string_6);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00004984 File Offset: 0x00002B84
	static void smethod_61(MailMessage mailMessage_0, bool bool_0)
	{
		mailMessage_0.IsBodyHtml = bool_0;
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000498D File Offset: 0x00002B8D
	static void smethod_62(MailMessage mailMessage_0, string string_6)
	{
		mailMessage_0.Subject = string_6;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00004996 File Offset: 0x00002B96
	static void smethod_63(MailMessage mailMessage_0, string string_6)
	{
		mailMessage_0.Body = string_6;
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000499F File Offset: 0x00002B9F
	static void smethod_64(SmtpClient smtpClient_0, SmtpDeliveryMethod smtpDeliveryMethod_0)
	{
		smtpClient_0.DeliveryMethod = smtpDeliveryMethod_0;
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000049A8 File Offset: 0x00002BA8
	static void smethod_65(SmtpClient smtpClient_0, bool bool_0)
	{
		smtpClient_0.EnableSsl = bool_0;
	}

	// Token: 0x060001BE RID: 446 RVA: 0x000049B1 File Offset: 0x00002BB1
	static void smethod_66(SmtpClient smtpClient_0, bool bool_0)
	{
		smtpClient_0.UseDefaultCredentials = bool_0;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x000049BA File Offset: 0x00002BBA
	static NetworkCredential smethod_67(string string_6, string string_7)
	{
		return new NetworkCredential(string_6, string_7);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x000049C3 File Offset: 0x00002BC3
	static void smethod_68(SmtpClient smtpClient_0, ICredentialsByHost icredentialsByHost_0)
	{
		smtpClient_0.Credentials = icredentialsByHost_0;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x000049CC File Offset: 0x00002BCC
	static void smethod_69(SmtpClient smtpClient_0, MailMessage mailMessage_0)
	{
		smtpClient_0.Send(mailMessage_0);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x000045AB File Offset: 0x000027AB
	static bool smethod_70(string string_6, string string_7)
	{
		return string_6.Contains(string_7);
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x000049D5 File Offset: 0x00002BD5
	static string smethod_71(string string_6)
	{
		return Path.GetDirectoryName(string_6);
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x000049DD File Offset: 0x00002BDD
	static void smethod_72(string string_6, byte[] byte_0)
	{
		File.WriteAllBytes(string_6, byte_0);
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000049E6 File Offset: 0x00002BE6
	static Stream smethod_73(Assembly assembly_2, string string_6)
	{
		return assembly_2.GetManifestResourceStream(string_6);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000049EF File Offset: 0x00002BEF
	static MemoryStream smethod_74()
	{
		return new MemoryStream();
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000049F6 File Offset: 0x00002BF6
	static void smethod_75(Stream stream_0, Stream stream_1)
	{
		stream_0.CopyTo(stream_1);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000049FF File Offset: 0x00002BFF
	static byte[] smethod_76(MemoryStream memoryStream_0)
	{
		return memoryStream_0.ToArray();
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00004A07 File Offset: 0x00002C07
	static void smethod_77(NotifyIcon notifyIcon_1, string string_6)
	{
		notifyIcon_1.BalloonTipText = string_6;
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00004A10 File Offset: 0x00002C10
	static void smethod_78(NotifyIcon notifyIcon_1, int int_0)
	{
		notifyIcon_1.ShowBalloonTip(int_0);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00004A19 File Offset: 0x00002C19
	static XmlWriterSettings smethod_79()
	{
		return new XmlWriterSettings();
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00004A20 File Offset: 0x00002C20
	static void smethod_80(XmlWriterSettings xmlWriterSettings_0, bool bool_0)
	{
		xmlWriterSettings_0.Indent = bool_0;
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00004A29 File Offset: 0x00002C29
	static void smethod_81(XmlWriterSettings xmlWriterSettings_0, string string_6)
	{
		xmlWriterSettings_0.IndentChars = string_6;
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00004A32 File Offset: 0x00002C32
	static Encoding smethod_82()
	{
		return Encoding.Default;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00004A39 File Offset: 0x00002C39
	static void smethod_83(XmlWriterSettings xmlWriterSettings_0, Encoding encoding_0)
	{
		xmlWriterSettings_0.Encoding = encoding_0;
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x00004A42 File Offset: 0x00002C42
	static XmlWriter smethod_84(string string_6, XmlWriterSettings xmlWriterSettings_0)
	{
		return XmlWriter.Create(string_6, xmlWriterSettings_0);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00004A4B File Offset: 0x00002C4B
	static XmlWriter smethod_85(TextWriter textWriter_0, XmlWriterSettings xmlWriterSettings_0)
	{
		return XmlWriter.Create(textWriter_0, xmlWriterSettings_0);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x00004A54 File Offset: 0x00002C54
	static XmlReaderSettings smethod_86()
	{
		return new XmlReaderSettings();
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00004A5B File Offset: 0x00002C5B
	static void smethod_87(XmlReaderSettings xmlReaderSettings_0, bool bool_0)
	{
		xmlReaderSettings_0.IgnoreWhitespace = bool_0;
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00004A64 File Offset: 0x00002C64
	static XmlReader smethod_88(string string_6, XmlReaderSettings xmlReaderSettings_0)
	{
		return XmlReader.Create(string_6, xmlReaderSettings_0);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00004A6D File Offset: 0x00002C6D
	static StringReader smethod_89(string string_6)
	{
		return new StringReader(string_6);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00004A75 File Offset: 0x00002C75
	static XmlReader smethod_90(TextReader textReader_0, XmlReaderSettings xmlReaderSettings_0)
	{
		return XmlReader.Create(textReader_0, xmlReaderSettings_0);
	}

	// Token: 0x04000071 RID: 113
	public static readonly Assembly assembly_0 = Assembly.GetAssembly(typeof(Class21));

	// Token: 0x04000072 RID: 114
	public static readonly Assembly assembly_1 = Assembly.GetEntryAssembly() ?? Class21.assembly_0;

	// Token: 0x04000073 RID: 115
	public static readonly Version version_0 = new Version("1.0.0.27");

	// Token: 0x04000074 RID: 116
	public static readonly string string_0 = Class21.assembly_1.Location;

	// Token: 0x04000075 RID: 117
	public static readonly string string_1 = Path.GetDirectoryName(Class21.string_0) + "\\";

	// Token: 0x04000076 RID: 118
	public static readonly string string_2 = Environment.GetEnvironmentVariable("LocalAppData") + "\\\\GcWr RTM Tool\\\\";

	// Token: 0x04000077 RID: 119
	public static readonly Icon icon_0 = Icon.ExtractAssociatedIcon(Class21.string_0);

	// Token: 0x04000078 RID: 120
	public static readonly string string_3 = "GcWr RTM Tool Private v" + Class21.version_0.ToString();

	// Token: 0x04000079 RID: 121
	private static List<Class21.Class22> list_0 = new List<Class21.Class22>();

	// Token: 0x0400007A RID: 122
	public static readonly NotifyIcon notifyIcon_0 = new NotifyIcon
	{
		Icon = Class21.icon_0,
		BalloonTipTitle = "GcWr RTM Tool",
		BalloonTipIcon = ToolTipIcon.Info,
		Text = Class21.string_3
	};

	// Token: 0x0400007B RID: 123
	public const string string_4 = "Private";

	// Token: 0x0400007C RID: 124
	public const string string_5 = "GcWr RTM Tool";

	// Token: 0x02000028 RID: 40
	private class Class22
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x00004A7E File Offset: 0x00002C7E
		public Class22()
		{
			this.string_0 = "";
			this.string_1 = "";
		}

		// Token: 0x0400007D RID: 125
		public string string_0;

		// Token: 0x0400007E RID: 126
		public string string_1;
	}

	// Token: 0x02000029 RID: 41
	[CompilerGenerated]
	[Serializable]
	private sealed class Class23
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00004AA8 File Offset: 0x00002CA8
		internal void method_0(object sender, UnhandledExceptionEventArgs e)
		{
			Class21.Class23.smethod_1(new ReportBugUI((Exception)Class21.Class23.smethod_0(e)));
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00004AC0 File Offset: 0x00002CC0
		internal void method_1(object sender, ThreadExceptionEventArgs e)
		{
			Class21.Class23.smethod_1(new ReportBugUI(Class21.Class23.smethod_2(e)));
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00004AD3 File Offset: 0x00002CD3
		static object smethod_0(UnhandledExceptionEventArgs unhandledExceptionEventArgs_0)
		{
			return unhandledExceptionEventArgs_0.ExceptionObject;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00004ADB File Offset: 0x00002CDB
		static DialogResult smethod_1(Form form_0)
		{
			return form_0.ShowDialog();
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00004AE3 File Offset: 0x00002CE3
		static Exception smethod_2(ThreadExceptionEventArgs threadExceptionEventArgs_0)
		{
			return threadExceptionEventArgs_0.Exception;
		}

		// Token: 0x0400007F RID: 127
		public static readonly Class21.Class23 <>9 = new Class21.Class23();

		// Token: 0x04000080 RID: 128
		public static UnhandledExceptionEventHandler <>9__13_0;

		// Token: 0x04000081 RID: 129
		public static ThreadExceptionEventHandler <>9__13_1;
	}
}
