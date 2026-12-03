using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A47 RID: 2631
	public class ColorPaletteApplicator : Il2CppSystem.Object
	{
		// Token: 0x0600D646 RID: 54854 RVA: 0x00392D3C File Offset: 0x00390F3C
		// Note: this type is marked as 'beforefieldinit'.
		static ColorPaletteApplicator()
		{
			Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "ColorPaletteApplicator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr);
			ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_RENDERERS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, "TEMP_RENDERERS");
			ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_CUR_MATERIALS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, "TEMP_CUR_MATERIALS");
			ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_NEW_MATERIALS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, "TEMP_NEW_MATERIALS");
			ColorPaletteApplicator.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, "_instance");
			ColorPaletteApplicator.NativeFieldInfoPtr__targets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, "_targets");
			ColorPaletteApplicator.NativeFieldInfoPtr__materialMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, "_materialMap");
			ColorPaletteApplicator.NativeMethodInfoPtr_get_Instance_Public_Static_get_ColorPaletteApplicator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689105);
			ColorPaletteApplicator.NativeMethodInfoPtr_RegisterColorTarget_Private_Void_PaletteTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689106);
			ColorPaletteApplicator.NativeMethodInfoPtr_SetupForTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689107);
			ColorPaletteApplicator.NativeMethodInfoPtr_RemoveFromTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689108);
			ColorPaletteApplicator.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Void_PaletteTarget_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689109);
			ColorPaletteApplicator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689110);
			ColorPaletteApplicator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr, 100689111);
		}

		// Token: 0x170043E4 RID: 17380
		// (get) Token: 0x0600D647 RID: 54855 RVA: 0x00392E70 File Offset: 0x00391070
		public unsafe static ColorPaletteApplicator Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258273, XrefRangeEnd = 258284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr_get_Instance_Public_Static_get_ColorPaletteApplicator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorPaletteApplicator>(intPtr3) : null;
			}
		}

		// Token: 0x0600D648 RID: 54856 RVA: 0x00392EA4 File Offset: 0x003910A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258311, RefRangeEnd = 258312, XrefRangeStart = 258284, XrefRangeEnd = 258311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterColorTarget(PaletteTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr_RegisterColorTarget_Private_Void_PaletteTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D649 RID: 54857 RVA: 0x00392EE8 File Offset: 0x003910E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258312, XrefRangeEnd = 258392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetupForTarget(PaletteTarget target, ApplyPalette applyTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(applyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr_SetupForTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D64A RID: 54858 RVA: 0x00392F3C File Offset: 0x0039113C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveFromTarget(PaletteTarget target, ApplyPalette applyTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(applyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr_RemoveFromTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D64B RID: 54859 RVA: 0x00392F90 File Offset: 0x00391190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258392, XrefRangeEnd = 258441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Apply(PaletteTarget target, Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Void_PaletteTarget_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D64C RID: 54860 RVA: 0x00392FE4 File Offset: 0x003911E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258441, XrefRangeEnd = 258447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D64D RID: 54861 RVA: 0x00393018 File Offset: 0x00391218
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 258467, RefRangeEnd = 258469, XrefRangeStart = 258447, XrefRangeEnd = 258467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorPaletteApplicator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorPaletteApplicator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorPaletteApplicator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D64E RID: 54862 RVA: 0x0007275E File Offset: 0x0007095E
		public ColorPaletteApplicator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170043DE RID: 17374
		// (get) Token: 0x0600D64F RID: 54863 RVA: 0x00393054 File Offset: 0x00391254
		// (set) Token: 0x0600D650 RID: 54864 RVA: 0x00072767 File Offset: 0x00070967
		public unsafe static List<Renderer> TEMP_RENDERERS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_RENDERERS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Renderer>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_RENDERERS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043DF RID: 17375
		// (get) Token: 0x0600D651 RID: 54865 RVA: 0x0039307C File Offset: 0x0039127C
		// (set) Token: 0x0600D652 RID: 54866 RVA: 0x00072779 File Offset: 0x00070979
		public unsafe static List<Material> TEMP_CUR_MATERIALS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_CUR_MATERIALS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Material>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_CUR_MATERIALS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043E0 RID: 17376
		// (get) Token: 0x0600D653 RID: 54867 RVA: 0x003930A4 File Offset: 0x003912A4
		// (set) Token: 0x0600D654 RID: 54868 RVA: 0x0007278B File Offset: 0x0007098B
		public unsafe static List<Material> TEMP_NEW_MATERIALS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_NEW_MATERIALS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Material>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPaletteApplicator.NativeFieldInfoPtr_TEMP_NEW_MATERIALS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043E1 RID: 17377
		// (get) Token: 0x0600D655 RID: 54869 RVA: 0x003930CC File Offset: 0x003912CC
		// (set) Token: 0x0600D656 RID: 54870 RVA: 0x0007279D File Offset: 0x0007099D
		public unsafe static ColorPaletteApplicator _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ColorPaletteApplicator.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPaletteApplicator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorPaletteApplicator.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043E2 RID: 17378
		// (get) Token: 0x0600D657 RID: 54871 RVA: 0x003930F4 File Offset: 0x003912F4
		// (set) Token: 0x0600D658 RID: 54872 RVA: 0x000727AF File Offset: 0x000709AF
		public unsafe HashSet<PaletteTarget> _targets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteApplicator.NativeFieldInfoPtr__targets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<PaletteTarget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteApplicator.NativeFieldInfoPtr__targets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170043E3 RID: 17379
		// (get) Token: 0x0600D659 RID: 54873 RVA: 0x00393124 File Offset: 0x00391324
		// (set) Token: 0x0600D65A RID: 54874 RVA: 0x000727CE File Offset: 0x000709CE
		public unsafe PaletteMaterialMap _materialMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteApplicator.NativeFieldInfoPtr__materialMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteMaterialMap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorPaletteApplicator.NativeFieldInfoPtr__materialMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008BBA RID: 35770
		private static readonly IntPtr NativeFieldInfoPtr_TEMP_RENDERERS;

		// Token: 0x04008BBB RID: 35771
		private static readonly IntPtr NativeFieldInfoPtr_TEMP_CUR_MATERIALS;

		// Token: 0x04008BBC RID: 35772
		private static readonly IntPtr NativeFieldInfoPtr_TEMP_NEW_MATERIALS;

		// Token: 0x04008BBD RID: 35773
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04008BBE RID: 35774
		private static readonly IntPtr NativeFieldInfoPtr__targets;

		// Token: 0x04008BBF RID: 35775
		private static readonly IntPtr NativeFieldInfoPtr__materialMap;

		// Token: 0x04008BC0 RID: 35776
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ColorPaletteApplicator_0;

		// Token: 0x04008BC1 RID: 35777
		private static readonly IntPtr NativeMethodInfoPtr_RegisterColorTarget_Private_Void_PaletteTarget_0;

		// Token: 0x04008BC2 RID: 35778
		private static readonly IntPtr NativeMethodInfoPtr_SetupForTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0;

		// Token: 0x04008BC3 RID: 35779
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0;

		// Token: 0x04008BC4 RID: 35780
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Void_PaletteTarget_Palette_0;

		// Token: 0x04008BC5 RID: 35781
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04008BC6 RID: 35782
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
