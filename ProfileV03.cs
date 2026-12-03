using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ACC RID: 2764
	public class ProfileV03 : VersionedPersistedDataSet<ProfileV02>
	{
		// Token: 0x0600E3FB RID: 58363 RVA: 0x003BD70C File Offset: 0x003BB90C
		// Note: this type is marked as 'beforefieldinit'.
		static ProfileV03()
		{
			Il2CppClassPointerStore<ProfileV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ProfileV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr);
			ProfileV03.NativeFieldInfoPtr_ContinueGameName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, "ContinueGameName");
			ProfileV03.NativeFieldInfoPtr_Sr2AnalyticsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, "Sr2AnalyticsId");
			ProfileV03.NativeFieldInfoPtr_ProfileFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, "ProfileFlags");
			ProfileV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, 100690580);
			ProfileV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, 100690581);
			ProfileV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, 100690582);
			ProfileV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ProfileV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, 100690583);
			ProfileV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr, 100690584);
		}

		// Token: 0x170048F3 RID: 18675
		// (get) Token: 0x0600E3FC RID: 58364 RVA: 0x003BD7DC File Offset: 0x003BB9DC
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3FD RID: 58365 RVA: 0x003BD824 File Offset: 0x003BBA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284664, XrefRangeEnd = 284666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3FE RID: 58366 RVA: 0x003BD874 File Offset: 0x003BBA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284666, XrefRangeEnd = 284667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3FF RID: 58367 RVA: 0x003BD8C4 File Offset: 0x003BBAC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284667, XrefRangeEnd = 284671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ProfileV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ProfileV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ProfileV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E400 RID: 58368 RVA: 0x003BD914 File Offset: 0x003BBB14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 284679, RefRangeEnd = 284682, XrefRangeStart = 284671, XrefRangeEnd = 284679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfileV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProfileV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfileV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E401 RID: 58369 RVA: 0x0007ABAE File Offset: 0x00078DAE
		public ProfileV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048F0 RID: 18672
		// (get) Token: 0x0600E402 RID: 58370 RVA: 0x003BD950 File Offset: 0x003BBB50
		// (set) Token: 0x0600E403 RID: 58371 RVA: 0x0007ABB7 File Offset: 0x00078DB7
		public unsafe string ContinueGameName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV03.NativeFieldInfoPtr_ContinueGameName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV03.NativeFieldInfoPtr_ContinueGameName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048F1 RID: 18673
		// (get) Token: 0x0600E404 RID: 58372 RVA: 0x003BD978 File Offset: 0x003BBB78
		// (set) Token: 0x0600E405 RID: 58373 RVA: 0x0007ABD6 File Offset: 0x00078DD6
		public unsafe string Sr2AnalyticsId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV03.NativeFieldInfoPtr_Sr2AnalyticsId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV03.NativeFieldInfoPtr_Sr2AnalyticsId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048F2 RID: 18674
		// (get) Token: 0x0600E406 RID: 58374 RVA: 0x003BD9A0 File Offset: 0x003BBBA0
		// (set) Token: 0x0600E407 RID: 58375 RVA: 0x0007ABF5 File Offset: 0x00078DF5
		public unsafe ProfileFlags ProfileFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV03.NativeFieldInfoPtr_ProfileFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProfileV03.NativeFieldInfoPtr_ProfileFlags)) = value;
			}
		}

		// Token: 0x04009421 RID: 37921
		private static readonly IntPtr NativeFieldInfoPtr_ContinueGameName;

		// Token: 0x04009422 RID: 37922
		private static readonly IntPtr NativeFieldInfoPtr_Sr2AnalyticsId;

		// Token: 0x04009423 RID: 37923
		private static readonly IntPtr NativeFieldInfoPtr_ProfileFlags;

		// Token: 0x04009424 RID: 37924
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009425 RID: 37925
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009426 RID: 37926
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009427 RID: 37927
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ProfileV02_0;

		// Token: 0x04009428 RID: 37928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
