using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000034 RID: 52
internal partial class MainUI : Form
{
	// Token: 0x0600020B RID: 523
	public MainUI()
	{
		this.bool_0 = false;
		this.icontainer_0 = null;
		this.InitializeComponent();
		MainUI.smethod_0(this, Class21.string_3);
		MainUI.smethod_1(this.TextIPAddress, Class5.string_3);
		MainUI.smethod_2(false);
		Class5.thread_0 = MainUI.smethod_3(new ThreadStart(this.method_0));
		MainUI.smethod_6(MainUI.smethod_5(this.GrabberList));
		for (uint num = 0U; num < 18U; num += 1U)
		{
			ListViewItem listViewItem = new ListViewItem(num.ToString());
			listViewItem.SubItems.Add("<Null>");
			listViewItem.SubItems.Add("0.0.0.0");
			this.GrabberList.Items.Add(listViewItem);
		}
		this.GrabberList.View = View.Details;
		this.GrabberList.GridLines = true;
		this.GrabberList.CheckBoxes = true;
		this.HistoryList.View = View.Details;
		this.HistoryList.GridLines = true;
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000C330 File Offset: 0x0000A530
	private void method_0()
	{
		Class17.smethod_2(MainUI.smethod_7(this.TextIPAddress));
		Class17.smethod_3();
		for (;;)
		{
			for (uint num = 0U; num < 1000U; num += 1U)
			{
				for (uint num2 = 0U; num2 < 18U; num2 += 1U)
				{
					if (this.bool_0 && (Class17.smethod_3() & Class17.smethod_8()))
					{
						uint uint_ = 4599916U;
						uint[] array = new uint[5];
						MainUI.smethod_8(array, fieldof(Class33.struct9_6).FieldHandle);
						Class17.smethod_46(uint_, array, true);
						uint uint_2 = 4173156U;
						uint[] array2 = new uint[5];
						MainUI.smethod_8(array2, fieldof(Class33.struct9_6).FieldHandle);
						Class17.smethod_46(uint_2, array2, true);
						Class17.smethod_5(3527124U, new byte[]
						{
							96
						});
						uint uint_3 = 8661040U;
						uint[] array3 = new uint[5];
						MainUI.smethod_8(array3, fieldof(Class33.struct9_6).FieldHandle);
						Class17.smethod_46(uint_3, array3, true);
						uint uint_4 = 8660972U;
						uint[] array4 = new uint[5];
						MainUI.smethod_8(array4, fieldof(Class33.struct9_6).FieldHandle);
						Class17.smethod_46(uint_4, array4, true);
						uint uint_5 = 8660960U;
						uint[] array5 = new uint[5];
						MainUI.smethod_8(array5, fieldof(Class33.struct9_6).FieldHandle);
						Class17.smethod_46(uint_5, array5, true);
						uint uint_6 = 4173260U;
						uint[] array6 = new uint[5];
						MainUI.smethod_8(array6, fieldof(Class33.struct9_6).FieldHandle);
						Class17.smethod_46(uint_6, array6, true);
						Class17.smethod_8();
					}
				}
				if (Class5.bool_1)
				{
					uint uint_7 = 1288840U;
					byte[] array_ = new byte[12];
					MainUI.smethod_8(array_, fieldof(Class33.struct5_1).FieldHandle);
					Class17.smethod_5(uint_7, array_);
					uint uint_8 = 16481116U;
					byte[] array_2 = new byte[12];
					MainUI.smethod_8(array_2, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_8, array_2);
					uint uint_9 = 16484144U;
					byte[] array_3 = new byte[12];
					MainUI.smethod_8(array_3, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_9, array_3);
					uint uint_10 = 16414964U;
					byte[] array_4 = new byte[12];
					MainUI.smethod_8(array_4, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_10, array_4);
					uint uint_11 = 16484219U;
					byte[] array_5 = new byte[22];
					MainUI.smethod_8(array_5, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_11, array_5);
					uint uint_12 = 16454744U;
					byte[] array_6 = new byte[22];
					MainUI.smethod_8(array_6, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_12, array_6);
					uint uint_13 = 16432872U;
					byte[] array_7 = new byte[22];
					MainUI.smethod_8(array_7, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_13, array_7);
					uint uint_14 = 16484267U;
					byte[] array_8 = new byte[22];
					MainUI.smethod_8(array_8, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_14, array_8);
					uint uint_15 = 16484251U;
					byte[] array_9 = new byte[22];
					MainUI.smethod_8(array_9, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_15, array_9);
					uint uint_16 = 16432856U;
					byte[] array_10 = new byte[22];
					MainUI.smethod_8(array_10, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_16, array_10);
					uint uint_17 = 16454416U;
					byte[] array_11 = new byte[22];
					MainUI.smethod_8(array_11, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_17, array_11);
					uint uint_18 = 16432616U;
					byte[] array_12 = new byte[22];
					MainUI.smethod_8(array_12, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_18, array_12);
					uint uint_19 = 16423280U;
					byte[] array_13 = new byte[22];
					MainUI.smethod_8(array_13, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_19, array_13);
					uint uint_20 = 16423532U;
					byte[] array_14 = new byte[22];
					MainUI.smethod_8(array_14, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_20, array_14);
					uint uint_21 = 16423316U;
					byte[] array_15 = new byte[22];
					MainUI.smethod_8(array_15, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_21, array_15);
					uint uint_22 = 16415135U;
					byte[] array_16 = new byte[22];
					MainUI.smethod_8(array_16, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_22, array_16);
					uint uint_23 = 16415162U;
					byte[] array_17 = new byte[22];
					MainUI.smethod_8(array_17, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_23, array_17);
					uint uint_24 = 16405703U;
					byte[] array_18 = new byte[22];
					MainUI.smethod_8(array_18, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_24, array_18);
					uint uint_25 = 16401950U;
					byte[] array_19 = new byte[22];
					MainUI.smethod_8(array_19, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_25, array_19);
					uint uint_26 = 16397252U;
					byte[] array_20 = new byte[22];
					MainUI.smethod_8(array_20, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_26, array_20);
					uint uint_27 = 16423442U;
					byte[] array_21 = new byte[12];
					MainUI.smethod_8(array_21, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_27, array_21);
					uint uint_28 = 16423469U;
					byte[] array_22 = new byte[12];
					MainUI.smethod_8(array_22, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_28, array_22);
					uint uint_29 = 16423361U;
					byte[] array_23 = new byte[22];
					MainUI.smethod_8(array_23, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_29, array_23);
					uint uint_30 = 16423604U;
					byte[] array_24 = new byte[22];
					MainUI.smethod_8(array_24, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_30, array_24);
					uint uint_31 = 16423253U;
					byte[] array_25 = new byte[22];
					MainUI.smethod_8(array_25, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_31, array_25);
					uint uint_32 = 16423442U;
					byte[] array_26 = new byte[12];
					MainUI.smethod_8(array_26, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_32, array_26);
					uint uint_33 = 16423469U;
					byte[] array_27 = new byte[12];
					MainUI.smethod_8(array_27, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_33, array_27);
					uint uint_34 = 16414910U;
					byte[] array_28 = new byte[12];
					MainUI.smethod_8(array_28, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_34, array_28);
					uint uint_35 = 16414856U;
					byte[] array_29 = new byte[12];
					MainUI.smethod_8(array_29, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_35, array_29);
					uint uint_36 = 16414883U;
					byte[] array_30 = new byte[12];
					MainUI.smethod_8(array_30, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_36, array_30);
					uint uint_37 = 16414937U;
					byte[] array_31 = new byte[12];
					MainUI.smethod_8(array_31, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_37, array_31);
					uint uint_38 = 16414964U;
					byte[] array_32 = new byte[12];
					MainUI.smethod_8(array_32, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_38, array_32);
					uint uint_39 = 16484219U;
					byte[] array_33 = new byte[22];
					MainUI.smethod_8(array_33, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_39, array_33);
					uint uint_40 = 16386776U;
					byte[] array_34 = new byte[22];
					MainUI.smethod_8(array_34, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_40, array_34);
					uint uint_41 = 16423515U;
					byte[] array_35 = new byte[22];
					MainUI.smethod_8(array_35, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_41, array_35);
					uint uint_42 = 16423519U;
					byte[] array_36 = new byte[22];
					MainUI.smethod_8(array_36, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_42, array_36);
					uint uint_43 = 16423843U;
					byte[] array_37 = new byte[22];
					MainUI.smethod_8(array_37, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_43, array_37);
					uint uint_44 = 16424171U;
					byte[] array_38 = new byte[22];
					MainUI.smethod_8(array_38, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_44, array_38);
					uint uint_45 = 16424176U;
					byte[] array_39 = new byte[22];
					MainUI.smethod_8(array_39, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_45, array_39);
					uint uint_46 = 16423847U;
					byte[] array_40 = new byte[22];
					MainUI.smethod_8(array_40, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_46, array_40);
					uint uint_47 = 16424499U;
					byte[] array_41 = new byte[22];
					MainUI.smethod_8(array_41, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_47, array_41);
					uint uint_48 = 16424503U;
					byte[] array_42 = new byte[22];
					MainUI.smethod_8(array_42, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_48, array_42);
					uint uint_49 = 16424827U;
					byte[] array_43 = new byte[22];
					MainUI.smethod_8(array_43, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_49, array_43);
					uint uint_50 = 16423442U;
					byte[] array_44 = new byte[12];
					MainUI.smethod_8(array_44, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_50, array_44);
					uint uint_51 = 16423469U;
					byte[] array_45 = new byte[12];
					MainUI.smethod_8(array_45, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_51, array_45);
					uint uint_52 = 16423361U;
					byte[] array_46 = new byte[22];
					MainUI.smethod_8(array_46, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_52, array_46);
					uint uint_53 = 16377683U;
					byte[] array_47 = new byte[22];
					MainUI.smethod_8(array_47, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_53, array_47);
					uint uint_54 = 16423604U;
					byte[] array_48 = new byte[22];
					MainUI.smethod_8(array_48, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_54, array_48);
					uint uint_55 = 16423253U;
					byte[] array_49 = new byte[22];
					MainUI.smethod_8(array_49, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_55, array_49);
					uint uint_56 = 16378015U;
					byte[] array_50 = new byte[22];
					MainUI.smethod_8(array_50, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_56, array_50);
					uint uint_57 = 16417124U;
					byte[] array_51 = new byte[32];
					MainUI.smethod_8(array_51, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_57, array_51);
					uint uint_58 = 16417151U;
					byte[] array_52 = new byte[32];
					MainUI.smethod_8(array_52, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_58, array_52);
					uint uint_59 = 16423226U;
					byte[] array_53 = new byte[32];
					MainUI.smethod_8(array_53, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_59, array_53);
					uint uint_60 = 16423280U;
					byte[] array_54 = new byte[32];
					MainUI.smethod_8(array_54, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_60, array_54);
					uint uint_61 = 16378018U;
					byte[] array_55 = new byte[22];
					MainUI.smethod_8(array_55, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_61, array_55);
					uint uint_62 = 16378019U;
					byte[] array_56 = new byte[22];
					MainUI.smethod_8(array_56, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_62, array_56);
					uint uint_63 = 16378339U;
					byte[] array_57 = new byte[22];
					MainUI.smethod_8(array_57, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_63, array_57);
					uint uint_64 = 16378343U;
					byte[] array_58 = new byte[22];
					MainUI.smethod_8(array_58, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_64, array_58);
					uint uint_65 = 16378340U;
					byte[] array_59 = new byte[22];
					MainUI.smethod_8(array_59, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_65, array_59);
					uint uint_66 = 16378341U;
					byte[] array_60 = new byte[22];
					MainUI.smethod_8(array_60, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_66, array_60);
					uint uint_67 = 16378342U;
					byte[] array_61 = new byte[22];
					MainUI.smethod_8(array_61, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_67, array_61);
					uint uint_68 = 16377684U;
					byte[] array_62 = new byte[22];
					MainUI.smethod_8(array_62, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_68, array_62);
					uint uint_69 = 16377685U;
					byte[] array_63 = new byte[22];
					MainUI.smethod_8(array_63, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_69, array_63);
					uint uint_70 = 16415153U;
					byte[] array_64 = new byte[22];
					MainUI.smethod_8(array_64, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_70, array_64);
					uint uint_71 = 16414856U;
					byte[] array_65 = new byte[22];
					MainUI.smethod_8(array_65, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_71, array_65);
					uint uint_72 = 16411238U;
					byte[] array_66 = new byte[22];
					MainUI.smethod_8(array_66, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_72, array_66);
					uint uint_73 = 16410833U;
					byte[] array_67 = new byte[22];
					MainUI.smethod_8(array_67, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_73, array_67);
					uint uint_74 = 16410239U;
					byte[] array_68 = new byte[22];
					MainUI.smethod_8(array_68, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_74, array_68);
					uint uint_75 = 16405703U;
					byte[] array_69 = new byte[22];
					MainUI.smethod_8(array_69, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_75, array_69);
					uint uint_76 = 16401950U;
					byte[] array_70 = new byte[22];
					MainUI.smethod_8(array_70, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_76, array_70);
					uint uint_77 = 16397252U;
					byte[] array_71 = new byte[22];
					MainUI.smethod_8(array_71, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_77, array_71);
					uint uint_78 = 16423442U;
					byte[] array_72 = new byte[12];
					MainUI.smethod_8(array_72, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_78, array_72);
					uint uint_79 = 16423469U;
					byte[] array_73 = new byte[12];
					MainUI.smethod_8(array_73, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_79, array_73);
					uint uint_80 = 16423361U;
					byte[] array_74 = new byte[22];
					MainUI.smethod_8(array_74, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_80, array_74);
					uint uint_81 = 16423604U;
					byte[] array_75 = new byte[22];
					MainUI.smethod_8(array_75, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_81, array_75);
					uint uint_82 = 16423253U;
					byte[] array_76 = new byte[22];
					MainUI.smethod_8(array_76, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_82, array_76);
					uint uint_83 = 16423442U;
					byte[] array_77 = new byte[12];
					MainUI.smethod_8(array_77, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_83, array_77);
					uint uint_84 = 16423469U;
					byte[] array_78 = new byte[12];
					MainUI.smethod_8(array_78, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_84, array_78);
					uint uint_85 = 16414910U;
					byte[] array_79 = new byte[12];
					MainUI.smethod_8(array_79, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_85, array_79);
					uint uint_86 = 16414856U;
					byte[] array_80 = new byte[12];
					MainUI.smethod_8(array_80, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_86, array_80);
					uint uint_87 = 16414883U;
					byte[] array_81 = new byte[12];
					MainUI.smethod_8(array_81, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_87, array_81);
					uint uint_88 = 16414937U;
					byte[] array_82 = new byte[12];
					MainUI.smethod_8(array_82, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_88, array_82);
					uint uint_89 = 16414964U;
					byte[] array_83 = new byte[12];
					MainUI.smethod_8(array_83, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_89, array_83);
					uint uint_90 = 16423361U;
					byte[] array_84 = new byte[22];
					MainUI.smethod_8(array_84, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_90, array_84);
					uint uint_91 = 16423604U;
					byte[] array_85 = new byte[22];
					MainUI.smethod_8(array_85, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_91, array_85);
					uint uint_92 = 16423253U;
					byte[] array_86 = new byte[22];
					MainUI.smethod_8(array_86, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_92, array_86);
					uint uint_93 = 16423515U;
					byte[] array_87 = new byte[22];
					MainUI.smethod_8(array_87, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_93, array_87);
					uint uint_94 = 16423519U;
					byte[] array_88 = new byte[22];
					MainUI.smethod_8(array_88, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_94, array_88);
					uint uint_95 = 16423843U;
					byte[] array_89 = new byte[22];
					MainUI.smethod_8(array_89, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_95, array_89);
					uint uint_96 = 16424171U;
					byte[] array_90 = new byte[22];
					MainUI.smethod_8(array_90, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_96, array_90);
					uint uint_97 = 16424176U;
					byte[] array_91 = new byte[22];
					MainUI.smethod_8(array_91, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_97, array_91);
					uint uint_98 = 16423847U;
					byte[] array_92 = new byte[22];
					MainUI.smethod_8(array_92, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_98, array_92);
					uint uint_99 = 16424499U;
					byte[] array_93 = new byte[22];
					MainUI.smethod_8(array_93, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_99, array_93);
					uint uint_100 = 16424503U;
					byte[] array_94 = new byte[22];
					MainUI.smethod_8(array_94, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_100, array_94);
					uint uint_101 = 16424827U;
					byte[] array_95 = new byte[22];
					MainUI.smethod_8(array_95, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_101, array_95);
					uint uint_102 = 16423442U;
					byte[] array_96 = new byte[12];
					MainUI.smethod_8(array_96, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_102, array_96);
					uint uint_103 = 16423469U;
					byte[] array_97 = new byte[12];
					MainUI.smethod_8(array_97, fieldof(Class33.struct5_0).FieldHandle);
					Class17.smethod_5(uint_103, array_97);
					uint uint_104 = 16423361U;
					byte[] array_98 = new byte[22];
					MainUI.smethod_8(array_98, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_104, array_98);
					uint uint_105 = 16460648U;
					byte[] array_99 = new byte[22];
					MainUI.smethod_8(array_99, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_105, array_99);
					uint uint_106 = 16461242U;
					byte[] array_100 = new byte[22];
					MainUI.smethod_8(array_100, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_106, array_100);
					uint uint_107 = 16423253U;
					byte[] array_101 = new byte[22];
					MainUI.smethod_8(array_101, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_107, array_101);
					uint uint_108 = 16460702U;
					byte[] array_102 = new byte[22];
					MainUI.smethod_8(array_102, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_108, array_102);
					uint uint_109 = 16383752U;
					byte[] array_103 = new byte[32];
					MainUI.smethod_8(array_103, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_109, array_103);
					uint uint_110 = 16417151U;
					byte[] array_104 = new byte[32];
					MainUI.smethod_8(array_104, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_110, array_104);
					uint uint_111 = 16461188U;
					byte[] array_105 = new byte[32];
					MainUI.smethod_8(array_105, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_111, array_105);
					uint uint_112 = 16423280U;
					byte[] array_106 = new byte[32];
					MainUI.smethod_8(array_106, fieldof(Class33.struct13_0).FieldHandle);
					Class17.smethod_5(uint_112, array_106);
					uint uint_113 = 16383725U;
					byte[] array_107 = new byte[22];
					MainUI.smethod_8(array_107, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_113, array_107);
					uint uint_114 = 16378019U;
					byte[] array_108 = new byte[22];
					MainUI.smethod_8(array_108, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_114, array_108);
					uint uint_115 = 16378339U;
					byte[] array_109 = new byte[22];
					MainUI.smethod_8(array_109, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_115, array_109);
					uint uint_116 = 16378343U;
					byte[] array_110 = new byte[22];
					MainUI.smethod_8(array_110, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_116, array_110);
					uint uint_117 = 16384697U;
					byte[] array_111 = new byte[22];
					MainUI.smethod_8(array_111, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_117, array_111);
					uint uint_118 = 16386587U;
					byte[] array_112 = new byte[22];
					MainUI.smethod_8(array_112, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_118, array_112);
					uint uint_119 = 16385750U;
					byte[] array_113 = new byte[22];
					MainUI.smethod_8(array_113, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_119, array_113);
					uint uint_120 = 16377684U;
					byte[] array_114 = new byte[22];
					MainUI.smethod_8(array_114, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_120, array_114);
					uint uint_121 = 16377685U;
					byte[] array_115 = new byte[22];
					MainUI.smethod_8(array_115, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_121, array_115);
					uint uint_122 = 16386668U;
					byte[] array_116 = new byte[22];
					MainUI.smethod_8(array_116, fieldof(Class33.struct10_0).FieldHandle);
					Class17.smethod_5(uint_122, array_116);
					uint uint_123 = 16386776U;
					byte[] array_117 = new byte[22];
					MainUI.smethod_8(array_117, fieldof(Class33.struct10_1).FieldHandle);
					Class17.smethod_5(uint_123, array_117);
				}
				MainUI.smethod_9(1);
				if (num % 250U == 0U)
				{
					int num3 = Class2.smethod_21();
					if (Class2.smethod_22())
					{
						Class20.smethod_1(902700U, new object[]
						{
							0
						});
						Class17.smethod_9(931328276U, "class\0");
					}
					for (uint num4 = 0U; num4 < 18U; num4 += 1U)
					{
						Class2.Class3.smethod_0(num4);
						string text = Class2.Class3.smethod_2(num4);
						string text2 = Class2.Class3.smethod_4(num4);
						ushort num5 = Class2.Class3.smethod_5(num4);
						ulong num6 = Class2.Class3.smethod_1(num4);
						int num7 = Class2.Class3.smethod_6(num4);
						bool flag = (long)num3 == (long)((ulong)num4);
						string text3 = MainUI.smethod_10(text, "") ? "<null>" : text;
						bool flag2 = false;
						IEnumerator enumerator = MainUI.smethod_11(MainUI.smethod_5(this.HistoryList));
						try
						{
							while (MainUI.smethod_18(enumerator))
							{
								ListViewItem listViewItem_ = (ListViewItem)MainUI.smethod_12(enumerator);
								if ((ulong)MainUI.smethod_13(listViewItem_) == num6)
								{
									MainUI.smethod_17(MainUI.smethod_15(MainUI.smethod_14(listViewItem_), 1), MainUI.smethod_16(text2, " :  ", num5));
									flag2 = true;
									break;
								}
							}
						}
						finally
						{
							IDisposable disposable = enumerator as IDisposable;
							if (disposable != null)
							{
								MainUI.smethod_19(disposable);
							}
						}
						if (!flag2 && this.ulong_0 != num6)
						{
							ListView.ListViewItemCollection listViewItemCollection_ = MainUI.smethod_5(this.HistoryList);
							int int_ = 0;
							ListViewItem listViewItem_2 = MainUI.smethod_20(text3);
							MainUI.smethod_21(listViewItem_2, num6);
							MainUI.smethod_22(MainUI.smethod_14(listViewItem_2), MainUI.smethod_16(text2, " :  ", num5));
							MainUI.smethod_23(listViewItemCollection_, int_, listViewItem_2);
							this.HCountLabel.Text = "C: " + MainUI.smethod_24(MainUI.smethod_5(this.HistoryList)).ToString();
						}
						this.GrabberList.Items[(int)num4].Checked = true;
						this.GrabberList.Items[(int)num4].Tag = num6;
						this.GrabberList.Items[(int)num4].SubItems[0].Text = (flag ? "*" : "").ToString() + ((num7 == 1) ? "" : ((num7 == 2) ? "" : "")) + num4;
						this.GrabberList.Items[(int)num4].SubItems[1].Text = text3;
						this.GrabberList.Items[(int)num4].SubItems[2].Text = text2 + " :  " + num5;
					}
				}
			}
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00004C22 File Offset: 0x00002E22
	private void MainUI_FormClosed(object sender, FormClosedEventArgs e)
	{
		MainUI.smethod_25(Class5.thread_0);
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000D478 File Offset: 0x0000B678
	private void MOTDRefresh_Click(object sender, EventArgs e)
	{
		MainUI.Class31 @class = new MainUI.Class31();
		@class.mainUI_0 = this;
		@class.toolStripMenuItem_0 = (ToolStripMenuItem)sender;
		MainUI.smethod_26(@class.toolStripMenuItem_0, false);
		WebClient webClient = MainUI.smethod_27();
		try
		{
			MainUI.smethod_0(this.MessageText, "Downloading...");
			MainUI.smethod_28(webClient, new DownloadStringCompletedEventHandler(@class.method_0));
			MainUI.smethod_30(webClient, MainUI.smethod_29(Class27.string_0));
		}
		finally
		{
			if (webClient != null)
			{
				MainUI.smethod_19(webClient);
			}
		}
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000D500 File Offset: 0x0000B700
	private void MainUI_Load(object sender, EventArgs e)
	{
		if ((Class17.API_0 & API.TMAPI) > API.NONE)
		{
			MainUI.smethod_32(MainUI.smethod_31(this.ComAPI), API.TMAPI.ToString());
		}
		if ((Class17.API_0 & API.CCAPI) > API.NONE)
		{
			MainUI.smethod_32(MainUI.smethod_31(this.ComAPI), API.CCAPI.ToString());
		}
		MainUI.smethod_33(this.ComAPI, 0);
		string text = Class27.smethod_0("api");
		if (text != null)
		{
			MainUI.smethod_1(this.ComAPI, text);
		}
		string text2 = Class27.smethod_0("ipaddress");
		MainUI.smethod_1(this.TextIPAddress, (text2 != null) ? text2 : "0.0.0.0");
		string text3 = Class27.smethod_0("UserName");
		MainUI.smethod_0(this.NameChangerText, (text3 != null) ? text3 : "");
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00004C2E File Offset: 0x00002E2E
	private void CloneXuid_Strip_Click(object sender, EventArgs e)
	{
		Class2.smethod_10((ulong)MainUI.smethod_13(MainUI.smethod_37(MainUI.smethod_36((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))), 0)));
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000D5D0 File Offset: 0x0000B7D0
	private void F_PlayerStrip_Click(object sender, EventArgs e)
	{
		IEnumerator enumerator = MainUI.smethod_39(MainUI.smethod_38((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))));
		try
		{
			while (MainUI.smethod_18(enumerator))
			{
				int uint_ = (int)MainUI.smethod_12(enumerator);
				Class2.smethod_13((uint)uint_);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				MainUI.smethod_19(disposable);
			}
		}
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000D644 File Offset: 0x0000B844
	private void K_PlayerStrip_Click(object sender, EventArgs e)
	{
		IEnumerator enumerator = MainUI.smethod_39(MainUI.smethod_38((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))));
		try
		{
			while (MainUI.smethod_18(enumerator))
			{
				int uint_ = (int)MainUI.smethod_12(enumerator);
				Class2.smethod_14((uint)uint_);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				MainUI.smethod_19(disposable);
			}
		}
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00004B53 File Offset: 0x00002D53
	private void method_1(object sender, EventArgs e)
	{
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000D5D0 File Offset: 0x0000B7D0
	private void F_Player2Strip_Click(object sender, EventArgs e)
	{
		IEnumerator enumerator = MainUI.smethod_39(MainUI.smethod_38((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))));
		try
		{
			while (MainUI.smethod_18(enumerator))
			{
				int uint_ = (int)MainUI.smethod_12(enumerator);
				Class2.smethod_13((uint)uint_);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				MainUI.smethod_19(disposable);
			}
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00004C64 File Offset: 0x00002E64
	private void HeAAimbot_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_5(Class6.Class7.uint_2, Class15.byte_1);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00004C76 File Offset: 0x00002E76
	private void RestartGameStrip_Click(object sender, EventArgs e)
	{
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			"Fast_restart"
		});
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00004C2E File Offset: 0x00002E2E
	private void cloneXuidToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Class2.smethod_10((ulong)MainUI.smethod_13(MainUI.smethod_37(MainUI.smethod_36((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))), 0)));
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000D6B8 File Offset: 0x0000B8B8
	private void feedbackToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FeedbackUI feedbackUI = new FeedbackUI();
		try
		{
			MainUI.smethod_40(feedbackUI);
			if (feedbackUI.bool_0)
			{
				MainUI.smethod_26((ToolStripMenuItem)sender, false);
			}
			MainUI.smethod_41(this);
		}
		finally
		{
			if (feedbackUI != null)
			{
				MainUI.smethod_19(feedbackUI);
			}
		}
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00004B53 File Offset: 0x00002D53
	private void method_2(object sender, EventArgs e)
	{
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00004C2E File Offset: 0x00002E2E
	private void HCXIStrip_Click(object sender, EventArgs e)
	{
		Class2.smethod_10((ulong)MainUI.smethod_13(MainUI.smethod_37(MainUI.smethod_36((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))), 0)));
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000D708 File Offset: 0x0000B908
	private void GrabberList_KeyUp(object sender, KeyEventArgs e)
	{
		if (MainUI.smethod_42(e))
		{
			ListView listView_ = (ListView)sender;
			if (MainUI.smethod_43(e) == Keys.C)
			{
				string string_ = "";
				IEnumerator enumerator = MainUI.smethod_44(MainUI.smethod_36(listView_));
				try
				{
					while (MainUI.smethod_18(enumerator))
					{
						ListViewItem listViewItem_ = (ListViewItem)MainUI.smethod_12(enumerator);
						string_ = MainUI.smethod_48(string_, MainUI.smethod_47(MainUI.smethod_15(MainUI.smethod_14(listViewItem_), MainUI.smethod_46(MainUI.smethod_45(listView_)) - 2)));
						string_ = MainUI.smethod_48(string_, " @ ");
						string_ = MainUI.smethod_48(string_, MainUI.smethod_47(MainUI.smethod_15(MainUI.smethod_14(listViewItem_), MainUI.smethod_46(MainUI.smethod_45(listView_)) - 1)));
						string_ = MainUI.smethod_48(string_, "\r\n");
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						MainUI.smethod_19(disposable);
					}
				}
				if (MainUI.smethod_49(string_) >= 2)
				{
					string_ = MainUI.smethod_50(string_, MainUI.smethod_49(string_) - 2);
				}
				MainUI.smethod_51(string_);
			}
			else if (MainUI.smethod_43(e) == Keys.A)
			{
				IEnumerator enumerator2 = MainUI.smethod_11(MainUI.smethod_5(listView_));
				try
				{
					while (MainUI.smethod_18(enumerator2))
					{
						ListViewItem listViewItem_2 = (ListViewItem)MainUI.smethod_12(enumerator2);
						MainUI.smethod_52(listViewItem_2, true);
					}
				}
				finally
				{
					IDisposable disposable = enumerator2 as IDisposable;
					if (disposable != null)
					{
						MainUI.smethod_19(disposable);
					}
				}
			}
		}
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000D870 File Offset: 0x0000BA70
	private void GrabberList_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
	{
		ListView listView_ = (ListView)sender;
		MainUI.smethod_56(e, MainUI.smethod_55(MainUI.smethod_54(MainUI.smethod_45(listView_), MainUI.smethod_53(e))));
		MainUI.smethod_57(e, true);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000D708 File Offset: 0x0000B908
	private void HistoryList_KeyUp(object sender, KeyEventArgs e)
	{
		if (MainUI.smethod_42(e))
		{
			ListView listView_ = (ListView)sender;
			if (MainUI.smethod_43(e) == Keys.C)
			{
				string string_ = "";
				IEnumerator enumerator = MainUI.smethod_44(MainUI.smethod_36(listView_));
				try
				{
					while (MainUI.smethod_18(enumerator))
					{
						ListViewItem listViewItem_ = (ListViewItem)MainUI.smethod_12(enumerator);
						string_ = MainUI.smethod_48(string_, MainUI.smethod_47(MainUI.smethod_15(MainUI.smethod_14(listViewItem_), MainUI.smethod_46(MainUI.smethod_45(listView_)) - 2)));
						string_ = MainUI.smethod_48(string_, " @ ");
						string_ = MainUI.smethod_48(string_, MainUI.smethod_47(MainUI.smethod_15(MainUI.smethod_14(listViewItem_), MainUI.smethod_46(MainUI.smethod_45(listView_)) - 1)));
						string_ = MainUI.smethod_48(string_, "\r\n");
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						MainUI.smethod_19(disposable);
					}
				}
				if (MainUI.smethod_49(string_) >= 2)
				{
					string_ = MainUI.smethod_50(string_, MainUI.smethod_49(string_) - 2);
				}
				MainUI.smethod_51(string_);
			}
			else if (MainUI.smethod_43(e) == Keys.A)
			{
				IEnumerator enumerator2 = MainUI.smethod_11(MainUI.smethod_5(listView_));
				try
				{
					while (MainUI.smethod_18(enumerator2))
					{
						ListViewItem listViewItem_2 = (ListViewItem)MainUI.smethod_12(enumerator2);
						MainUI.smethod_52(listViewItem_2, true);
					}
				}
				finally
				{
					IDisposable disposable = enumerator2 as IDisposable;
					if (disposable != null)
					{
						MainUI.smethod_19(disposable);
					}
				}
			}
		}
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00004B53 File Offset: 0x00002D53
	private void MainUI_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000D8A8 File Offset: 0x0000BAA8
	private void RestartStrip_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = Class21.smethod_0("RTM Tool Has Been Restarted", MessageBoxIcon.Question, false);
		if (dialogResult == DialogResult.Yes)
		{
			MainUI.smethod_58();
		}
		else if (dialogResult != DialogResult.No)
		{
		}
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000D870 File Offset: 0x0000BA70
	private void HistoryList_ColumnWidthChanging(object sender, ColumnWidthChangingEventArgs e)
	{
		ListView listView_ = (ListView)sender;
		MainUI.smethod_56(e, MainUI.smethod_55(MainUI.smethod_54(MainUI.smethod_45(listView_), MainUI.smethod_53(e))));
		MainUI.smethod_57(e, true);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000D870 File Offset: 0x0000BA70
	private void method_3(object sender, ColumnWidthChangingEventArgs e)
	{
		ListView listView_ = (ListView)sender;
		MainUI.smethod_56(e, MainUI.smethod_55(MainUI.smethod_54(MainUI.smethod_45(listView_), MainUI.smethod_53(e))));
		MainUI.smethod_57(e, true);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00004C9A File Offset: 0x00002E9A
	private void HIPCheck_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_46(1288748U, new uint[]
		{
			945887494U,
			MainUI.smethod_59(this.HIPCheck) ? 2424111310U : 1610612736U
		}, true);
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00004CD2 File Offset: 0x00002ED2
	private void HIDCheck_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(40634115U, MainUI.smethod_59(this.HIDCheck) ? 4 : 0);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
	private void SICheck_CheckedChanged(object sender, EventArgs e)
	{
		if (MainUI.smethod_59(this.SICheck))
		{
			Class17.smethod_5(5463275U, new byte[]
			{
				144
			});
			Class17.smethod_5(5463399U, new byte[]
			{
				128
			});
		}
		else
		{
			Class17.smethod_5(5463275U, new byte[]
			{
				128
			});
			Class17.smethod_5(5463399U, new byte[]
			{
				144
			});
		}
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00004CF0 File Offset: 0x00002EF0
	private void CLCheck_CheckedChanged(object sender, EventArgs e)
	{
		if (MainUI.smethod_59(this.CLCheck))
		{
			Class17.smethod_5(9417896U, new byte[9]);
		}
		else
		{
			uint uint_ = 9417896U;
			byte[] array_ = new byte[9];
			MainUI.smethod_8(array_, fieldof(Class33.struct3_0).FieldHandle);
			Class17.smethod_5(uint_, array_);
		}
	}

	// Token: 0x06000226 RID: 550 RVA: 0x0000D958 File Offset: 0x0000BB58
	private void FHCheck_CheckedChanged(object sender, EventArgs e)
	{
		if (!MainUI.smethod_59(this.FHCheck))
		{
			Class17.smethod_9(40633944U, MainUI.smethod_48(this.string_0, "\0"));
		}
		else
		{
			uint uint_ = 40633944U;
			byte[] array_ = new byte[18];
			MainUI.smethod_8(array_, fieldof(Class33.struct8_0).FieldHandle);
			Class17.smethod_5(uint_, array_);
			MainUI.smethod_9(50);
			uint uint_2 = 40633944U;
			byte[] array_2 = new byte[12];
			MainUI.smethod_8(array_2, fieldof(Class33.struct5_3).FieldHandle);
			Class17.smethod_5(uint_2, array_2);
			MainUI.smethod_9(50);
			uint uint_3 = 40633944U;
			byte[] array_3 = new byte[5];
			MainUI.smethod_8(array_3, fieldof(Class33.struct1_5).FieldHandle);
			Class17.smethod_5(uint_3, array_3);
			MainUI.smethod_9(50);
			uint uint_4 = 40633944U;
			byte[] array_4 = new byte[5];
			MainUI.smethod_8(array_4, fieldof(Class33.struct1_3).FieldHandle);
			Class17.smethod_5(uint_4, array_4);
			MainUI.smethod_9(50);
			uint uint_5 = 40633944U;
			byte[] array_5 = new byte[5];
			MainUI.smethod_8(array_5, fieldof(Class33.struct1_8).FieldHandle);
			Class17.smethod_5(uint_5, array_5);
			MainUI.smethod_9(50);
			uint uint_6 = 40633944U;
			byte[] array_6 = new byte[5];
			MainUI.smethod_8(array_6, fieldof(Class33.struct1_0).FieldHandle);
			Class17.smethod_5(uint_6, array_6);
			MainUI.smethod_9(50);
			uint uint_7 = 40633944U;
			byte[] array_7 = new byte[5];
			MainUI.smethod_8(array_7, fieldof(Class33.struct1_4).FieldHandle);
			Class17.smethod_5(uint_7, array_7);
			MainUI.smethod_9(50);
			uint uint_8 = 40633944U;
			byte[] array_8 = new byte[5];
			MainUI.smethod_8(array_8, fieldof(Class33.struct1_9).FieldHandle);
			Class17.smethod_5(uint_8, array_8);
			MainUI.smethod_9(50);
			uint uint_9 = 40633944U;
			byte[] array_9 = new byte[13];
			MainUI.smethod_8(array_9, fieldof(Class33.struct6_0).FieldHandle);
			Class17.smethod_5(uint_9, array_9);
			MainUI.smethod_9(50);
			uint uint_10 = 40633944U;
			byte[] array_10 = new byte[5];
			MainUI.smethod_8(array_10, fieldof(Class33.struct1_1).FieldHandle);
			Class17.smethod_5(uint_10, array_10);
			MainUI.smethod_9(50);
			uint uint_11 = 40633944U;
			byte[] array_11 = new byte[5];
			MainUI.smethod_8(array_11, fieldof(Class33.struct1_7).FieldHandle);
			Class17.smethod_5(uint_11, array_11);
			MainUI.smethod_9(50);
			uint uint_12 = 40633944U;
			byte[] array_12 = new byte[5];
			MainUI.smethod_8(array_12, fieldof(Class33.struct1_2).FieldHandle);
			Class17.smethod_5(uint_12, array_12);
			MainUI.smethod_9(50);
			uint uint_13 = 40633944U;
			byte[] array_13 = new byte[5];
			MainUI.smethod_8(array_13, fieldof(Class33.struct1_6).FieldHandle);
			Class17.smethod_5(uint_13, array_13);
			MainUI.smethod_9(50);
			uint uint_14 = 40633944U;
			byte[] array_14 = new byte[6];
			MainUI.smethod_8(array_14, fieldof(Class33.struct2_0).FieldHandle);
			Class17.smethod_5(uint_14, array_14);
			MainUI.smethod_9(50);
			uint uint_15 = 40633944U;
			byte[] array_15 = new byte[10];
			MainUI.smethod_8(array_15, fieldof(Class33.struct4_0).FieldHandle);
			Class17.smethod_5(uint_15, array_15);
		}
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00004D30 File Offset: 0x00002F30
	private void NameChangerText_TextChanged(object sender, EventArgs e)
	{
		Class2.smethod_3(MainUI.smethod_60(this.NameChangerText));
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0000DBA0 File Offset: 0x0000BDA0
	private void BtnConnect_Click(object sender, EventArgs e)
	{
		if (MainUI.smethod_10(MainUI.smethod_7(this.ComAPI), API.TMAPI.ToString()))
		{
			Class17.api_1 = API.TMAPI;
		}
		else if (MainUI.smethod_10(MainUI.smethod_7(this.ComAPI), API.CCAPI.ToString()))
		{
			Class17.api_1 = API.CCAPI;
		}
		if (Class17.smethod_2(MainUI.smethod_7(this.TextIPAddress)))
		{
			Class27.smethod_1("api", Class17.api_1.ToString());
			if (Class17.api_1 == API.CCAPI)
			{
				Class27.smethod_1("ipaddress", MainUI.smethod_7(this.TextIPAddress));
			}
			if (!Class17.smethod_3() || !Class17.smethod_8())
			{
				Class21.smethod_11("Failed to Attach", 3000);
			}
			else
			{
				this.ulong_0 = Class2.smethod_8();
				this.string_0 = Class17.smethod_11(40405132U);
				uint uint_ = 4046164U;
				byte[] array = new byte[2];
				array[0] = 72;
				Class17.smethod_5(uint_, array);
				uint uint_2 = 5273536U;
				byte[] array2 = new byte[2];
				array2[0] = 72;
				Class17.smethod_5(uint_2, array2);
				uint uint_3 = 5284768U;
				byte[] array3 = new byte[2];
				array3[0] = 72;
				Class17.smethod_5(uint_3, array3);
				uint uint_4 = 5289500U;
				byte[] array4 = new byte[2];
				array4[0] = 72;
				Class17.smethod_5(uint_4, array4);
				uint uint_5 = 5292000U;
				byte[] array5 = new byte[2];
				array5[0] = 72;
				Class17.smethod_5(uint_5, array5);
				uint uint_6 = 5295240U;
				byte[] array6 = new byte[2];
				array6[0] = 72;
				Class17.smethod_5(uint_6, array6);
				uint uint_7 = 5504108U;
				byte[] array7 = new byte[2];
				array7[0] = 72;
				Class17.smethod_5(uint_7, array7);
				uint uint_8 = 5290612U;
				byte[] array8 = new byte[4];
				array8[0] = 96;
				Class17.smethod_5(uint_8, array8);
				uint uint_9 = 5537236U;
				byte[] array9 = new byte[4];
				array9[0] = 96;
				Class17.smethod_5(uint_9, array9);
				uint uint_10 = 5538120U;
				byte[] array10 = new byte[4];
				array10[0] = 96;
				Class17.smethod_5(uint_10, array10);
				Class17.smethod_38(6797232U, 1012945152U, true);
				Class17.smethod_38(6976224U, 945815552U, true);
				uint uint_11 = 7978164U;
				byte[] array11 = new byte[2];
				array11[0] = 72;
				Class17.smethod_5(uint_11, array11);
				uint uint_12 = 8016436U;
				byte[] array12 = new byte[2];
				array12[0] = 72;
				Class17.smethod_5(uint_12, array12);
				uint uint_13 = 5536672U;
				byte[] array_ = new byte[4];
				MainUI.smethod_8(array_, fieldof(Class33.int_9).FieldHandle);
				Class17.smethod_5(uint_13, array_);
				uint uint_14 = 5537892U;
				byte[] array_2 = new byte[4];
				MainUI.smethod_8(array_2, fieldof(Class33.int_9).FieldHandle);
				Class17.smethod_5(uint_14, array_2);
				uint uint_15 = 779068U;
				byte[] array13 = new byte[4];
				array13[0] = 96;
				Class17.smethod_5(uint_15, array13);
				uint uint_16 = 1241292U;
				byte[] array14 = new byte[4];
				array14[0] = 96;
				Class17.smethod_5(uint_16, array14);
				uint uint_17 = 1673568U;
				byte[] array_3 = new byte[8];
				MainUI.smethod_8(array_3, fieldof(Class33.long_0).FieldHandle);
				Class17.smethod_5(uint_17, array_3);
				uint uint_18 = 1327440U;
				byte[] array15 = new byte[4];
				array15[0] = 96;
				Class17.smethod_5(uint_18, array15);
				Class21.smethod_4(Class2.smethod_7());
				Class5.class16_0 = new Class16();
				if (Class5.class16_0.injecterState_t_0 <= InjecterState_t.SI_OK)
				{
					Class20.smethod_0();
					MainUI.smethod_61(Class5.thread_0);
					MainUI.smethod_0(this.NameChangerText, this.string_0);
					MainUI.smethod_62(this.Tabs, true);
					MainUI.smethod_26(this.BtnConnect, false);
					Class21.smethod_11("Connected", 3000);
				}
				else
				{
					Class21.smethod_11(MainUI.smethod_48("Error: ", Class5.class16_0.injecterState_t_0.ToString()), 3000);
				}
			}
		}
		else
		{
			Class21.smethod_11("Failed to Connect", 3000);
		}
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00004B53 File Offset: 0x00002D53
	private void GrabberTab_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00004D42 File Offset: 0x00002F42
	private void RJBtn_Click(object sender, EventArgs e)
	{
		Class17.smethod_14(32538966U, true);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00004D50 File Offset: 0x00002F50
	private void llBtn_Click(object sender, EventArgs e)
	{
		Class20.smethod_2("disconnect;xstopallparties");
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00004D5C File Offset: 0x00002F5C
	private void GSIBtn_Click(object sender, EventArgs e)
	{
		this.byte_0 = Class2.smethod_23();
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00004D69 File Offset: 0x00002F69
	private void SIBtn_Click(object sender, EventArgs e)
	{
		Class2.smethod_4(this.ulong_0, this.byte_0);
		Class17.smethod_14(32538966U, true);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
	private void RIDBtn_Click(object sender, EventArgs e)
	{
		Class17.smethod_9(40633944U, MainUI.smethod_48(this.string_0, "\0"));
		Class17.smethod_5(40927800U, new byte[6]);
		Class17.smethod_9(40633983U, MainUI.smethod_48(this.string_0, "\0"));
		MainUI.smethod_0(this.NameChangerText, this.string_0);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00004D88 File Offset: 0x00002F88
	private void RXIBtn_Click(object sender, EventArgs e)
	{
		Class2.smethod_10(this.ulong_0);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00004D95 File Offset: 0x00002F95
	private void LeaveGameBtn_Click(object sender, EventArgs e)
	{
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			MainUI.smethod_16("cmd mr ", Class17.smethod_19(15801756U, true), "play; mouse_click; close; self; execFirstClient; xparty backout; execFirstClient; disconnect;")
		});
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000DF5C File Offset: 0x0000C15C
	private void EndGameBtn_Click(object sender, EventArgs e)
	{
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			MainUI.smethod_16("cmd mr ", Class17.smethod_19(15801756U, true), " 3 endround")
		});
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			MainUI.smethod_16("cmd mr ", Class17.smethod_19(15801756U, true), " 3 _ENDHOST")
		});
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00004DD3 File Offset: 0x00002FD3
	private void method_4(object sender, EventArgs e)
	{
		Class5.bool_1 = MainUI.smethod_59((CheckBox)sender);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00004DE5 File Offset: 0x00002FE5
	private void CXIBtn_Click(object sender, EventArgs e)
	{
		Class2.smethod_5(MainUI.smethod_60(this.NameChangerText));
	}

	// Token: 0x06000234 RID: 564 RVA: 0x00004DF7 File Offset: 0x00002FF7
	private void button1_Click(object sender, EventArgs e)
	{
		Class17.smethod_17(40634143U, 1);
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00004B53 File Offset: 0x00002D53
	private void connectionToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x06000236 RID: 566 RVA: 0x00004E05 File Offset: 0x00003005
	private void KickHostBtn_Click(object sender, EventArgs e)
	{
		Class20.smethod_1(3226648U, new object[]
		{
			0,
			"cmd sl"
		});
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000DFE4 File Offset: 0x0000C1E4
	private void ForceHostCheck_CheckedChanged(object sender, EventArgs e)
	{
		if (MainUI.smethod_59((CheckBox)sender))
		{
			Class17.smethod_5(30236696U, new byte[1]);
			Class17.smethod_5(30235163U, new byte[]
			{
				1
			});
			Class17.smethod_5(30237851U, new byte[]
			{
				1
			});
			Class17.smethod_5(30235451U, new byte[]
			{
				1
			});
		}
		else
		{
			Class17.smethod_5(30236696U, new byte[]
			{
				1
			});
			Class17.smethod_5(30235163U, new byte[]
			{
				6
			});
			Class17.smethod_5(30237851U, new byte[]
			{
				45
			});
			Class17.smethod_5(30235451U, new byte[]
			{
				10
			});
		}
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00004E29 File Offset: 0x00003029
	private void StopLobbyCheck_CheckedChanged(object sender, EventArgs e)
	{
		if (MainUI.smethod_59((CheckBox)sender))
		{
			Class17.smethod_5(30235163U, new byte[]
			{
				6
			});
		}
		else
		{
			Class17.smethod_5(30235163U, new byte[]
			{
				208
			});
		}
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
	private void SetBtn_Click(object sender, EventArgs e)
	{
		if (MainUI.smethod_63(this.ChangeCombo) == 0)
		{
			Class17.smethod_17(16422692U, 1);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 1)
		{
			Class17.smethod_17(16422692U, 2);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 2)
		{
			Class17.smethod_17(16422692U, 3);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 3)
		{
			Class17.smethod_17(16422692U, 4);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 4)
		{
			Class17.smethod_17(16422692U, 5);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 5)
		{
			Class17.smethod_17(16422692U, 6);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 6)
		{
			Class17.smethod_17(16422692U, 7);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 7)
		{
			Class17.smethod_17(16422692U, 8);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 8)
		{
			Class17.smethod_17(16422692U, 9);
			Class17.smethod_17(16422693U, 13);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 9)
		{
			Class17.smethod_17(16422692U, 0);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 10)
		{
			Class17.smethod_17(16422692U, 10);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 11)
		{
			Class17.smethod_17(16422692U, 11);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 12)
		{
			Class17.smethod_17(16422692U, 12);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 13)
		{
			Class17.smethod_17(16422692U, 13);
		}
		if (MainUI.smethod_63(this.ChangeCombo) == 14)
		{
			Class17.smethod_17(16422692U, 30);
			Class17.smethod_17(16422693U, 13);
		}
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00004B53 File Offset: 0x00002D53
	private void ChangeCombo_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00004B53 File Offset: 0x00002D53
	private void tabPage1_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00004B53 File Offset: 0x00002D53
	private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00004B53 File Offset: 0x00002D53
	private void method_5(object sender, EventArgs e)
	{
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00004E68 File Offset: 0x00003068
	private void checkBox3_CheckedChanged(object sender, EventArgs e)
	{
		if (!MainUI.smethod_59((CheckBox)sender))
		{
			Class17.smethod_5(30233528U, new byte[]
			{
				0,
				0,
				0,
				12
			});
		}
		else
		{
			Class17.smethod_5(30233528U, new byte[]
			{
				0,
				0,
				0,
				2
			});
		}
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00004EA4 File Offset: 0x000030A4
	private void checkBox4_CheckedChanged(object sender, EventArgs e)
	{
		if (!MainUI.smethod_59((CheckBox)sender))
		{
			Class17.smethod_5(30233528U, new byte[]
			{
				0,
				0,
				0,
				12
			});
		}
		else
		{
			Class17.smethod_5(30233528U, new byte[]
			{
				0,
				0,
				0,
				5
			});
		}
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00004EE0 File Offset: 0x000030E0
	private void checkBox6_CheckedChanged(object sender, EventArgs e)
	{
		if (MainUI.smethod_59((CheckBox)sender))
		{
			Class17.smethod_5(30233528U, new byte[]
			{
				0,
				0,
				0,
				18
			});
		}
		else
		{
			Class17.smethod_5(30233528U, new byte[]
			{
				0,
				0,
				0,
				12
			});
		}
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00004B53 File Offset: 0x00002D53
	private void HistoryList_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000E280 File Offset: 0x0000C480
	private void kLToolStripMenuItem_Click(object sender, EventArgs e)
	{
		IEnumerator enumerator = MainUI.smethod_39(MainUI.smethod_38((ListView)MainUI.smethod_35((ContextMenuStrip)MainUI.smethod_34((ToolStripItem)sender))));
		try
		{
			while (MainUI.smethod_18(enumerator))
			{
				int uint_ = (int)MainUI.smethod_12(enumerator);
				Class2.smethod_15((uint)uint_);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				MainUI.smethod_19(disposable);
			}
		}
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00004B53 File Offset: 0x00002D53
	private void GrabberList_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	// Token: 0x06000244 RID: 580 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
	private void checkBox5_CheckedChanged(object sender, EventArgs e)
	{
		if (MainUI.smethod_59(this.checkBox5))
		{
			Class17.smethod_46(3243404U, new uint[]
			{
				744488960U,
				1317011488U
			}, true);
			Class17.smethod_46(4062308U, new uint[]
			{
				744488960U,
				1317011488U
			}, true);
			Class17.smethod_46(3468604U, new uint[]
			{
				1610612736U,
				1317011488U
			}, true);
			Class17.smethod_46(4062312U, new uint[]
			{
				744488960U,
				1317011488U
			}, true);
			Class17.smethod_46(1278668U, new uint[]
			{
				744488960U,
				1210743189U
			}, true);
			Class17.smethod_46(3243408U, new uint[]
			{
				744488960U,
				2086862900U
			}, true);
		}
		else
		{
			Class17.smethod_46(3243404U, new uint[]
			{
				1012924631U,
				2154033024U
			}, true);
			Class17.smethod_46(4062308U, new uint[]
			{
				1015021784U,
				2556691192U
			}, true);
			Class17.smethod_46(3468604U, new uint[]
			{
				2466578432U,
				2092904494U
			}, true);
			Class17.smethod_46(4062312U, new uint[]
			{
				2556691192U,
				1317011488U
			}, true);
			Class17.smethod_46(1278668U, new uint[]
			{
				945815552U,
				1210743189U
			}, true);
			Class17.smethod_46(3243408U, new uint[]
			{
				2154033024U,
				2086862900U
			}, true);
		}
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00004F1D File Offset: 0x0000311D
	private void checkBox8_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3251956U, MainUI.smethod_59(this.checkBox8) ? 62 : 78);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00004F3D File Offset: 0x0000313D
	private void checkBox9_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3252365U, MainUI.smethod_59(this.checkBox9) ? 58 : 3);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00004F5C File Offset: 0x0000315C
	private void button2_Click(object sender, EventArgs e)
	{
		Class17.smethod_38(16415149U, 945815552U, true);
		Class17.smethod_38(16415356U, 0U, true);
		Class17.smethod_38(16415105U, 0U, true);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000E4B0 File Offset: 0x0000C6B0
	private void checkBox7_CheckedChanged(object sender, EventArgs e)
	{
		if (!MainUI.smethod_59(this.checkBox7))
		{
			Class17.smethod_9(29557908U, "mp_la\0");
			Class17.smethod_9(29558020U, "mp_dockside\0");
			Class17.smethod_9(29558132U, "mp_carrier\0");
			Class17.smethod_9(29558244U, "mp_drone \0");
			Class17.smethod_9(29558356U, "mp_express\0");
			Class17.smethod_9(29558468U, "mp_hijacked\0");
			Class17.smethod_9(29558580U, "mp_meltdown\0");
			Class17.smethod_9(29558692U, "mp_overflow\0");
			Class17.smethod_9(29558804U, "mp_nightclub\0");
			Class17.smethod_9(29558916U, "mp_raid\0");
			Class17.smethod_9(29559028U, "mp_slums\0");
			Class17.smethod_9(29559140U, "mp_village\0");
			Class17.smethod_9(29559252U, "mp_turbine\0");
			Class17.smethod_9(29559364U, "mp_socotra\0");
			Class17.smethod_9(29559476U, "mp_nuketown_2020\0");
		}
		else
		{
			Class17.smethod_9(29557908U, "mp_array\0");
			Class17.smethod_9(29558020U, "mp_cairo\0");
			Class17.smethod_9(29558132U, "mp_cosmodrome\0");
			Class17.smethod_9(29558244U, "so_rts_mp_dockside\0");
			Class17.smethod_9(29558356U, "mp_crisis\0");
			Class17.smethod_9(29558468U, "mp_duga\0");
			Class17.smethod_9(29558580U, "mp_firingrange\0");
			Class17.smethod_9(29558692U, "mp_hanoi\0");
			Class17.smethod_9(29558804U, "mp_havoc\0");
			Class17.smethod_9(29558916U, "mp_mountain\0");
			Class17.smethod_9(29559028U, "mp_radiation\0");
			Class17.smethod_9(29559140U, "mp_russianbase\0");
			Class17.smethod_9(29559252U, "mp_villa\0");
			Class17.smethod_9(29559364U, "mp_socotra\0");
			Class17.smethod_9(29559476U, "mp_nuked\0");
		}
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00004F89 File Offset: 0x00003189
	private void checkBox10_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_46(3252352U, new uint[]
		{
			744488960U,
			MainUI.smethod_59(this.checkBox10) ? 1610612736U : 1012924631U
		}, true);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00004B53 File Offset: 0x00002D53
	private void method_6(object sender, EventArgs e)
	{
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00004FC1 File Offset: 0x000031C1
	private void checkBox12_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3243449U, MainUI.smethod_59(this.checkBox12) ? 0 : 3);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00004FDF File Offset: 0x000031DF
	private void checkBox13_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3243480U, MainUI.smethod_59(this.checkBox13) ? 96 : 144);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00005002 File Offset: 0x00003202
	private void checkBox15_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3231581U, MainUI.smethod_59(this.checkBox15) ? 0 : 3);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00005020 File Offset: 0x00003220
	private void checkBox16_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3252336U, MainUI.smethod_59(this.checkBox16) ? 96 : 72);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00004B53 File Offset: 0x00002D53
	private void method_7(object sender, EventArgs e)
	{
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00005040 File Offset: 0x00003240
	private void checkBox18_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(40634148U, MainUI.smethod_59(this.checkBox18) ? 153 : 0);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00004B53 File Offset: 0x00002D53
	private void groupBox1_Enter(object sender, EventArgs e)
	{
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00005062 File Offset: 0x00003262
	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(328652U, MainUI.smethod_59(this.checkBox1) ? 96 : 72);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00005082 File Offset: 0x00003282
	private void checkBox2_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(1178668U, MainUI.smethod_59(this.checkBox2) ? 107 : 75);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
	private void HCountLabel_Click(object sender, EventArgs e)
	{
		MainUI.smethod_64(this.HistoryList);
		this.HCountLabel.Text = "C: " + MainUI.smethod_24(MainUI.smethod_5(this.HistoryList)).ToString();
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000E6FC File Offset: 0x0000C8FC
	private void QuitGameBtn_Click(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.bool_1 = false;
			MainUI.smethod_65(this.QuitGameBtn, Color.Green);
			this.bool_0 = true;
		}
		else
		{
			this.bool_1 = true;
			MainUI.smethod_65(this.QuitGameBtn, Color.Black);
			this.bool_0 = false;
		}
	}

	// Token: 0x06000256 RID: 598 RVA: 0x000050A2 File Offset: 0x000032A2
	private void checkBox11_CheckedChanged(object sender, EventArgs e)
	{
		Class17.smethod_17(3251968U, MainUI.smethod_59(this.checkBox11) ? 96 : 128);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x000050C5 File Offset: 0x000032C5
	protected virtual void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			MainUI.smethod_19(this.icontainer_0);
		}
		base.Dispose(disposing);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00004706 File Offset: 0x00002906
	static void smethod_0(Control control_0, string string_1)
	{
		control_0.Text = string_1;
	}

	// Token: 0x0600025A RID: 602 RVA: 0x000050EA File Offset: 0x000032EA
	static void smethod_1(ToolStripItem toolStripItem_0, string string_1)
	{
		toolStripItem_0.Text = string_1;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x000050F3 File Offset: 0x000032F3
	static void smethod_2(bool bool_2)
	{
		Control.CheckForIllegalCrossThreadCalls = bool_2;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x000050FB File Offset: 0x000032FB
	static Thread smethod_3(ThreadStart threadStart_0)
	{
		return new Thread(threadStart_0);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00005103 File Offset: 0x00003303
	static void smethod_4(ToolStripItem toolStripItem_0)
	{
		toolStripItem_0.PerformClick();
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000510B File Offset: 0x0000330B
	static ListView.ListViewItemCollection smethod_5(ListView listView_0)
	{
		return listView_0.Items;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00005113 File Offset: 0x00003313
	static void smethod_6(ListView.ListViewItemCollection listViewItemCollection_0)
	{
		listViewItemCollection_0.Clear();
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000511B File Offset: 0x0000331B
	static string smethod_7(ToolStripItem toolStripItem_0)
	{
		return toolStripItem_0.Text;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000419E File Offset: 0x0000239E
	static void smethod_8(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000405F File Offset: 0x0000225F
	static void smethod_9(int int_0)
	{
		Thread.Sleep(int_0);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000434F File Offset: 0x0000254F
	static bool smethod_10(string string_1, string string_2)
	{
		return string_1 == string_2;
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00005123 File Offset: 0x00003323
	static IEnumerator smethod_11(ListView.ListViewItemCollection listViewItemCollection_0)
	{
		return listViewItemCollection_0.GetEnumerator();
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000512B File Offset: 0x0000332B
	static object smethod_12(IEnumerator ienumerator_0)
	{
		return ienumerator_0.Current;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00005133 File Offset: 0x00003333
	static object smethod_13(ListViewItem listViewItem_0)
	{
		return listViewItem_0.Tag;
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000513B File Offset: 0x0000333B
	static ListViewItem.ListViewSubItemCollection smethod_14(ListViewItem listViewItem_0)
	{
		return listViewItem_0.SubItems;
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00005143 File Offset: 0x00003343
	static ListViewItem.ListViewSubItem smethod_15(ListViewItem.ListViewSubItemCollection listViewSubItemCollection_0, int int_0)
	{
		return listViewSubItemCollection_0[int_0];
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000514C File Offset: 0x0000334C
	static string smethod_16(object object_0, object object_1, object object_2)
	{
		return object_0 + object_1 + object_2;
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00005156 File Offset: 0x00003356
	static void smethod_17(ListViewItem.ListViewSubItem listViewSubItem_0, string string_1)
	{
		listViewSubItem_0.Text = string_1;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000515F File Offset: 0x0000335F
	static bool smethod_18(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000430E File Offset: 0x0000250E
	static void smethod_19(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00005167 File Offset: 0x00003367
	static ListViewItem smethod_20(string string_1)
	{
		return new ListViewItem(string_1);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000516F File Offset: 0x0000336F
	static void smethod_21(ListViewItem listViewItem_0, object object_0)
	{
		listViewItem_0.Tag = object_0;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00005178 File Offset: 0x00003378
	static ListViewItem.ListViewSubItem smethod_22(ListViewItem.ListViewSubItemCollection listViewSubItemCollection_0, string string_1)
	{
		return listViewSubItemCollection_0.Add(string_1);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00005181 File Offset: 0x00003381
	static ListViewItem smethod_23(ListView.ListViewItemCollection listViewItemCollection_0, int int_0, ListViewItem listViewItem_0)
	{
		return listViewItemCollection_0.Insert(int_0, listViewItem_0);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000518B File Offset: 0x0000338B
	static int smethod_24(ListView.ListViewItemCollection listViewItemCollection_0)
	{
		return listViewItemCollection_0.Count;
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00005193 File Offset: 0x00003393
	static void smethod_25(Thread thread_0)
	{
		thread_0.Abort();
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0000519B File Offset: 0x0000339B
	static void smethod_26(ToolStripItem toolStripItem_0, bool bool_2)
	{
		toolStripItem_0.Enabled = bool_2;
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000048C4 File Offset: 0x00002AC4
	static WebClient smethod_27()
	{
		return new WebClient();
	}

	// Token: 0x06000275 RID: 629 RVA: 0x000051A4 File Offset: 0x000033A4
	static void smethod_28(WebClient webClient_0, DownloadStringCompletedEventHandler downloadStringCompletedEventHandler_0)
	{
		webClient_0.DownloadStringCompleted += downloadStringCompletedEventHandler_0;
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00004BA7 File Offset: 0x00002DA7
	static Uri smethod_29(string string_1)
	{
		return new Uri(string_1);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x000051AD File Offset: 0x000033AD
	static void smethod_30(WebClient webClient_0, Uri uri_0)
	{
		webClient_0.DownloadStringAsync(uri_0);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x000051B6 File Offset: 0x000033B6
	static ComboBox.ObjectCollection smethod_31(ToolStripComboBox toolStripComboBox_0)
	{
		return toolStripComboBox_0.Items;
	}

	// Token: 0x06000279 RID: 633 RVA: 0x000051BE File Offset: 0x000033BE
	static int smethod_32(ComboBox.ObjectCollection objectCollection_0, object object_0)
	{
		return objectCollection_0.Add(object_0);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x000051C7 File Offset: 0x000033C7
	static void smethod_33(ToolStripComboBox toolStripComboBox_0, int int_0)
	{
		toolStripComboBox_0.SelectedIndex = int_0;
	}

	// Token: 0x0600027B RID: 635 RVA: 0x000051D0 File Offset: 0x000033D0
	static ToolStrip smethod_34(ToolStripItem toolStripItem_0)
	{
		return toolStripItem_0.GetCurrentParent();
	}

	// Token: 0x0600027C RID: 636 RVA: 0x000051D8 File Offset: 0x000033D8
	static Control smethod_35(ContextMenuStrip contextMenuStrip_0)
	{
		return contextMenuStrip_0.SourceControl;
	}

	// Token: 0x0600027D RID: 637 RVA: 0x000051E0 File Offset: 0x000033E0
	static ListView.SelectedListViewItemCollection smethod_36(ListView listView_0)
	{
		return listView_0.SelectedItems;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x000051E8 File Offset: 0x000033E8
	static ListViewItem smethod_37(ListView.SelectedListViewItemCollection selectedListViewItemCollection_0, int int_0)
	{
		return selectedListViewItemCollection_0[int_0];
	}

	// Token: 0x0600027F RID: 639 RVA: 0x000051F1 File Offset: 0x000033F1
	static ListView.SelectedIndexCollection smethod_38(ListView listView_0)
	{
		return listView_0.SelectedIndices;
	}

	// Token: 0x06000280 RID: 640 RVA: 0x000051F9 File Offset: 0x000033F9
	static IEnumerator smethod_39(ListView.SelectedIndexCollection selectedIndexCollection_0)
	{
		return selectedIndexCollection_0.GetEnumerator();
	}

	// Token: 0x06000281 RID: 641 RVA: 0x000048F0 File Offset: 0x00002AF0
	static DialogResult smethod_40(Form form_0)
	{
		return form_0.ShowDialog();
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00005201 File Offset: 0x00003401
	static void smethod_41(Control control_0)
	{
		control_0.Show();
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00005209 File Offset: 0x00003409
	static bool smethod_42(KeyEventArgs keyEventArgs_0)
	{
		return keyEventArgs_0.Control;
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00005211 File Offset: 0x00003411
	static Keys smethod_43(KeyEventArgs keyEventArgs_0)
	{
		return keyEventArgs_0.KeyCode;
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00005219 File Offset: 0x00003419
	static IEnumerator smethod_44(ListView.SelectedListViewItemCollection selectedListViewItemCollection_0)
	{
		return selectedListViewItemCollection_0.GetEnumerator();
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00005221 File Offset: 0x00003421
	static ListView.ColumnHeaderCollection smethod_45(ListView listView_0)
	{
		return listView_0.Columns;
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00005229 File Offset: 0x00003429
	static int smethod_46(ListView.ColumnHeaderCollection columnHeaderCollection_0)
	{
		return columnHeaderCollection_0.Count;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00005231 File Offset: 0x00003431
	static string smethod_47(ListViewItem.ListViewSubItem listViewSubItem_0)
	{
		return listViewSubItem_0.Text;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00004023 File Offset: 0x00002223
	static string smethod_48(string string_1, string string_2)
	{
		return string_1 + string_2;
	}

	// Token: 0x0600028A RID: 650 RVA: 0x000040B9 File Offset: 0x000022B9
	static int smethod_49(string string_1)
	{
		return string_1.Length;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x000045BD File Offset: 0x000027BD
	static string smethod_50(string string_1, int int_0)
	{
		return string_1.Remove(int_0);
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00005239 File Offset: 0x00003439
	static void smethod_51(string string_1)
	{
		Clipboard.SetText(string_1);
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00005241 File Offset: 0x00003441
	static void smethod_52(ListViewItem listViewItem_0, bool bool_2)
	{
		listViewItem_0.Selected = bool_2;
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0000524A File Offset: 0x0000344A
	static int smethod_53(ColumnWidthChangingEventArgs columnWidthChangingEventArgs_0)
	{
		return columnWidthChangingEventArgs_0.ColumnIndex;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00005252 File Offset: 0x00003452
	static ColumnHeader smethod_54(ListView.ColumnHeaderCollection columnHeaderCollection_0, int int_0)
	{
		return columnHeaderCollection_0[int_0];
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0000525B File Offset: 0x0000345B
	static int smethod_55(ColumnHeader columnHeader_5)
	{
		return columnHeader_5.Width;
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00005263 File Offset: 0x00003463
	static void smethod_56(ColumnWidthChangingEventArgs columnWidthChangingEventArgs_0, int int_0)
	{
		columnWidthChangingEventArgs_0.NewWidth = int_0;
	}

	// Token: 0x06000292 RID: 658 RVA: 0x0000526C File Offset: 0x0000346C
	static void smethod_57(CancelEventArgs cancelEventArgs_0, bool bool_2)
	{
		cancelEventArgs_0.Cancel = bool_2;
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00005275 File Offset: 0x00003475
	static void smethod_58()
	{
		Application.Restart();
	}

	// Token: 0x06000294 RID: 660 RVA: 0x0000527C File Offset: 0x0000347C
	static bool smethod_59(CheckBox checkBox_0)
	{
		return checkBox_0.Checked;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000471F File Offset: 0x0000291F
	static string smethod_60(Control control_0)
	{
		return control_0.Text;
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00005284 File Offset: 0x00003484
	static void smethod_61(Thread thread_0)
	{
		thread_0.Start();
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000528C File Offset: 0x0000348C
	static void smethod_62(Control control_0, bool bool_2)
	{
		control_0.Enabled = bool_2;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00005295 File Offset: 0x00003495
	static int smethod_63(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0000529D File Offset: 0x0000349D
	static void smethod_64(ListView listView_0)
	{
		listView_0.Clear();
	}

	// Token: 0x0600029A RID: 666 RVA: 0x000052A5 File Offset: 0x000034A5
	static void smethod_65(Control control_0, Color color_0)
	{
		control_0.ForeColor = color_0;
	}

	// Token: 0x0600029B RID: 667 RVA: 0x000052AE File Offset: 0x000034AE
	static Container smethod_66()
	{
		return new Container();
	}

	// Token: 0x0600029C RID: 668 RVA: 0x000052B5 File Offset: 0x000034B5
	static ListViewItem smethod_67(string[] string_1, int int_0)
	{
		return new ListViewItem(string_1, int_0);
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00004011 File Offset: 0x00002211
	static Type smethod_68(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00004740 File Offset: 0x00002940
	static ComponentResourceManager smethod_69(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	// Token: 0x0600029F RID: 671 RVA: 0x000052BE File Offset: 0x000034BE
	static ToolStripMenuItem smethod_70()
	{
		return new ToolStripMenuItem();
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x000052C5 File Offset: 0x000034C5
	static ToolStripComboBox smethod_71()
	{
		return new ToolStripComboBox();
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x000052CC File Offset: 0x000034CC
	static ToolStripSeparator smethod_72()
	{
		return new ToolStripSeparator();
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x000052D3 File Offset: 0x000034D3
	static ToolStripLabel smethod_73()
	{
		return new ToolStripLabel();
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x000052DA File Offset: 0x000034DA
	static ToolStripTextBox smethod_74()
	{
		return new ToolStripTextBox();
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x000052E1 File Offset: 0x000034E1
	static ContextMenuStrip smethod_75(IContainer icontainer_1)
	{
		return new ContextMenuStrip(icontainer_1);
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00004748 File Offset: 0x00002948
	static Button smethod_76()
	{
		return new Button();
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x000052E9 File Offset: 0x000034E9
	static CheckBox smethod_77()
	{
		return new CheckBox();
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x000052F0 File Offset: 0x000034F0
	static TabPage smethod_78()
	{
		return new TabPage();
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0000474F File Offset: 0x0000294F
	static TextBox smethod_79()
	{
		return new TextBox();
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x000052F7 File Offset: 0x000034F7
	static ListView smethod_80()
	{
		return new ListView();
	}

	// Token: 0x060002AA RID: 682 RVA: 0x000052FE File Offset: 0x000034FE
	static ColumnHeader smethod_81()
	{
		return new ColumnHeader();
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00004756 File Offset: 0x00002956
	static Label smethod_82()
	{
		return new Label();
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00005305 File Offset: 0x00003505
	static ComboBox smethod_83()
	{
		return new ComboBox();
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000530C File Offset: 0x0000350C
	static TabControl smethod_84()
	{
		return new TabControl();
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00005313 File Offset: 0x00003513
	static GroupBox smethod_85()
	{
		return new GroupBox();
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0000531A File Offset: 0x0000351A
	static MenuStrip smethod_86()
	{
		return new MenuStrip();
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x00005321 File Offset: 0x00003521
	static void smethod_87(Control control_0)
	{
		control_0.SuspendLayout();
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000475D File Offset: 0x0000295D
	static void smethod_88(Control control_0)
	{
		control_0.SuspendLayout();
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00005329 File Offset: 0x00003529
	static void smethod_89(ToolStripItem toolStripItem_0, string string_1)
	{
		toolStripItem_0.Name = string_1;
	}

	// Token: 0x040000CA RID: 202
	public string string_0;

	// Token: 0x040000CB RID: 203
	public ulong ulong_0;

	// Token: 0x040000CC RID: 204
	private byte[] byte_0;

	// Token: 0x040000CD RID: 205
	private bool bool_0;

	// Token: 0x040000CE RID: 206
	private bool bool_1;

	// Token: 0x02000035 RID: 53
	[CompilerGenerated]
	private sealed class Class31
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x00011790 File Offset: 0x0000F990
		internal void method_0(object sender, DownloadStringCompletedEventArgs e)
		{
			if (MainUI.Class31.smethod_0(e) == null)
			{
				MainUI.Class31.smethod_1(this.mainUI_0.MessageText, MainUI.Class31.smethod_2(e));
			}
			else
			{
				MainUI.Class31.smethod_1(this.mainUI_0.MessageText, "Error: No internet connection Please check your internet connection");
			}
			MainUI.Class31.smethod_3(this.toolStripMenuItem_0, true);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00005332 File Offset: 0x00003532
		static Exception smethod_0(AsyncCompletedEventArgs asyncCompletedEventArgs_0)
		{
			return asyncCompletedEventArgs_0.Error;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00004706 File Offset: 0x00002906
		static void smethod_1(Control control_0, string string_0)
		{
			control_0.Text = string_0;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000533A File Offset: 0x0000353A
		static string smethod_2(DownloadStringCompletedEventArgs downloadStringCompletedEventArgs_0)
		{
			return downloadStringCompletedEventArgs_0.Result;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000519B File Offset: 0x0000339B
		static void smethod_3(ToolStripItem toolStripItem_0, bool bool_0)
		{
			toolStripItem_0.Enabled = bool_0;
		}

		// Token: 0x04000123 RID: 291
		public ToolStripMenuItem toolStripMenuItem_0;

		// Token: 0x04000124 RID: 292
		public MainUI mainUI_0;
	}
}
