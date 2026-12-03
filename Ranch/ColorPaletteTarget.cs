using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Validation;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A48 RID: 2632
	public class ColorPaletteTarget : PaletteTarget
	{
		// Token: 0x0600D65B RID: 54875 RVA: 0x00393154 File Offset: 0x00391354
		// Note: this type is marked as 'beforefieldinit'.
		static ColorPaletteTarget()
		{
			Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "ColorPaletteTarget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr);
			ColorPaletteTarget.NativeFieldInfoPtr__defaultPalette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, "_defaultPalette");
			ColorPaletteTarget.NativeFieldInfoPtr__materials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, "_materials");
			ColorPaletteTarget.NativeMethodInfoPtr_get_DefaultPalette_Public_Virtual_get_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, 100689113);
			ColorPaletteTarget.NativeMethodInfoPtr_CreateApplicator_Public_Virtual_IPaletteApplicator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, 100689114);
			ColorPaletteTarget.NativeMethodInfoPtr_CreateRecoloredMaterials_Public_Void_PaletteMaterialMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, 100689115);
			ColorPaletteTarget.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, 100689116);
			ColorPaletteTarget.NativeMethodInfoPtr_GetMaterials_Public_IReadOnlyList_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, 100689117);
			ColorPaletteTarget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr, 100689118);
		}

		// Token: 0x170043E7 RID: 17383
		// (get) Token: 0x0600D65C RID: 54876 RVA: 0x00393224 File Offset: 0x00391424
		public unsafe override Palette DefaultPalette
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorPaletteTarget.NativeMethodInfoPtr_get_DefaultPalette_Public_Virtual_get_Palette_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr3) : null;
			}
		}

		// Token: 0x0600D65D RID: 54877 RVA: 0x00393270 File Offset: 0x00391470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258469, XrefRangeEnd = 258473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IPaletteApplicator CreateApplicator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorPaletteTarget.NativeMethodInfoPtr_CreateApplicator_Public_Virtual_IPaletteApplicator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPaletteApplicator>(intPtr3) : null;
		}

		// Token: 0x0600D65E RID: 54878 RVA: 0x003932BC File Offset: 0x003914BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258473, XrefRangeEnd = 258489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRecoloredMaterials(PaletteMaterialMap materialMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(materialMap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteTarget.NativeMethodInfoPtr_CreateRecoloredMaterials_Public_Void_PaletteMaterialMap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D65F RID: 54879 RVA: 0x00393300 File Offset: 0x00391500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258489, XrefRangeEnd = 258504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorPaletteTarget.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D660 RID: 54880 RVA: 0x00393350 File Offset: 0x00391550
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<Material> GetMaterials()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteTarget.NativeMethodInfoPtr_GetMaterials_Public_IReadOnlyList_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<Material>>(intPtr3) : null;
		}

		// Token: 0x0600D661 RID: 54881 RVA: 0x00393390 File Offset: 0x00391590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258504, XrefRangeEnd = 258509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorPaletteTarget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorPaletteTarget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteTarget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D662 RID: 54882 RVA: 0x000727ED File Offset: 0x000709ED
		public ColorPaletteTarget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170043E5 RID: 17381
		// (get) Token: 0x0600D663 RID: 54883 RVA: 0x003933CC File Offset: 0x003915CC
		// (set) Token: 0x0600D664 RID: 54884 RVA: 0x000727F6 File Offset: 0x000709F6
		public unsafe ColorPalette _defaultPalette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteTarget.NativeFieldInfoPtr__defaultPalette);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPalette>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteTarget.NativeFieldInfoPtr__defaultPalette), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043E6 RID: 17382
		// (get) Token: 0x0600D665 RID: 54885 RVA: 0x003933FC File Offset: 0x003915FC
		// (set) Token: 0x0600D666 RID: 54886 RVA: 0x00072815 File Offset: 0x00070A15
		public unsafe Il2CppReferenceArray<Material> _materials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteTarget.NativeFieldInfoPtr__materials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteTarget.NativeFieldInfoPtr__materials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008BC7 RID: 35783
		private static readonly IntPtr NativeFieldInfoPtr__defaultPalette;

		// Token: 0x04008BC8 RID: 35784
		private static readonly IntPtr NativeFieldInfoPtr__materials;

		// Token: 0x04008BC9 RID: 35785
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultPalette_Public_Virtual_get_Palette_0;

		// Token: 0x04008BCA RID: 35786
		private static readonly IntPtr NativeMethodInfoPtr_CreateApplicator_Public_Virtual_IPaletteApplicator_0;

		// Token: 0x04008BCB RID: 35787
		private static readonly IntPtr NativeMethodInfoPtr_CreateRecoloredMaterials_Public_Void_PaletteMaterialMap_0;

		// Token: 0x04008BCC RID: 35788
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0;

		// Token: 0x04008BCD RID: 35789
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterials_Public_IReadOnlyList_1_Material_0;

		// Token: 0x04008BCE RID: 35790
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
