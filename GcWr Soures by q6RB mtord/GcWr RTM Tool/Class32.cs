using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

// Token: 0x02000038 RID: 56
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Class32
{
	// Token: 0x060002E0 RID: 736 RVA: 0x0000407D File Offset: 0x0000227D
	internal Class32()
	{
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x060002E1 RID: 737 RVA: 0x00012088 File Offset: 0x00010288
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager_0
	{
		get
		{
			if (Class32.resourceManager_0 == null)
			{
				ResourceManager resourceManager = Class32.smethod_2("wm)~F\\]I>oIl\\&7?w\\*O7i~8QmE!", Class32.smethod_1(Class32.smethod_0(typeof(Class32).TypeHandle)));
				Class32.resourceManager_0 = resourceManager;
			}
			return Class32.resourceManager_0;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060002E2 RID: 738 RVA: 0x000120C8 File Offset: 0x000102C8
	// (set) Token: 0x060002E3 RID: 739 RVA: 0x00005427 File Offset: 0x00003627
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo CultureInfo_0
	{
		get
		{
			return Class32.cultureInfo_0;
		}
		set
		{
			Class32.cultureInfo_0 = value;
		}
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00004C11 File Offset: 0x00002E11
	static Assembly smethod_1(Type type_0)
	{
		return type_0.Assembly;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00004C19 File Offset: 0x00002E19
	static ResourceManager smethod_2(string string_0, Assembly assembly_0)
	{
		return new ResourceManager(string_0, assembly_0);
	}

	// Token: 0x04000131 RID: 305
	private static ResourceManager resourceManager_0;

	// Token: 0x04000132 RID: 306
	private static CultureInfo cultureInfo_0;
}
