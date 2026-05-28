using System;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x02000002 RID: 2
internal class Class0
{
	// Token: 0x0600001A RID: 26
	[DllImport("kernel32.dll")]
	private unsafe static extern bool VirtualProtect(byte* pByte_0, int int_0, uint uint_0, out uint uint_1);

	// Token: 0x0600001B RID: 27 RVA: 0x00005584 File Offset: 0x00003784
	public unsafe static void smethod_0()
	{
		Module module_ = Class0.smethod_2(Class0.smethod_1(typeof(Class0).TypeHandle));
		byte* ptr = (byte*)((void*)Class0.smethod_3(module_));
		byte* ptr2 = ptr + 60;
		ptr2 = ptr + *(uint*)ptr2;
		ptr2 += 6;
		ushort num = *(ushort*)ptr2;
		ptr2 += 14;
		ushort num2 = *(ushort*)ptr2;
		ptr2 = ptr2 + 4 + num2;
		byte* ptr3 = stackalloc byte[checked(unchecked((UIntPtr)11) * 1)];
		uint num5;
		if (Class0.smethod_5(Class0.smethod_4(module_), 0) == '<')
		{
			uint num3 = *(uint*)(ptr2 - 16);
			uint num4 = *(uint*)(ptr2 - 120);
			uint[] array = new uint[(int)num];
			uint[] array2 = new uint[(int)num];
			uint[] array3 = new uint[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				Class0.VirtualProtect(ptr2, 8, 64U, out num5);
				Class0.smethod_6(new byte[8], 0, (IntPtr)((void*)ptr2), 8);
				array[i] = *(uint*)(ptr2 + 12);
				array2[i] = *(uint*)(ptr2 + 8);
				array3[i] = *(uint*)(ptr2 + 20);
				ptr2 += 40;
			}
			if (num4 > 0U)
			{
				for (int j = 0; j < (int)num; j++)
				{
					if (array[j] <= num4 && num4 < array[j] + array2[j])
					{
						num4 = num4 - array[j] + array3[j];
						IL_368:
						byte* ptr4 = ptr + num4;
						uint num6 = *(uint*)ptr4;
						for (int k = 0; k < (int)num; k++)
						{
							if (array[k] <= num6 && num6 < array[k] + array2[k])
							{
								num6 = num6 - array[k] + array3[k];
								break;
							}
						}
						byte* ptr5 = ptr + num6;
						uint num7 = *(uint*)(ptr4 + 12);
						for (int l = 0; l < (int)num; l++)
						{
							if (array[l] <= num7 && num7 < array[l] + array2[l])
							{
								num7 = num7 - array[l] + array3[l];
								IL_405:
								uint num8 = *(uint*)ptr5 + 2U;
								for (int m = 0; m < (int)num; m++)
								{
									if (array[m] <= num8 && num8 < array[m] + array2[m])
									{
										num8 = num8 - array[m] + array3[m];
										break;
									}
								}
								Class0.VirtualProtect(ptr + num7, 11, 64U, out num5);
								*(int*)ptr3 = 1818522734;
								*(int*)(ptr3 + 4) = 1818504812;
								*(short*)(ptr3 + (IntPtr)4 * 2) = 108;
								ptr3[10] = 0;
								for (int n = 0; n < 11; n++)
								{
									(ptr + num7)[n] = ptr3[n];
								}
								Class0.VirtualProtect(ptr + num8, 11, 64U, out num5);
								*(int*)ptr3 = 1866691662;
								*(int*)(ptr3 + 4) = 1852404846;
								*(short*)(ptr3 + (IntPtr)4 * 2) = 25973;
								ptr3[10] = 0;
								for (int num9 = 0; num9 < 11; num9++)
								{
									(ptr + num8)[num9] = ptr3[num9];
								}
								goto IL_4FC;
							}
						}
						goto IL_405;
					}
				}
				goto IL_368;
			}
			IL_4FC:
			for (int num10 = 0; num10 < (int)num; num10++)
			{
				if (array[num10] <= num3 && num3 < array[num10] + array2[num10])
				{
					num3 = num3 - array[num10] + array3[num10];
					break;
				}
			}
			byte* ptr6 = ptr + num3;
			Class0.VirtualProtect(ptr6, 72, 64U, out num5);
			uint num11 = *(uint*)(ptr6 + 8);
			for (int num12 = 0; num12 < (int)num; num12++)
			{
				if (array[num12] <= num11 && num11 < array[num12] + array2[num12])
				{
					num11 = num11 - array[num12] + array3[num12];
					IL_59A:
					*(int*)ptr6 = 0;
					*(int*)(ptr6 + 4) = 0;
					*(int*)(ptr6 + (IntPtr)2 * 4) = 0;
					*(int*)(ptr6 + (IntPtr)3 * 4) = 0;
					byte* ptr7 = ptr + num11;
					Class0.VirtualProtect(ptr7, 4, 64U, out num5);
					*(int*)ptr7 = 0;
					ptr7 += 12;
					ptr7 += *(uint*)ptr7;
					ptr7 = (ptr7 + 7L & -4L);
					ptr7 += 2;
					ushort num13 = (ushort)(*ptr7);
					ptr7 += 2;
					int num14 = 0;
					IL_6A7:
					while (num14 < (int)num13)
					{
						Class0.VirtualProtect(ptr7, 8, 64U, out num5);
						ptr7 += 4;
						ptr7 += 4;
						int num15 = 0;
						while (num15 < 8)
						{
							Class0.VirtualProtect(ptr7, 4, 64U, out num5);
							*ptr7 = 0;
							ptr7++;
							if (*ptr7 != 0)
							{
								*ptr7 = 0;
								ptr7++;
								if (*ptr7 != 0)
								{
									*ptr7 = 0;
									ptr7++;
									if (*ptr7 != 0)
									{
										*ptr7 = 0;
										ptr7++;
										num15++;
										continue;
									}
									ptr7++;
								}
								else
								{
									ptr7 += 2;
								}
							}
							else
							{
								ptr7 += 3;
							}
							IL_6A1:
							num14++;
							goto IL_6A7;
						}
						goto IL_6A1;
					}
					return;
				}
			}
			goto IL_59A;
		}
		byte* ptr8 = ptr + *(uint*)(ptr2 - 16);
		if (*(uint*)(ptr2 - 120) > 0U)
		{
			byte* ptr9 = ptr + *(uint*)(ptr2 - 120);
			byte* ptr10 = ptr + *(uint*)ptr9;
			byte* ptr11 = ptr + *(uint*)(ptr9 + 12);
			byte* ptr12 = ptr + *(uint*)ptr10 + 2;
			Class0.VirtualProtect(ptr11, 11, 64U, out num5);
			*(int*)ptr3 = 1818522734;
			*(int*)(ptr3 + 4) = 1818504812;
			*(short*)(ptr3 + (IntPtr)4 * 2) = 108;
			ptr3[10] = 0;
			for (int num16 = 0; num16 < 11; num16++)
			{
				ptr11[num16] = ptr3[num16];
			}
			Class0.VirtualProtect(ptr12, 11, 64U, out num5);
			*(int*)ptr3 = 1866691662;
			*(int*)(ptr3 + 4) = 1852404846;
			*(short*)(ptr3 + (IntPtr)4 * 2) = 25973;
			ptr3[10] = 0;
			for (int num17 = 0; num17 < 11; num17++)
			{
				ptr12[num17] = ptr3[num17];
			}
		}
		for (int num18 = 0; num18 < (int)num; num18++)
		{
			Class0.VirtualProtect(ptr2, 8, 64U, out num5);
			Class0.smethod_6(new byte[8], 0, (IntPtr)((void*)ptr2), 8);
			ptr2 += 40;
		}
		Class0.VirtualProtect(ptr8, 72, 64U, out num5);
		byte* ptr13 = ptr + *(uint*)(ptr8 + 8);
		*(int*)ptr8 = 0;
		*(int*)(ptr8 + 4) = 0;
		*(int*)(ptr8 + (IntPtr)2 * 4) = 0;
		*(int*)(ptr8 + (IntPtr)3 * 4) = 0;
		Class0.VirtualProtect(ptr13, 4, 64U, out num5);
		*(int*)ptr13 = 0;
		ptr13 += 12;
		ptr13 += *(uint*)ptr13;
		ptr13 = (ptr13 + 7L & -4L);
		ptr13 += 2;
		ushort num19 = (ushort)(*ptr13);
		ptr13 += 2;
		int num20 = 0;
		IL_294:
		while (num20 < (int)num19)
		{
			Class0.VirtualProtect(ptr13, 8, 64U, out num5);
			ptr13 += 4;
			ptr13 += 4;
			int num21 = 0;
			while (num21 < 8)
			{
				Class0.VirtualProtect(ptr13, 4, 64U, out num5);
				*ptr13 = 0;
				ptr13++;
				if (*ptr13 != 0)
				{
					*ptr13 = 0;
					ptr13++;
					if (*ptr13 != 0)
					{
						*ptr13 = 0;
						ptr13++;
						if (*ptr13 != 0)
						{
							*ptr13 = 0;
							ptr13++;
							num21++;
							continue;
						}
						ptr13++;
					}
					else
					{
						ptr13 += 2;
					}
				}
				else
				{
					ptr13 += 3;
				}
				IL_28E:
				num20++;
				goto IL_294;
			}
			goto IL_28E;
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00004085 File Offset: 0x00002285
	static Module smethod_2(Type type_0)
	{
		return type_0.Module;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0000408D File Offset: 0x0000228D
	static IntPtr smethod_3(Module module_0)
	{
		return Marshal.GetHINSTANCE(module_0);
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00004095 File Offset: 0x00002295
	static string smethod_4(Module module_0)
	{
		return module_0.FullyQualifiedName;
	}

	// Token: 0x06000021 RID: 33 RVA: 0x0000409D File Offset: 0x0000229D
	static char smethod_5(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	// Token: 0x06000022 RID: 34 RVA: 0x000040A6 File Offset: 0x000022A6
	static void smethod_6(byte[] byte_0, int int_0, IntPtr intptr_0, int int_1)
	{
		Marshal.Copy(byte_0, int_0, intptr_0, int_1);
	}
}
