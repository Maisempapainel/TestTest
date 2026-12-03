using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A58 RID: 2648
	public class VacPaletteTarget : PaletteTarget
	{
		// Token: 0x0600D6FF RID: 55039 RVA: 0x003955B8 File Offset: 0x003937B8
		// Note: this type is marked as 'beforefieldinit'.
		static VacPaletteTarget()
		{
			Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "VacPaletteTarget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr);
			VacPaletteTarget.NativeFieldInfoPtr__defaultPalette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr, "_defaultPalette");
			VacPaletteTarget.NativeMethodInfoPtr_get_DefaultPalette_Public_Virtual_get_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr, 100689191);
			VacPaletteTarget.NativeMethodInfoPtr_get_DefaultVacPalette_Public_get_VacPalette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr, 100689192);
			VacPaletteTarget.NativeMethodInfoPtr_CreateApplicator_Public_Virtual_IPaletteApplicator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr, 100689193);
			VacPaletteTarget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr, 100689194);
		}

		// Token: 0x1700440C RID: 17420
		// (get) Token: 0x0600D700 RID: 55040 RVA: 0x0039564C File Offset: 0x0039384C
		public unsafe override Palette DefaultPalette
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VacPaletteTarget.NativeMethodInfoPtr_get_DefaultPalette_Public_Virtual_get_Palette_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr3) : null;
			}
		}

		// Token: 0x1700440D RID: 17421
		// (get) Token: 0x0600D701 RID: 55041 RVA: 0x00395698 File Offset: 0x00393898
		public unsafe VacPalette DefaultVacPalette
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteTarget.NativeMethodInfoPtr_get_DefaultVacPalette_Public_get_VacPalette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VacPalette>(intPtr3) : null;
			}
		}

		// Token: 0x0600D702 RID: 55042 RVA: 0x003956D8 File Offset: 0x003938D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259111, XrefRangeEnd = 259122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IPaletteApplicator CreateApplicator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VacPaletteTarget.NativeMethodInfoPtr_CreateApplicator_Public_Virtual_IPaletteApplicator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPaletteApplicator>(intPtr3) : null;
		}

		// Token: 0x0600D703 RID: 55043 RVA: 0x00395724 File Offset: 0x00393924
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VacPaletteTarget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VacPaletteTarget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VacPaletteTarget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D704 RID: 55044 RVA: 0x00072C29 File Offset: 0x00070E29
		public VacPaletteTarget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700440B RID: 17419
		// (get) Token: 0x0600D705 RID: 55045 RVA: 0x00395760 File Offset: 0x00393960
		// (set) Token: 0x0600D706 RID: 55046 RVA: 0x00072C32 File Offset: 0x00070E32
		public unsafe VacPalette _defaultPalette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteTarget.NativeFieldInfoPtr__defaultPalette);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacPalette>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VacPaletteTarget.NativeFieldInfoPtr__defaultPalette), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008C2F RID: 35887
		private static readonly IntPtr NativeFieldInfoPtr__defaultPalette;

		// Token: 0x04008C30 RID: 35888
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultPalette_Public_Virtual_get_Palette_0;

		// Token: 0x04008C31 RID: 35889
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultVacPalette_Public_get_VacPalette_0;

		// Token: 0x04008C32 RID: 35890
		private static readonly IntPtr NativeMethodInfoPtr_CreateApplicator_Public_Virtual_IPaletteApplicator_0;

		// Token: 0x04008C33 RID: 35891
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
