using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Util;
using Il2CppMonomiPark.SlimeRancher.Validation;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A51 RID: 2641
	public class PaletteTarget : ScriptableObjectWithGuid
	{
		// Token: 0x0600D6CE RID: 54990 RVA: 0x00394B5C File Offset: 0x00392D5C
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteTarget()
		{
			Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteTarget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr);
			PaletteTarget.NativeMethodInfoPtr_get_DefaultPalette_Public_Abstract_Virtual_New_get_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr, 100689170);
			PaletteTarget.NativeMethodInfoPtr_CreateApplicator_Public_Abstract_Virtual_New_IPaletteApplicator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr, 100689171);
			PaletteTarget.NativeMethodInfoPtr_ResetDefault_Public_Void_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr, 100689172);
			PaletteTarget.NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr, 100689173);
			PaletteTarget.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr, 100689174);
		}

		// Token: 0x17004402 RID: 17410
		// (get) Token: 0x0600D6CF RID: 54991 RVA: 0x00394BF0 File Offset: 0x00392DF0
		public unsafe virtual Palette DefaultPalette
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteTarget.NativeMethodInfoPtr_get_DefaultPalette_Public_Abstract_Virtual_New_get_Palette_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr3) : null;
			}
		}

		// Token: 0x0600D6D0 RID: 54992 RVA: 0x00394C3C File Offset: 0x00392E3C
		[CallerCount(0)]
		public unsafe virtual IPaletteApplicator CreateApplicator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteTarget.NativeMethodInfoPtr_CreateApplicator_Public_Abstract_Virtual_New_IPaletteApplicator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPaletteApplicator>(intPtr3) : null;
		}

		// Token: 0x0600D6D1 RID: 54993 RVA: 0x00394C88 File Offset: 0x00392E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258898, XrefRangeEnd = 258900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetDefault(RanchModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteTarget.NativeMethodInfoPtr_ResetDefault_Public_Void_RanchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6D2 RID: 54994 RVA: 0x00394CCC File Offset: 0x00392ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258900, XrefRangeEnd = 258908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteTarget.NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6D3 RID: 54995 RVA: 0x00394D1C File Offset: 0x00392F1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteTarget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteTarget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteTarget.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6D4 RID: 54996 RVA: 0x00072ADC File Offset: 0x00070CDC
		public PaletteTarget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008C13 RID: 35859
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultPalette_Public_Abstract_Virtual_New_get_Palette_0;

		// Token: 0x04008C14 RID: 35860
		private static readonly IntPtr NativeMethodInfoPtr_CreateApplicator_Public_Abstract_Virtual_New_IPaletteApplicator_0;

		// Token: 0x04008C15 RID: 35861
		private static readonly IntPtr NativeMethodInfoPtr_ResetDefault_Public_Void_RanchModel_0;

		// Token: 0x04008C16 RID: 35862
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0;

		// Token: 0x04008C17 RID: 35863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
