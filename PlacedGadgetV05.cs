using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB4 RID: 2740
	public class PlacedGadgetV05 : VersionedPersistedDataSet<PlacedGadgetV04>
	{
		// Token: 0x0600E01F RID: 57375 RVA: 0x003B2B08 File Offset: 0x003B0D08
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV05()
		{
			Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV05");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr);
			PlacedGadgetV05.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "TypeId");
			PlacedGadgetV05.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "ActorId");
			PlacedGadgetV05.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "Ammo");
			PlacedGadgetV05.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV05.NativeFieldInfoPtr_BehaviorEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "BehaviorEndTime");
			PlacedGadgetV05.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "GadgetBehaviorRotation");
			PlacedGadgetV05.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV05.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV05.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV05.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "Pos");
			PlacedGadgetV05.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "Rot");
			PlacedGadgetV05.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV05.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV05.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV05.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "Fashions");
			PlacedGadgetV05.NativeFieldInfoPtr_RelatedDisruptionAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "RelatedDisruptionAreas");
			PlacedGadgetV05.NativeFieldInfoPtr_DroneEnergyDepleteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "DroneEnergyDepleteTime");
			PlacedGadgetV05.NativeFieldInfoPtr_IsDroneAtStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "IsDroneAtStation");
			PlacedGadgetV05.NativeFieldInfoPtr_DroneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "DroneType");
			PlacedGadgetV05.NativeFieldInfoPtr_CloudPendingExtractionQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "CloudPendingExtractionQueue");
			PlacedGadgetV05.NativeFieldInfoPtr_DroneZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "DroneZones");
			PlacedGadgetV05.NativeFieldInfoPtr_Task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "Task");
			PlacedGadgetV05.NativeFieldInfoPtr_NextCollectingTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "NextCollectingTypeId");
			PlacedGadgetV05.NativeFieldInfoPtr_NextCollectingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "NextCollectingTime");
			PlacedGadgetV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690175);
			PlacedGadgetV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690176);
			PlacedGadgetV05.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690177);
			PlacedGadgetV05.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690178);
			PlacedGadgetV05.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690179);
			PlacedGadgetV05.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690180);
			PlacedGadgetV05.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV05_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690181);
			PlacedGadgetV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV05_PlacedGadgetV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690182);
			PlacedGadgetV05.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, 100690183);
		}

		// Token: 0x1700476E RID: 18286
		// (get) Token: 0x0600E020 RID: 57376 RVA: 0x003B2DCC File Offset: 0x003B0FCC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277882, XrefRangeEnd = 277884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700476F RID: 18287
		// (get) Token: 0x0600E021 RID: 57377 RVA: 0x003B2E10 File Offset: 0x003B1010
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E022 RID: 57378 RVA: 0x003B2E58 File Offset: 0x003B1058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277884, XrefRangeEnd = 277921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV05() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E023 RID: 57379 RVA: 0x003B2E94 File Offset: 0x003B1094
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277958, RefRangeEnd = 277959, XrefRangeStart = 277921, XrefRangeEnd = 277958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV05(PlacedGadgetV04 legacyGadget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyGadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV04_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E024 RID: 57380 RVA: 0x003B2EE0 File Offset: 0x003B10E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277959, XrefRangeEnd = 278043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV05.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E025 RID: 57381 RVA: 0x003B2F30 File Offset: 0x003B1130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278043, XrefRangeEnd = 278116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV05.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E026 RID: 57382 RVA: 0x003B2F80 File Offset: 0x003B1180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278116, XrefRangeEnd = 278156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV05 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV05_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV05>(intPtr3) : null;
		}

		// Token: 0x0600E027 RID: 57383 RVA: 0x003B2FC4 File Offset: 0x003B11C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278156, XrefRangeEnd = 278189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV05 expected, PlacedGadgetV05 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV05_PlacedGadgetV05_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E028 RID: 57384 RVA: 0x003B300C File Offset: 0x003B120C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 278189, XrefRangeEnd = 278202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlacedGadgetV04 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV05.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV04_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E029 RID: 57385 RVA: 0x00077F29 File Offset: 0x00076129
		public PlacedGadgetV05(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004756 RID: 18262
		// (get) Token: 0x0600E02A RID: 57386 RVA: 0x003B305C File Offset: 0x003B125C
		// (set) Token: 0x0600E02B RID: 57387 RVA: 0x00077F32 File Offset: 0x00076132
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x17004757 RID: 18263
		// (get) Token: 0x0600E02C RID: 57388 RVA: 0x003B3084 File Offset: 0x003B1284
		// (set) Token: 0x0600E02D RID: 57389 RVA: 0x00077F4D File Offset: 0x0007614D
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17004758 RID: 18264
		// (get) Token: 0x0600E02E RID: 57390 RVA: 0x003B30AC File Offset: 0x003B12AC
		// (set) Token: 0x0600E02F RID: 57391 RVA: 0x00077F68 File Offset: 0x00076168
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004759 RID: 18265
		// (get) Token: 0x0600E030 RID: 57392 RVA: 0x003B30DC File Offset: 0x003B12DC
		// (set) Token: 0x0600E031 RID: 57393 RVA: 0x00077F87 File Offset: 0x00076187
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x1700475A RID: 18266
		// (get) Token: 0x0600E032 RID: 57394 RVA: 0x003B3104 File Offset: 0x003B1304
		// (set) Token: 0x0600E033 RID: 57395 RVA: 0x00077FA2 File Offset: 0x000761A2
		public unsafe double BehaviorEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_BehaviorEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_BehaviorEndTime)) = value;
			}
		}

		// Token: 0x1700475B RID: 18267
		// (get) Token: 0x0600E034 RID: 57396 RVA: 0x003B312C File Offset: 0x003B132C
		// (set) Token: 0x0600E035 RID: 57397 RVA: 0x00077FBD File Offset: 0x000761BD
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x1700475C RID: 18268
		// (get) Token: 0x0600E036 RID: 57398 RVA: 0x003B3154 File Offset: 0x003B1354
		// (set) Token: 0x0600E037 RID: 57399 RVA: 0x00077FD8 File Offset: 0x000761D8
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x1700475D RID: 18269
		// (get) Token: 0x0600E038 RID: 57400 RVA: 0x003B317C File Offset: 0x003B137C
		// (set) Token: 0x0600E039 RID: 57401 RVA: 0x00077FF3 File Offset: 0x000761F3
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x1700475E RID: 18270
		// (get) Token: 0x0600E03A RID: 57402 RVA: 0x003B31A4 File Offset: 0x003B13A4
		// (set) Token: 0x0600E03B RID: 57403 RVA: 0x0007800E File Offset: 0x0007620E
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700475F RID: 18271
		// (get) Token: 0x0600E03C RID: 57404 RVA: 0x003B31D4 File Offset: 0x003B13D4
		// (set) Token: 0x0600E03D RID: 57405 RVA: 0x0007802D File Offset: 0x0007622D
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004760 RID: 18272
		// (get) Token: 0x0600E03E RID: 57406 RVA: 0x003B3204 File Offset: 0x003B1404
		// (set) Token: 0x0600E03F RID: 57407 RVA: 0x0007804C File Offset: 0x0007624C
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004761 RID: 18273
		// (get) Token: 0x0600E040 RID: 57408 RVA: 0x003B3234 File Offset: 0x003B1434
		// (set) Token: 0x0600E041 RID: 57409 RVA: 0x0007806B File Offset: 0x0007626B
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x17004762 RID: 18274
		// (get) Token: 0x0600E042 RID: 57410 RVA: 0x003B325C File Offset: 0x003B145C
		// (set) Token: 0x0600E043 RID: 57411 RVA: 0x00078086 File Offset: 0x00076286
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x17004763 RID: 18275
		// (get) Token: 0x0600E044 RID: 57412 RVA: 0x003B3284 File Offset: 0x003B1484
		// (set) Token: 0x0600E045 RID: 57413 RVA: 0x000780A1 File Offset: 0x000762A1
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x17004764 RID: 18276
		// (get) Token: 0x0600E046 RID: 57414 RVA: 0x003B32AC File Offset: 0x003B14AC
		// (set) Token: 0x0600E047 RID: 57415 RVA: 0x000780BC File Offset: 0x000762BC
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004765 RID: 18277
		// (get) Token: 0x0600E048 RID: 57416 RVA: 0x003B32DC File Offset: 0x003B14DC
		// (set) Token: 0x0600E049 RID: 57417 RVA: 0x000780DB File Offset: 0x000762DB
		public unsafe List<int> RelatedDisruptionAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_RelatedDisruptionAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_RelatedDisruptionAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004766 RID: 18278
		// (get) Token: 0x0600E04A RID: 57418 RVA: 0x003B330C File Offset: 0x003B150C
		// (set) Token: 0x0600E04B RID: 57419 RVA: 0x000780FA File Offset: 0x000762FA
		public unsafe double DroneEnergyDepleteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_DroneEnergyDepleteTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_DroneEnergyDepleteTime)) = value;
			}
		}

		// Token: 0x17004767 RID: 18279
		// (get) Token: 0x0600E04C RID: 57420 RVA: 0x003B3334 File Offset: 0x003B1534
		// (set) Token: 0x0600E04D RID: 57421 RVA: 0x00078115 File Offset: 0x00076315
		public unsafe bool IsDroneAtStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_IsDroneAtStation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_IsDroneAtStation)) = value;
			}
		}

		// Token: 0x17004768 RID: 18280
		// (get) Token: 0x0600E04E RID: 57422 RVA: 0x003B335C File Offset: 0x003B155C
		// (set) Token: 0x0600E04F RID: 57423 RVA: 0x00078130 File Offset: 0x00076330
		public unsafe sbyte DroneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_DroneType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_DroneType)) = value;
			}
		}

		// Token: 0x17004769 RID: 18281
		// (get) Token: 0x0600E050 RID: 57424 RVA: 0x003B3384 File Offset: 0x003B1584
		// (set) Token: 0x0600E051 RID: 57425 RVA: 0x0007814B File Offset: 0x0007634B
		public unsafe List<int> CloudPendingExtractionQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_CloudPendingExtractionQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_CloudPendingExtractionQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700476A RID: 18282
		// (get) Token: 0x0600E052 RID: 57426 RVA: 0x003B33B4 File Offset: 0x003B15B4
		// (set) Token: 0x0600E053 RID: 57427 RVA: 0x0007816A File Offset: 0x0007636A
		public unsafe List<int> DroneZones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_DroneZones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_DroneZones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700476B RID: 18283
		// (get) Token: 0x0600E054 RID: 57428 RVA: 0x003B33E4 File Offset: 0x003B15E4
		// (set) Token: 0x0600E055 RID: 57429 RVA: 0x00078189 File Offset: 0x00076389
		public unsafe DroneTaskV01 Task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_Task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700476C RID: 18284
		// (get) Token: 0x0600E056 RID: 57430 RVA: 0x003B3414 File Offset: 0x003B1614
		// (set) Token: 0x0600E057 RID: 57431 RVA: 0x000781A8 File Offset: 0x000763A8
		public unsafe int NextCollectingTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_NextCollectingTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_NextCollectingTypeId)) = value;
			}
		}

		// Token: 0x1700476D RID: 18285
		// (get) Token: 0x0600E058 RID: 57432 RVA: 0x003B343C File Offset: 0x003B163C
		// (set) Token: 0x0600E059 RID: 57433 RVA: 0x000781C3 File Offset: 0x000763C3
		public unsafe double NextCollectingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_NextCollectingTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV05.NativeFieldInfoPtr_NextCollectingTime)) = value;
			}
		}

		// Token: 0x040091E4 RID: 37348
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x040091E5 RID: 37349
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x040091E6 RID: 37350
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040091E7 RID: 37351
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x040091E8 RID: 37352
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorEndTime;

		// Token: 0x040091E9 RID: 37353
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x040091EA RID: 37354
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x040091EB RID: 37355
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040091EC RID: 37356
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x040091ED RID: 37357
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x040091EE RID: 37358
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x040091EF RID: 37359
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x040091F0 RID: 37360
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x040091F1 RID: 37361
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x040091F2 RID: 37362
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x040091F3 RID: 37363
		private static readonly IntPtr NativeFieldInfoPtr_RelatedDisruptionAreas;

		// Token: 0x040091F4 RID: 37364
		private static readonly IntPtr NativeFieldInfoPtr_DroneEnergyDepleteTime;

		// Token: 0x040091F5 RID: 37365
		private static readonly IntPtr NativeFieldInfoPtr_IsDroneAtStation;

		// Token: 0x040091F6 RID: 37366
		private static readonly IntPtr NativeFieldInfoPtr_DroneType;

		// Token: 0x040091F7 RID: 37367
		private static readonly IntPtr NativeFieldInfoPtr_CloudPendingExtractionQueue;

		// Token: 0x040091F8 RID: 37368
		private static readonly IntPtr NativeFieldInfoPtr_DroneZones;

		// Token: 0x040091F9 RID: 37369
		private static readonly IntPtr NativeFieldInfoPtr_Task;

		// Token: 0x040091FA RID: 37370
		private static readonly IntPtr NativeFieldInfoPtr_NextCollectingTypeId;

		// Token: 0x040091FB RID: 37371
		private static readonly IntPtr NativeFieldInfoPtr_NextCollectingTime;

		// Token: 0x040091FC RID: 37372
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040091FD RID: 37373
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040091FE RID: 37374
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040091FF RID: 37375
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV04_0;

		// Token: 0x04009200 RID: 37376
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009201 RID: 37377
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009202 RID: 37378
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV05_BinaryReader_0;

		// Token: 0x04009203 RID: 37379
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV05_PlacedGadgetV05_0;

		// Token: 0x04009204 RID: 37380
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV04_0;

		// Token: 0x020016CF RID: 5839
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV05+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601810A RID: 98570 RVA: 0x005A9C84 File Offset: 0x005A7E84
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV05>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr);
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__30_0");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__30_1");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__30_2");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__30_3");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__31_0");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__31_1");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__31_2");
				PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, "<>9__31_3");
				PlacedGadgetV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690185);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690186);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690187);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690188);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690189);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690190);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690191);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690192);
				PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr, 100690193);
			}

			// Token: 0x0601810B RID: 98571 RVA: 0x005A9E18 File Offset: 0x005A8018
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV05.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601810C RID: 98572 RVA: 0x005A9E54 File Offset: 0x005A8054
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601810D RID: 98573 RVA: 0x005A9EA0 File Offset: 0x005A80A0
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601810E RID: 98574 RVA: 0x005A9EEC File Offset: 0x005A80EC
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601810F RID: 98575 RVA: 0x005A9F38 File Offset: 0x005A8138
			[CallerCount(0)]
			public unsafe int _LoadData_b__30_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__LoadData_b__30_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018110 RID: 98576 RVA: 0x005A9F84 File Offset: 0x005A8184
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018111 RID: 98577 RVA: 0x005A9FD0 File Offset: 0x005A81D0
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018112 RID: 98578 RVA: 0x005AA01C File Offset: 0x005A821C
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_2(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018113 RID: 98579 RVA: 0x005AA068 File Offset: 0x005A8268
			[CallerCount(0)]
			public unsafe int _WriteData_b__31_3(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV05.__c.NativeMethodInfoPtr__WriteData_b__31_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018114 RID: 98580 RVA: 0x000CB5F5 File Offset: 0x000C97F5
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B4A RID: 31562
			// (get) Token: 0x06018115 RID: 98581 RVA: 0x005AA0B4 File Offset: 0x005A82B4
			// (set) Token: 0x06018116 RID: 98582 RVA: 0x000CB5FE File Offset: 0x000C97FE
			public unsafe static PlacedGadgetV05.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV05.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B4B RID: 31563
			// (get) Token: 0x06018117 RID: 98583 RVA: 0x005AA0DC File Offset: 0x005A82DC
			// (set) Token: 0x06018118 RID: 98584 RVA: 0x000CB610 File Offset: 0x000C9810
			public unsafe static Func<int, int> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B4C RID: 31564
			// (get) Token: 0x06018119 RID: 98585 RVA: 0x005AA104 File Offset: 0x005A8304
			// (set) Token: 0x0601811A RID: 98586 RVA: 0x000CB622 File Offset: 0x000C9822
			public unsafe static Func<int, int> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B4D RID: 31565
			// (get) Token: 0x0601811B RID: 98587 RVA: 0x005AA12C File Offset: 0x005A832C
			// (set) Token: 0x0601811C RID: 98588 RVA: 0x000CB634 File Offset: 0x000C9834
			public unsafe static Func<int, int> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B4E RID: 31566
			// (get) Token: 0x0601811D RID: 98589 RVA: 0x005AA154 File Offset: 0x005A8354
			// (set) Token: 0x0601811E RID: 98590 RVA: 0x000CB646 File Offset: 0x000C9846
			public unsafe static Func<int, int> __9__30_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__30_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B4F RID: 31567
			// (get) Token: 0x0601811F RID: 98591 RVA: 0x005AA17C File Offset: 0x005A837C
			// (set) Token: 0x06018120 RID: 98592 RVA: 0x000CB658 File Offset: 0x000C9858
			public unsafe static Func<int, int> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B50 RID: 31568
			// (get) Token: 0x06018121 RID: 98593 RVA: 0x005AA1A4 File Offset: 0x005A83A4
			// (set) Token: 0x06018122 RID: 98594 RVA: 0x000CB66A File Offset: 0x000C986A
			public unsafe static Func<int, int> __9__31_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B51 RID: 31569
			// (get) Token: 0x06018123 RID: 98595 RVA: 0x005AA1CC File Offset: 0x005A83CC
			// (set) Token: 0x06018124 RID: 98596 RVA: 0x000CB67C File Offset: 0x000C987C
			public unsafe static Func<int, int> __9__31_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B52 RID: 31570
			// (get) Token: 0x06018125 RID: 98597 RVA: 0x005AA1F4 File Offset: 0x005A83F4
			// (set) Token: 0x06018126 RID: 98598 RVA: 0x000CB68E File Offset: 0x000C988E
			public unsafe static Func<int, int> __9__31_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV05.__c.NativeFieldInfoPtr___9__31_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F912 RID: 63762
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F913 RID: 63763
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400F914 RID: 63764
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x0400F915 RID: 63765
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x0400F916 RID: 63766
			private static readonly IntPtr NativeFieldInfoPtr___9__30_3;

			// Token: 0x0400F917 RID: 63767
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400F918 RID: 63768
			private static readonly IntPtr NativeFieldInfoPtr___9__31_1;

			// Token: 0x0400F919 RID: 63769
			private static readonly IntPtr NativeFieldInfoPtr___9__31_2;

			// Token: 0x0400F91A RID: 63770
			private static readonly IntPtr NativeFieldInfoPtr___9__31_3;

			// Token: 0x0400F91B RID: 63771
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F91C RID: 63772
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_0_Internal_Int32_Int32_0;

			// Token: 0x0400F91D RID: 63773
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_1_Internal_Int32_Int32_0;

			// Token: 0x0400F91E RID: 63774
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_2_Internal_Int32_Int32_0;

			// Token: 0x0400F91F RID: 63775
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__30_3_Internal_Int32_Int32_0;

			// Token: 0x0400F920 RID: 63776
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_0_Internal_Int32_Int32_0;

			// Token: 0x0400F921 RID: 63777
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_1_Internal_Int32_Int32_0;

			// Token: 0x0400F922 RID: 63778
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_2_Internal_Int32_Int32_0;

			// Token: 0x0400F923 RID: 63779
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__31_3_Internal_Int32_Int32_0;
		}
	}
}
