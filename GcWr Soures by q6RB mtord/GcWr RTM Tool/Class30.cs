using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

// Token: 0x02000033 RID: 51
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
internal class Class30
{
	// Token: 0x06000204 RID: 516 RVA: 0x0000407D File Offset: 0x0000227D
	internal Class30()
	{
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000205 RID: 517 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager_0
	{
		get
		{
			if (Class30.resourceManager_0 == null)
			{
				ResourceManager resourceManager = Class30.smethod_2(">R4:n?2avq!Bu@%0NYUkwkg#\\,", Class30.smethod_1(Class30.smethod_0(typeof(Class30).TypeHandle)));
				Class30.resourceManager_0 = resourceManager;
			}
			return Class30.resourceManager_0;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000206 RID: 518 RVA: 0x0000C214 File Offset: 0x0000A414
	// (set) Token: 0x06000207 RID: 519 RVA: 0x00004C09 File Offset: 0x00002E09
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo CultureInfo_0
	{
		get
		{
			return Class30.cultureInfo_0;
		}
		set
		{
			Class30.cultureInfo_0 = value;
		}
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x00004C11 File Offset: 0x00002E11
	static Assembly smethod_1(Type type_0)
	{
		return type_0.Assembly;
	}

	// Token: 0x0600020A RID: 522 RVA: 0x00004C19 File Offset: 0x00002E19
	static ResourceManager smethod_2(string string_0, Assembly assembly_0)
	{
		return new ResourceManager(string_0, assembly_0);
	}

	// Token: 0x040000C8 RID: 200
	private static ResourceManager resourceManager_0;

	// Token: 0x040000C9 RID: 201
	private static CultureInfo cultureInfo_0;
}
