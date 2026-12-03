using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB6 RID: 2742
	public class PlacedGadgetV07 : VersionedPersistedDataSet<PlacedGadgetV06>
	{
		// Token: 0x0600E097 RID: 57495 RVA: 0x003B3DFC File Offset: 0x003B1FFC
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV07()
		{
			Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV07");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr);
			PlacedGadgetV07.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "TypeId");
			PlacedGadgetV07.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "ActorId");
			PlacedGadgetV07.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "Ammo");
			PlacedGadgetV07.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV07.NativeFieldInfoPtr_BehaviorEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "BehaviorEndTime");
			PlacedGadgetV07.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "GadgetBehaviorRotation");
			PlacedGadgetV07.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV07.NativeFieldInfoPtr_IsPrePlaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "IsPrePlaced");
			PlacedGadgetV07.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV07.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV07.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "Pos");
			PlacedGadgetV07.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "Rot");
			PlacedGadgetV07.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV07.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV07.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV07.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "Fashions");
			PlacedGadgetV07.NativeFieldInfoPtr_RelatedDisruptionAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "RelatedDisruptionAreas");
			PlacedGadgetV07.NativeFieldInfoPtr_DroneEnergyDepleteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "DroneEnergyDepleteTime");
			PlacedGadgetV07.NativeFieldInfoPtr_IsDroneAtStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "IsDroneAtStation");
			PlacedGadgetV07.NativeFieldInfoPtr_DroneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "DroneType");
			PlacedGadgetV07.NativeFieldInfoPtr_CloudPendingExtractionQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "CloudPendingExtractionQueue");
			PlacedGadgetV07.NativeFieldInfoPtr_DroneZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "DroneZones");
			PlacedGadgetV07.NativeFieldInfoPtr_Task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "Task");
			PlacedGadgetV07.NativeFieldInfoPtr_NextCollectingTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "NextCollectingTypeId");
			PlacedGadgetV07.NativeFieldInfoPtr_NextCollectingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "NextCollectingTime");
			PlacedGadgetV07.NativeFieldInfoPtr_StackedGadgetIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "StackedGadgetIds");
			PlacedGadgetV07.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690214);
			PlacedGadgetV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690215);
			PlacedGadgetV07.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690216);
			PlacedGadgetV07.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690217);
			PlacedGadgetV07.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690218);
			PlacedGadgetV07.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690219);
			PlacedGadgetV07.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690220);
			PlacedGadgetV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV07_PlacedGadgetV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690221);
			PlacedGadgetV07.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, 100690222);
		}

		// Token: 0x170047A5 RID: 18341
		// (get) Token: 0x0600E098 RID: 57496 RVA: 0x003B40E8 File Offset: 0x003B22E8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278546, XrefRangeEnd = 278548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV07.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170047A6 RID: 18342
		// (get) Token: 0x0600E099 RID: 57497 RVA: 0x003B412C File Offset: 0x003B232C
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E09A RID: 57498 RVA: 0x003B4174 File Offset: 0x003B2374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278592, RefRangeEnd = 278593, XrefRangeStart = 278548, XrefRangeEnd = 278592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV07() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E09B RID: 57499 RVA: 0x003B41B0 File Offset: 0x003B23B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 278637, RefRangeEnd = 278638, XrefRangeStart = 278593, XrefRangeEnd = 278637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV07(PlacedGadgetV06 legacyGadget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyGadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV06_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E09C RID: 57500 RVA: 0x003B41FC File Offset: 0x003B23FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278638, XrefRangeEnd = 278740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV07.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E09D RID: 57501 RVA: 0x003B424C File Offset: 0x003B244C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278740, XrefRangeEnd = 278830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV07.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E09E RID: 57502 RVA: 0x003B429C File Offset: 0x003B249C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 278877, RefRangeEnd = 278881, XrefRangeStart = 278830, XrefRangeEnd = 278877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV07 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV07_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07>(intPtr3) : null;
		}

		// Token: 0x0600E09F RID: 57503 RVA: 0x003B42E0 File Offset: 0x003B24E0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 278920, RefRangeEnd = 278924, XrefRangeStart = 278881, XrefRangeEnd = 278920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV07 expected, PlacedGadgetV07 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV07_PlacedGadgetV07_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0A0 RID: 57504 RVA: 0x003B4328 File Offset: 0x003B2528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278924, XrefRangeEnd = 278933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlacedGadgetV06 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV07.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV06_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E0A1 RID: 57505 RVA: 0x000784AE File Offset: 0x000766AE
		public PlacedGadgetV07(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700478B RID: 18315
		// (get) Token: 0x0600E0A2 RID: 57506 RVA: 0x003B4378 File Offset: 0x003B2578
		// (set) Token: 0x0600E0A3 RID: 57507 RVA: 0x000784B7 File Offset: 0x000766B7
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x1700478C RID: 18316
		// (get) Token: 0x0600E0A4 RID: 57508 RVA: 0x003B43A0 File Offset: 0x003B25A0
		// (set) Token: 0x0600E0A5 RID: 57509 RVA: 0x000784D2 File Offset: 0x000766D2
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x1700478D RID: 18317
		// (get) Token: 0x0600E0A6 RID: 57510 RVA: 0x003B43C8 File Offset: 0x003B25C8
		// (set) Token: 0x0600E0A7 RID: 57511 RVA: 0x000784ED File Offset: 0x000766ED
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700478E RID: 18318
		// (get) Token: 0x0600E0A8 RID: 57512 RVA: 0x003B43F8 File Offset: 0x003B25F8
		// (set) Token: 0x0600E0A9 RID: 57513 RVA: 0x0007850C File Offset: 0x0007670C
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x1700478F RID: 18319
		// (get) Token: 0x0600E0AA RID: 57514 RVA: 0x003B4420 File Offset: 0x003B2620
		// (set) Token: 0x0600E0AB RID: 57515 RVA: 0x00078527 File Offset: 0x00076727
		public unsafe double BehaviorEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_BehaviorEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_BehaviorEndTime)) = value;
			}
		}

		// Token: 0x17004790 RID: 18320
		// (get) Token: 0x0600E0AC RID: 57516 RVA: 0x003B4448 File Offset: 0x003B2648
		// (set) Token: 0x0600E0AD RID: 57517 RVA: 0x00078542 File Offset: 0x00076742
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x17004791 RID: 18321
		// (get) Token: 0x0600E0AE RID: 57518 RVA: 0x003B4470 File Offset: 0x003B2670
		// (set) Token: 0x0600E0AF RID: 57519 RVA: 0x0007855D File Offset: 0x0007675D
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x17004792 RID: 18322
		// (get) Token: 0x0600E0B0 RID: 57520 RVA: 0x003B4498 File Offset: 0x003B2698
		// (set) Token: 0x0600E0B1 RID: 57521 RVA: 0x00078578 File Offset: 0x00076778
		public unsafe bool IsPrePlaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_IsPrePlaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_IsPrePlaced)) = value;
			}
		}

		// Token: 0x17004793 RID: 18323
		// (get) Token: 0x0600E0B2 RID: 57522 RVA: 0x003B44C0 File Offset: 0x003B26C0
		// (set) Token: 0x0600E0B3 RID: 57523 RVA: 0x00078593 File Offset: 0x00076793
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004794 RID: 18324
		// (get) Token: 0x0600E0B4 RID: 57524 RVA: 0x003B44E8 File Offset: 0x003B26E8
		// (set) Token: 0x0600E0B5 RID: 57525 RVA: 0x000785AE File Offset: 0x000767AE
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004795 RID: 18325
		// (get) Token: 0x0600E0B6 RID: 57526 RVA: 0x003B4518 File Offset: 0x003B2718
		// (set) Token: 0x0600E0B7 RID: 57527 RVA: 0x000785CD File Offset: 0x000767CD
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004796 RID: 18326
		// (get) Token: 0x0600E0B8 RID: 57528 RVA: 0x003B4548 File Offset: 0x003B2748
		// (set) Token: 0x0600E0B9 RID: 57529 RVA: 0x000785EC File Offset: 0x000767EC
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004797 RID: 18327
		// (get) Token: 0x0600E0BA RID: 57530 RVA: 0x003B4578 File Offset: 0x003B2778
		// (set) Token: 0x0600E0BB RID: 57531 RVA: 0x0007860B File Offset: 0x0007680B
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x17004798 RID: 18328
		// (get) Token: 0x0600E0BC RID: 57532 RVA: 0x003B45A0 File Offset: 0x003B27A0
		// (set) Token: 0x0600E0BD RID: 57533 RVA: 0x00078626 File Offset: 0x00076826
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x17004799 RID: 18329
		// (get) Token: 0x0600E0BE RID: 57534 RVA: 0x003B45C8 File Offset: 0x003B27C8
		// (set) Token: 0x0600E0BF RID: 57535 RVA: 0x00078641 File Offset: 0x00076841
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x1700479A RID: 18330
		// (get) Token: 0x0600E0C0 RID: 57536 RVA: 0x003B45F0 File Offset: 0x003B27F0
		// (set) Token: 0x0600E0C1 RID: 57537 RVA: 0x0007865C File Offset: 0x0007685C
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700479B RID: 18331
		// (get) Token: 0x0600E0C2 RID: 57538 RVA: 0x003B4620 File Offset: 0x003B2820
		// (set) Token: 0x0600E0C3 RID: 57539 RVA: 0x0007867B File Offset: 0x0007687B
		public unsafe List<int> RelatedDisruptionAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_RelatedDisruptionAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_RelatedDisruptionAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700479C RID: 18332
		// (get) Token: 0x0600E0C4 RID: 57540 RVA: 0x003B4650 File Offset: 0x003B2850
		// (set) Token: 0x0600E0C5 RID: 57541 RVA: 0x0007869A File Offset: 0x0007689A
		public unsafe double DroneEnergyDepleteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_DroneEnergyDepleteTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_DroneEnergyDepleteTime)) = value;
			}
		}

		// Token: 0x1700479D RID: 18333
		// (get) Token: 0x0600E0C6 RID: 57542 RVA: 0x003B4678 File Offset: 0x003B2878
		// (set) Token: 0x0600E0C7 RID: 57543 RVA: 0x000786B5 File Offset: 0x000768B5
		public unsafe bool IsDroneAtStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_IsDroneAtStation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_IsDroneAtStation)) = value;
			}
		}

		// Token: 0x1700479E RID: 18334
		// (get) Token: 0x0600E0C8 RID: 57544 RVA: 0x003B46A0 File Offset: 0x003B28A0
		// (set) Token: 0x0600E0C9 RID: 57545 RVA: 0x000786D0 File Offset: 0x000768D0
		public unsafe sbyte DroneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_DroneType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_DroneType)) = value;
			}
		}

		// Token: 0x1700479F RID: 18335
		// (get) Token: 0x0600E0CA RID: 57546 RVA: 0x003B46C8 File Offset: 0x003B28C8
		// (set) Token: 0x0600E0CB RID: 57547 RVA: 0x000786EB File Offset: 0x000768EB
		public unsafe List<int> CloudPendingExtractionQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_CloudPendingExtractionQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_CloudPendingExtractionQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047A0 RID: 18336
		// (get) Token: 0x0600E0CC RID: 57548 RVA: 0x003B46F8 File Offset: 0x003B28F8
		// (set) Token: 0x0600E0CD RID: 57549 RVA: 0x0007870A File Offset: 0x0007690A
		public unsafe List<int> DroneZones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_DroneZones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_DroneZones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047A1 RID: 18337
		// (get) Token: 0x0600E0CE RID: 57550 RVA: 0x003B4728 File Offset: 0x003B2928
		// (set) Token: 0x0600E0CF RID: 57551 RVA: 0x00078729 File Offset: 0x00076929
		public unsafe DroneTaskV01 Task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_Task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170047A2 RID: 18338
		// (get) Token: 0x0600E0D0 RID: 57552 RVA: 0x003B4758 File Offset: 0x003B2958
		// (set) Token: 0x0600E0D1 RID: 57553 RVA: 0x00078748 File Offset: 0x00076948
		public unsafe int NextCollectingTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_NextCollectingTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_NextCollectingTypeId)) = value;
			}
		}

		// Token: 0x170047A3 RID: 18339
		// (get) Token: 0x0600E0D2 RID: 57554 RVA: 0x003B4780 File Offset: 0x003B2980
		// (set) Token: 0x0600E0D3 RID: 57555 RVA: 0x00078763 File Offset: 0x00076963
		public unsafe double NextCollectingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_NextCollectingTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_NextCollectingTime)) = value;
			}
		}

		// Token: 0x170047A4 RID: 18340
		// (get) Token: 0x0600E0D4 RID: 57556 RVA: 0x003B47A8 File Offset: 0x003B29A8
		// (set) Token: 0x0600E0D5 RID: 57557 RVA: 0x0007877E File Offset: 0x0007697E
		public unsafe List<long> StackedGadgetIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_StackedGadgetIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV07.NativeFieldInfoPtr_StackedGadgetIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009227 RID: 37415
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04009228 RID: 37416
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04009229 RID: 37417
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400922A RID: 37418
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x0400922B RID: 37419
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorEndTime;

		// Token: 0x0400922C RID: 37420
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x0400922D RID: 37421
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x0400922E RID: 37422
		private static readonly IntPtr NativeFieldInfoPtr_IsPrePlaced;

		// Token: 0x0400922F RID: 37423
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x04009230 RID: 37424
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x04009231 RID: 37425
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04009232 RID: 37426
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04009233 RID: 37427
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x04009234 RID: 37428
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x04009235 RID: 37429
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x04009236 RID: 37430
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04009237 RID: 37431
		private static readonly IntPtr NativeFieldInfoPtr_RelatedDisruptionAreas;

		// Token: 0x04009238 RID: 37432
		private static readonly IntPtr NativeFieldInfoPtr_DroneEnergyDepleteTime;

		// Token: 0x04009239 RID: 37433
		private static readonly IntPtr NativeFieldInfoPtr_IsDroneAtStation;

		// Token: 0x0400923A RID: 37434
		private static readonly IntPtr NativeFieldInfoPtr_DroneType;

		// Token: 0x0400923B RID: 37435
		private static readonly IntPtr NativeFieldInfoPtr_CloudPendingExtractionQueue;

		// Token: 0x0400923C RID: 37436
		private static readonly IntPtr NativeFieldInfoPtr_DroneZones;

		// Token: 0x0400923D RID: 37437
		private static readonly IntPtr NativeFieldInfoPtr_Task;

		// Token: 0x0400923E RID: 37438
		private static readonly IntPtr NativeFieldInfoPtr_NextCollectingTypeId;

		// Token: 0x0400923F RID: 37439
		private static readonly IntPtr NativeFieldInfoPtr_NextCollectingTime;

		// Token: 0x04009240 RID: 37440
		private static readonly IntPtr NativeFieldInfoPtr_StackedGadgetIds;

		// Token: 0x04009241 RID: 37441
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009242 RID: 37442
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009243 RID: 37443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009244 RID: 37444
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV06_0;

		// Token: 0x04009245 RID: 37445
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009246 RID: 37446
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009247 RID: 37447
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV07_BinaryReader_0;

		// Token: 0x04009248 RID: 37448
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV07_PlacedGadgetV07_0;

		// Token: 0x04009249 RID: 37449
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV06_0;

		// Token: 0x020016D1 RID: 5841
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV07+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018147 RID: 98631 RVA: 0x005AA854 File Offset: 0x005A8A54
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV07>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr);
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__32_0");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__32_1");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__32_2");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__32_3");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__32_4");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__33_0");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__33_1");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__33_2");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__33_3");
				PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, "<>9__33_4");
				PlacedGadgetV07.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690224);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690225);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690226);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690227);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690228);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690229);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690230);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690231);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690232);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690233);
				PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_4_Internal_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr, 100690234);
			}

			// Token: 0x06018148 RID: 98632 RVA: 0x005AAA38 File Offset: 0x005A8C38
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV07.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018149 RID: 98633 RVA: 0x005AAA74 File Offset: 0x005A8C74
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601814A RID: 98634 RVA: 0x005AAAC0 File Offset: 0x005A8CC0
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601814B RID: 98635 RVA: 0x005AAB0C File Offset: 0x005A8D0C
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601814C RID: 98636 RVA: 0x005AAB58 File Offset: 0x005A8D58
			[CallerCount(0)]
			public unsafe int _LoadData_b__32_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601814D RID: 98637 RVA: 0x005AABA4 File Offset: 0x005A8DA4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long _LoadData_b__32_4(long v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601814E RID: 98638 RVA: 0x005AABF0 File Offset: 0x005A8DF0
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601814F RID: 98639 RVA: 0x005AAC3C File Offset: 0x005A8E3C
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018150 RID: 98640 RVA: 0x005AAC88 File Offset: 0x005A8E88
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018151 RID: 98641 RVA: 0x005AACD4 File Offset: 0x005A8ED4
			[CallerCount(0)]
			public unsafe int _WriteData_b__33_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018152 RID: 98642 RVA: 0x005AAD20 File Offset: 0x005A8F20
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long _WriteData_b__33_4(long v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV07.__c.NativeMethodInfoPtr__WriteData_b__33_4_Internal_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018153 RID: 98643 RVA: 0x000CB75D File Offset: 0x000C995D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B5D RID: 31581
			// (get) Token: 0x06018154 RID: 98644 RVA: 0x005AAD6C File Offset: 0x005A8F6C
			// (set) Token: 0x06018155 RID: 98645 RVA: 0x000CB766 File Offset: 0x000C9966
			public unsafe static PlacedGadgetV07.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B5E RID: 31582
			// (get) Token: 0x06018156 RID: 98646 RVA: 0x005AAD94 File Offset: 0x005A8F94
			// (set) Token: 0x06018157 RID: 98647 RVA: 0x000CB778 File Offset: 0x000C9978
			public unsafe static Func<int, int> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B5F RID: 31583
			// (get) Token: 0x06018158 RID: 98648 RVA: 0x005AADBC File Offset: 0x005A8FBC
			// (set) Token: 0x06018159 RID: 98649 RVA: 0x000CB78A File Offset: 0x000C998A
			public unsafe static Func<int, int> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B60 RID: 31584
			// (get) Token: 0x0601815A RID: 98650 RVA: 0x005AADE4 File Offset: 0x005A8FE4
			// (set) Token: 0x0601815B RID: 98651 RVA: 0x000CB79C File Offset: 0x000C999C
			public unsafe static Func<int, int> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B61 RID: 31585
			// (get) Token: 0x0601815C RID: 98652 RVA: 0x005AAE0C File Offset: 0x005A900C
			// (set) Token: 0x0601815D RID: 98653 RVA: 0x000CB7AE File Offset: 0x000C99AE
			public unsafe static Func<int, int> __9__32_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B62 RID: 31586
			// (get) Token: 0x0601815E RID: 98654 RVA: 0x005AAE34 File Offset: 0x005A9034
			// (set) Token: 0x0601815F RID: 98655 RVA: 0x000CB7C0 File Offset: 0x000C99C0
			public unsafe static Func<long, long> __9__32_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__32_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B63 RID: 31587
			// (get) Token: 0x06018160 RID: 98656 RVA: 0x005AAE5C File Offset: 0x005A905C
			// (set) Token: 0x06018161 RID: 98657 RVA: 0x000CB7D2 File Offset: 0x000C99D2
			public unsafe static Func<int, int> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B64 RID: 31588
			// (get) Token: 0x06018162 RID: 98658 RVA: 0x005AAE84 File Offset: 0x005A9084
			// (set) Token: 0x06018163 RID: 98659 RVA: 0x000CB7E4 File Offset: 0x000C99E4
			public unsafe static Func<int, int> __9__33_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B65 RID: 31589
			// (get) Token: 0x06018164 RID: 98660 RVA: 0x005AAEAC File Offset: 0x005A90AC
			// (set) Token: 0x06018165 RID: 98661 RVA: 0x000CB7F6 File Offset: 0x000C99F6
			public unsafe static Func<int, int> __9__33_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B66 RID: 31590
			// (get) Token: 0x06018166 RID: 98662 RVA: 0x005AAED4 File Offset: 0x005A90D4
			// (set) Token: 0x06018167 RID: 98663 RVA: 0x000CB808 File Offset: 0x000C9A08
			public unsafe static Func<int, int> __9__33_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B67 RID: 31591
			// (get) Token: 0x06018168 RID: 98664 RVA: 0x005AAEFC File Offset: 0x005A90FC
			// (set) Token: 0x06018169 RID: 98665 RVA: 0x000CB81A File Offset: 0x000C9A1A
			public unsafe static Func<long, long> __9__33_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV07.__c.NativeFieldInfoPtr___9__33_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F938 RID: 63800
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F939 RID: 63801
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400F93A RID: 63802
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x0400F93B RID: 63803
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x0400F93C RID: 63804
			private static readonly IntPtr NativeFieldInfoPtr___9__32_3;

			// Token: 0x0400F93D RID: 63805
			private static readonly IntPtr NativeFieldInfoPtr___9__32_4;

			// Token: 0x0400F93E RID: 63806
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x0400F93F RID: 63807
			private static readonly IntPtr NativeFieldInfoPtr___9__33_1;

			// Token: 0x0400F940 RID: 63808
			private static readonly IntPtr NativeFieldInfoPtr___9__33_2;

			// Token: 0x0400F941 RID: 63809
			private static readonly IntPtr NativeFieldInfoPtr___9__33_3;

			// Token: 0x0400F942 RID: 63810
			private static readonly IntPtr NativeFieldInfoPtr___9__33_4;

			// Token: 0x0400F943 RID: 63811
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F944 RID: 63812
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_0_Internal_Int32_Int32_0;

			// Token: 0x0400F945 RID: 63813
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_1_Internal_Int32_Int32_0;

			// Token: 0x0400F946 RID: 63814
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_Int32_0;

			// Token: 0x0400F947 RID: 63815
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_3_Internal_Int32_Int32_0;

			// Token: 0x0400F948 RID: 63816
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int64_Int64_0;

			// Token: 0x0400F949 RID: 63817
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_0_Internal_Int32_Int32_0;

			// Token: 0x0400F94A RID: 63818
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_1_Internal_Int32_Int32_0;

			// Token: 0x0400F94B RID: 63819
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_2_Internal_Int32_Int32_0;

			// Token: 0x0400F94C RID: 63820
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_3_Internal_Int32_Int32_0;

			// Token: 0x0400F94D RID: 63821
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_4_Internal_Int64_Int64_0;
		}
	}
}
