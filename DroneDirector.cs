using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Drone.Cloud;
using Il2CppMonomiPark.SlimeRancher.Drone.Productivity;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE3 RID: 3043
	public class DroneDirector : MonoBehaviour
	{
		// Token: 0x0600F7F9 RID: 63481 RVA: 0x003FE7F0 File Offset: 0x003FC9F0
		// Note: this type is marked as 'beforefieldinit'.
		static DroneDirector()
		{
			Il2CppClassPointerStore<DroneDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr);
			DroneDirector.NativeFieldInfoPtr__ranchDroneIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_ranchDroneIdent");
			DroneDirector.NativeFieldInfoPtr__explorerDroneIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_explorerDroneIdent");
			DroneDirector.NativeFieldInfoPtr__componentAcqDroneIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_componentAcqDroneIdent");
			DroneDirector.NativeFieldInfoPtr_EnergyDepletedPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "EnergyDepletedPerHour");
			DroneDirector.NativeFieldInfoPtr_StartEnergyInHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "StartEnergyInHours");
			DroneDirector.NativeFieldInfoPtr__dronePlacedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_dronePlacedEvent");
			DroneDirector.NativeFieldInfoPtr__quantumCloudStackLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_quantumCloudStackLimit");
			DroneDirector.NativeFieldInfoPtr__quantumCloudStorableTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_quantumCloudStorableTypes");
			DroneDirector.NativeFieldInfoPtr__droneAudioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_droneAudioMetadata");
			DroneDirector.NativeFieldInfoPtr__explorerDroneConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_explorerDroneConfig");
			DroneDirector.NativeFieldInfoPtr__droneStationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_droneStationType");
			DroneDirector.NativeFieldInfoPtr__droneTaskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_droneTaskConfig");
			DroneDirector.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_model");
			DroneDirector.NativeFieldInfoPtr__componentAcqDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_componentAcqDrones");
			DroneDirector.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_timeDir");
			DroneDirector.NativeFieldInfoPtr__gameModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_gameModel");
			DroneDirector.NativeFieldInfoPtr__sessionFuelSpentCountRancher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionFuelSpentCountRancher");
			DroneDirector.NativeFieldInfoPtr__sessionFuelSpentCountExplorer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionFuelSpentCountExplorer");
			DroneDirector.NativeFieldInfoPtr__sessionSoldCountRancher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionSoldCountRancher");
			DroneDirector.NativeFieldInfoPtr__sessionSoldCountCloud = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionSoldCountCloud");
			DroneDirector.NativeFieldInfoPtr__sessionRefinedCountRancher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionRefinedCountRancher");
			DroneDirector.NativeFieldInfoPtr__sessionRefinedCountCloud = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionRefinedCountCloud");
			DroneDirector.NativeFieldInfoPtr__sessionQuantumCloudAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_sessionQuantumCloudAdded");
			DroneDirector.NativeFieldInfoPtr__explorerDroneLootTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "_explorerDroneLootTable");
			DroneDirector.NativeFieldInfoPtr_OnDroneRegistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "OnDroneRegistered");
			DroneDirector.NativeFieldInfoPtr_OnDroneDeregistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "OnDroneDeregistered");
			DroneDirector.NativeMethodInfoPtr_get_ExplorerDroneConfig_Public_get_ExplorerDroneConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693759);
			DroneDirector.NativeMethodInfoPtr_get_DroneAudioMetadata_Public_get_RanchDroneAudioMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693760);
			DroneDirector.NativeMethodInfoPtr_ResetStaticStateBetweenRuns_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693761);
			DroneDirector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693762);
			DroneDirector.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693763);
			DroneDirector.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693764);
			DroneDirector.NativeMethodInfoPtr_GetExplorerLootTypeConfig_Public_LootTableEntry_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693765);
			DroneDirector.NativeMethodInfoPtr_TrackFuelSpent_Public_Void_DroneType_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693766);
			DroneDirector.NativeMethodInfoPtr_TrackSoldCount_Public_Void_SoldSource_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693767);
			DroneDirector.NativeMethodInfoPtr_TrackRefinedCount_Public_Void_SoldSource_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693768);
			DroneDirector.NativeMethodInfoPtr_TrackQuantumCloudAdded_Public_Void_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693769);
			DroneDirector.NativeMethodInfoPtr_SendSessionEndAnalyticsEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693770);
			DroneDirector.NativeMethodInfoPtr_SendDroneStatusAnalyticsEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693771);
			DroneDirector.NativeMethodInfoPtr_SendDroneStatusAnalyticsEvent_Private_Void_DroneType_SceneGroup_List_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693772);
			DroneDirector.NativeMethodInfoPtr_SendDroneFuelSpentAnalyticsEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693773);
			DroneDirector.NativeMethodInfoPtr_SendDroneSoldCountAnalyticsEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693774);
			DroneDirector.NativeMethodInfoPtr_SendDroneRefinedAnalyticsEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693775);
			DroneDirector.NativeMethodInfoPtr_SendQuantumCloudAddedAnalyticsEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693776);
			DroneDirector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_DroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693777);
			DroneDirector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_DroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693778);
			DroneDirector.NativeMethodInfoPtr_get_EventStore_Public_get_IEventStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693779);
			DroneDirector.NativeMethodInfoPtr_NotifyDroneJustPlaced_Public_Void_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693780);
			DroneDirector.NativeMethodInfoPtr_RegisterRanchDroneStation_Public_RanchDroneModel_DroneStationGadgetModel_GameObject_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693781);
			DroneDirector.NativeMethodInfoPtr_RegisterExplorerDroneStation_Public_ExplorerDroneModel_DroneStationGadgetModel_GameObject_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693782);
			DroneDirector.NativeMethodInfoPtr_GetStationAreaResources_Public_Dictionary_2_IdentifiableType_Int32_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693783);
			DroneDirector.NativeMethodInfoPtr_SpawnComponentAcqDrone_Public_ComponentAcqDrone_String_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693784);
			DroneDirector.NativeMethodInfoPtr_InstantiateComponentAcqDroneFromModel_Public_GameObject_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693785);
			DroneDirector.NativeMethodInfoPtr_DeregisterRanchDroneStation_Public_Void_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693786);
			DroneDirector.NativeMethodInfoPtr_DeregisterExplorerDroneStation_Public_Void_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693787);
			DroneDirector.NativeMethodInfoPtr_DeregisterComponentAcqDrone_Public_Void_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693788);
			DroneDirector.NativeMethodInfoPtr_RegisterToModel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693789);
			DroneDirector.NativeMethodInfoPtr_GetCloudModel_Public_DroneCloudModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693790);
			DroneDirector.NativeMethodInfoPtr_GetDroneTaskConfig_Public_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693791);
			DroneDirector.NativeMethodInfoPtr_GetAllDroneStations_Public_IEnumerable_1_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693792);
			DroneDirector.NativeMethodInfoPtr_GetComponentAcqDrone_Public_ComponentAcqDrone_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693793);
			DroneDirector.NativeMethodInfoPtr_GetCurrEnergy_Public_Single_DroneStationGadgetModel_TimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693794);
			DroneDirector.NativeMethodInfoPtr_GatherStationDronePairs_Public_IEnumerable_1_StationDroneModelPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693795);
			DroneDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, 100693796);
		}

		// Token: 0x17004FFC RID: 20476
		// (get) Token: 0x0600F7FA RID: 63482 RVA: 0x003FED20 File Offset: 0x003FCF20
		public unsafe ExplorerDroneConfig ExplorerDroneConfig
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_get_ExplorerDroneConfig_Public_get_ExplorerDroneConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneConfig>(intPtr3) : null;
			}
		}

		// Token: 0x17004FFD RID: 20477
		// (get) Token: 0x0600F7FB RID: 63483 RVA: 0x003FED60 File Offset: 0x003FCF60
		public unsafe RanchDroneAudioMetadata DroneAudioMetadata
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_get_DroneAudioMetadata_Public_get_RanchDroneAudioMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneAudioMetadata>(intPtr3) : null;
			}
		}

		// Token: 0x0600F7FC RID: 63484 RVA: 0x003FEDA0 File Offset: 0x003FCFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315891, XrefRangeEnd = 315931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetStaticStateBetweenRuns()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_ResetStaticStateBetweenRuns_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7FD RID: 63485 RVA: 0x003FEDC8 File Offset: 0x003FCFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315931, XrefRangeEnd = 315967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7FE RID: 63486 RVA: 0x003FEDFC File Offset: 0x003FCFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315967, XrefRangeEnd = 315990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7FF RID: 63487 RVA: 0x003FEE30 File Offset: 0x003FD030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315990, XrefRangeEnd = 316006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F800 RID: 63488 RVA: 0x003FEE64 File Offset: 0x003FD064
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 316015, RefRangeEnd = 316019, XrefRangeStart = 316006, XrefRangeEnd = 316015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneConfig.LootTableEntry GetExplorerLootTypeConfig(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetExplorerLootTypeConfig_Public_LootTableEntry_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new ExplorerDroneConfig.LootTableEntry(pointer);
		}

		// Token: 0x0600F801 RID: 63489 RVA: 0x003FEEAC File Offset: 0x003FD0AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316019, XrefRangeEnd = 316043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackFuelSpent(DroneType droneType, IdentifiableType id, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_TrackFuelSpent_Public_Void_DroneType_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F802 RID: 63490 RVA: 0x003FEF0C File Offset: 0x003FD10C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 316067, RefRangeEnd = 316073, XrefRangeStart = 316043, XrefRangeEnd = 316067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackSoldCount(DroneDirector.SoldSource soldSource, IdentifiableType id, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref soldSource;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_TrackSoldCount_Public_Void_SoldSource_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F803 RID: 63491 RVA: 0x003FEF6C File Offset: 0x003FD16C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316097, RefRangeEnd = 316099, XrefRangeStart = 316073, XrefRangeEnd = 316097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackRefinedCount(DroneDirector.SoldSource soldSource, IdentifiableType id, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref soldSource;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_TrackRefinedCount_Public_Void_SoldSource_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F804 RID: 63492 RVA: 0x003FEFCC File Offset: 0x003FD1CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316116, RefRangeEnd = 316117, XrefRangeStart = 316099, XrefRangeEnd = 316116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackQuantumCloudAdded(IdentifiableType id, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_TrackQuantumCloudAdded_Public_Void_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F805 RID: 63493 RVA: 0x003FF01C File Offset: 0x003FD21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316117, XrefRangeEnd = 316122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendSessionEndAnalyticsEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendSessionEndAnalyticsEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F806 RID: 63494 RVA: 0x003FF050 File Offset: 0x003FD250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316207, RefRangeEnd = 316208, XrefRangeStart = 316122, XrefRangeEnd = 316207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDroneStatusAnalyticsEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendDroneStatusAnalyticsEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F807 RID: 63495 RVA: 0x003FF084 File Offset: 0x003FD284
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316231, RefRangeEnd = 316233, XrefRangeStart = 316208, XrefRangeEnd = 316231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDroneStatusAnalyticsEvent(DroneType droneType, SceneGroup sceneGroup, List<float> fuelValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fuelValues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendDroneStatusAnalyticsEvent_Private_Void_DroneType_SceneGroup_List_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F808 RID: 63496 RVA: 0x003FF0E8 File Offset: 0x003FD2E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316284, RefRangeEnd = 316285, XrefRangeStart = 316233, XrefRangeEnd = 316284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDroneFuelSpentAnalyticsEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendDroneFuelSpentAnalyticsEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F809 RID: 63497 RVA: 0x003FF11C File Offset: 0x003FD31C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316336, RefRangeEnd = 316337, XrefRangeStart = 316285, XrefRangeEnd = 316336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDroneSoldCountAnalyticsEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendDroneSoldCountAnalyticsEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F80A RID: 63498 RVA: 0x003FF150 File Offset: 0x003FD350
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316388, RefRangeEnd = 316389, XrefRangeStart = 316337, XrefRangeEnd = 316388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDroneRefinedAnalyticsEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendDroneRefinedAnalyticsEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F80B RID: 63499 RVA: 0x003FF184 File Offset: 0x003FD384
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316416, RefRangeEnd = 316417, XrefRangeStart = 316389, XrefRangeEnd = 316416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendQuantumCloudAddedAnalyticsEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SendQuantumCloudAddedAnalyticsEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F80C RID: 63500 RVA: 0x003FF1B8 File Offset: 0x003FD3B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316417, XrefRangeEnd = 316418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(DroneModel droneModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_DroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F80D RID: 63501 RVA: 0x003FF1FC File Offset: 0x003FD3FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316418, XrefRangeEnd = 316443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(DroneModel droneModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_DroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004FFE RID: 20478
		// (get) Token: 0x0600F80E RID: 63502 RVA: 0x003FF240 File Offset: 0x003FD440
		public unsafe IEventStore EventStore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 316443, RefRangeEnd = 316445, XrefRangeStart = 316443, XrefRangeEnd = 316443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_get_EventStore_Public_get_IEventStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventStore>(intPtr3) : null;
			}
		}

		// Token: 0x0600F80F RID: 63503 RVA: 0x003FF280 File Offset: 0x003FD480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316445, XrefRangeEnd = 316449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyDroneJustPlaced(DroneType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_NotifyDroneJustPlaced_Public_Void_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F810 RID: 63504 RVA: 0x003FF2C0 File Offset: 0x003FD4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316449, XrefRangeEnd = 316452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneModel RegisterRanchDroneStation(DroneStationGadgetModel stationModel, GameObject stationObject, Vector3 spawnPos, Quaternion spawnRot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnRot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_RegisterRanchDroneStation_Public_RanchDroneModel_DroneStationGadgetModel_GameObject_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr3) : null;
		}

		// Token: 0x0600F811 RID: 63505 RVA: 0x003FF340 File Offset: 0x003FD540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316452, XrefRangeEnd = 316460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneModel RegisterExplorerDroneStation(DroneStationGadgetModel stationModel, GameObject stationObject, Vector3 spawnPos, Quaternion spawnRot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnRot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_RegisterExplorerDroneStation_Public_ExplorerDroneModel_DroneStationGadgetModel_GameObject_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr3) : null;
		}

		// Token: 0x0600F812 RID: 63506 RVA: 0x003FF3C0 File Offset: 0x003FD5C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 316527, RefRangeEnd = 316533, XrefRangeStart = 316460, XrefRangeEnd = 316527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<IdentifiableType, int> GetStationAreaResources(DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetStationAreaResources_Public_Dictionary_2_IdentifiableType_Int32_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr3) : null;
		}

		// Token: 0x0600F813 RID: 63507 RVA: 0x003FF410 File Offset: 0x003FD610
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316550, RefRangeEnd = 316552, XrefRangeStart = 316533, XrefRangeEnd = 316550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDrone SpawnComponentAcqDrone(string spawnerId, SceneGroup sceneGroup, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spawnerId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_SpawnComponentAcqDrone_Public_ComponentAcqDrone_String_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComponentAcqDrone>(intPtr3) : null;
		}

		// Token: 0x0600F814 RID: 63508 RVA: 0x003FF490 File Offset: 0x003FD690
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316561, RefRangeEnd = 316562, XrefRangeStart = 316552, XrefRangeEnd = 316561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject InstantiateComponentAcqDroneFromModel(ComponentAcqDroneModel droneModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_InstantiateComponentAcqDroneFromModel_Public_GameObject_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600F815 RID: 63509 RVA: 0x003FF4E0 File Offset: 0x003FD6E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316562, XrefRangeEnd = 316564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterRanchDroneStation(DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_DeregisterRanchDroneStation_Public_Void_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F816 RID: 63510 RVA: 0x003FF524 File Offset: 0x003FD724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316564, XrefRangeEnd = 316566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterExplorerDroneStation(DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_DeregisterExplorerDroneStation_Public_Void_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F817 RID: 63511 RVA: 0x003FF568 File Offset: 0x003FD768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316566, XrefRangeEnd = 316568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterComponentAcqDrone(ComponentAcqDroneModel droneModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_DeregisterComponentAcqDrone_Public_Void_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F818 RID: 63512 RVA: 0x003FF5AC File Offset: 0x003FD7AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316573, RefRangeEnd = 316574, XrefRangeStart = 316568, XrefRangeEnd = 316573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterToModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_RegisterToModel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F819 RID: 63513 RVA: 0x003FF5E0 File Offset: 0x003FD7E0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 316574, RefRangeEnd = 316578, XrefRangeStart = 316574, XrefRangeEnd = 316574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudModel GetCloudModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetCloudModel_Public_DroneCloudModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr3) : null;
		}

		// Token: 0x0600F81A RID: 63514 RVA: 0x003FF620 File Offset: 0x003FD820
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 46230, RefRangeEnd = 46231, XrefRangeStart = 46230, XrefRangeEnd = 46231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskConfig GetDroneTaskConfig()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetDroneTaskConfig_Public_DroneTaskConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr3) : null;
		}

		// Token: 0x0600F81B RID: 63515 RVA: 0x003FF660 File Offset: 0x003FD860
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316583, RefRangeEnd = 316585, XrefRangeStart = 316578, XrefRangeEnd = 316583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<DroneStationGadgetModel> GetAllDroneStations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetAllDroneStations_Public_IEnumerable_1_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneStationGadgetModel>>(intPtr3) : null;
		}

		// Token: 0x0600F81C RID: 63516 RVA: 0x003FF6A0 File Offset: 0x003FD8A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316585, XrefRangeEnd = 316600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDrone GetComponentAcqDrone(string spawnerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spawnerId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetComponentAcqDrone_Public_ComponentAcqDrone_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComponentAcqDrone>(intPtr3) : null;
		}

		// Token: 0x0600F81D RID: 63517 RVA: 0x003FF6F0 File Offset: 0x003FD8F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 316602, RefRangeEnd = 316607, XrefRangeStart = 316600, XrefRangeEnd = 316602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetCurrEnergy(DroneStationGadgetModel model, TimeDirector timeDirector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GetCurrEnergy_Public_Single_DroneStationGadgetModel_TimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F81E RID: 63518 RVA: 0x003FF750 File Offset: 0x003FD950
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316613, RefRangeEnd = 316615, XrefRangeStart = 316607, XrefRangeEnd = 316613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<DroneDirector.StationDroneModelPair> GatherStationDronePairs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr_GatherStationDronePairs_Public_IEnumerable_1_StationDroneModelPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneDirector.StationDroneModelPair>>(intPtr3) : null;
		}

		// Token: 0x0600F81F RID: 63519 RVA: 0x003FF790 File Offset: 0x003FD990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316615, XrefRangeEnd = 316630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F820 RID: 63520 RVA: 0x0008528B File Offset: 0x0008348B
		public DroneDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FE2 RID: 20450
		// (get) Token: 0x0600F821 RID: 63521 RVA: 0x003FF7CC File Offset: 0x003FD9CC
		// (set) Token: 0x0600F822 RID: 63522 RVA: 0x00085294 File Offset: 0x00083494
		public unsafe IdentifiableType _ranchDroneIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__ranchDroneIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__ranchDroneIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FE3 RID: 20451
		// (get) Token: 0x0600F823 RID: 63523 RVA: 0x003FF7FC File Offset: 0x003FD9FC
		// (set) Token: 0x0600F824 RID: 63524 RVA: 0x000852B3 File Offset: 0x000834B3
		public unsafe IdentifiableType _explorerDroneIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__explorerDroneIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__explorerDroneIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FE4 RID: 20452
		// (get) Token: 0x0600F825 RID: 63525 RVA: 0x003FF82C File Offset: 0x003FDA2C
		// (set) Token: 0x0600F826 RID: 63526 RVA: 0x000852D2 File Offset: 0x000834D2
		public unsafe IdentifiableType _componentAcqDroneIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__componentAcqDroneIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__componentAcqDroneIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FE5 RID: 20453
		// (get) Token: 0x0600F827 RID: 63527 RVA: 0x003FF85C File Offset: 0x003FDA5C
		// (set) Token: 0x0600F828 RID: 63528 RVA: 0x000852F1 File Offset: 0x000834F1
		public unsafe float EnergyDepletedPerHour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_EnergyDepletedPerHour);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_EnergyDepletedPerHour)) = value;
			}
		}

		// Token: 0x17004FE6 RID: 20454
		// (get) Token: 0x0600F829 RID: 63529 RVA: 0x003FF884 File Offset: 0x003FDA84
		// (set) Token: 0x0600F82A RID: 63530 RVA: 0x0008530C File Offset: 0x0008350C
		public unsafe float StartEnergyInHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_StartEnergyInHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_StartEnergyInHours)) = value;
			}
		}

		// Token: 0x17004FE7 RID: 20455
		// (get) Token: 0x0600F82B RID: 63531 RVA: 0x003FF8AC File Offset: 0x003FDAAC
		// (set) Token: 0x0600F82C RID: 63532 RVA: 0x00085327 File Offset: 0x00083527
		public unsafe QuantumDroneTypeEventProducer _dronePlacedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__dronePlacedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneTypeEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__dronePlacedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FE8 RID: 20456
		// (get) Token: 0x0600F82D RID: 63533 RVA: 0x003FF8DC File Offset: 0x003FDADC
		// (set) Token: 0x0600F82E RID: 63534 RVA: 0x00085346 File Offset: 0x00083546
		public unsafe int _quantumCloudStackLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__quantumCloudStackLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__quantumCloudStackLimit)) = value;
			}
		}

		// Token: 0x17004FE9 RID: 20457
		// (get) Token: 0x0600F82F RID: 63535 RVA: 0x003FF904 File Offset: 0x003FDB04
		// (set) Token: 0x0600F830 RID: 63536 RVA: 0x00085361 File Offset: 0x00083561
		public unsafe IdentifiableTypeGroup _quantumCloudStorableTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__quantumCloudStorableTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__quantumCloudStorableTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FEA RID: 20458
		// (get) Token: 0x0600F831 RID: 63537 RVA: 0x003FF934 File Offset: 0x003FDB34
		// (set) Token: 0x0600F832 RID: 63538 RVA: 0x00085380 File Offset: 0x00083580
		public unsafe RanchDroneAudioMetadata _droneAudioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__droneAudioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__droneAudioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FEB RID: 20459
		// (get) Token: 0x0600F833 RID: 63539 RVA: 0x003FF964 File Offset: 0x003FDB64
		// (set) Token: 0x0600F834 RID: 63540 RVA: 0x0008539F File Offset: 0x0008359F
		public unsafe ExplorerDroneConfig _explorerDroneConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__explorerDroneConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__explorerDroneConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FEC RID: 20460
		// (get) Token: 0x0600F835 RID: 63541 RVA: 0x003FF994 File Offset: 0x003FDB94
		// (set) Token: 0x0600F836 RID: 63542 RVA: 0x000853BE File Offset: 0x000835BE
		public unsafe IdentifiableType _droneStationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__droneStationType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__droneStationType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FED RID: 20461
		// (get) Token: 0x0600F837 RID: 63543 RVA: 0x003FF9C4 File Offset: 0x003FDBC4
		// (set) Token: 0x0600F838 RID: 63544 RVA: 0x000853DD File Offset: 0x000835DD
		public unsafe DroneTaskConfig _droneTaskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__droneTaskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__droneTaskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FEE RID: 20462
		// (get) Token: 0x0600F839 RID: 63545 RVA: 0x003FF9F4 File Offset: 0x003FDBF4
		// (set) Token: 0x0600F83A RID: 63546 RVA: 0x000853FC File Offset: 0x000835FC
		public unsafe DroneModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FEF RID: 20463
		// (get) Token: 0x0600F83B RID: 63547 RVA: 0x003FFA24 File Offset: 0x003FDC24
		// (set) Token: 0x0600F83C RID: 63548 RVA: 0x0008541B File Offset: 0x0008361B
		public unsafe List<ComponentAcqDrone> _componentAcqDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__componentAcqDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ComponentAcqDrone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__componentAcqDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF0 RID: 20464
		// (get) Token: 0x0600F83D RID: 63549 RVA: 0x003FFA54 File Offset: 0x003FDC54
		// (set) Token: 0x0600F83E RID: 63550 RVA: 0x0008543A File Offset: 0x0008363A
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF1 RID: 20465
		// (get) Token: 0x0600F83F RID: 63551 RVA: 0x003FFA84 File Offset: 0x003FDC84
		// (set) Token: 0x0600F840 RID: 63552 RVA: 0x00085459 File Offset: 0x00083659
		public unsafe GameModel _gameModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__gameModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__gameModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF2 RID: 20466
		// (get) Token: 0x0600F841 RID: 63553 RVA: 0x003FFAB4 File Offset: 0x003FDCB4
		// (set) Token: 0x0600F842 RID: 63554 RVA: 0x00085478 File Offset: 0x00083678
		public unsafe Dictionary<IdentifiableType, int> _sessionFuelSpentCountRancher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionFuelSpentCountRancher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionFuelSpentCountRancher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF3 RID: 20467
		// (get) Token: 0x0600F843 RID: 63555 RVA: 0x003FFAE4 File Offset: 0x003FDCE4
		// (set) Token: 0x0600F844 RID: 63556 RVA: 0x00085497 File Offset: 0x00083697
		public unsafe Dictionary<IdentifiableType, int> _sessionFuelSpentCountExplorer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionFuelSpentCountExplorer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionFuelSpentCountExplorer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF4 RID: 20468
		// (get) Token: 0x0600F845 RID: 63557 RVA: 0x003FFB14 File Offset: 0x003FDD14
		// (set) Token: 0x0600F846 RID: 63558 RVA: 0x000854B6 File Offset: 0x000836B6
		public unsafe Dictionary<IdentifiableType, int> _sessionSoldCountRancher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionSoldCountRancher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionSoldCountRancher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF5 RID: 20469
		// (get) Token: 0x0600F847 RID: 63559 RVA: 0x003FFB44 File Offset: 0x003FDD44
		// (set) Token: 0x0600F848 RID: 63560 RVA: 0x000854D5 File Offset: 0x000836D5
		public unsafe Dictionary<IdentifiableType, int> _sessionSoldCountCloud
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionSoldCountCloud);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionSoldCountCloud), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF6 RID: 20470
		// (get) Token: 0x0600F849 RID: 63561 RVA: 0x003FFB74 File Offset: 0x003FDD74
		// (set) Token: 0x0600F84A RID: 63562 RVA: 0x000854F4 File Offset: 0x000836F4
		public unsafe Dictionary<IdentifiableType, int> _sessionRefinedCountRancher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionRefinedCountRancher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionRefinedCountRancher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF7 RID: 20471
		// (get) Token: 0x0600F84B RID: 63563 RVA: 0x003FFBA4 File Offset: 0x003FDDA4
		// (set) Token: 0x0600F84C RID: 63564 RVA: 0x00085513 File Offset: 0x00083713
		public unsafe Dictionary<IdentifiableType, int> _sessionRefinedCountCloud
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionRefinedCountCloud);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionRefinedCountCloud), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF8 RID: 20472
		// (get) Token: 0x0600F84D RID: 63565 RVA: 0x003FFBD4 File Offset: 0x003FDDD4
		// (set) Token: 0x0600F84E RID: 63566 RVA: 0x00085532 File Offset: 0x00083732
		public unsafe Dictionary<IdentifiableType, int> _sessionQuantumCloudAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionQuantumCloudAdded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__sessionQuantumCloudAdded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FF9 RID: 20473
		// (get) Token: 0x0600F84F RID: 63567 RVA: 0x003FFC04 File Offset: 0x003FDE04
		// (set) Token: 0x0600F850 RID: 63568 RVA: 0x00085551 File Offset: 0x00083751
		public unsafe Dictionary<IdentifiableType, ExplorerDroneConfig.LootTableEntry> _explorerDroneLootTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__explorerDroneLootTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, ExplorerDroneConfig.LootTableEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr__explorerDroneLootTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FFA RID: 20474
		// (get) Token: 0x0600F851 RID: 63569 RVA: 0x003FFC34 File Offset: 0x003FDE34
		// (set) Token: 0x0600F852 RID: 63570 RVA: 0x00085570 File Offset: 0x00083770
		public unsafe DroneDirector.OnDroneRegisteredDelegate OnDroneRegistered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_OnDroneRegistered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector.OnDroneRegisteredDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_OnDroneRegistered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FFB RID: 20475
		// (get) Token: 0x0600F853 RID: 63571 RVA: 0x003FFC64 File Offset: 0x003FDE64
		// (set) Token: 0x0600F854 RID: 63572 RVA: 0x0008558F File Offset: 0x0008378F
		public unsafe DroneDirector.OnDroneDeregisteredDelegate OnDroneDeregistered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_OnDroneDeregistered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector.OnDroneDeregisteredDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.NativeFieldInfoPtr_OnDroneDeregistered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A0EA RID: 41194
		private static readonly IntPtr NativeFieldInfoPtr__ranchDroneIdent;

		// Token: 0x0400A0EB RID: 41195
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneIdent;

		// Token: 0x0400A0EC RID: 41196
		private static readonly IntPtr NativeFieldInfoPtr__componentAcqDroneIdent;

		// Token: 0x0400A0ED RID: 41197
		private static readonly IntPtr NativeFieldInfoPtr_EnergyDepletedPerHour;

		// Token: 0x0400A0EE RID: 41198
		private static readonly IntPtr NativeFieldInfoPtr_StartEnergyInHours;

		// Token: 0x0400A0EF RID: 41199
		private static readonly IntPtr NativeFieldInfoPtr__dronePlacedEvent;

		// Token: 0x0400A0F0 RID: 41200
		private static readonly IntPtr NativeFieldInfoPtr__quantumCloudStackLimit;

		// Token: 0x0400A0F1 RID: 41201
		private static readonly IntPtr NativeFieldInfoPtr__quantumCloudStorableTypes;

		// Token: 0x0400A0F2 RID: 41202
		private static readonly IntPtr NativeFieldInfoPtr__droneAudioMetadata;

		// Token: 0x0400A0F3 RID: 41203
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneConfig;

		// Token: 0x0400A0F4 RID: 41204
		private static readonly IntPtr NativeFieldInfoPtr__droneStationType;

		// Token: 0x0400A0F5 RID: 41205
		private static readonly IntPtr NativeFieldInfoPtr__droneTaskConfig;

		// Token: 0x0400A0F6 RID: 41206
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A0F7 RID: 41207
		private static readonly IntPtr NativeFieldInfoPtr__componentAcqDrones;

		// Token: 0x0400A0F8 RID: 41208
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A0F9 RID: 41209
		private static readonly IntPtr NativeFieldInfoPtr__gameModel;

		// Token: 0x0400A0FA RID: 41210
		private static readonly IntPtr NativeFieldInfoPtr__sessionFuelSpentCountRancher;

		// Token: 0x0400A0FB RID: 41211
		private static readonly IntPtr NativeFieldInfoPtr__sessionFuelSpentCountExplorer;

		// Token: 0x0400A0FC RID: 41212
		private static readonly IntPtr NativeFieldInfoPtr__sessionSoldCountRancher;

		// Token: 0x0400A0FD RID: 41213
		private static readonly IntPtr NativeFieldInfoPtr__sessionSoldCountCloud;

		// Token: 0x0400A0FE RID: 41214
		private static readonly IntPtr NativeFieldInfoPtr__sessionRefinedCountRancher;

		// Token: 0x0400A0FF RID: 41215
		private static readonly IntPtr NativeFieldInfoPtr__sessionRefinedCountCloud;

		// Token: 0x0400A100 RID: 41216
		private static readonly IntPtr NativeFieldInfoPtr__sessionQuantumCloudAdded;

		// Token: 0x0400A101 RID: 41217
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneLootTable;

		// Token: 0x0400A102 RID: 41218
		private static readonly IntPtr NativeFieldInfoPtr_OnDroneRegistered;

		// Token: 0x0400A103 RID: 41219
		private static readonly IntPtr NativeFieldInfoPtr_OnDroneDeregistered;

		// Token: 0x0400A104 RID: 41220
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneConfig_Public_get_ExplorerDroneConfig_0;

		// Token: 0x0400A105 RID: 41221
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneAudioMetadata_Public_get_RanchDroneAudioMetadata_0;

		// Token: 0x0400A106 RID: 41222
		private static readonly IntPtr NativeMethodInfoPtr_ResetStaticStateBetweenRuns_Private_Static_Void_0;

		// Token: 0x0400A107 RID: 41223
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400A108 RID: 41224
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A109 RID: 41225
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A10A RID: 41226
		private static readonly IntPtr NativeMethodInfoPtr_GetExplorerLootTypeConfig_Public_LootTableEntry_IdentifiableType_0;

		// Token: 0x0400A10B RID: 41227
		private static readonly IntPtr NativeMethodInfoPtr_TrackFuelSpent_Public_Void_DroneType_IdentifiableType_Int32_0;

		// Token: 0x0400A10C RID: 41228
		private static readonly IntPtr NativeMethodInfoPtr_TrackSoldCount_Public_Void_SoldSource_IdentifiableType_Int32_0;

		// Token: 0x0400A10D RID: 41229
		private static readonly IntPtr NativeMethodInfoPtr_TrackRefinedCount_Public_Void_SoldSource_IdentifiableType_Int32_0;

		// Token: 0x0400A10E RID: 41230
		private static readonly IntPtr NativeMethodInfoPtr_TrackQuantumCloudAdded_Public_Void_IdentifiableType_Int32_0;

		// Token: 0x0400A10F RID: 41231
		private static readonly IntPtr NativeMethodInfoPtr_SendSessionEndAnalyticsEvents_Private_Void_0;

		// Token: 0x0400A110 RID: 41232
		private static readonly IntPtr NativeMethodInfoPtr_SendDroneStatusAnalyticsEvents_Private_Void_0;

		// Token: 0x0400A111 RID: 41233
		private static readonly IntPtr NativeMethodInfoPtr_SendDroneStatusAnalyticsEvent_Private_Void_DroneType_SceneGroup_List_1_Single_0;

		// Token: 0x0400A112 RID: 41234
		private static readonly IntPtr NativeMethodInfoPtr_SendDroneFuelSpentAnalyticsEvents_Private_Void_0;

		// Token: 0x0400A113 RID: 41235
		private static readonly IntPtr NativeMethodInfoPtr_SendDroneSoldCountAnalyticsEvents_Private_Void_0;

		// Token: 0x0400A114 RID: 41236
		private static readonly IntPtr NativeMethodInfoPtr_SendDroneRefinedAnalyticsEvents_Private_Void_0;

		// Token: 0x0400A115 RID: 41237
		private static readonly IntPtr NativeMethodInfoPtr_SendQuantumCloudAddedAnalyticsEvents_Private_Void_0;

		// Token: 0x0400A116 RID: 41238
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_DroneModel_0;

		// Token: 0x0400A117 RID: 41239
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_DroneModel_0;

		// Token: 0x0400A118 RID: 41240
		private static readonly IntPtr NativeMethodInfoPtr_get_EventStore_Public_get_IEventStore_0;

		// Token: 0x0400A119 RID: 41241
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDroneJustPlaced_Public_Void_DroneType_0;

		// Token: 0x0400A11A RID: 41242
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRanchDroneStation_Public_RanchDroneModel_DroneStationGadgetModel_GameObject_Vector3_Quaternion_0;

		// Token: 0x0400A11B RID: 41243
		private static readonly IntPtr NativeMethodInfoPtr_RegisterExplorerDroneStation_Public_ExplorerDroneModel_DroneStationGadgetModel_GameObject_Vector3_Quaternion_0;

		// Token: 0x0400A11C RID: 41244
		private static readonly IntPtr NativeMethodInfoPtr_GetStationAreaResources_Public_Dictionary_2_IdentifiableType_Int32_DroneStationGadgetModel_0;

		// Token: 0x0400A11D RID: 41245
		private static readonly IntPtr NativeMethodInfoPtr_SpawnComponentAcqDrone_Public_ComponentAcqDrone_String_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400A11E RID: 41246
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateComponentAcqDroneFromModel_Public_GameObject_ComponentAcqDroneModel_0;

		// Token: 0x0400A11F RID: 41247
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterRanchDroneStation_Public_Void_DroneStationGadgetModel_0;

		// Token: 0x0400A120 RID: 41248
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterExplorerDroneStation_Public_Void_DroneStationGadgetModel_0;

		// Token: 0x0400A121 RID: 41249
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterComponentAcqDrone_Public_Void_ComponentAcqDroneModel_0;

		// Token: 0x0400A122 RID: 41250
		private static readonly IntPtr NativeMethodInfoPtr_RegisterToModel_Public_Void_0;

		// Token: 0x0400A123 RID: 41251
		private static readonly IntPtr NativeMethodInfoPtr_GetCloudModel_Public_DroneCloudModel_0;

		// Token: 0x0400A124 RID: 41252
		private static readonly IntPtr NativeMethodInfoPtr_GetDroneTaskConfig_Public_DroneTaskConfig_0;

		// Token: 0x0400A125 RID: 41253
		private static readonly IntPtr NativeMethodInfoPtr_GetAllDroneStations_Public_IEnumerable_1_DroneStationGadgetModel_0;

		// Token: 0x0400A126 RID: 41254
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentAcqDrone_Public_ComponentAcqDrone_String_0;

		// Token: 0x0400A127 RID: 41255
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrEnergy_Public_Single_DroneStationGadgetModel_TimeDirector_0;

		// Token: 0x0400A128 RID: 41256
		private static readonly IntPtr NativeMethodInfoPtr_GatherStationDronePairs_Public_IEnumerable_1_StationDroneModelPair_0;

		// Token: 0x0400A129 RID: 41257
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001777 RID: 6007
		[OriginalName("Assembly-CSharp.dll", "", "SoldSource")]
		public enum SoldSource
		{
			// Token: 0x0401043F RID: 66623
			RANCHER_DRONE,
			// Token: 0x04010440 RID: 66624
			QUANTUM_CLOUD
		}

		// Token: 0x02001778 RID: 6008
		public sealed class OnDroneRegisteredDelegate : MulticastDelegate
		{
			// Token: 0x060192B9 RID: 103097 RVA: 0x005E1828 File Offset: 0x005DFA28
			// Note: this type is marked as 'beforefieldinit'.
			static OnDroneRegisteredDelegate()
			{
				Il2CppClassPointerStore<DroneDirector.OnDroneRegisteredDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "OnDroneRegisteredDelegate");
				DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneRegisteredDelegate>.NativeClassPtr, 100693797);
				DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneRegisteredDelegate>.NativeClassPtr, 100693798);
				DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneType_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneRegisteredDelegate>.NativeClassPtr, 100693799);
				DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneRegisteredDelegate>.NativeClassPtr, 100693800);
			}

			// Token: 0x060192BA RID: 103098 RVA: 0x005E189C File Offset: 0x005DFA9C
			[CallerCount(260)]
			[CachedScanResults(RefRangeStart = 92478, RefRangeEnd = 92738, XrefRangeStart = 92478, XrefRangeEnd = 92738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDroneRegisteredDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector.OnDroneRegisteredDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192BB RID: 103099 RVA: 0x005E18F8 File Offset: 0x005DFAF8
			[CallerCount(0)]
			public unsafe void Invoke(DroneType type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192BC RID: 103100 RVA: 0x005E1938 File Offset: 0x005DFB38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315827, XrefRangeEnd = 315831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(DroneType type, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref type;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneType_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060192BD RID: 103101 RVA: 0x005E19A8 File Offset: 0x005DFBA8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneRegisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192BE RID: 103102 RVA: 0x000D286C File Offset: 0x000D0A6C
			public OnDroneRegisteredDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060192BF RID: 103103 RVA: 0x000D2875 File Offset: 0x000D0A75
			public static implicit operator DroneDirector.OnDroneRegisteredDelegate(Action<DroneType> A_0)
			{
				return DelegateSupport.ConvertDelegate<DroneDirector.OnDroneRegisteredDelegate>(A_0);
			}

			// Token: 0x060192C0 RID: 103104 RVA: 0x000D287D File Offset: 0x000D0A7D
			public static DroneDirector.OnDroneRegisteredDelegate operator +(DroneDirector.OnDroneRegisteredDelegate A_0, DroneDirector.OnDroneRegisteredDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DroneDirector.OnDroneRegisteredDelegate>();
			}

			// Token: 0x060192C1 RID: 103105 RVA: 0x000D288B File Offset: 0x000D0A8B
			public static DroneDirector.OnDroneRegisteredDelegate operator -(DroneDirector.OnDroneRegisteredDelegate A_0, DroneDirector.OnDroneRegisteredDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<DroneDirector.OnDroneRegisteredDelegate>();
				}
				return result;
			}

			// Token: 0x04010441 RID: 66625
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010442 RID: 66626
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneType_0;

			// Token: 0x04010443 RID: 66627
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneType_AsyncCallback_Object_0;

			// Token: 0x04010444 RID: 66628
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001779 RID: 6009
		public sealed class OnDroneDeregisteredDelegate : MulticastDelegate
		{
			// Token: 0x060192C2 RID: 103106 RVA: 0x005E19EC File Offset: 0x005DFBEC
			// Note: this type is marked as 'beforefieldinit'.
			static OnDroneDeregisteredDelegate()
			{
				Il2CppClassPointerStore<DroneDirector.OnDroneDeregisteredDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "OnDroneDeregisteredDelegate");
				DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneDeregisteredDelegate>.NativeClassPtr, 100693801);
				DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneDeregisteredDelegate>.NativeClassPtr, 100693802);
				DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneType_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneDeregisteredDelegate>.NativeClassPtr, 100693803);
				DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.OnDroneDeregisteredDelegate>.NativeClassPtr, 100693804);
			}

			// Token: 0x060192C3 RID: 103107 RVA: 0x005E1A60 File Offset: 0x005DFC60
			[CallerCount(260)]
			[CachedScanResults(RefRangeStart = 92478, RefRangeEnd = 92738, XrefRangeStart = 92478, XrefRangeEnd = 92738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDroneDeregisteredDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector.OnDroneDeregisteredDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192C4 RID: 103108 RVA: 0x005E1ABC File Offset: 0x005DFCBC
			[CallerCount(0)]
			public unsafe void Invoke(DroneType type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192C5 RID: 103109 RVA: 0x005E1AFC File Offset: 0x005DFCFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315831, XrefRangeEnd = 315835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(DroneType type, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref type;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneType_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060192C6 RID: 103110 RVA: 0x005E1B6C File Offset: 0x005DFD6C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.OnDroneDeregisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192C7 RID: 103111 RVA: 0x000D289C File Offset: 0x000D0A9C
			public OnDroneDeregisteredDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060192C8 RID: 103112 RVA: 0x000D28A5 File Offset: 0x000D0AA5
			public static implicit operator DroneDirector.OnDroneDeregisteredDelegate(Action<DroneType> A_0)
			{
				return DelegateSupport.ConvertDelegate<DroneDirector.OnDroneDeregisteredDelegate>(A_0);
			}

			// Token: 0x060192C9 RID: 103113 RVA: 0x000D28AD File Offset: 0x000D0AAD
			public static DroneDirector.OnDroneDeregisteredDelegate operator +(DroneDirector.OnDroneDeregisteredDelegate A_0, DroneDirector.OnDroneDeregisteredDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DroneDirector.OnDroneDeregisteredDelegate>();
			}

			// Token: 0x060192CA RID: 103114 RVA: 0x000D28BB File Offset: 0x000D0ABB
			public static DroneDirector.OnDroneDeregisteredDelegate operator -(DroneDirector.OnDroneDeregisteredDelegate A_0, DroneDirector.OnDroneDeregisteredDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<DroneDirector.OnDroneDeregisteredDelegate>();
				}
				return result;
			}

			// Token: 0x04010445 RID: 66629
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010446 RID: 66630
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneType_0;

			// Token: 0x04010447 RID: 66631
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneType_AsyncCallback_Object_0;

			// Token: 0x04010448 RID: 66632
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200177A RID: 6010
		public sealed class StationDroneModelPair : ValueType
		{
			// Token: 0x060192CB RID: 103115 RVA: 0x005E1BB0 File Offset: 0x005DFDB0
			// Note: this type is marked as 'beforefieldinit'.
			static StationDroneModelPair()
			{
				Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "StationDroneModelPair");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr);
				DroneDirector.StationDroneModelPair.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, "_stationModel");
				DroneDirector.StationDroneModelPair.NativeFieldInfoPtr__identifiableModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, "_identifiableModel");
				DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_DroneType_Public_get_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, 100693805);
				DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_StationModel_Public_get_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, 100693806);
				DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_RanchDroneModel_Public_get_RanchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, 100693807);
				DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_ExplorerDroneModel_Public_get_ExplorerDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, 100693808);
				DroneDirector.StationDroneModelPair.NativeMethodInfoPtr__ctor_Public_Void_DroneStationGadgetModel_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, 100693809);
			}

			// Token: 0x170080D5 RID: 32981
			// (get) Token: 0x060192CC RID: 103116 RVA: 0x005E1C68 File Offset: 0x005DFE68
			public unsafe DroneType DroneType
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 315835, RefRangeEnd = 315836, XrefRangeStart = 315835, XrefRangeEnd = 315835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_DroneType_Public_get_DroneType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170080D6 RID: 32982
			// (get) Token: 0x060192CD RID: 103117 RVA: 0x005E1CAC File Offset: 0x005DFEAC
			public unsafe DroneStationGadgetModel StationModel
			{
				[CallerCount(120)]
				[CachedScanResults(RefRangeStart = 29622, RefRangeEnd = 29742, XrefRangeStart = 29622, XrefRangeEnd = 29742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_StationModel_Public_get_DroneStationGadgetModel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr3) : null;
				}
			}

			// Token: 0x170080D7 RID: 32983
			// (get) Token: 0x060192CE RID: 103118 RVA: 0x005E1CF0 File Offset: 0x005DFEF0
			public unsafe RanchDroneModel RanchDroneModel
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315836, XrefRangeEnd = 315837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_RanchDroneModel_Public_get_RanchDroneModel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr3) : null;
				}
			}

			// Token: 0x170080D8 RID: 32984
			// (get) Token: 0x060192CF RID: 103119 RVA: 0x005E1D34 File Offset: 0x005DFF34
			public unsafe ExplorerDroneModel ExplorerDroneModel
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315837, XrefRangeEnd = 315838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.StationDroneModelPair.NativeMethodInfoPtr_get_ExplorerDroneModel_Public_get_ExplorerDroneModel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr3) : null;
				}
			}

			// Token: 0x060192D0 RID: 103120 RVA: 0x005E1D78 File Offset: 0x005DFF78
			[CallerCount(119)]
			[CachedScanResults(RefRangeStart = 31684, RefRangeEnd = 31803, XrefRangeStart = 31684, XrefRangeEnd = 31803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StationDroneModelPair(DroneStationGadgetModel stationModel, IdentifiableModel identifiableModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.StationDroneModelPair.NativeMethodInfoPtr__ctor_Public_Void_DroneStationGadgetModel_IdentifiableModel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192D1 RID: 103121 RVA: 0x000D28CC File Offset: 0x000D0ACC
			public StationDroneModelPair(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060192D2 RID: 103122 RVA: 0x000D28D5 File Offset: 0x000D0AD5
			public StationDroneModelPair() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr))
			{
			}

			// Token: 0x170080D3 RID: 32979
			// (get) Token: 0x060192D3 RID: 103123 RVA: 0x005E1DDC File Offset: 0x005DFFDC
			// (set) Token: 0x060192D4 RID: 103124 RVA: 0x000D28E7 File Offset: 0x000D0AE7
			public unsafe DroneStationGadgetModel _stationModel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.StationDroneModelPair.NativeFieldInfoPtr__stationModel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.StationDroneModelPair.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080D4 RID: 32980
			// (get) Token: 0x060192D5 RID: 103125 RVA: 0x005E1E0C File Offset: 0x005E000C
			// (set) Token: 0x060192D6 RID: 103126 RVA: 0x000D2906 File Offset: 0x000D0B06
			public unsafe IdentifiableModel _identifiableModel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.StationDroneModelPair.NativeFieldInfoPtr__identifiableModel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.StationDroneModelPair.NativeFieldInfoPtr__identifiableModel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010449 RID: 66633
			private static readonly IntPtr NativeFieldInfoPtr__stationModel;

			// Token: 0x0401044A RID: 66634
			private static readonly IntPtr NativeFieldInfoPtr__identifiableModel;

			// Token: 0x0401044B RID: 66635
			private static readonly IntPtr NativeMethodInfoPtr_get_DroneType_Public_get_DroneType_0;

			// Token: 0x0401044C RID: 66636
			private static readonly IntPtr NativeMethodInfoPtr_get_StationModel_Public_get_DroneStationGadgetModel_0;

			// Token: 0x0401044D RID: 66637
			private static readonly IntPtr NativeMethodInfoPtr_get_RanchDroneModel_Public_get_RanchDroneModel_0;

			// Token: 0x0401044E RID: 66638
			private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneModel_Public_get_ExplorerDroneModel_0;

			// Token: 0x0401044F RID: 66639
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneStationGadgetModel_IdentifiableModel_0;
		}

		// Token: 0x0200177B RID: 6011
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneDirector+<>c__DisplayClass67_0")]
		public sealed class __c__DisplayClass67_0 : Il2CppSystem.Object
		{
			// Token: 0x060192D7 RID: 103127 RVA: 0x005E1E3C File Offset: 0x005E003C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass67_0()
			{
				Il2CppClassPointerStore<DroneDirector.__c__DisplayClass67_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "<>c__DisplayClass67_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneDirector.__c__DisplayClass67_0>.NativeClassPtr);
				DroneDirector.__c__DisplayClass67_0.NativeFieldInfoPtr_spawnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector.__c__DisplayClass67_0>.NativeClassPtr, "spawnerId");
				DroneDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.__c__DisplayClass67_0>.NativeClassPtr, 100693810);
				DroneDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__GetComponentAcqDrone_b__0_Internal_Boolean_ComponentAcqDrone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector.__c__DisplayClass67_0>.NativeClassPtr, 100693811);
			}

			// Token: 0x060192D8 RID: 103128 RVA: 0x005E1EA4 File Offset: 0x005E00A4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass67_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector.__c__DisplayClass67_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192D9 RID: 103129 RVA: 0x005E1EE0 File Offset: 0x005E00E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315838, XrefRangeEnd = 315842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetComponentAcqDrone_b__0(ComponentAcqDrone d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__GetComponentAcqDrone_b__0_Internal_Boolean_ComponentAcqDrone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060192DA RID: 103130 RVA: 0x000D2925 File Offset: 0x000D0B25
			public __c__DisplayClass67_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080D9 RID: 32985
			// (get) Token: 0x060192DB RID: 103131 RVA: 0x005E1F30 File Offset: 0x005E0130
			// (set) Token: 0x060192DC RID: 103132 RVA: 0x000D292E File Offset: 0x000D0B2E
			public unsafe string spawnerId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.__c__DisplayClass67_0.NativeFieldInfoPtr_spawnerId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector.__c__DisplayClass67_0.NativeFieldInfoPtr_spawnerId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04010450 RID: 66640
			private static readonly IntPtr NativeFieldInfoPtr_spawnerId;

			// Token: 0x04010451 RID: 66641
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010452 RID: 66642
			private static readonly IntPtr NativeMethodInfoPtr__GetComponentAcqDrone_b__0_Internal_Boolean_ComponentAcqDrone_0;
		}

		// Token: 0x0200177C RID: 6012
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneDirector+<GatherStationDronePairs>d__69")]
		public sealed class _GatherStationDronePairs_d__69 : Il2CppSystem.Object
		{
			// Token: 0x060192DD RID: 103133 RVA: 0x005E1F58 File Offset: 0x005E0158
			// Note: this type is marked as 'beforefieldinit'.
			static _GatherStationDronePairs_d__69()
			{
				Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneDirector>.NativeClassPtr, "<GatherStationDronePairs>d__69");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr);
				DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, "<>1__state");
				DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, "<>2__current");
				DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, "<>l__initialThreadId");
				DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, "<>4__this");
				DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, "<>7__wrap1");
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693812);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693813);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693814);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693815);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__get_Current_Private_Virtual_Final_New_get_StationDroneModelPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693816);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693817);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693818);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StationDroneModelPair_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693819);
				DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr, 100693820);
			}

			// Token: 0x060192DE RID: 103134 RVA: 0x005E209C File Offset: 0x005E029C
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 171391, RefRangeEnd = 171411, XrefRangeStart = 171391, XrefRangeEnd = 171411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GatherStationDronePairs_d__69(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDirector._GatherStationDronePairs_d__69>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192DF RID: 103135 RVA: 0x005E20E4 File Offset: 0x005E02E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315842, XrefRangeEnd = 315847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192E0 RID: 103136 RVA: 0x005E2118 File Offset: 0x005E0318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315847, XrefRangeEnd = 315878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060192E1 RID: 103137 RVA: 0x005E2154 File Offset: 0x005E0354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315878, XrefRangeEnd = 315881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170080DF RID: 32991
			// (get) Token: 0x060192E2 RID: 103138 RVA: 0x005E2188 File Offset: 0x005E0388
			public unsafe DroneDirector.StationDroneModelPair Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr;
					IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__get_Current_Private_Virtual_Final_New_get_StationDroneModelPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
					Il2CppException.RaiseExceptionIfNecessary(intPtr);
					return new DroneDirector.StationDroneModelPair(pointer);
				}
			}

			// Token: 0x060192E3 RID: 103139 RVA: 0x005E21C0 File Offset: 0x005E03C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315881, XrefRangeEnd = 315886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170080E0 RID: 32992
			// (get) Token: 0x060192E4 RID: 103140 RVA: 0x005E21F4 File Offset: 0x005E03F4
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315886, XrefRangeEnd = 315889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060192E5 RID: 103141 RVA: 0x005E2234 File Offset: 0x005E0434
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315889, XrefRangeEnd = 315891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<DroneDirector.StationDroneModelPair> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StationDroneModelPair_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<DroneDirector.StationDroneModelPair>>(intPtr3) : null;
			}

			// Token: 0x060192E6 RID: 103142 RVA: 0x005E2274 File Offset: 0x005E0474
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDirector._GatherStationDronePairs_d__69.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060192E7 RID: 103143 RVA: 0x000D294D File Offset: 0x000D0B4D
			public _GatherStationDronePairs_d__69(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080DA RID: 32986
			// (get) Token: 0x060192E8 RID: 103144 RVA: 0x005E22B4 File Offset: 0x005E04B4
			// (set) Token: 0x060192E9 RID: 103145 RVA: 0x000D2956 File Offset: 0x000D0B56
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170080DB RID: 32987
			// (get) Token: 0x060192EA RID: 103146 RVA: 0x005E22DC File Offset: 0x005E04DC
			// (set) Token: 0x060192EB RID: 103147 RVA: 0x000D2971 File Offset: 0x000D0B71
			public DroneDirector.StationDroneModelPair __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___2__current);
					return new DroneDirector.StationDroneModelPair(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___2__current), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DroneDirector.StationDroneModelPair>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170080DC RID: 32988
			// (get) Token: 0x060192EC RID: 103148 RVA: 0x005E230C File Offset: 0x005E050C
			// (set) Token: 0x060192ED RID: 103149 RVA: 0x000D299F File Offset: 0x000D0B9F
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170080DD RID: 32989
			// (get) Token: 0x060192EE RID: 103150 RVA: 0x005E2334 File Offset: 0x005E0534
			// (set) Token: 0x060192EF RID: 103151 RVA: 0x000D29BA File Offset: 0x000D0BBA
			public unsafe DroneDirector __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080DE RID: 32990
			// (get) Token: 0x060192F0 RID: 103152 RVA: 0x005E2364 File Offset: 0x005E0564
			// (set) Token: 0x060192F1 RID: 103153 RVA: 0x000D29D9 File Offset: 0x000D0BD9
			public unsafe IEnumerator<DroneStationGadgetModel> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<DroneStationGadgetModel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDirector._GatherStationDronePairs_d__69.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010453 RID: 66643
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010454 RID: 66644
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04010455 RID: 66645
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x04010456 RID: 66646
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010457 RID: 66647
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04010458 RID: 66648
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010459 RID: 66649
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0401045A RID: 66650
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0401045B RID: 66651
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0401045C RID: 66652
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__get_Current_Private_Virtual_Final_New_get_StationDroneModelPair_0;

			// Token: 0x0401045D RID: 66653
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0401045E RID: 66654
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0401045F RID: 66655
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_DroneDirector_StationDroneModelPair__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_StationDroneModelPair_0;

			// Token: 0x04010460 RID: 66656
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
