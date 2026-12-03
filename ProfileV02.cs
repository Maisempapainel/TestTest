using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ACA RID: 2762
	public class ProfileV02 : VersionedPersistedDataSet<ProfileV01>
	{
		// Token: 0x0600E3F0 RID: 58352 RVA: 0x003BD48C File Offset: 0x003BB68C
		// Note: this type is marked as 'beforefieldinit'.
		static ProfileV02()
		{
			Il2CppClassPointerStore<ProfileV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ProfileV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr);
			ProfileV02.NativeFieldInfoPtr_ContinueGameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, "ContinueGameName");
			ProfileV02.NativeFieldInfoPtr_Sr2AnalyticsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, "Sr2AnalyticsId");
			ProfileV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, 100690575);
			ProfileV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, 100690576);
			ProfileV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, 100690577);
			ProfileV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ProfileV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, 100690578);
			ProfileV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr, 100690579);
		}

		// Token: 0x170048EF RID: 18671
		// (get) Token: 0x0600E3F1 RID: 58353 RVA: 0x003BD548 File Offset: 0x003BB748
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3F2 RID: 58354 RVA: 0x003BD590 File Offset: 0x003BB790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3F3 RID: 58355 RVA: 0x003BD5E0 File Offset: 0x003BB7E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3F4 RID: 58356 RVA: 0x003BD630 File Offset: 0x003BB830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284652, XrefRangeEnd = 284656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ProfileV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ProfileV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3F5 RID: 58357 RVA: 0x003BD680 File Offset: 0x003BB880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284656, XrefRangeEnd = 284664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfileV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfileV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfileV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3F6 RID: 58358 RVA: 0x0007AB67 File Offset: 0x00078D67
		public ProfileV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048ED RID: 18669
		// (get) Token: 0x0600E3F7 RID: 58359 RVA: 0x003BD6BC File Offset: 0x003BB8BC
		// (set) Token: 0x0600E3F8 RID: 58360 RVA: 0x0007AB70 File Offset: 0x00078D70
		public unsafe string ContinueGameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV02.NativeFieldInfoPtr_ContinueGameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV02.NativeFieldInfoPtr_ContinueGameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048EE RID: 18670
		// (get) Token: 0x0600E3F9 RID: 58361 RVA: 0x003BD6E4 File Offset: 0x003BB8E4
		// (set) Token: 0x0600E3FA RID: 58362 RVA: 0x0007AB8F File Offset: 0x00078D8F
		public unsafe string Sr2AnalyticsId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV02.NativeFieldInfoPtr_Sr2AnalyticsId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV02.NativeFieldInfoPtr_Sr2AnalyticsId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009417 RID: 37911
		private static readonly IntPtr NativeFieldInfoPtr_ContinueGameName;

		// Token: 0x04009418 RID: 37912
		private static readonly IntPtr NativeFieldInfoPtr_Sr2AnalyticsId;

		// Token: 0x04009419 RID: 37913
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400941A RID: 37914
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400941B RID: 37915
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400941C RID: 37916
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ProfileV01_0;

		// Token: 0x0400941D RID: 37917
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
