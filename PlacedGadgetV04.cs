using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB3 RID: 2739
	public class PlacedGadgetV04 : VersionedPersistedDataSet<PlacedGadgetV03>
	{
		// Token: 0x0600DFEA RID: 57322 RVA: 0x003B2268 File Offset: 0x003B0468
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV04()
		{
			Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV04");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr);
			PlacedGadgetV04.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "TypeId");
			PlacedGadgetV04.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "ActorId");
			PlacedGadgetV04.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "Ammo");
			PlacedGadgetV04.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV04.NativeFieldInfoPtr_BehaviorEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "BehaviorEndTime");
			PlacedGadgetV04.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "GadgetBehaviorRotation");
			PlacedGadgetV04.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV04.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV04.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV04.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "Pos");
			PlacedGadgetV04.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "Rot");
			PlacedGadgetV04.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV04.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV04.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV04.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "Fashions");
			PlacedGadgetV04.NativeFieldInfoPtr_RelatedDisruptionAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "RelatedDisruptionAreas");
			PlacedGadgetV04.NativeFieldInfoPtr_DroneEnergyDepleteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "DroneEnergyDepleteTime");
			PlacedGadgetV04.NativeFieldInfoPtr_IsDroneAtStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "IsDroneAtStation");
			PlacedGadgetV04.NativeFieldInfoPtr_DroneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "DroneType");
			PlacedGadgetV04.NativeFieldInfoPtr_CloudPendingExtractionQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "CloudPendingExtractionQueue");
			PlacedGadgetV04.NativeFieldInfoPtr_DroneZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "DroneZones");
			PlacedGadgetV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690156);
			PlacedGadgetV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690157);
			PlacedGadgetV04.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690158);
			PlacedGadgetV04.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690159);
			PlacedGadgetV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690160);
			PlacedGadgetV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690161);
			PlacedGadgetV04.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV04_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690162);
			PlacedGadgetV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV04_PlacedGadgetV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690163);
			PlacedGadgetV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, 100690164);
		}

		// Token: 0x17004754 RID: 18260
		// (get) Token: 0x0600DFEB RID: 57323 RVA: 0x003B24F0 File Offset: 0x003B06F0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277581, XrefRangeEnd = 277583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004755 RID: 18261
		// (get) Token: 0x0600DFEC RID: 57324 RVA: 0x003B2534 File Offset: 0x003B0734
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DFED RID: 57325 RVA: 0x003B257C File Offset: 0x003B077C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277583, XrefRangeEnd = 277615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV04() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFEE RID: 57326 RVA: 0x003B25B8 File Offset: 0x003B07B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277647, RefRangeEnd = 277648, XrefRangeStart = 277615, XrefRangeEnd = 277647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV04(PlacedGadgetV03 legacyGadget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyGadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFEF RID: 57327 RVA: 0x003B2604 File Offset: 0x003B0804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277648, XrefRangeEnd = 277728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFF0 RID: 57328 RVA: 0x003B2654 File Offset: 0x003B0854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277728, XrefRangeEnd = 277800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFF1 RID: 57329 RVA: 0x003B26A4 File Offset: 0x003B08A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277800, XrefRangeEnd = 277835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV04 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV04_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV04>(intPtr3) : null;
		}

		// Token: 0x0600DFF2 RID: 57330 RVA: 0x003B26E8 File Offset: 0x003B08E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277835, XrefRangeEnd = 277863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV04 expected, PlacedGadgetV04 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV04_PlacedGadgetV04_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFF3 RID: 57331 RVA: 0x003B2730 File Offset: 0x003B0930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277863, XrefRangeEnd = 277882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlacedGadgetV03 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV03_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFF4 RID: 57332 RVA: 0x00077CC9 File Offset: 0x00075EC9
		public PlacedGadgetV04(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700473F RID: 18239
		// (get) Token: 0x0600DFF5 RID: 57333 RVA: 0x003B2780 File Offset: 0x003B0980
		// (set) Token: 0x0600DFF6 RID: 57334 RVA: 0x00077CD2 File Offset: 0x00075ED2
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x17004740 RID: 18240
		// (get) Token: 0x0600DFF7 RID: 57335 RVA: 0x003B27A8 File Offset: 0x003B09A8
		// (set) Token: 0x0600DFF8 RID: 57336 RVA: 0x00077CED File Offset: 0x00075EED
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17004741 RID: 18241
		// (get) Token: 0x0600DFF9 RID: 57337 RVA: 0x003B27D0 File Offset: 0x003B09D0
		// (set) Token: 0x0600DFFA RID: 57338 RVA: 0x00077D08 File Offset: 0x00075F08
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004742 RID: 18242
		// (get) Token: 0x0600DFFB RID: 57339 RVA: 0x003B2800 File Offset: 0x003B0A00
		// (set) Token: 0x0600DFFC RID: 57340 RVA: 0x00077D27 File Offset: 0x00075F27
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x17004743 RID: 18243
		// (get) Token: 0x0600DFFD RID: 57341 RVA: 0x003B2828 File Offset: 0x003B0A28
		// (set) Token: 0x0600DFFE RID: 57342 RVA: 0x00077D42 File Offset: 0x00075F42
		public unsafe double BehaviorEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_BehaviorEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_BehaviorEndTime)) = value;
			}
		}

		// Token: 0x17004744 RID: 18244
		// (get) Token: 0x0600DFFF RID: 57343 RVA: 0x003B2850 File Offset: 0x003B0A50
		// (set) Token: 0x0600E000 RID: 57344 RVA: 0x00077D5D File Offset: 0x00075F5D
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x17004745 RID: 18245
		// (get) Token: 0x0600E001 RID: 57345 RVA: 0x003B2878 File Offset: 0x003B0A78
		// (set) Token: 0x0600E002 RID: 57346 RVA: 0x00077D78 File Offset: 0x00075F78
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x17004746 RID: 18246
		// (get) Token: 0x0600E003 RID: 57347 RVA: 0x003B28A0 File Offset: 0x003B0AA0
		// (set) Token: 0x0600E004 RID: 57348 RVA: 0x00077D93 File Offset: 0x00075F93
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004747 RID: 18247
		// (get) Token: 0x0600E005 RID: 57349 RVA: 0x003B28C8 File Offset: 0x003B0AC8
		// (set) Token: 0x0600E006 RID: 57350 RVA: 0x00077DAE File Offset: 0x00075FAE
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004748 RID: 18248
		// (get) Token: 0x0600E007 RID: 57351 RVA: 0x003B28F8 File Offset: 0x003B0AF8
		// (set) Token: 0x0600E008 RID: 57352 RVA: 0x00077DCD File Offset: 0x00075FCD
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004749 RID: 18249
		// (get) Token: 0x0600E009 RID: 57353 RVA: 0x003B2928 File Offset: 0x003B0B28
		// (set) Token: 0x0600E00A RID: 57354 RVA: 0x00077DEC File Offset: 0x00075FEC
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700474A RID: 18250
		// (get) Token: 0x0600E00B RID: 57355 RVA: 0x003B2958 File Offset: 0x003B0B58
		// (set) Token: 0x0600E00C RID: 57356 RVA: 0x00077E0B File Offset: 0x0007600B
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x1700474B RID: 18251
		// (get) Token: 0x0600E00D RID: 57357 RVA: 0x003B2980 File Offset: 0x003B0B80
		// (set) Token: 0x0600E00E RID: 57358 RVA: 0x00077E26 File Offset: 0x00076026
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x1700474C RID: 18252
		// (get) Token: 0x0600E00F RID: 57359 RVA: 0x003B29A8 File Offset: 0x003B0BA8
		// (set) Token: 0x0600E010 RID: 57360 RVA: 0x00077E41 File Offset: 0x00076041
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x1700474D RID: 18253
		// (get) Token: 0x0600E011 RID: 57361 RVA: 0x003B29D0 File Offset: 0x003B0BD0
		// (set) Token: 0x0600E012 RID: 57362 RVA: 0x00077E5C File Offset: 0x0007605C
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700474E RID: 18254
		// (get) Token: 0x0600E013 RID: 57363 RVA: 0x003B2A00 File Offset: 0x003B0C00
		// (set) Token: 0x0600E014 RID: 57364 RVA: 0x00077E7B File Offset: 0x0007607B
		public unsafe List<int> RelatedDisruptionAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_RelatedDisruptionAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_RelatedDisruptionAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700474F RID: 18255
		// (get) Token: 0x0600E015 RID: 57365 RVA: 0x003B2A30 File Offset: 0x003B0C30
		// (set) Token: 0x0600E016 RID: 57366 RVA: 0x00077E9A File Offset: 0x0007609A
		public unsafe double DroneEnergyDepleteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_DroneEnergyDepleteTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_DroneEnergyDepleteTime)) = value;
			}
		}

		// Token: 0x17004750 RID: 18256
		// (get) Token: 0x0600E017 RID: 57367 RVA: 0x003B2A58 File Offset: 0x003B0C58
		// (set) Token: 0x0600E018 RID: 57368 RVA: 0x00077EB5 File Offset: 0x000760B5
		public unsafe bool IsDroneAtStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_IsDroneAtStation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_IsDroneAtStation)) = value;
			}
		}

		// Token: 0x17004751 RID: 18257
		// (get) Token: 0x0600E019 RID: 57369 RVA: 0x003B2A80 File Offset: 0x003B0C80
		// (set) Token: 0x0600E01A RID: 57370 RVA: 0x00077ED0 File Offset: 0x000760D0
		public unsafe sbyte DroneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_DroneType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_DroneType)) = value;
			}
		}

		// Token: 0x17004752 RID: 18258
		// (get) Token: 0x0600E01B RID: 57371 RVA: 0x003B2AA8 File Offset: 0x003B0CA8
		// (set) Token: 0x0600E01C RID: 57372 RVA: 0x00077EEB File Offset: 0x000760EB
		public unsafe List<int> CloudPendingExtractionQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_CloudPendingExtractionQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_CloudPendingExtractionQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004753 RID: 18259
		// (get) Token: 0x0600E01D RID: 57373 RVA: 0x003B2AD8 File Offset: 0x003B0CD8
		// (set) Token: 0x0600E01E RID: 57374 RVA: 0x00077F0A File Offset: 0x0007610A
		public unsafe List<int> DroneZones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_DroneZones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV04.NativeFieldInfoPtr_DroneZones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040091C6 RID: 37318
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x040091C7 RID: 37319
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x040091C8 RID: 37320
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040091C9 RID: 37321
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x040091CA RID: 37322
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorEndTime;

		// Token: 0x040091CB RID: 37323
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x040091CC RID: 37324
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x040091CD RID: 37325
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040091CE RID: 37326
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x040091CF RID: 37327
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x040091D0 RID: 37328
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x040091D1 RID: 37329
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x040091D2 RID: 37330
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x040091D3 RID: 37331
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x040091D4 RID: 37332
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x040091D5 RID: 37333
		private static readonly IntPtr NativeFieldInfoPtr_RelatedDisruptionAreas;

		// Token: 0x040091D6 RID: 37334
		private static readonly IntPtr NativeFieldInfoPtr_DroneEnergyDepleteTime;

		// Token: 0x040091D7 RID: 37335
		private static readonly IntPtr NativeFieldInfoPtr_IsDroneAtStation;

		// Token: 0x040091D8 RID: 37336
		private static readonly IntPtr NativeFieldInfoPtr_DroneType;

		// Token: 0x040091D9 RID: 37337
		private static readonly IntPtr NativeFieldInfoPtr_CloudPendingExtractionQueue;

		// Token: 0x040091DA RID: 37338
		private static readonly IntPtr NativeFieldInfoPtr_DroneZones;

		// Token: 0x040091DB RID: 37339
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040091DC RID: 37340
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040091DD RID: 37341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040091DE RID: 37342
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV03_0;

		// Token: 0x040091DF RID: 37343
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040091E0 RID: 37344
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040091E1 RID: 37345
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV04_BinaryReader_0;

		// Token: 0x040091E2 RID: 37346
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV04_PlacedGadgetV04_0;

		// Token: 0x040091E3 RID: 37347
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV03_0;

		// Token: 0x020016CE RID: 5838
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV04+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060180ED RID: 98541 RVA: 0x005A96EC File Offset: 0x005A78EC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV04>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr);
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__27_0");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__27_1");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__27_2");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__27_3");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__28_0");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__28_1");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__28_2");
				PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, "<>9__28_3");
				PlacedGadgetV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690166);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690167);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690168);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690169);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690170);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690171);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690172);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690173);
				PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr, 100690174);
			}

			// Token: 0x060180EE RID: 98542 RVA: 0x005A9880 File Offset: 0x005A7A80
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV04.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060180EF RID: 98543 RVA: 0x005A98BC File Offset: 0x005A7ABC
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F0 RID: 98544 RVA: 0x005A9908 File Offset: 0x005A7B08
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F1 RID: 98545 RVA: 0x005A9954 File Offset: 0x005A7B54
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F2 RID: 98546 RVA: 0x005A99A0 File Offset: 0x005A7BA0
			[CallerCount(0)]
			public unsafe int _LoadData_b__27_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F3 RID: 98547 RVA: 0x005A99EC File Offset: 0x005A7BEC
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F4 RID: 98548 RVA: 0x005A9A38 File Offset: 0x005A7C38
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F5 RID: 98549 RVA: 0x005A9A84 File Offset: 0x005A7C84
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F6 RID: 98550 RVA: 0x005A9AD0 File Offset: 0x005A7CD0
			[CallerCount(0)]
			public unsafe int _WriteData_b__28_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV04.__c.NativeMethodInfoPtr__WriteData_b__28_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180F7 RID: 98551 RVA: 0x000CB54A File Offset: 0x000C974A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B41 RID: 31553
			// (get) Token: 0x060180F8 RID: 98552 RVA: 0x005A9B1C File Offset: 0x005A7D1C
			// (set) Token: 0x060180F9 RID: 98553 RVA: 0x000CB553 File Offset: 0x000C9753
			public unsafe static PlacedGadgetV04.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV04.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B42 RID: 31554
			// (get) Token: 0x060180FA RID: 98554 RVA: 0x005A9B44 File Offset: 0x005A7D44
			// (set) Token: 0x060180FB RID: 98555 RVA: 0x000CB565 File Offset: 0x000C9765
			public unsafe static Func<int, int> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B43 RID: 31555
			// (get) Token: 0x060180FC RID: 98556 RVA: 0x005A9B6C File Offset: 0x005A7D6C
			// (set) Token: 0x060180FD RID: 98557 RVA: 0x000CB577 File Offset: 0x000C9777
			public unsafe static Func<int, int> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B44 RID: 31556
			// (get) Token: 0x060180FE RID: 98558 RVA: 0x005A9B94 File Offset: 0x005A7D94
			// (set) Token: 0x060180FF RID: 98559 RVA: 0x000CB589 File Offset: 0x000C9789
			public unsafe static Func<int, int> __9__27_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B45 RID: 31557
			// (get) Token: 0x06018100 RID: 98560 RVA: 0x005A9BBC File Offset: 0x005A7DBC
			// (set) Token: 0x06018101 RID: 98561 RVA: 0x000CB59B File Offset: 0x000C979B
			public unsafe static Func<int, int> __9__27_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__27_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B46 RID: 31558
			// (get) Token: 0x06018102 RID: 98562 RVA: 0x005A9BE4 File Offset: 0x005A7DE4
			// (set) Token: 0x06018103 RID: 98563 RVA: 0x000CB5AD File Offset: 0x000C97AD
			public unsafe static Func<int, int> __9__28_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B47 RID: 31559
			// (get) Token: 0x06018104 RID: 98564 RVA: 0x005A9C0C File Offset: 0x005A7E0C
			// (set) Token: 0x06018105 RID: 98565 RVA: 0x000CB5BF File Offset: 0x000C97BF
			public unsafe static Func<int, int> __9__28_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B48 RID: 31560
			// (get) Token: 0x06018106 RID: 98566 RVA: 0x005A9C34 File Offset: 0x005A7E34
			// (set) Token: 0x06018107 RID: 98567 RVA: 0x000CB5D1 File Offset: 0x000C97D1
			public unsafe static Func<int, int> __9__28_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B49 RID: 31561
			// (get) Token: 0x06018108 RID: 98568 RVA: 0x005A9C5C File Offset: 0x005A7E5C
			// (set) Token: 0x06018109 RID: 98569 RVA: 0x000CB5E3 File Offset: 0x000C97E3
			public unsafe static Func<int, int> __9__28_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV04.__c.NativeFieldInfoPtr___9__28_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F900 RID: 63744
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F901 RID: 63745
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400F902 RID: 63746
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x0400F903 RID: 63747
			private static readonly IntPtr NativeFieldInfoPtr___9__27_2;

			// Token: 0x0400F904 RID: 63748
			private static readonly IntPtr NativeFieldInfoPtr___9__27_3;

			// Token: 0x0400F905 RID: 63749
			private static readonly IntPtr NativeFieldInfoPtr___9__28_0;

			// Token: 0x0400F906 RID: 63750
			private static readonly IntPtr NativeFieldInfoPtr___9__28_1;

			// Token: 0x0400F907 RID: 63751
			private static readonly IntPtr NativeFieldInfoPtr___9__28_2;

			// Token: 0x0400F908 RID: 63752
			private static readonly IntPtr NativeFieldInfoPtr___9__28_3;

			// Token: 0x0400F909 RID: 63753
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F90A RID: 63754
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_0_Internal_Int32_Int32_0;

			// Token: 0x0400F90B RID: 63755
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_1_Internal_Int32_Int32_0;

			// Token: 0x0400F90C RID: 63756
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_2_Internal_Int32_Int32_0;

			// Token: 0x0400F90D RID: 63757
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__27_3_Internal_Int32_Int32_0;

			// Token: 0x0400F90E RID: 63758
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_0_Internal_Int32_Int32_0;

			// Token: 0x0400F90F RID: 63759
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_1_Internal_Int32_Int32_0;

			// Token: 0x0400F910 RID: 63760
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_2_Internal_Int32_Int32_0;

			// Token: 0x0400F911 RID: 63761
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__28_3_Internal_Int32_Int32_0;
		}
	}
}
