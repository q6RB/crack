using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000015 RID: 21
internal class Class16
{
	// Token: 0x060000BD RID: 189 RVA: 0x00009674 File Offset: 0x00007874
	public Class16()
	{
		while (!Class17.smethod_7(1426063360U, 1))
		{
			Class16.smethod_3(1);
		}
		while (!Class2.smethod_2())
		{
			Class16.smethod_3(1);
		}
		uint num = 229248U;
		uint[] array = new uint[105];
		Class16.smethod_4(array, fieldof(Class33.struct18_0).FieldHandle);
		uint[] array2 = array;
		this.uint_4 = Class16.smethod_0();
		if (this.uint_4 <= 0U)
		{
			byte[] array3 = Class21.smethod_9("xKvex.SPRX");
			Class17.smethod_9(11478368U, "/dev_hdd0/game_debug/xKvex_RTM_Tool\0");
			Class17.smethod_35(1426063364U, 11478368, true);
			Class17.smethod_35(1426063368U, array3.Length, true);
			Class17.smethod_5(1426063372U, array3);
			Class16.smethod_1(InjecterState_t.SI_INJECT);
			byte[] byte_ = Class17.smethod_6(num, 4);
			Class2.smethod_0(Class2.smethod_1(array2), num, false);
			Class2.smethod_19();
			Class2.smethod_17();
			while (Class16.smethod_2() == InjecterState_t.SI_INJECT)
			{
				Class16.smethod_3(1);
			}
			Class17.smethod_5(num, byte_);
			Class17.smethod_5(1426063372U, new byte[array3.Length]);
			this.injecterState_t_0 = Class16.smethod_2();
			if (this.injecterState_t_0 <= InjecterState_t.SI_OK)
			{
				this.uint_4 = Class16.smethod_0();
				if (this.method_1() != Enum0.const_4)
				{
					this.method_2(Enum0.const_1);
					while (this.method_1() != Enum0.const_2)
					{
						Class16.smethod_3(1);
					}
					this.method_0(Class5.string_0);
					uint num2 = this.method_3();
					for (uint num3 = 0U; num3 < num2; num3 += 1U)
					{
						this.method_4(num3);
					}
					this.method_2(Enum0.const_3);
					while (this.method_1() != Enum0.const_4)
					{
						Class16.smethod_3(1);
					}
				}
			}
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x0000441D File Offset: 0x0000261D
	private void method_0(string string_0)
	{
		Class17.smethod_9(Class17.smethod_22(this.uint_4 + Class16.uint_0, true), string_0);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00009810 File Offset: 0x00007A10
	private Enum0 method_1()
	{
		return (Enum0)Class17.smethod_19(this.uint_4 + Class16.uint_1, true);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00004438 File Offset: 0x00002638
	private void method_2(Enum0 enum0_0)
	{
		Class17.smethod_35(this.uint_4 + Class16.uint_1, (int)enum0_0, true);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00009834 File Offset: 0x00007A34
	private uint method_3()
	{
		return Class17.smethod_22(this.uint_4 + Class16.uint_2, true);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00009858 File Offset: 0x00007A58
	private void method_4(uint uint_5)
	{
		uint num = Class17.smethod_22(this.uint_4 + Class16.uint_3, true) + uint_5 * 8U;
		uint num2 = Class17.smethod_22(num, true);
		uint num3 = Class17.smethod_22(num + 4U, true);
		bool flag;
		if (flag = ((num3 & 1U) == 1U))
		{
			num3 -= 1U;
		}
		uint[] array = new uint[]
		{
			1029701632U + (num3 >> 16),
			1634402304U + (num3 & 65535U),
			2104034214U,
			1317012512U + (flag ? 1U : 0U)
		};
		Class17.smethod_46(num2, array, true);
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x000098E4 File Offset: 0x00007AE4
	private static uint smethod_0()
	{
		return Class17.smethod_22(40633940U, true);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0000444E File Offset: 0x0000264E
	private static void smethod_1(InjecterState_t injecterState_t_1)
	{
		Class17.smethod_35(1426063360U, (int)injecterState_t_1, true);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00009900 File Offset: 0x00007B00
	private static InjecterState_t smethod_2()
	{
		return (InjecterState_t)Class17.smethod_19(1426063360U, true);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x0000405F File Offset: 0x0000225F
	static void smethod_3(int int_0)
	{
		Thread.Sleep(int_0);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000419E File Offset: 0x0000239E
	static void smethod_4(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	// Token: 0x0400004C RID: 76
	private static uint uint_0 = 0U;

	// Token: 0x0400004D RID: 77
	private static uint uint_1 = 4U;

	// Token: 0x0400004E RID: 78
	private static uint uint_2 = 8U;

	// Token: 0x0400004F RID: 79
	private static uint uint_3 = 12U;

	// Token: 0x04000050 RID: 80
	public InjecterState_t injecterState_t_0;

	// Token: 0x04000051 RID: 81
	private uint uint_4;
}
