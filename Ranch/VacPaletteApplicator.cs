using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A56 RID: 2646
	public class VacPaletteApplicator : Object
	{
		// Token: 0x0600D6E9 RID: 55017 RVA: 0x00395128 File Offset: 0x00393328
		// Note: this type is marked as 'beforefieldinit'.
		static VacPaletteApplicator()
		{
			Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "VacPaletteApplicator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr);
			VacPaletteApplicator.NativeFieldInfoPtr__applyPalettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, "_applyPalettes");
			VacPaletteApplicator.NativeFieldInfoPtr__vacPalette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, "_vacPalette");
			VacPaletteApplicator.NativeMethodInfoPtr_SetupForTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, 100689183);
			VacPaletteApplicator.NativeMethodInfoPtr_RemoveFromTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, 100689184);
			VacPaletteApplicator.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Void_PaletteTarget_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, 100689185);
			VacPaletteApplicator.NativeMethodInfoPtr_Apply_Private_Void_ApplyPalette_VacPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, 100689186);
			VacPaletteApplicator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, 100689187);
			VacPaletteApplicator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr, 100689188);
		}

		// Token: 0x0600D6EA RID: 55018 RVA: 0x003951F8 File Offset: 0x003933F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259034, XrefRangeEnd = 259042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetupForTarget(PaletteTarget target, ApplyPalette applyTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(applyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteApplicator.NativeMethodInfoPtr_SetupForTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6EB RID: 55019 RVA: 0x0039524C File Offset: 0x0039344C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259042, XrefRangeEnd = 259046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveFromTarget(PaletteTarget target, ApplyPalette applyTo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(applyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteApplicator.NativeMethodInfoPtr_RemoveFromTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6EC RID: 55020 RVA: 0x003952A0 File Offset: 0x003934A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259046, XrefRangeEnd = 259069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Apply(PaletteTarget target, Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteApplicator.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Void_PaletteTarget_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6ED RID: 55021 RVA: 0x003952F4 File Offset: 0x003934F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 259095, RefRangeEnd = 259097, XrefRangeStart = 259069, XrefRangeEnd = 259095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply(ApplyPalette applyPalette, VacPalette vacPalette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(applyPalette);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vacPalette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteApplicator.NativeMethodInfoPtr_Apply_Private_Void_ApplyPalette_VacPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6EE RID: 55022 RVA: 0x00395348 File Offset: 0x00393548
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteApplicator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6EF RID: 55023 RVA: 0x0039537C File Offset: 0x0039357C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259097, XrefRangeEnd = 259105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VacPaletteApplicator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacPaletteApplicator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteApplicator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6F0 RID: 55024 RVA: 0x00072B7C File Offset: 0x00070D7C
		public VacPaletteApplicator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004406 RID: 17414
		// (get) Token: 0x0600D6F1 RID: 55025 RVA: 0x003953B8 File Offset: 0x003935B8
		// (set) Token: 0x0600D6F2 RID: 55026 RVA: 0x00072B85 File Offset: 0x00070D85
		public unsafe HashSet<ApplyPalette> _applyPalettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteApplicator.NativeFieldInfoPtr__applyPalettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ApplyPalette>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteApplicator.NativeFieldInfoPtr__applyPalettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004407 RID: 17415
		// (get) Token: 0x0600D6F3 RID: 55027 RVA: 0x003953E8 File Offset: 0x003935E8
		// (set) Token: 0x0600D6F4 RID: 55028 RVA: 0x00072BA4 File Offset: 0x00070DA4
		public unsafe VacPalette _vacPalette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteApplicator.NativeFieldInfoPtr__vacPalette);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacPalette>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteApplicator.NativeFieldInfoPtr__vacPalette), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008C22 RID: 35874
		private static readonly IntPtr NativeFieldInfoPtr__applyPalettes;

		// Token: 0x04008C23 RID: 35875
		private static readonly IntPtr NativeFieldInfoPtr__vacPalette;

		// Token: 0x04008C24 RID: 35876
		private static readonly IntPtr NativeMethodInfoPtr_SetupForTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0;

		// Token: 0x04008C25 RID: 35877
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromTarget_Public_Virtual_Final_New_Void_PaletteTarget_ApplyPalette_0;

		// Token: 0x04008C26 RID: 35878
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Void_PaletteTarget_Palette_0;

		// Token: 0x04008C27 RID: 35879
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Private_Void_ApplyPalette_VacPalette_0;

		// Token: 0x04008C28 RID: 35880
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04008C29 RID: 35881
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
