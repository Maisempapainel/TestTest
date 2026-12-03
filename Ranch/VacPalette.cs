using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A55 RID: 2645
	public class VacPalette : Palette
	{
		// Token: 0x0600D6E3 RID: 55011 RVA: 0x00395010 File Offset: 0x00393210
		// Note: this type is marked as 'beforefieldinit'.
		static VacPalette()
		{
			Il2CppClassPointerStore<VacPalette>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "VacPalette");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VacPalette>.NativeClassPtr);
			VacPalette.NativeFieldInfoPtr__materialSlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPalette>.NativeClassPtr, "_materialSlots");
			VacPalette.NativeMethodInfoPtr_get_MaterialSlots_Public_get_IReadOnlyList_1_VacPaletteSlotMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPalette>.NativeClassPtr, 100689181);
			VacPalette.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPalette>.NativeClassPtr, 100689182);
		}

		// Token: 0x17004405 RID: 17413
		// (get) Token: 0x0600D6E4 RID: 55012 RVA: 0x0039507C File Offset: 0x0039327C
		public unsafe IReadOnlyList<VacPaletteSlotMaterial> MaterialSlots
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPalette.NativeMethodInfoPtr_get_MaterialSlots_Public_get_IReadOnlyList_1_VacPaletteSlotMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<VacPaletteSlotMaterial>>(intPtr3) : null;
			}
		}

		// Token: 0x0600D6E5 RID: 55013 RVA: 0x003950BC File Offset: 0x003932BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259029, XrefRangeEnd = 259034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VacPalette() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacPalette>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPalette.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6E6 RID: 55014 RVA: 0x00072B54 File Offset: 0x00070D54
		public VacPalette(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004404 RID: 17412
		// (get) Token: 0x0600D6E7 RID: 55015 RVA: 0x003950F8 File Offset: 0x003932F8
		// (set) Token: 0x0600D6E8 RID: 55016 RVA: 0x00072B5D File Offset: 0x00070D5D
		public unsafe Il2CppReferenceArray<VacPaletteSlotMaterial> _materialSlots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPalette.NativeFieldInfoPtr__materialSlots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VacPaletteSlotMaterial>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPalette.NativeFieldInfoPtr__materialSlots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008C1F RID: 35871
		private static readonly IntPtr NativeFieldInfoPtr__materialSlots;

		// Token: 0x04008C20 RID: 35872
		private static readonly IntPtr NativeMethodInfoPtr_get_MaterialSlots_Public_get_IReadOnlyList_1_VacPaletteSlotMaterial_0;

		// Token: 0x04008C21 RID: 35873
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
