using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB5 RID: 2741
	public class PlacedGadgetV06 : VersionedPersistedDataSet<PlacedGadgetV05>
	{
		// Token: 0x0600E05A RID: 57434 RVA: 0x003B3464 File Offset: 0x003B1664
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV06()
		{
			Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV06");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr);
			PlacedGadgetV06.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "TypeId");
			PlacedGadgetV06.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "ActorId");
			PlacedGadgetV06.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "Ammo");
			PlacedGadgetV06.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV06.NativeFieldInfoPtr_BehaviorEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "BehaviorEndTime");
			PlacedGadgetV06.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "GadgetBehaviorRotation");
			PlacedGadgetV06.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV06.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV06.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV06.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "Pos");
			PlacedGadgetV06.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "Rot");
			PlacedGadgetV06.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV06.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV06.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV06.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "Fashions");
			PlacedGadgetV06.NativeFieldInfoPtr_RelatedDisruptionAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "RelatedDisruptionAreas");
			PlacedGadgetV06.NativeFieldInfoPtr_TargetTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "TargetTypeId");
			PlacedGadgetV06.NativeFieldInfoPtr_DroneEnergyDepleteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "DroneEnergyDepleteTime");
			PlacedGadgetV06.NativeFieldInfoPtr_IsDroneAtStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "IsDroneAtStation");
			PlacedGadgetV06.NativeFieldInfoPtr_DroneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "DroneType");
			PlacedGadgetV06.NativeFieldInfoPtr_CloudPendingExtractionQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "CloudPendingExtractionQueue");
			PlacedGadgetV06.NativeFieldInfoPtr_DroneZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "DroneZones");
			PlacedGadgetV06.NativeFieldInfoPtr_Task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "Task");
			PlacedGadgetV06.NativeFieldInfoPtr_NextCollectingTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "NextCollectingTypeId");
			PlacedGadgetV06.NativeFieldInfoPtr_NextCollectingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "NextCollectingTime");
			PlacedGadgetV06.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690194);
			PlacedGadgetV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690195);
			PlacedGadgetV06.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690196);
			PlacedGadgetV06.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690197);
			PlacedGadgetV06.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690198);
			PlacedGadgetV06.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690199);
			PlacedGadgetV06.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV06_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690200);
			PlacedGadgetV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV06_PlacedGadgetV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690201);
			PlacedGadgetV06.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, 100690202);
		}

		// Token: 0x17004789 RID: 18313
		// (get) Token: 0x0600E05B RID: 57435 RVA: 0x003B373C File Offset: 0x003B193C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278206, XrefRangeEnd = 278208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV06.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700478A RID: 18314
		// (get) Token: 0x0600E05C RID: 57436 RVA: 0x003B3780 File Offset: 0x003B1980
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E05D RID: 57437 RVA: 0x003B37C8 File Offset: 0x003B19C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278208, XrefRangeEnd = 278245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV06() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E05E RID: 57438 RVA: 0x003B3804 File Offset: 0x003B1A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278282, RefRangeEnd = 278283, XrefRangeStart = 278245, XrefRangeEnd = 278282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV06(PlacedGadgetV05 legacyGadget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyGadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV05_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E05F RID: 57439 RVA: 0x003B3850 File Offset: 0x003B1A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278283, XrefRangeEnd = 278367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV06.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E060 RID: 57440 RVA: 0x003B38A0 File Offset: 0x003B1AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278367, XrefRangeEnd = 278440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV06.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E061 RID: 57441 RVA: 0x003B38F0 File Offset: 0x003B1AF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278480, RefRangeEnd = 278481, XrefRangeStart = 278440, XrefRangeEnd = 278480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV06 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV06_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV06>(intPtr3) : null;
		}

		// Token: 0x0600E062 RID: 57442 RVA: 0x003B3934 File Offset: 0x003B1B34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278515, RefRangeEnd = 278516, XrefRangeStart = 278481, XrefRangeEnd = 278515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV06 expected, PlacedGadgetV06 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV06_PlacedGadgetV06_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E063 RID: 57443 RVA: 0x003B397C File Offset: 0x003B1B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278516, XrefRangeEnd = 278546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlacedGadgetV05 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV06.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV05_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E064 RID: 57444 RVA: 0x000781DE File Offset: 0x000763DE
		public PlacedGadgetV06(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004770 RID: 18288
		// (get) Token: 0x0600E065 RID: 57445 RVA: 0x003B39CC File Offset: 0x003B1BCC
		// (set) Token: 0x0600E066 RID: 57446 RVA: 0x000781E7 File Offset: 0x000763E7
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x17004771 RID: 18289
		// (get) Token: 0x0600E067 RID: 57447 RVA: 0x003B39F4 File Offset: 0x003B1BF4
		// (set) Token: 0x0600E068 RID: 57448 RVA: 0x00078202 File Offset: 0x00076402
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17004772 RID: 18290
		// (get) Token: 0x0600E069 RID: 57449 RVA: 0x003B3A1C File Offset: 0x003B1C1C
		// (set) Token: 0x0600E06A RID: 57450 RVA: 0x0007821D File Offset: 0x0007641D
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004773 RID: 18291
		// (get) Token: 0x0600E06B RID: 57451 RVA: 0x003B3A4C File Offset: 0x003B1C4C
		// (set) Token: 0x0600E06C RID: 57452 RVA: 0x0007823C File Offset: 0x0007643C
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x17004774 RID: 18292
		// (get) Token: 0x0600E06D RID: 57453 RVA: 0x003B3A74 File Offset: 0x003B1C74
		// (set) Token: 0x0600E06E RID: 57454 RVA: 0x00078257 File Offset: 0x00076457
		public unsafe double BehaviorEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_BehaviorEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_BehaviorEndTime)) = value;
			}
		}

		// Token: 0x17004775 RID: 18293
		// (get) Token: 0x0600E06F RID: 57455 RVA: 0x003B3A9C File Offset: 0x003B1C9C
		// (set) Token: 0x0600E070 RID: 57456 RVA: 0x00078272 File Offset: 0x00076472
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x17004776 RID: 18294
		// (get) Token: 0x0600E071 RID: 57457 RVA: 0x003B3AC4 File Offset: 0x003B1CC4
		// (set) Token: 0x0600E072 RID: 57458 RVA: 0x0007828D File Offset: 0x0007648D
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x17004777 RID: 18295
		// (get) Token: 0x0600E073 RID: 57459 RVA: 0x003B3AEC File Offset: 0x003B1CEC
		// (set) Token: 0x0600E074 RID: 57460 RVA: 0x000782A8 File Offset: 0x000764A8
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004778 RID: 18296
		// (get) Token: 0x0600E075 RID: 57461 RVA: 0x003B3B14 File Offset: 0x003B1D14
		// (set) Token: 0x0600E076 RID: 57462 RVA: 0x000782C3 File Offset: 0x000764C3
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004779 RID: 18297
		// (get) Token: 0x0600E077 RID: 57463 RVA: 0x003B3B44 File Offset: 0x003B1D44
		// (set) Token: 0x0600E078 RID: 57464 RVA: 0x000782E2 File Offset: 0x000764E2
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700477A RID: 18298
		// (get) Token: 0x0600E079 RID: 57465 RVA: 0x003B3B74 File Offset: 0x003B1D74
		// (set) Token: 0x0600E07A RID: 57466 RVA: 0x00078301 File Offset: 0x00076501
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700477B RID: 18299
		// (get) Token: 0x0600E07B RID: 57467 RVA: 0x003B3BA4 File Offset: 0x003B1DA4
		// (set) Token: 0x0600E07C RID: 57468 RVA: 0x00078320 File Offset: 0x00076520
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x1700477C RID: 18300
		// (get) Token: 0x0600E07D RID: 57469 RVA: 0x003B3BCC File Offset: 0x003B1DCC
		// (set) Token: 0x0600E07E RID: 57470 RVA: 0x0007833B File Offset: 0x0007653B
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x1700477D RID: 18301
		// (get) Token: 0x0600E07F RID: 57471 RVA: 0x003B3BF4 File Offset: 0x003B1DF4
		// (set) Token: 0x0600E080 RID: 57472 RVA: 0x00078356 File Offset: 0x00076556
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x1700477E RID: 18302
		// (get) Token: 0x0600E081 RID: 57473 RVA: 0x003B3C1C File Offset: 0x003B1E1C
		// (set) Token: 0x0600E082 RID: 57474 RVA: 0x00078371 File Offset: 0x00076571
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700477F RID: 18303
		// (get) Token: 0x0600E083 RID: 57475 RVA: 0x003B3C4C File Offset: 0x003B1E4C
		// (set) Token: 0x0600E084 RID: 57476 RVA: 0x00078390 File Offset: 0x00076590
		public unsafe List<int> RelatedDisruptionAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_RelatedDisruptionAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_RelatedDisruptionAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004780 RID: 18304
		// (get) Token: 0x0600E085 RID: 57477 RVA: 0x003B3C7C File Offset: 0x003B1E7C
		// (set) Token: 0x0600E086 RID: 57478 RVA: 0x000783AF File Offset: 0x000765AF
		public unsafe int TargetTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_TargetTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_TargetTypeId)) = value;
			}
		}

		// Token: 0x17004781 RID: 18305
		// (get) Token: 0x0600E087 RID: 57479 RVA: 0x003B3CA4 File Offset: 0x003B1EA4
		// (set) Token: 0x0600E088 RID: 57480 RVA: 0x000783CA File Offset: 0x000765CA
		public unsafe double DroneEnergyDepleteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_DroneEnergyDepleteTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_DroneEnergyDepleteTime)) = value;
			}
		}

		// Token: 0x17004782 RID: 18306
		// (get) Token: 0x0600E089 RID: 57481 RVA: 0x003B3CCC File Offset: 0x003B1ECC
		// (set) Token: 0x0600E08A RID: 57482 RVA: 0x000783E5 File Offset: 0x000765E5
		public unsafe bool IsDroneAtStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_IsDroneAtStation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_IsDroneAtStation)) = value;
			}
		}

		// Token: 0x17004783 RID: 18307
		// (get) Token: 0x0600E08B RID: 57483 RVA: 0x003B3CF4 File Offset: 0x003B1EF4
		// (set) Token: 0x0600E08C RID: 57484 RVA: 0x00078400 File Offset: 0x00076600
		public unsafe sbyte DroneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_DroneType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_DroneType)) = value;
			}
		}

		// Token: 0x17004784 RID: 18308
		// (get) Token: 0x0600E08D RID: 57485 RVA: 0x003B3D1C File Offset: 0x003B1F1C
		// (set) Token: 0x0600E08E RID: 57486 RVA: 0x0007841B File Offset: 0x0007661B
		public unsafe List<int> CloudPendingExtractionQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_CloudPendingExtractionQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_CloudPendingExtractionQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004785 RID: 18309
		// (get) Token: 0x0600E08F RID: 57487 RVA: 0x003B3D4C File Offset: 0x003B1F4C
		// (set) Token: 0x0600E090 RID: 57488 RVA: 0x0007843A File Offset: 0x0007663A
		public unsafe List<int> DroneZones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_DroneZones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_DroneZones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004786 RID: 18310
		// (get) Token: 0x0600E091 RID: 57489 RVA: 0x003B3D7C File Offset: 0x003B1F7C
		// (set) Token: 0x0600E092 RID: 57490 RVA: 0x00078459 File Offset: 0x00076659
		public unsafe DroneTaskV01 Task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_Task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004787 RID: 18311
		// (get) Token: 0x0600E093 RID: 57491 RVA: 0x003B3DAC File Offset: 0x003B1FAC
		// (set) Token: 0x0600E094 RID: 57492 RVA: 0x00078478 File Offset: 0x00076678
		public unsafe int NextCollectingTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_NextCollectingTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_NextCollectingTypeId)) = value;
			}
		}

		// Token: 0x17004788 RID: 18312
		// (get) Token: 0x0600E095 RID: 57493 RVA: 0x003B3DD4 File Offset: 0x003B1FD4
		// (set) Token: 0x0600E096 RID: 57494 RVA: 0x00078493 File Offset: 0x00076693
		public unsafe double NextCollectingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_NextCollectingTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV06.NativeFieldInfoPtr_NextCollectingTime)) = value;
			}
		}

		// Token: 0x04009205 RID: 37381
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04009206 RID: 37382
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04009207 RID: 37383
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009208 RID: 37384
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x04009209 RID: 37385
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorEndTime;

		// Token: 0x0400920A RID: 37386
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x0400920B RID: 37387
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x0400920C RID: 37388
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400920D RID: 37389
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x0400920E RID: 37390
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x0400920F RID: 37391
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04009210 RID: 37392
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x04009211 RID: 37393
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x04009212 RID: 37394
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x04009213 RID: 37395
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04009214 RID: 37396
		private static readonly IntPtr NativeFieldInfoPtr_RelatedDisruptionAreas;

		// Token: 0x04009215 RID: 37397
		private static readonly IntPtr NativeFieldInfoPtr_TargetTypeId;

		// Token: 0x04009216 RID: 37398
		private static readonly IntPtr NativeFieldInfoPtr_DroneEnergyDepleteTime;

		// Token: 0x04009217 RID: 37399
		private static readonly IntPtr NativeFieldInfoPtr_IsDroneAtStation;

		// Token: 0x04009218 RID: 37400
		private static readonly IntPtr NativeFieldInfoPtr_DroneType;

		// Token: 0x04009219 RID: 37401
		private static readonly IntPtr NativeFieldInfoPtr_CloudPendingExtractionQueue;

		// Token: 0x0400921A RID: 37402
		private static readonly IntPtr NativeFieldInfoPtr_DroneZones;

		// Token: 0x0400921B RID: 37403
		private static readonly IntPtr NativeFieldInfoPtr_Task;

		// Token: 0x0400921C RID: 37404
		private static readonly IntPtr NativeFieldInfoPtr_NextCollectingTypeId;

		// Token: 0x0400921D RID: 37405
		private static readonly IntPtr NativeFieldInfoPtr_NextCollectingTime;

		// Token: 0x0400921E RID: 37406
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400921F RID: 37407
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009220 RID: 37408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009221 RID: 37409
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV05_0;

		// Token: 0x04009222 RID: 37410
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009223 RID: 37411
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009224 RID: 37412
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV06_BinaryReader_0;

		// Token: 0x04009225 RID: 37413
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV06_PlacedGadgetV06_0;

		// Token: 0x04009226 RID: 37414
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV05_0;

		// Token: 0x020016D0 RID: 5840
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV06+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018127 RID: 98599 RVA: 0x005AA21C File Offset: 0x005A841C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV06>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr);
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__31_0");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__31_1");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__31_2");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__31_3");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__32_0");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__32_1");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__32_2");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__32_3");
				PlacedGadgetV06.__c.NativeFieldInfoPtr___9__35_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, "<>9__35_0");
				PlacedGadgetV06.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690204);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690205);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690206);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690207);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690208);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690209);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690210);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690211);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690212);
				PlacedGadgetV06.__c.NativeMethodInfoPtr__UpgradeFrom_b__35_0_Internal_AmmoDataV02_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr, 100690213);
			}

			// Token: 0x06018128 RID: 98600 RVA: 0x005AA3D8 File Offset: 0x005A85D8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV06.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018129 RID: 98601 RVA: 0x005AA414 File Offset: 0x005A8614
			[CallerCount(0)]
			public unsafe int _LoadData_b__31_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601812A RID: 98602 RVA: 0x005AA460 File Offset: 0x005A8660
			[CallerCount(0)]
			public unsafe int _LoadData_b__31_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601812B RID: 98603 RVA: 0x005AA4AC File Offset: 0x005A86AC
			[CallerCount(0)]
			public unsafe int _LoadData_b__31_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601812C RID: 98604 RVA: 0x005AA4F8 File Offset: 0x005A86F8
			[CallerCount(0)]
			public unsafe int _LoadData_b__31_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__LoadData_b__31_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601812D RID: 98605 RVA: 0x005AA544 File Offset: 0x005A8744
			[CallerCount(0)]
			public unsafe int _WriteData_b__32_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601812E RID: 98606 RVA: 0x005AA590 File Offset: 0x005A8790
			[CallerCount(0)]
			public unsafe int _WriteData_b__32_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601812F RID: 98607 RVA: 0x005AA5DC File Offset: 0x005A87DC
			[CallerCount(0)]
			public unsafe int _WriteData_b__32_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018130 RID: 98608 RVA: 0x005AA628 File Offset: 0x005A8828
			[CallerCount(0)]
			public unsafe int _WriteData_b__32_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__WriteData_b__32_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018131 RID: 98609 RVA: 0x005AA674 File Offset: 0x005A8874
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278202, XrefRangeEnd = 278206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AmmoDataV02 _UpgradeFrom_b__35_0(AmmoDataV01 v01)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v01);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV06.__c.NativeMethodInfoPtr__UpgradeFrom_b__35_0_Internal_AmmoDataV02_AmmoDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoDataV02>(intPtr3) : null;
			}

			// Token: 0x06018132 RID: 98610 RVA: 0x000CB6A0 File Offset: 0x000C98A0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B53 RID: 31571
			// (get) Token: 0x06018133 RID: 98611 RVA: 0x005AA6C4 File Offset: 0x005A88C4
			// (set) Token: 0x06018134 RID: 98612 RVA: 0x000CB6A9 File Offset: 0x000C98A9
			public unsafe static PlacedGadgetV06.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV06.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B54 RID: 31572
			// (get) Token: 0x06018135 RID: 98613 RVA: 0x005AA6EC File Offset: 0x005A88EC
			// (set) Token: 0x06018136 RID: 98614 RVA: 0x000CB6BB File Offset: 0x000C98BB
			public unsafe static Func<int, int> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B55 RID: 31573
			// (get) Token: 0x06018137 RID: 98615 RVA: 0x005AA714 File Offset: 0x005A8914
			// (set) Token: 0x06018138 RID: 98616 RVA: 0x000CB6CD File Offset: 0x000C98CD
			public unsafe static Func<int, int> __9__31_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B56 RID: 31574
			// (get) Token: 0x06018139 RID: 98617 RVA: 0x005AA73C File Offset: 0x005A893C
			// (set) Token: 0x0601813A RID: 98618 RVA: 0x000CB6DF File Offset: 0x000C98DF
			public unsafe static Func<int, int> __9__31_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B57 RID: 31575
			// (get) Token: 0x0601813B RID: 98619 RVA: 0x005AA764 File Offset: 0x005A8964
			// (set) Token: 0x0601813C RID: 98620 RVA: 0x000CB6F1 File Offset: 0x000C98F1
			public unsafe static Func<int, int> __9__31_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__31_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B58 RID: 31576
			// (get) Token: 0x0601813D RID: 98621 RVA: 0x005AA78C File Offset: 0x005A898C
			// (set) Token: 0x0601813E RID: 98622 RVA: 0x000CB703 File Offset: 0x000C9903
			public unsafe static Func<int, int> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B59 RID: 31577
			// (get) Token: 0x0601813F RID: 98623 RVA: 0x005AA7B4 File Offset: 0x005A89B4
			// (set) Token: 0x06018140 RID: 98624 RVA: 0x000CB715 File Offset: 0x000C9915
			public unsafe static Func<int, int> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B5A RID: 31578
			// (get) Token: 0x06018141 RID: 98625 RVA: 0x005AA7DC File Offset: 0x005A89DC
			// (set) Token: 0x06018142 RID: 98626 RVA: 0x000CB727 File Offset: 0x000C9927
			public unsafe static Func<int, int> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B5B RID: 31579
			// (get) Token: 0x06018143 RID: 98627 RVA: 0x005AA804 File Offset: 0x005A8A04
			// (set) Token: 0x06018144 RID: 98628 RVA: 0x000CB739 File Offset: 0x000C9939
			public unsafe static Func<int, int> __9__32_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B5C RID: 31580
			// (get) Token: 0x06018145 RID: 98629 RVA: 0x005AA82C File Offset: 0x005A8A2C
			// (set) Token: 0x06018146 RID: 98630 RVA: 0x000CB74B File Offset: 0x000C994B
			public unsafe static Func<AmmoDataV01, AmmoDataV02> __9__35_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__35_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AmmoDataV01, AmmoDataV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV06.__c.NativeFieldInfoPtr___9__35_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F924 RID: 63780
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F925 RID: 63781
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400F926 RID: 63782
			private static readonly IntPtr NativeFieldInfoPtr___9__31_1;

			// Token: 0x0400F927 RID: 63783
			private static readonly IntPtr NativeFieldInfoPtr___9__31_2;

			// Token: 0x0400F928 RID: 63784
			private static readonly IntPtr NativeFieldInfoPtr___9__31_3;

			// Token: 0x0400F929 RID: 63785
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400F92A RID: 63786
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x0400F92B RID: 63787
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x0400F92C RID: 63788
			private static readonly IntPtr NativeFieldInfoPtr___9__32_3;

			// Token: 0x0400F92D RID: 63789
			private static readonly IntPtr NativeFieldInfoPtr___9__35_0;

			// Token: 0x0400F92E RID: 63790
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F92F RID: 63791
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_0_Internal_Int32_Int32_0;

			// Token: 0x0400F930 RID: 63792
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_1_Internal_Int32_Int32_0;

			// Token: 0x0400F931 RID: 63793
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_2_Internal_Int32_Int32_0;

			// Token: 0x0400F932 RID: 63794
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_3_Internal_Int32_Int32_0;

			// Token: 0x0400F933 RID: 63795
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_0_Internal_Int32_Int32_0;

			// Token: 0x0400F934 RID: 63796
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_1_Internal_Int32_Int32_0;

			// Token: 0x0400F935 RID: 63797
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_2_Internal_Int32_Int32_0;

			// Token: 0x0400F936 RID: 63798
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_3_Internal_Int32_Int32_0;

			// Token: 0x0400F937 RID: 63799
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__35_0_Internal_AmmoDataV02_AmmoDataV01_0;
		}
	}
}
