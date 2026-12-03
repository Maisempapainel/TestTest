using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A81 RID: 2689
	public class DroneV02 : VersionedPersistedDataSet<DroneV01>
	{
		// Token: 0x0600DA96 RID: 55958 RVA: 0x003A0DE8 File Offset: 0x0039EFE8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneV02()
		{
			Il2CppClassPointerStore<DroneV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DroneV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneV02>.NativeClassPtr);
			DroneV02.NativeFieldInfoPtr_RanchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, "RanchDrones");
			DroneV02.NativeFieldInfoPtr_ExplorerDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, "ExplorerDrones");
			DroneV02.NativeFieldInfoPtr_ComponentAcqDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, "ComponentAcqDrones");
			DroneV02.NativeFieldInfoPtr_Events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, "Events");
			DroneV02.NativeFieldInfoPtr_Cloud = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, "Cloud");
			DroneV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689602);
			DroneV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689603);
			DroneV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689604);
			DroneV02.NativeMethodInfoPtr_Load_Public_Static_DroneV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689605);
			DroneV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneV02_DroneV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689606);
			DroneV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_DroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689607);
			DroneV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneV02>.NativeClassPtr, 100689608);
		}

		// Token: 0x1700454C RID: 17740
		// (get) Token: 0x0600DA97 RID: 55959 RVA: 0x003A0F08 File Offset: 0x0039F108
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA98 RID: 55960 RVA: 0x003A0F50 File Offset: 0x0039F150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263092, XrefRangeEnd = 263115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA99 RID: 55961 RVA: 0x003A0FA0 File Offset: 0x0039F1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263115, XrefRangeEnd = 263129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA9A RID: 55962 RVA: 0x003A0FF0 File Offset: 0x0039F1F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263134, RefRangeEnd = 263136, XrefRangeStart = 263129, XrefRangeEnd = 263134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneV02.NativeMethodInfoPtr_Load_Public_Static_DroneV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneV02>(intPtr3) : null;
		}

		// Token: 0x0600DA9B RID: 55963 RVA: 0x003A1034 File Offset: 0x0039F234
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 263182, RefRangeEnd = 263187, XrefRangeStart = 263136, XrefRangeEnd = 263182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DroneV02 expected, DroneV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneV02_DroneV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA9C RID: 55964 RVA: 0x003A107C File Offset: 0x0039F27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263187, XrefRangeEnd = 263197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(DroneV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_DroneV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA9D RID: 55965 RVA: 0x003A10CC File Offset: 0x0039F2CC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 263233, RefRangeEnd = 263242, XrefRangeStart = 263197, XrefRangeEnd = 263233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA9E RID: 55966 RVA: 0x00074A94 File Offset: 0x00072C94
		public DroneV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004547 RID: 17735
		// (get) Token: 0x0600DA9F RID: 55967 RVA: 0x003A1108 File Offset: 0x0039F308
		// (set) Token: 0x0600DAA0 RID: 55968 RVA: 0x00074A9D File Offset: 0x00072C9D
		public unsafe List<RanchDroneV01> RanchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_RanchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RanchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_RanchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004548 RID: 17736
		// (get) Token: 0x0600DAA1 RID: 55969 RVA: 0x003A1138 File Offset: 0x0039F338
		// (set) Token: 0x0600DAA2 RID: 55970 RVA: 0x00074ABC File Offset: 0x00072CBC
		public unsafe List<ExplorerDroneV01> ExplorerDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_ExplorerDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ExplorerDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_ExplorerDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004549 RID: 17737
		// (get) Token: 0x0600DAA3 RID: 55971 RVA: 0x003A1168 File Offset: 0x0039F368
		// (set) Token: 0x0600DAA4 RID: 55972 RVA: 0x00074ADB File Offset: 0x00072CDB
		public unsafe List<ComponentAcqDroneV01> ComponentAcqDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_ComponentAcqDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ComponentAcqDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_ComponentAcqDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700454A RID: 17738
		// (get) Token: 0x0600DAA5 RID: 55973 RVA: 0x003A1198 File Offset: 0x0039F398
		// (set) Token: 0x0600DAA6 RID: 55974 RVA: 0x00074AFA File Offset: 0x00072CFA
		public unsafe List<DroneProductivityEventV01> Events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_Events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneProductivityEventV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_Events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700454B RID: 17739
		// (get) Token: 0x0600DAA7 RID: 55975 RVA: 0x003A11C8 File Offset: 0x0039F3C8
		// (set) Token: 0x0600DAA8 RID: 55976 RVA: 0x00074B19 File Offset: 0x00072D19
		public unsafe DroneCloudV01 Cloud
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_Cloud);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneV02.NativeFieldInfoPtr_Cloud), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E75 RID: 36469
		private static readonly IntPtr NativeFieldInfoPtr_RanchDrones;

		// Token: 0x04008E76 RID: 36470
		private static readonly IntPtr NativeFieldInfoPtr_ExplorerDrones;

		// Token: 0x04008E77 RID: 36471
		private static readonly IntPtr NativeFieldInfoPtr_ComponentAcqDrones;

		// Token: 0x04008E78 RID: 36472
		private static readonly IntPtr NativeFieldInfoPtr_Events;

		// Token: 0x04008E79 RID: 36473
		private static readonly IntPtr NativeFieldInfoPtr_Cloud;

		// Token: 0x04008E7A RID: 36474
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E7B RID: 36475
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E7C RID: 36476
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E7D RID: 36477
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_DroneV02_BinaryReader_0;

		// Token: 0x04008E7E RID: 36478
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneV02_DroneV02_0;

		// Token: 0x04008E7F RID: 36479
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_DroneV01_0;

		// Token: 0x04008E80 RID: 36480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
