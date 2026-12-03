using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200042E RID: 1070
	public class ColorPalette : Palette
	{
		// Token: 0x06005CDB RID: 23771 RVA: 0x002063E0 File Offset: 0x002045E0
		// Note: this type is marked as 'beforefieldinit'.
		static ColorPalette()
		{
			Il2CppClassPointerStore<ColorPalette>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ColorPalette");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr);
			ColorPalette.NativeFieldInfoPtr_COLOR00 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR00");
			ColorPalette.NativeFieldInfoPtr_COLOR01 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR01");
			ColorPalette.NativeFieldInfoPtr_COLOR02 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR02");
			ColorPalette.NativeFieldInfoPtr_COLOR10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR10");
			ColorPalette.NativeFieldInfoPtr_COLOR11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR11");
			ColorPalette.NativeFieldInfoPtr_COLOR12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR12");
			ColorPalette.NativeFieldInfoPtr_COLOR20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR20");
			ColorPalette.NativeFieldInfoPtr_COLOR21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR21");
			ColorPalette.NativeFieldInfoPtr_COLOR22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR22");
			ColorPalette.NativeFieldInfoPtr_COLOR30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR30");
			ColorPalette.NativeFieldInfoPtr_COLOR31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR31");
			ColorPalette.NativeFieldInfoPtr_COLOR32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR32");
			ColorPalette.NativeFieldInfoPtr_COLOR40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR40");
			ColorPalette.NativeFieldInfoPtr_COLOR41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR41");
			ColorPalette.NativeFieldInfoPtr_COLOR42 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR42");
			ColorPalette.NativeFieldInfoPtr_COLOR50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR50");
			ColorPalette.NativeFieldInfoPtr_COLOR51 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR51");
			ColorPalette.NativeFieldInfoPtr_COLOR52 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR52");
			ColorPalette.NativeFieldInfoPtr_COLOR60 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR60");
			ColorPalette.NativeFieldInfoPtr_COLOR61 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR61");
			ColorPalette.NativeFieldInfoPtr_COLOR62 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR62");
			ColorPalette.NativeFieldInfoPtr_COLOR70 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR70");
			ColorPalette.NativeFieldInfoPtr_COLOR71 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR71");
			ColorPalette.NativeFieldInfoPtr_COLOR72 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "COLOR72");
			ColorPalette.NativeFieldInfoPtr__redDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_redDark");
			ColorPalette.NativeFieldInfoPtr__redLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_redLight");
			ColorPalette.NativeFieldInfoPtr__redSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_redSpec");
			ColorPalette.NativeFieldInfoPtr__greenDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_greenDark");
			ColorPalette.NativeFieldInfoPtr__greenLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_greenLight");
			ColorPalette.NativeFieldInfoPtr__greenSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_greenSpec");
			ColorPalette.NativeFieldInfoPtr__blueDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_blueDark");
			ColorPalette.NativeFieldInfoPtr__blueLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_blueLight");
			ColorPalette.NativeFieldInfoPtr__blueSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_blueSpec");
			ColorPalette.NativeFieldInfoPtr__blackDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_blackDark");
			ColorPalette.NativeFieldInfoPtr__blackLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_blackLight");
			ColorPalette.NativeFieldInfoPtr__blackSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_blackSpec");
			ColorPalette.NativeFieldInfoPtr__magentaDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_magentaDark");
			ColorPalette.NativeFieldInfoPtr__magentaLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_magentaLight");
			ColorPalette.NativeFieldInfoPtr__magentaSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_magentaSpec");
			ColorPalette.NativeFieldInfoPtr__yellowDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_yellowDark");
			ColorPalette.NativeFieldInfoPtr__yellowLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_yellowLight");
			ColorPalette.NativeFieldInfoPtr__yellowSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_yellowSpec");
			ColorPalette.NativeFieldInfoPtr__cyanDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_cyanDark");
			ColorPalette.NativeFieldInfoPtr__cyanLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_cyanLight");
			ColorPalette.NativeFieldInfoPtr__cyanSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_cyanSpec");
			ColorPalette.NativeFieldInfoPtr__whiteDark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_whiteDark");
			ColorPalette.NativeFieldInfoPtr__whiteLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_whiteLight");
			ColorPalette.NativeFieldInfoPtr__whiteSpec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, "_whiteSpec");
			ColorPalette.NativeMethodInfoPtr_SetColors_Public_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, 100675386);
			ColorPalette.NativeMethodInfoPtr_SetColors_Public_Void_Renderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, 100675387);
			ColorPalette.NativeMethodInfoPtr_MakeTestPalette_Public_Static_ColorPalette_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, 100675388);
			ColorPalette.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr, 100675389);
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x00206820 File Offset: 0x00204A20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139107, RefRangeEnd = 139108, XrefRangeStart = 139056, XrefRangeEnd = 139107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPalette.NativeMethodInfoPtr_SetColors_Public_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CDD RID: 23773 RVA: 0x00206864 File Offset: 0x00204A64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 139263, RefRangeEnd = 139265, XrefRangeStart = 139108, XrefRangeEnd = 139263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColors(Renderer renderer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPalette.NativeMethodInfoPtr_SetColors_Public_Void_Renderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CDE RID: 23774 RVA: 0x002068A8 File Offset: 0x00204AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139265, XrefRangeEnd = 139270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ColorPalette MakeTestPalette(string name)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPalette.NativeMethodInfoPtr_MakeTestPalette_Public_Static_ColorPalette_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorPalette>(intPtr3) : null;
		}

		// Token: 0x06005CDF RID: 23775 RVA: 0x002068EC File Offset: 0x00204AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139270, XrefRangeEnd = 139271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorPalette() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorPalette>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPalette.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CE0 RID: 23776 RVA: 0x000327F0 File Offset: 0x000309F0
		public ColorPalette(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001DC3 RID: 7619
		// (get) Token: 0x06005CE1 RID: 23777 RVA: 0x00206928 File Offset: 0x00204B28
		// (set) Token: 0x06005CE2 RID: 23778 RVA: 0x000327F9 File Offset: 0x000309F9
		public unsafe static int COLOR00
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR00, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR00, (void*)(&value));
			}
		}

		// Token: 0x17001DC4 RID: 7620
		// (get) Token: 0x06005CE3 RID: 23779 RVA: 0x00206944 File Offset: 0x00204B44
		// (set) Token: 0x06005CE4 RID: 23780 RVA: 0x00032807 File Offset: 0x00030A07
		public unsafe static int COLOR01
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR01, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR01, (void*)(&value));
			}
		}

		// Token: 0x17001DC5 RID: 7621
		// (get) Token: 0x06005CE5 RID: 23781 RVA: 0x00206960 File Offset: 0x00204B60
		// (set) Token: 0x06005CE6 RID: 23782 RVA: 0x00032815 File Offset: 0x00030A15
		public unsafe static int COLOR02
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR02, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR02, (void*)(&value));
			}
		}

		// Token: 0x17001DC6 RID: 7622
		// (get) Token: 0x06005CE7 RID: 23783 RVA: 0x0020697C File Offset: 0x00204B7C
		// (set) Token: 0x06005CE8 RID: 23784 RVA: 0x00032823 File Offset: 0x00030A23
		public unsafe static int COLOR10
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR10, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR10, (void*)(&value));
			}
		}

		// Token: 0x17001DC7 RID: 7623
		// (get) Token: 0x06005CE9 RID: 23785 RVA: 0x00206998 File Offset: 0x00204B98
		// (set) Token: 0x06005CEA RID: 23786 RVA: 0x00032831 File Offset: 0x00030A31
		public unsafe static int COLOR11
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR11, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR11, (void*)(&value));
			}
		}

		// Token: 0x17001DC8 RID: 7624
		// (get) Token: 0x06005CEB RID: 23787 RVA: 0x002069B4 File Offset: 0x00204BB4
		// (set) Token: 0x06005CEC RID: 23788 RVA: 0x0003283F File Offset: 0x00030A3F
		public unsafe static int COLOR12
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR12, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR12, (void*)(&value));
			}
		}

		// Token: 0x17001DC9 RID: 7625
		// (get) Token: 0x06005CED RID: 23789 RVA: 0x002069D0 File Offset: 0x00204BD0
		// (set) Token: 0x06005CEE RID: 23790 RVA: 0x0003284D File Offset: 0x00030A4D
		public unsafe static int COLOR20
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR20, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR20, (void*)(&value));
			}
		}

		// Token: 0x17001DCA RID: 7626
		// (get) Token: 0x06005CEF RID: 23791 RVA: 0x002069EC File Offset: 0x00204BEC
		// (set) Token: 0x06005CF0 RID: 23792 RVA: 0x0003285B File Offset: 0x00030A5B
		public unsafe static int COLOR21
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR21, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR21, (void*)(&value));
			}
		}

		// Token: 0x17001DCB RID: 7627
		// (get) Token: 0x06005CF1 RID: 23793 RVA: 0x00206A08 File Offset: 0x00204C08
		// (set) Token: 0x06005CF2 RID: 23794 RVA: 0x00032869 File Offset: 0x00030A69
		public unsafe static int COLOR22
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR22, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR22, (void*)(&value));
			}
		}

		// Token: 0x17001DCC RID: 7628
		// (get) Token: 0x06005CF3 RID: 23795 RVA: 0x00206A24 File Offset: 0x00204C24
		// (set) Token: 0x06005CF4 RID: 23796 RVA: 0x00032877 File Offset: 0x00030A77
		public unsafe static int COLOR30
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR30, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR30, (void*)(&value));
			}
		}

		// Token: 0x17001DCD RID: 7629
		// (get) Token: 0x06005CF5 RID: 23797 RVA: 0x00206A40 File Offset: 0x00204C40
		// (set) Token: 0x06005CF6 RID: 23798 RVA: 0x00032885 File Offset: 0x00030A85
		public unsafe static int COLOR31
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR31, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR31, (void*)(&value));
			}
		}

		// Token: 0x17001DCE RID: 7630
		// (get) Token: 0x06005CF7 RID: 23799 RVA: 0x00206A5C File Offset: 0x00204C5C
		// (set) Token: 0x06005CF8 RID: 23800 RVA: 0x00032893 File Offset: 0x00030A93
		public unsafe static int COLOR32
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR32, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR32, (void*)(&value));
			}
		}

		// Token: 0x17001DCF RID: 7631
		// (get) Token: 0x06005CF9 RID: 23801 RVA: 0x00206A78 File Offset: 0x00204C78
		// (set) Token: 0x06005CFA RID: 23802 RVA: 0x000328A1 File Offset: 0x00030AA1
		public unsafe static int COLOR40
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR40, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR40, (void*)(&value));
			}
		}

		// Token: 0x17001DD0 RID: 7632
		// (get) Token: 0x06005CFB RID: 23803 RVA: 0x00206A94 File Offset: 0x00204C94
		// (set) Token: 0x06005CFC RID: 23804 RVA: 0x000328AF File Offset: 0x00030AAF
		public unsafe static int COLOR41
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR41, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR41, (void*)(&value));
			}
		}

		// Token: 0x17001DD1 RID: 7633
		// (get) Token: 0x06005CFD RID: 23805 RVA: 0x00206AB0 File Offset: 0x00204CB0
		// (set) Token: 0x06005CFE RID: 23806 RVA: 0x000328BD File Offset: 0x00030ABD
		public unsafe static int COLOR42
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR42, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR42, (void*)(&value));
			}
		}

		// Token: 0x17001DD2 RID: 7634
		// (get) Token: 0x06005CFF RID: 23807 RVA: 0x00206ACC File Offset: 0x00204CCC
		// (set) Token: 0x06005D00 RID: 23808 RVA: 0x000328CB File Offset: 0x00030ACB
		public unsafe static int COLOR50
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR50, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR50, (void*)(&value));
			}
		}

		// Token: 0x17001DD3 RID: 7635
		// (get) Token: 0x06005D01 RID: 23809 RVA: 0x00206AE8 File Offset: 0x00204CE8
		// (set) Token: 0x06005D02 RID: 23810 RVA: 0x000328D9 File Offset: 0x00030AD9
		public unsafe static int COLOR51
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR51, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR51, (void*)(&value));
			}
		}

		// Token: 0x17001DD4 RID: 7636
		// (get) Token: 0x06005D03 RID: 23811 RVA: 0x00206B04 File Offset: 0x00204D04
		// (set) Token: 0x06005D04 RID: 23812 RVA: 0x000328E7 File Offset: 0x00030AE7
		public unsafe static int COLOR52
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR52, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR52, (void*)(&value));
			}
		}

		// Token: 0x17001DD5 RID: 7637
		// (get) Token: 0x06005D05 RID: 23813 RVA: 0x00206B20 File Offset: 0x00204D20
		// (set) Token: 0x06005D06 RID: 23814 RVA: 0x000328F5 File Offset: 0x00030AF5
		public unsafe static int COLOR60
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR60, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR60, (void*)(&value));
			}
		}

		// Token: 0x17001DD6 RID: 7638
		// (get) Token: 0x06005D07 RID: 23815 RVA: 0x00206B3C File Offset: 0x00204D3C
		// (set) Token: 0x06005D08 RID: 23816 RVA: 0x00032903 File Offset: 0x00030B03
		public unsafe static int COLOR61
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR61, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR61, (void*)(&value));
			}
		}

		// Token: 0x17001DD7 RID: 7639
		// (get) Token: 0x06005D09 RID: 23817 RVA: 0x00206B58 File Offset: 0x00204D58
		// (set) Token: 0x06005D0A RID: 23818 RVA: 0x00032911 File Offset: 0x00030B11
		public unsafe static int COLOR62
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR62, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR62, (void*)(&value));
			}
		}

		// Token: 0x17001DD8 RID: 7640
		// (get) Token: 0x06005D0B RID: 23819 RVA: 0x00206B74 File Offset: 0x00204D74
		// (set) Token: 0x06005D0C RID: 23820 RVA: 0x0003291F File Offset: 0x00030B1F
		public unsafe static int COLOR70
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR70, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR70, (void*)(&value));
			}
		}

		// Token: 0x17001DD9 RID: 7641
		// (get) Token: 0x06005D0D RID: 23821 RVA: 0x00206B90 File Offset: 0x00204D90
		// (set) Token: 0x06005D0E RID: 23822 RVA: 0x0003292D File Offset: 0x00030B2D
		public unsafe static int COLOR71
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR71, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR71, (void*)(&value));
			}
		}

		// Token: 0x17001DDA RID: 7642
		// (get) Token: 0x06005D0F RID: 23823 RVA: 0x00206BAC File Offset: 0x00204DAC
		// (set) Token: 0x06005D10 RID: 23824 RVA: 0x0003293B File Offset: 0x00030B3B
		public unsafe static int COLOR72
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ColorPalette.NativeFieldInfoPtr_COLOR72, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPalette.NativeFieldInfoPtr_COLOR72, (void*)(&value));
			}
		}

		// Token: 0x17001DDB RID: 7643
		// (get) Token: 0x06005D11 RID: 23825 RVA: 0x00206BC8 File Offset: 0x00204DC8
		// (set) Token: 0x06005D12 RID: 23826 RVA: 0x00032949 File Offset: 0x00030B49
		public unsafe Color _redDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__redDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__redDark)) = value;
			}
		}

		// Token: 0x17001DDC RID: 7644
		// (get) Token: 0x06005D13 RID: 23827 RVA: 0x00206BF0 File Offset: 0x00204DF0
		// (set) Token: 0x06005D14 RID: 23828 RVA: 0x00032964 File Offset: 0x00030B64
		public unsafe Color _redLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__redLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__redLight)) = value;
			}
		}

		// Token: 0x17001DDD RID: 7645
		// (get) Token: 0x06005D15 RID: 23829 RVA: 0x00206C18 File Offset: 0x00204E18
		// (set) Token: 0x06005D16 RID: 23830 RVA: 0x0003297F File Offset: 0x00030B7F
		public unsafe Color _redSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__redSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__redSpec)) = value;
			}
		}

		// Token: 0x17001DDE RID: 7646
		// (get) Token: 0x06005D17 RID: 23831 RVA: 0x00206C40 File Offset: 0x00204E40
		// (set) Token: 0x06005D18 RID: 23832 RVA: 0x0003299A File Offset: 0x00030B9A
		public unsafe Color _greenDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__greenDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__greenDark)) = value;
			}
		}

		// Token: 0x17001DDF RID: 7647
		// (get) Token: 0x06005D19 RID: 23833 RVA: 0x00206C68 File Offset: 0x00204E68
		// (set) Token: 0x06005D1A RID: 23834 RVA: 0x000329B5 File Offset: 0x00030BB5
		public unsafe Color _greenLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__greenLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__greenLight)) = value;
			}
		}

		// Token: 0x17001DE0 RID: 7648
		// (get) Token: 0x06005D1B RID: 23835 RVA: 0x00206C90 File Offset: 0x00204E90
		// (set) Token: 0x06005D1C RID: 23836 RVA: 0x000329D0 File Offset: 0x00030BD0
		public unsafe Color _greenSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__greenSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__greenSpec)) = value;
			}
		}

		// Token: 0x17001DE1 RID: 7649
		// (get) Token: 0x06005D1D RID: 23837 RVA: 0x00206CB8 File Offset: 0x00204EB8
		// (set) Token: 0x06005D1E RID: 23838 RVA: 0x000329EB File Offset: 0x00030BEB
		public unsafe Color _blueDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blueDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blueDark)) = value;
			}
		}

		// Token: 0x17001DE2 RID: 7650
		// (get) Token: 0x06005D1F RID: 23839 RVA: 0x00206CE0 File Offset: 0x00204EE0
		// (set) Token: 0x06005D20 RID: 23840 RVA: 0x00032A06 File Offset: 0x00030C06
		public unsafe Color _blueLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blueLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blueLight)) = value;
			}
		}

		// Token: 0x17001DE3 RID: 7651
		// (get) Token: 0x06005D21 RID: 23841 RVA: 0x00206D08 File Offset: 0x00204F08
		// (set) Token: 0x06005D22 RID: 23842 RVA: 0x00032A21 File Offset: 0x00030C21
		public unsafe Color _blueSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blueSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blueSpec)) = value;
			}
		}

		// Token: 0x17001DE4 RID: 7652
		// (get) Token: 0x06005D23 RID: 23843 RVA: 0x00206D30 File Offset: 0x00204F30
		// (set) Token: 0x06005D24 RID: 23844 RVA: 0x00032A3C File Offset: 0x00030C3C
		public unsafe Color _blackDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blackDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blackDark)) = value;
			}
		}

		// Token: 0x17001DE5 RID: 7653
		// (get) Token: 0x06005D25 RID: 23845 RVA: 0x00206D58 File Offset: 0x00204F58
		// (set) Token: 0x06005D26 RID: 23846 RVA: 0x00032A57 File Offset: 0x00030C57
		public unsafe Color _blackLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blackLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blackLight)) = value;
			}
		}

		// Token: 0x17001DE6 RID: 7654
		// (get) Token: 0x06005D27 RID: 23847 RVA: 0x00206D80 File Offset: 0x00204F80
		// (set) Token: 0x06005D28 RID: 23848 RVA: 0x00032A72 File Offset: 0x00030C72
		public unsafe Color _blackSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blackSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__blackSpec)) = value;
			}
		}

		// Token: 0x17001DE7 RID: 7655
		// (get) Token: 0x06005D29 RID: 23849 RVA: 0x00206DA8 File Offset: 0x00204FA8
		// (set) Token: 0x06005D2A RID: 23850 RVA: 0x00032A8D File Offset: 0x00030C8D
		public unsafe Color _magentaDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__magentaDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__magentaDark)) = value;
			}
		}

		// Token: 0x17001DE8 RID: 7656
		// (get) Token: 0x06005D2B RID: 23851 RVA: 0x00206DD0 File Offset: 0x00204FD0
		// (set) Token: 0x06005D2C RID: 23852 RVA: 0x00032AA8 File Offset: 0x00030CA8
		public unsafe Color _magentaLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__magentaLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__magentaLight)) = value;
			}
		}

		// Token: 0x17001DE9 RID: 7657
		// (get) Token: 0x06005D2D RID: 23853 RVA: 0x00206DF8 File Offset: 0x00204FF8
		// (set) Token: 0x06005D2E RID: 23854 RVA: 0x00032AC3 File Offset: 0x00030CC3
		public unsafe Color _magentaSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__magentaSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__magentaSpec)) = value;
			}
		}

		// Token: 0x17001DEA RID: 7658
		// (get) Token: 0x06005D2F RID: 23855 RVA: 0x00206E20 File Offset: 0x00205020
		// (set) Token: 0x06005D30 RID: 23856 RVA: 0x00032ADE File Offset: 0x00030CDE
		public unsafe Color _yellowDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__yellowDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__yellowDark)) = value;
			}
		}

		// Token: 0x17001DEB RID: 7659
		// (get) Token: 0x06005D31 RID: 23857 RVA: 0x00206E48 File Offset: 0x00205048
		// (set) Token: 0x06005D32 RID: 23858 RVA: 0x00032AF9 File Offset: 0x00030CF9
		public unsafe Color _yellowLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__yellowLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__yellowLight)) = value;
			}
		}

		// Token: 0x17001DEC RID: 7660
		// (get) Token: 0x06005D33 RID: 23859 RVA: 0x00206E70 File Offset: 0x00205070
		// (set) Token: 0x06005D34 RID: 23860 RVA: 0x00032B14 File Offset: 0x00030D14
		public unsafe Color _yellowSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__yellowSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__yellowSpec)) = value;
			}
		}

		// Token: 0x17001DED RID: 7661
		// (get) Token: 0x06005D35 RID: 23861 RVA: 0x00206E98 File Offset: 0x00205098
		// (set) Token: 0x06005D36 RID: 23862 RVA: 0x00032B2F File Offset: 0x00030D2F
		public unsafe Color _cyanDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__cyanDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__cyanDark)) = value;
			}
		}

		// Token: 0x17001DEE RID: 7662
		// (get) Token: 0x06005D37 RID: 23863 RVA: 0x00206EC0 File Offset: 0x002050C0
		// (set) Token: 0x06005D38 RID: 23864 RVA: 0x00032B4A File Offset: 0x00030D4A
		public unsafe Color _cyanLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__cyanLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__cyanLight)) = value;
			}
		}

		// Token: 0x17001DEF RID: 7663
		// (get) Token: 0x06005D39 RID: 23865 RVA: 0x00206EE8 File Offset: 0x002050E8
		// (set) Token: 0x06005D3A RID: 23866 RVA: 0x00032B65 File Offset: 0x00030D65
		public unsafe Color _cyanSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__cyanSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__cyanSpec)) = value;
			}
		}

		// Token: 0x17001DF0 RID: 7664
		// (get) Token: 0x06005D3B RID: 23867 RVA: 0x00206F10 File Offset: 0x00205110
		// (set) Token: 0x06005D3C RID: 23868 RVA: 0x00032B80 File Offset: 0x00030D80
		public unsafe Color _whiteDark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__whiteDark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__whiteDark)) = value;
			}
		}

		// Token: 0x17001DF1 RID: 7665
		// (get) Token: 0x06005D3D RID: 23869 RVA: 0x00206F38 File Offset: 0x00205138
		// (set) Token: 0x06005D3E RID: 23870 RVA: 0x00032B9B File Offset: 0x00030D9B
		public unsafe Color _whiteLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__whiteLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__whiteLight)) = value;
			}
		}

		// Token: 0x17001DF2 RID: 7666
		// (get) Token: 0x06005D3F RID: 23871 RVA: 0x00206F60 File Offset: 0x00205160
		// (set) Token: 0x06005D40 RID: 23872 RVA: 0x00032BB6 File Offset: 0x00030DB6
		public unsafe Color _whiteSpec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__whiteSpec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPalette.NativeFieldInfoPtr__whiteSpec)) = value;
			}
		}

		// Token: 0x04003CD9 RID: 15577
		private static readonly IntPtr NativeFieldInfoPtr_COLOR00;

		// Token: 0x04003CDA RID: 15578
		private static readonly IntPtr NativeFieldInfoPtr_COLOR01;

		// Token: 0x04003CDB RID: 15579
		private static readonly IntPtr NativeFieldInfoPtr_COLOR02;

		// Token: 0x04003CDC RID: 15580
		private static readonly IntPtr NativeFieldInfoPtr_COLOR10;

		// Token: 0x04003CDD RID: 15581
		private static readonly IntPtr NativeFieldInfoPtr_COLOR11;

		// Token: 0x04003CDE RID: 15582
		private static readonly IntPtr NativeFieldInfoPtr_COLOR12;

		// Token: 0x04003CDF RID: 15583
		private static readonly IntPtr NativeFieldInfoPtr_COLOR20;

		// Token: 0x04003CE0 RID: 15584
		private static readonly IntPtr NativeFieldInfoPtr_COLOR21;

		// Token: 0x04003CE1 RID: 15585
		private static readonly IntPtr NativeFieldInfoPtr_COLOR22;

		// Token: 0x04003CE2 RID: 15586
		private static readonly IntPtr NativeFieldInfoPtr_COLOR30;

		// Token: 0x04003CE3 RID: 15587
		private static readonly IntPtr NativeFieldInfoPtr_COLOR31;

		// Token: 0x04003CE4 RID: 15588
		private static readonly IntPtr NativeFieldInfoPtr_COLOR32;

		// Token: 0x04003CE5 RID: 15589
		private static readonly IntPtr NativeFieldInfoPtr_COLOR40;

		// Token: 0x04003CE6 RID: 15590
		private static readonly IntPtr NativeFieldInfoPtr_COLOR41;

		// Token: 0x04003CE7 RID: 15591
		private static readonly IntPtr NativeFieldInfoPtr_COLOR42;

		// Token: 0x04003CE8 RID: 15592
		private static readonly IntPtr NativeFieldInfoPtr_COLOR50;

		// Token: 0x04003CE9 RID: 15593
		private static readonly IntPtr NativeFieldInfoPtr_COLOR51;

		// Token: 0x04003CEA RID: 15594
		private static readonly IntPtr NativeFieldInfoPtr_COLOR52;

		// Token: 0x04003CEB RID: 15595
		private static readonly IntPtr NativeFieldInfoPtr_COLOR60;

		// Token: 0x04003CEC RID: 15596
		private static readonly IntPtr NativeFieldInfoPtr_COLOR61;

		// Token: 0x04003CED RID: 15597
		private static readonly IntPtr NativeFieldInfoPtr_COLOR62;

		// Token: 0x04003CEE RID: 15598
		private static readonly IntPtr NativeFieldInfoPtr_COLOR70;

		// Token: 0x04003CEF RID: 15599
		private static readonly IntPtr NativeFieldInfoPtr_COLOR71;

		// Token: 0x04003CF0 RID: 15600
		private static readonly IntPtr NativeFieldInfoPtr_COLOR72;

		// Token: 0x04003CF1 RID: 15601
		private static readonly IntPtr NativeFieldInfoPtr__redDark;

		// Token: 0x04003CF2 RID: 15602
		private static readonly IntPtr NativeFieldInfoPtr__redLight;

		// Token: 0x04003CF3 RID: 15603
		private static readonly IntPtr NativeFieldInfoPtr__redSpec;

		// Token: 0x04003CF4 RID: 15604
		private static readonly IntPtr NativeFieldInfoPtr__greenDark;

		// Token: 0x04003CF5 RID: 15605
		private static readonly IntPtr NativeFieldInfoPtr__greenLight;

		// Token: 0x04003CF6 RID: 15606
		private static readonly IntPtr NativeFieldInfoPtr__greenSpec;

		// Token: 0x04003CF7 RID: 15607
		private static readonly IntPtr NativeFieldInfoPtr__blueDark;

		// Token: 0x04003CF8 RID: 15608
		private static readonly IntPtr NativeFieldInfoPtr__blueLight;

		// Token: 0x04003CF9 RID: 15609
		private static readonly IntPtr NativeFieldInfoPtr__blueSpec;

		// Token: 0x04003CFA RID: 15610
		private static readonly IntPtr NativeFieldInfoPtr__blackDark;

		// Token: 0x04003CFB RID: 15611
		private static readonly IntPtr NativeFieldInfoPtr__blackLight;

		// Token: 0x04003CFC RID: 15612
		private static readonly IntPtr NativeFieldInfoPtr__blackSpec;

		// Token: 0x04003CFD RID: 15613
		private static readonly IntPtr NativeFieldInfoPtr__magentaDark;

		// Token: 0x04003CFE RID: 15614
		private static readonly IntPtr NativeFieldInfoPtr__magentaLight;

		// Token: 0x04003CFF RID: 15615
		private static readonly IntPtr NativeFieldInfoPtr__magentaSpec;

		// Token: 0x04003D00 RID: 15616
		private static readonly IntPtr NativeFieldInfoPtr__yellowDark;

		// Token: 0x04003D01 RID: 15617
		private static readonly IntPtr NativeFieldInfoPtr__yellowLight;

		// Token: 0x04003D02 RID: 15618
		private static readonly IntPtr NativeFieldInfoPtr__yellowSpec;

		// Token: 0x04003D03 RID: 15619
		private static readonly IntPtr NativeFieldInfoPtr__cyanDark;

		// Token: 0x04003D04 RID: 15620
		private static readonly IntPtr NativeFieldInfoPtr__cyanLight;

		// Token: 0x04003D05 RID: 15621
		private static readonly IntPtr NativeFieldInfoPtr__cyanSpec;

		// Token: 0x04003D06 RID: 15622
		private static readonly IntPtr NativeFieldInfoPtr__whiteDark;

		// Token: 0x04003D07 RID: 15623
		private static readonly IntPtr NativeFieldInfoPtr__whiteLight;

		// Token: 0x04003D08 RID: 15624
		private static readonly IntPtr NativeFieldInfoPtr__whiteSpec;

		// Token: 0x04003D09 RID: 15625
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_Material_0;

		// Token: 0x04003D0A RID: 15626
		private static readonly IntPtr NativeMethodInfoPtr_SetColors_Public_Void_Renderer_0;

		// Token: 0x04003D0B RID: 15627
		private static readonly IntPtr NativeMethodInfoPtr_MakeTestPalette_Public_Static_ColorPalette_String_0;

		// Token: 0x04003D0C RID: 15628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
