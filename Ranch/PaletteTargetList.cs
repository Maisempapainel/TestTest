using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Validation;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A52 RID: 2642
	public class PaletteTargetList : ListAsset<PaletteTarget>
	{
		// Token: 0x0600D6D5 RID: 54997 RVA: 0x00394D58 File Offset: 0x00392F58
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteTargetList()
		{
			Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteTargetList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr);
			PaletteTargetList.NativeMethodInfoPtr_ResetDefaults_Public_Void_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr, 100689175);
			PaletteTargetList.NativeMethodInfoPtr_TryGetWithKey_Public_Boolean_String_byref_PaletteTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr, 100689176);
			PaletteTargetList.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr, 100689177);
			PaletteTargetList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr, 100689178);
		}

		// Token: 0x0600D6D6 RID: 54998 RVA: 0x00394DD8 File Offset: 0x00392FD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258926, RefRangeEnd = 258927, XrefRangeStart = 258908, XrefRangeEnd = 258926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetDefaults(RanchModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteTargetList.NativeMethodInfoPtr_ResetDefaults_Public_Void_RanchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6D7 RID: 54999 RVA: 0x00394E1C File Offset: 0x0039301C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 258948, RefRangeEnd = 258949, XrefRangeStart = 258927, XrefRangeEnd = 258948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetWithKey(string targetKey, out PaletteTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(targetKey);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PaletteTargetList.NativeMethodInfoPtr_TryGetWithKey_Public_Boolean_String_byref_PaletteTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			target = ((intPtr4 == 0) ? null : new PaletteTarget(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600D6D8 RID: 55000 RVA: 0x00394E8C File Offset: 0x0039308C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258949, XrefRangeEnd = 259026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteTargetList.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6D9 RID: 55001 RVA: 0x00394EDC File Offset: 0x003930DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259026, XrefRangeEnd = 259029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteTargetList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteTargetList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteTargetList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6DA RID: 55002 RVA: 0x00072AE5 File Offset: 0x00070CE5
		public PaletteTargetList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008C18 RID: 35864
		private static readonly IntPtr NativeMethodInfoPtr_ResetDefaults_Public_Void_RanchModel_0;

		// Token: 0x04008C19 RID: 35865
		private static readonly IntPtr NativeMethodInfoPtr_TryGetWithKey_Public_Boolean_String_byref_PaletteTarget_0;

		// Token: 0x04008C1A RID: 35866
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0;

		// Token: 0x04008C1B RID: 35867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
