using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00004008 File Offset: 0x00002208
	static <Module>()
	{
		<Module>.smethod_0();
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00005460 File Offset: 0x00003660
	private static void smethod_0()
	{
		string string_ = "COR";
		Type type_ = <Module>.smethod_2(typeof(Environment).TypeHandle);
		MethodInfo methodInfo = <Module>.smethod_4(type_, "GetEnvironmentVariable", new Type[]
		{
			<Module>.smethod_3(typeof(string).TypeHandle)
		});
		if (methodInfo != null && (<Module>.smethod_6(methodInfo, null, new object[]
		{
			<Module>.smethod_5(string_, "_PROFILER")
		}) != null || <Module>.smethod_8(methodInfo, null, new object[]
		{
			<Module>.smethod_7(string_, "_ENABLE_PROFILING")
		}) != null))
		{
			<Module>.smethod_9(null);
		}
		Thread thread_ = <Module>.smethod_10(new ParameterizedThreadStart(<Module>.smethod_1));
		<Module>.smethod_11(thread_, true);
		<Module>.smethod_12(thread_, null);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00005510 File Offset: 0x00003710
	private static void smethod_1(object object_0)
	{
		Thread thread = object_0 as Thread;
		if (thread == null)
		{
			thread = <Module>.smethod_13(new ParameterizedThreadStart(<Module>.smethod_1));
			<Module>.smethod_14(thread, true);
			<Module>.smethod_16(thread, <Module>.smethod_15());
			<Module>.smethod_17(500);
		}
		for (;;)
		{
			if (<Module>.smethod_18())
			{
				goto IL_41;
			}
			if (<Module>.smethod_19())
			{
				goto IL_41;
			}
			IL_47:
			if (!<Module>.smethod_21(thread))
			{
				<Module>.smethod_22(null);
			}
			<Module>.smethod_23(1000);
			continue;
			IL_41:
			<Module>.smethod_20(null);
			goto IL_47;
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_3(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00004019 File Offset: 0x00002219
	static MethodInfo smethod_4(Type type_0, string string_0, Type[] type_1)
	{
		return type_0.GetMethod(string_0, type_1);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_5(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0000402C File Offset: 0x0000222C
	static object smethod_6(MethodBase methodBase_0, object object_0, object[] object_1)
	{
		return methodBase_0.Invoke(object_0, object_1);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_7(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000402C File Offset: 0x0000222C
	static object smethod_8(MethodBase methodBase_0, object object_0, object[] object_1)
	{
		return methodBase_0.Invoke(object_0, object_1);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00004036 File Offset: 0x00002236
	static void smethod_9(string string_0)
	{
		Environment.FailFast(string_0);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0000403E File Offset: 0x0000223E
	static Thread smethod_10(ParameterizedThreadStart parameterizedThreadStart_0)
	{
		return new Thread(parameterizedThreadStart_0);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00004046 File Offset: 0x00002246
	static void smethod_11(Thread thread_0, bool bool_0)
	{
		thread_0.IsBackground = bool_0;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000404F File Offset: 0x0000224F
	static void smethod_12(Thread thread_0, object object_0)
	{
		thread_0.Start(object_0);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0000403E File Offset: 0x0000223E
	static Thread smethod_13(ParameterizedThreadStart parameterizedThreadStart_0)
	{
		return new Thread(parameterizedThreadStart_0);
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00004046 File Offset: 0x00002246
	static void smethod_14(Thread thread_0, bool bool_0)
	{
		thread_0.IsBackground = bool_0;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00004058 File Offset: 0x00002258
	static Thread smethod_15()
	{
		return Thread.CurrentThread;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000404F File Offset: 0x0000224F
	static void smethod_16(Thread thread_0, object object_0)
	{
		thread_0.Start(object_0);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0000405F File Offset: 0x0000225F
	static void smethod_17(int int_0)
	{
		Thread.Sleep(int_0);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00004067 File Offset: 0x00002267
	static bool smethod_18()
	{
		return Debugger.IsAttached;
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000406E File Offset: 0x0000226E
	static bool smethod_19()
	{
		return Debugger.IsLogging();
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00004036 File Offset: 0x00002236
	static void smethod_20(string string_0)
	{
		Environment.FailFast(string_0);
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00004075 File Offset: 0x00002275
	static bool smethod_21(Thread thread_0)
	{
		return thread_0.IsAlive;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00004036 File Offset: 0x00002236
	static void smethod_22(string string_0)
	{
		Environment.FailFast(string_0);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000405F File Offset: 0x0000225F
	static void smethod_23(int int_0)
	{
		Thread.Sleep(int_0);
	}
}
