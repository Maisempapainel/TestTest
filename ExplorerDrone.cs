using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BFE RID: 3070
	public class ExplorerDrone : Identifiable
	{
		// Token: 0x0600FA17 RID: 64023 RVA: 0x00405230 File Offset: 0x00403430
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDrone()
		{
			Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDrone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr);
			ExplorerDrone.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_stationModel");
			ExplorerDrone.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_model");
			ExplorerDrone.NativeFieldInfoPtr__energyLevelConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_energyLevelConfig");
			ExplorerDrone.NativeFieldInfoPtr__energyBarRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_energyBarRenderer");
			ExplorerDrone.NativeFieldInfoPtr__overchargedZapGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_overchargedZapGameObjects");
			ExplorerDrone.NativeFieldInfoPtr__droneConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_droneConfig");
			ExplorerDrone.NativeFieldInfoPtr__despawnPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_despawnPrefab");
			ExplorerDrone.NativeFieldInfoPtr__energyBarMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_energyBarMaterial");
			ExplorerDrone.NativeFieldInfoPtr__regularEnergyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_regularEnergyID");
			ExplorerDrone.NativeFieldInfoPtr__overchargedEnergyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_overchargedEnergyID");
			ExplorerDrone.NativeFieldInfoPtr__explorerDroneMovementManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_explorerDroneMovementManager");
			ExplorerDrone.NativeFieldInfoPtr__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_droneStation");
			ExplorerDrone.NativeFieldInfoPtr__taskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_taskConfig");
			ExplorerDrone.NativeFieldInfoPtr__currentTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_currentTarget");
			ExplorerDrone.NativeFieldInfoPtr__movementSpline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_movementSpline");
			ExplorerDrone.NativeFieldInfoPtr__droneAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_droneAnimator");
			ExplorerDrone.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_timeDir");
			ExplorerDrone.NativeFieldInfoPtr__justPlaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "_justPlaced");
			ExplorerDrone.NativeFieldInfoPtr__CurrentExplorerDroneState_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "<CurrentExplorerDroneState>k__BackingField");
			ExplorerDrone.NativeFieldInfoPtr_OnExplorerDroneStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "OnExplorerDroneStateChanged");
			ExplorerDrone.NativeFieldInfoPtr__CurrentExplorerDroneEnergyMode_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "<CurrentExplorerDroneEnergyMode>k__BackingField");
			ExplorerDrone.NativeFieldInfoPtr_OnExplorerDroneEnergyModeChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "OnExplorerDroneEnergyModeChanged");
			ExplorerDrone.NativeFieldInfoPtr_OnCollectionFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, "OnCollectionFinished");
			ExplorerDrone.NativeMethodInfoPtr_get_DroneAnimator_Public_get_QuantumDroneAnimator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693983);
			ExplorerDrone.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693984);
			ExplorerDrone.NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693985);
			ExplorerDrone.NativeMethodInfoPtr_OnDisable_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693986);
			ExplorerDrone.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ExplorerDroneModel_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693987);
			ExplorerDrone.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ExplorerDroneModel_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693988);
			ExplorerDrone.NativeMethodInfoPtr_Init_Public_Void_DroneStation_DroneTaskConfig_Spline_List_1_DiscoverableResourceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693989);
			ExplorerDrone.NativeMethodInfoPtr_InitStart_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693990);
			ExplorerDrone.NativeMethodInfoPtr_InitTask_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693991);
			ExplorerDrone.NativeMethodInfoPtr_GatherTargetTasks_Public_List_1_DroneTaskTarget_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693992);
			ExplorerDrone.NativeMethodInfoPtr_GatherTargetTask_Public_DroneTaskTarget_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693993);
			ExplorerDrone.NativeMethodInfoPtr_AssignTask_Public_Void_DroneTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693994);
			ExplorerDrone.NativeMethodInfoPtr_ProgramStateChanged_Private_Void_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693995);
			ExplorerDrone.NativeMethodInfoPtr_GetCurrentEnergy_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693996);
			ExplorerDrone.NativeMethodInfoPtr_UpdateEnergy_Public_Void_Single_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693997);
			ExplorerDrone.NativeMethodInfoPtr_UpdateExplorerDroneEnergyMode_Public_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693998);
			ExplorerDrone.NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100693999);
			ExplorerDrone.NativeMethodInfoPtr_UpdateOverchargedZaps_Private_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694000);
			ExplorerDrone.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694001);
			ExplorerDrone.NativeMethodInfoPtr_DestroyDrone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694002);
			ExplorerDrone.NativeMethodInfoPtr_get_CurrentExplorerDroneState_Public_Virtual_Final_New_get_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694003);
			ExplorerDrone.NativeMethodInfoPtr_set_CurrentExplorerDroneState_Public_Virtual_Final_New_set_Void_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694004);
			ExplorerDrone.NativeMethodInfoPtr_add_OnExplorerDroneStateChanged_Public_Virtual_Final_New_add_Void_ExplorerDroneStateChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694005);
			ExplorerDrone.NativeMethodInfoPtr_remove_OnExplorerDroneStateChanged_Public_Virtual_Final_New_rem_Void_ExplorerDroneStateChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694006);
			ExplorerDrone.NativeMethodInfoPtr_get_CurrentExplorerDroneEnergyMode_Public_Virtual_Final_New_get_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694007);
			ExplorerDrone.NativeMethodInfoPtr_set_CurrentExplorerDroneEnergyMode_Public_Virtual_Final_New_set_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694008);
			ExplorerDrone.NativeMethodInfoPtr_add_OnExplorerDroneEnergyModeChanged_Public_Virtual_Final_New_add_Void_ExplorerDroneEnergyModeChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694009);
			ExplorerDrone.NativeMethodInfoPtr_remove_OnExplorerDroneEnergyModeChanged_Public_Virtual_Final_New_rem_Void_ExplorerDroneEnergyModeChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694010);
			ExplorerDrone.NativeMethodInfoPtr_get_DroneStationPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694011);
			ExplorerDrone.NativeMethodInfoPtr_get_DroneStationRestingPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694012);
			ExplorerDrone.NativeMethodInfoPtr_get_DroneStationRestingRotation_Public_Virtual_Final_New_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694013);
			ExplorerDrone.NativeMethodInfoPtr_get_ExplorerDroneOperationRadius_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694014);
			ExplorerDrone.NativeMethodInfoPtr_get_CollectionTimer_Public_Virtual_Final_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694015);
			ExplorerDrone.NativeMethodInfoPtr_get_SecondsUntilNextCollection_Public_Virtual_Final_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694016);
			ExplorerDrone.NativeMethodInfoPtr_add_OnCollectionFinished_Public_Virtual_Final_New_add_Void_CollectionFinished_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694017);
			ExplorerDrone.NativeMethodInfoPtr_remove_OnCollectionFinished_Public_Virtual_Final_New_rem_Void_CollectionFinished_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694018);
			ExplorerDrone.NativeMethodInfoPtr_CollectionEventFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694019);
			ExplorerDrone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr, 100694020);
		}

		// Token: 0x170050AE RID: 20654
		// (get) Token: 0x0600FA18 RID: 64024 RVA: 0x00405724 File Offset: 0x00403924
		public unsafe QuantumDroneAnimator DroneAnimator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_DroneAnimator_Public_get_QuantumDroneAnimator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<QuantumDroneAnimator>(intPtr3) : null;
			}
		}

		// Token: 0x0600FA19 RID: 64025 RVA: 0x00405764 File Offset: 0x00403964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317953, XrefRangeEnd = 317968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDrone.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA1A RID: 64026 RVA: 0x004057A0 File Offset: 0x004039A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317968, XrefRangeEnd = 317990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDrone.NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA1B RID: 64027 RVA: 0x004057DC File Offset: 0x004039DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317990, XrefRangeEnd = 318016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDrone.NativeMethodInfoPtr_OnDisable_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA1C RID: 64028 RVA: 0x00405818 File Offset: 0x00403A18
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(ExplorerDroneModel model, DroneTaskConfig taskConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ExplorerDroneModel_DroneTaskConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA1D RID: 64029 RVA: 0x0040586C File Offset: 0x00403A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318016, XrefRangeEnd = 318041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ExplorerDroneModel model, DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ExplorerDroneModel_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA1E RID: 64030 RVA: 0x004058C0 File Offset: 0x00403AC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318054, RefRangeEnd = 318055, XrefRangeStart = 318041, XrefRangeEnd = 318054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(DroneStation droneStation, DroneTaskConfig taskConfig, Spline spline, List<DiscoverableResourceData> nearbyResources)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spline);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_Init_Public_Void_DroneStation_DroneTaskConfig_Spline_List_1_DiscoverableResourceData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA1F RID: 64031 RVA: 0x0040593C File Offset: 0x00403B3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318065, RefRangeEnd = 318067, XrefRangeStart = 318055, XrefRangeEnd = 318065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStart(bool justPlaced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref justPlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_InitStart_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA20 RID: 64032 RVA: 0x0040597C File Offset: 0x00403B7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318103, RefRangeEnd = 318104, XrefRangeStart = 318067, XrefRangeEnd = 318103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_InitTask_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA21 RID: 64033 RVA: 0x004059B0 File Offset: 0x00403BB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318205, RefRangeEnd = 318207, XrefRangeStart = 318104, XrefRangeEnd = 318205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneTaskTarget> GatherTargetTasks(List<IdentifiableType> nearbyResources)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nearbyResources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_GatherTargetTasks_Public_List_1_DroneTaskTarget_List_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskTarget>>(intPtr3) : null;
		}

		// Token: 0x0600FA22 RID: 64034 RVA: 0x00405A00 File Offset: 0x00403C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318207, XrefRangeEnd = 318214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskTarget GatherTargetTask(DroneTaskTargetType targetType, IdentifiableType singleIdentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(singleIdentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_GatherTargetTask_Public_DroneTaskTarget_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr3) : null;
		}

		// Token: 0x0600FA23 RID: 64035 RVA: 0x00405A60 File Offset: 0x00403C60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318218, RefRangeEnd = 318220, XrefRangeStart = 318214, XrefRangeEnd = 318218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignTask(DroneTask task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_AssignTask_Public_Void_DroneTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA24 RID: 64036 RVA: 0x00405AA4 File Offset: 0x00403CA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318222, RefRangeEnd = 318224, XrefRangeStart = 318220, XrefRangeEnd = 318222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProgramStateChanged(IExplorerDroneInterface.ExplorerDroneState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_ProgramStateChanged_Private_Void_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA25 RID: 64037 RVA: 0x00405AE4 File Offset: 0x00403CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318224, XrefRangeEnd = 318229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetCurrentEnergy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_GetCurrentEnergy_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FA26 RID: 64038 RVA: 0x00405B20 File Offset: 0x00403D20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318235, RefRangeEnd = 318236, XrefRangeStart = 318229, XrefRangeEnd = 318235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEnergy(float currEnergy, EnergyMode currEnergyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currEnergy;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currEnergyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_UpdateEnergy_Public_Void_Single_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA27 RID: 64039 RVA: 0x00405B6C File Offset: 0x00403D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318236, XrefRangeEnd = 318237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateExplorerDroneEnergyMode(EnergyMode newEnergyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newEnergyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_UpdateExplorerDroneEnergyMode_Public_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA28 RID: 64040 RVA: 0x00405BAC File Offset: 0x00403DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318237, XrefRangeEnd = 318242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEnergyBar(EnergyMode newEnergyMode, float currEnergy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newEnergyMode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currEnergy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA29 RID: 64041 RVA: 0x00405BF8 File Offset: 0x00403DF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318257, RefRangeEnd = 318259, XrefRangeStart = 318242, XrefRangeEnd = 318257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateOverchargedZaps(EnergyMode newEnergyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newEnergyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_UpdateOverchargedZaps_Private_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA2A RID: 64042 RVA: 0x00405C38 File Offset: 0x00403E38
		[CallerCount(0)]
		public unsafe override ActorId GetActorId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDrone.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FA2B RID: 64043 RVA: 0x00405C80 File Offset: 0x00403E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318259, XrefRangeEnd = 318272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_DestroyDrone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170050AF RID: 20655
		// (get) Token: 0x0600FA2C RID: 64044 RVA: 0x00405CB4 File Offset: 0x00403EB4
		// (set) Token: 0x0600FA2D RID: 64045 RVA: 0x00405CF0 File Offset: 0x00403EF0
		public unsafe virtual IExplorerDroneInterface.ExplorerDroneState CurrentExplorerDroneState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_CurrentExplorerDroneState_Public_Virtual_Final_New_get_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_set_CurrentExplorerDroneState_Public_Virtual_Final_New_set_Void_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FA2E RID: 64046 RVA: 0x00405D30 File Offset: 0x00403F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318272, XrefRangeEnd = 318276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_OnExplorerDroneStateChanged(IExplorerDroneInterface.ExplorerDroneStateChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_add_OnExplorerDroneStateChanged_Public_Virtual_Final_New_add_Void_ExplorerDroneStateChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA2F RID: 64047 RVA: 0x00405D74 File Offset: 0x00403F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318276, XrefRangeEnd = 318280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_OnExplorerDroneStateChanged(IExplorerDroneInterface.ExplorerDroneStateChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_remove_OnExplorerDroneStateChanged_Public_Virtual_Final_New_rem_Void_ExplorerDroneStateChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170050B0 RID: 20656
		// (get) Token: 0x0600FA30 RID: 64048 RVA: 0x00405DB8 File Offset: 0x00403FB8
		// (set) Token: 0x0600FA31 RID: 64049 RVA: 0x00405DF4 File Offset: 0x00403FF4
		public unsafe virtual EnergyMode CurrentExplorerDroneEnergyMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_CurrentExplorerDroneEnergyMode_Public_Virtual_Final_New_get_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_set_CurrentExplorerDroneEnergyMode_Public_Virtual_Final_New_set_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FA32 RID: 64050 RVA: 0x00405E34 File Offset: 0x00404034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318280, XrefRangeEnd = 318284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_OnExplorerDroneEnergyModeChanged(IExplorerDroneInterface.ExplorerDroneEnergyModeChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_add_OnExplorerDroneEnergyModeChanged_Public_Virtual_Final_New_add_Void_ExplorerDroneEnergyModeChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA33 RID: 64051 RVA: 0x00405E78 File Offset: 0x00404078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318284, XrefRangeEnd = 318288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_OnExplorerDroneEnergyModeChanged(IExplorerDroneInterface.ExplorerDroneEnergyModeChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_remove_OnExplorerDroneEnergyModeChanged_Public_Virtual_Final_New_rem_Void_ExplorerDroneEnergyModeChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170050B1 RID: 20657
		// (get) Token: 0x0600FA34 RID: 64052 RVA: 0x00405EBC File Offset: 0x004040BC
		public unsafe virtual Vector3 DroneStationPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_DroneStationPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050B2 RID: 20658
		// (get) Token: 0x0600FA35 RID: 64053 RVA: 0x00405EF8 File Offset: 0x004040F8
		public unsafe virtual Vector3 DroneStationRestingPosition
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318288, XrefRangeEnd = 318290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_DroneStationRestingPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050B3 RID: 20659
		// (get) Token: 0x0600FA36 RID: 64054 RVA: 0x00405F34 File Offset: 0x00404134
		public unsafe virtual Quaternion DroneStationRestingRotation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318290, XrefRangeEnd = 318292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_DroneStationRestingRotation_Public_Virtual_Final_New_get_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050B4 RID: 20660
		// (get) Token: 0x0600FA37 RID: 64055 RVA: 0x00405F70 File Offset: 0x00404170
		public unsafe virtual float ExplorerDroneOperationRadius
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 318292, RefRangeEnd = 318293, XrefRangeStart = 318292, XrefRangeEnd = 318292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_ExplorerDroneOperationRadius_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050B5 RID: 20661
		// (get) Token: 0x0600FA38 RID: 64056 RVA: 0x00405FAC File Offset: 0x004041AC
		public unsafe virtual double CollectionTimer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318293, XrefRangeEnd = 318298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_CollectionTimer_Public_Virtual_Final_New_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050B6 RID: 20662
		// (get) Token: 0x0600FA39 RID: 64057 RVA: 0x00405FE8 File Offset: 0x004041E8
		public unsafe virtual double SecondsUntilNextCollection
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318298, XrefRangeEnd = 318300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_get_SecondsUntilNextCollection_Public_Virtual_Final_New_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FA3A RID: 64058 RVA: 0x00406024 File Offset: 0x00404224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318300, XrefRangeEnd = 318304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_OnCollectionFinished(IExplorerDroneInterface.CollectionFinished value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_add_OnCollectionFinished_Public_Virtual_Final_New_add_Void_CollectionFinished_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA3B RID: 64059 RVA: 0x00406068 File Offset: 0x00404268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318304, XrefRangeEnd = 318308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_OnCollectionFinished(IExplorerDroneInterface.CollectionFinished value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_remove_OnCollectionFinished_Public_Virtual_Final_New_rem_Void_CollectionFinished_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA3C RID: 64060 RVA: 0x004060AC File Offset: 0x004042AC
		[CallerCount(0)]
		public unsafe void CollectionEventFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr_CollectionEventFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA3D RID: 64061 RVA: 0x004060E0 File Offset: 0x004042E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318308, XrefRangeEnd = 318325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDrone() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDrone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDrone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA3E RID: 64062 RVA: 0x0008663B File Offset: 0x0008483B
		public ExplorerDrone(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005097 RID: 20631
		// (get) Token: 0x0600FA3F RID: 64063 RVA: 0x0040611C File Offset: 0x0040431C
		// (set) Token: 0x0600FA40 RID: 64064 RVA: 0x00086644 File Offset: 0x00084844
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005098 RID: 20632
		// (get) Token: 0x0600FA41 RID: 64065 RVA: 0x0040614C File Offset: 0x0040434C
		// (set) Token: 0x0600FA42 RID: 64066 RVA: 0x00086663 File Offset: 0x00084863
		public unsafe ExplorerDroneModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005099 RID: 20633
		// (get) Token: 0x0600FA43 RID: 64067 RVA: 0x0040617C File Offset: 0x0040437C
		// (set) Token: 0x0600FA44 RID: 64068 RVA: 0x00086682 File Offset: 0x00084882
		public unsafe DroneEnergyLevelConfig _energyLevelConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__energyLevelConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneEnergyLevelConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__energyLevelConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700509A RID: 20634
		// (get) Token: 0x0600FA45 RID: 64069 RVA: 0x004061AC File Offset: 0x004043AC
		// (set) Token: 0x0600FA46 RID: 64070 RVA: 0x000866A1 File Offset: 0x000848A1
		public unsafe Renderer _energyBarRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__energyBarRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__energyBarRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700509B RID: 20635
		// (get) Token: 0x0600FA47 RID: 64071 RVA: 0x004061DC File Offset: 0x004043DC
		// (set) Token: 0x0600FA48 RID: 64072 RVA: 0x000866C0 File Offset: 0x000848C0
		public unsafe List<GameObject> _overchargedZapGameObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__overchargedZapGameObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__overchargedZapGameObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700509C RID: 20636
		// (get) Token: 0x0600FA49 RID: 64073 RVA: 0x0040620C File Offset: 0x0040440C
		// (set) Token: 0x0600FA4A RID: 64074 RVA: 0x000866DF File Offset: 0x000848DF
		public unsafe ExplorerDroneConfig _droneConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__droneConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__droneConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700509D RID: 20637
		// (get) Token: 0x0600FA4B RID: 64075 RVA: 0x0040623C File Offset: 0x0040443C
		// (set) Token: 0x0600FA4C RID: 64076 RVA: 0x000866FE File Offset: 0x000848FE
		public unsafe GameObject _despawnPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__despawnPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__despawnPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700509E RID: 20638
		// (get) Token: 0x0600FA4D RID: 64077 RVA: 0x0040626C File Offset: 0x0040446C
		// (set) Token: 0x0600FA4E RID: 64078 RVA: 0x0008671D File Offset: 0x0008491D
		public unsafe Material _energyBarMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__energyBarMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__energyBarMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700509F RID: 20639
		// (get) Token: 0x0600FA4F RID: 64079 RVA: 0x0040629C File Offset: 0x0040449C
		// (set) Token: 0x0600FA50 RID: 64080 RVA: 0x0008673C File Offset: 0x0008493C
		public unsafe int _regularEnergyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__regularEnergyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__regularEnergyID)) = value;
			}
		}

		// Token: 0x170050A0 RID: 20640
		// (get) Token: 0x0600FA51 RID: 64081 RVA: 0x004062C4 File Offset: 0x004044C4
		// (set) Token: 0x0600FA52 RID: 64082 RVA: 0x00086757 File Offset: 0x00084957
		public unsafe int _overchargedEnergyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__overchargedEnergyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__overchargedEnergyID)) = value;
			}
		}

		// Token: 0x170050A1 RID: 20641
		// (get) Token: 0x0600FA53 RID: 64083 RVA: 0x004062EC File Offset: 0x004044EC
		// (set) Token: 0x0600FA54 RID: 64084 RVA: 0x00086772 File Offset: 0x00084972
		public unsafe ExplorerDroneMovementManager _explorerDroneMovementManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__explorerDroneMovementManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneMovementManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__explorerDroneMovementManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A2 RID: 20642
		// (get) Token: 0x0600FA55 RID: 64085 RVA: 0x0040631C File Offset: 0x0040451C
		// (set) Token: 0x0600FA56 RID: 64086 RVA: 0x00086791 File Offset: 0x00084991
		public unsafe DroneStation _droneStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__droneStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A3 RID: 20643
		// (get) Token: 0x0600FA57 RID: 64087 RVA: 0x0040634C File Offset: 0x0040454C
		// (set) Token: 0x0600FA58 RID: 64088 RVA: 0x000867B0 File Offset: 0x000849B0
		public unsafe DroneTaskConfig _taskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__taskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__taskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A4 RID: 20644
		// (get) Token: 0x0600FA59 RID: 64089 RVA: 0x0040637C File Offset: 0x0040457C
		// (set) Token: 0x0600FA5A RID: 64090 RVA: 0x000867CF File Offset: 0x000849CF
		public unsafe DroneTaskTarget _currentTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__currentTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__currentTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A5 RID: 20645
		// (get) Token: 0x0600FA5B RID: 64091 RVA: 0x004063AC File Offset: 0x004045AC
		// (set) Token: 0x0600FA5C RID: 64092 RVA: 0x000867EE File Offset: 0x000849EE
		public unsafe Spline _movementSpline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__movementSpline);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Spline>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__movementSpline), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A6 RID: 20646
		// (get) Token: 0x0600FA5D RID: 64093 RVA: 0x004063DC File Offset: 0x004045DC
		// (set) Token: 0x0600FA5E RID: 64094 RVA: 0x0008680D File Offset: 0x00084A0D
		public unsafe QuantumDroneAnimator _droneAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__droneAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAnimator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__droneAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A7 RID: 20647
		// (get) Token: 0x0600FA5F RID: 64095 RVA: 0x0040640C File Offset: 0x0040460C
		// (set) Token: 0x0600FA60 RID: 64096 RVA: 0x0008682C File Offset: 0x00084A2C
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050A8 RID: 20648
		// (get) Token: 0x0600FA61 RID: 64097 RVA: 0x0040643C File Offset: 0x0040463C
		// (set) Token: 0x0600FA62 RID: 64098 RVA: 0x0008684B File Offset: 0x00084A4B
		public unsafe bool _justPlaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__justPlaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__justPlaced)) = value;
			}
		}

		// Token: 0x170050A9 RID: 20649
		// (get) Token: 0x0600FA63 RID: 64099 RVA: 0x00406464 File Offset: 0x00404664
		// (set) Token: 0x0600FA64 RID: 64100 RVA: 0x00086866 File Offset: 0x00084A66
		public unsafe IExplorerDroneInterface.ExplorerDroneState _CurrentExplorerDroneState_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__CurrentExplorerDroneState_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__CurrentExplorerDroneState_k__BackingField)) = value;
			}
		}

		// Token: 0x170050AA RID: 20650
		// (get) Token: 0x0600FA65 RID: 64101 RVA: 0x0040648C File Offset: 0x0040468C
		// (set) Token: 0x0600FA66 RID: 64102 RVA: 0x00086881 File Offset: 0x00084A81
		public unsafe IExplorerDroneInterface.ExplorerDroneStateChange OnExplorerDroneStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr_OnExplorerDroneStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExplorerDroneInterface.ExplorerDroneStateChange>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr_OnExplorerDroneStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050AB RID: 20651
		// (get) Token: 0x0600FA67 RID: 64103 RVA: 0x004064BC File Offset: 0x004046BC
		// (set) Token: 0x0600FA68 RID: 64104 RVA: 0x000868A0 File Offset: 0x00084AA0
		public unsafe EnergyMode _CurrentExplorerDroneEnergyMode_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__CurrentExplorerDroneEnergyMode_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr__CurrentExplorerDroneEnergyMode_k__BackingField)) = value;
			}
		}

		// Token: 0x170050AC RID: 20652
		// (get) Token: 0x0600FA69 RID: 64105 RVA: 0x004064E4 File Offset: 0x004046E4
		// (set) Token: 0x0600FA6A RID: 64106 RVA: 0x000868BB File Offset: 0x00084ABB
		public unsafe IExplorerDroneInterface.ExplorerDroneEnergyModeChange OnExplorerDroneEnergyModeChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr_OnExplorerDroneEnergyModeChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr_OnExplorerDroneEnergyModeChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050AD RID: 20653
		// (get) Token: 0x0600FA6B RID: 64107 RVA: 0x00406514 File Offset: 0x00404714
		// (set) Token: 0x0600FA6C RID: 64108 RVA: 0x000868DA File Offset: 0x00084ADA
		public unsafe IExplorerDroneInterface.CollectionFinished OnCollectionFinished
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr_OnCollectionFinished);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExplorerDroneInterface.CollectionFinished>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDrone.NativeFieldInfoPtr_OnCollectionFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A261 RID: 41569
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A262 RID: 41570
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A263 RID: 41571
		private static readonly IntPtr NativeFieldInfoPtr__energyLevelConfig;

		// Token: 0x0400A264 RID: 41572
		private static readonly IntPtr NativeFieldInfoPtr__energyBarRenderer;

		// Token: 0x0400A265 RID: 41573
		private static readonly IntPtr NativeFieldInfoPtr__overchargedZapGameObjects;

		// Token: 0x0400A266 RID: 41574
		private static readonly IntPtr NativeFieldInfoPtr__droneConfig;

		// Token: 0x0400A267 RID: 41575
		private static readonly IntPtr NativeFieldInfoPtr__despawnPrefab;

		// Token: 0x0400A268 RID: 41576
		private static readonly IntPtr NativeFieldInfoPtr__energyBarMaterial;

		// Token: 0x0400A269 RID: 41577
		private static readonly IntPtr NativeFieldInfoPtr__regularEnergyID;

		// Token: 0x0400A26A RID: 41578
		private static readonly IntPtr NativeFieldInfoPtr__overchargedEnergyID;

		// Token: 0x0400A26B RID: 41579
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneMovementManager;

		// Token: 0x0400A26C RID: 41580
		private static readonly IntPtr NativeFieldInfoPtr__droneStation;

		// Token: 0x0400A26D RID: 41581
		private static readonly IntPtr NativeFieldInfoPtr__taskConfig;

		// Token: 0x0400A26E RID: 41582
		private static readonly IntPtr NativeFieldInfoPtr__currentTarget;

		// Token: 0x0400A26F RID: 41583
		private static readonly IntPtr NativeFieldInfoPtr__movementSpline;

		// Token: 0x0400A270 RID: 41584
		private static readonly IntPtr NativeFieldInfoPtr__droneAnimator;

		// Token: 0x0400A271 RID: 41585
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A272 RID: 41586
		private static readonly IntPtr NativeFieldInfoPtr__justPlaced;

		// Token: 0x0400A273 RID: 41587
		private static readonly IntPtr NativeFieldInfoPtr__CurrentExplorerDroneState_k__BackingField;

		// Token: 0x0400A274 RID: 41588
		private static readonly IntPtr NativeFieldInfoPtr_OnExplorerDroneStateChanged;

		// Token: 0x0400A275 RID: 41589
		private static readonly IntPtr NativeFieldInfoPtr__CurrentExplorerDroneEnergyMode_k__BackingField;

		// Token: 0x0400A276 RID: 41590
		private static readonly IntPtr NativeFieldInfoPtr_OnExplorerDroneEnergyModeChanged;

		// Token: 0x0400A277 RID: 41591
		private static readonly IntPtr NativeFieldInfoPtr_OnCollectionFinished;

		// Token: 0x0400A278 RID: 41592
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneAnimator_Public_get_QuantumDroneAnimator_0;

		// Token: 0x0400A279 RID: 41593
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_Void_0;

		// Token: 0x0400A27A RID: 41594
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0;

		// Token: 0x0400A27B RID: 41595
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Virtual_Void_0;

		// Token: 0x0400A27C RID: 41596
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ExplorerDroneModel_DroneTaskConfig_0;

		// Token: 0x0400A27D RID: 41597
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ExplorerDroneModel_DroneStationGadgetModel_0;

		// Token: 0x0400A27E RID: 41598
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_DroneStation_DroneTaskConfig_Spline_List_1_DiscoverableResourceData_0;

		// Token: 0x0400A27F RID: 41599
		private static readonly IntPtr NativeMethodInfoPtr_InitStart_Public_Void_Boolean_0;

		// Token: 0x0400A280 RID: 41600
		private static readonly IntPtr NativeMethodInfoPtr_InitTask_Private_Void_0;

		// Token: 0x0400A281 RID: 41601
		private static readonly IntPtr NativeMethodInfoPtr_GatherTargetTasks_Public_List_1_DroneTaskTarget_List_1_IdentifiableType_0;

		// Token: 0x0400A282 RID: 41602
		private static readonly IntPtr NativeMethodInfoPtr_GatherTargetTask_Public_DroneTaskTarget_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x0400A283 RID: 41603
		private static readonly IntPtr NativeMethodInfoPtr_AssignTask_Public_Void_DroneTask_0;

		// Token: 0x0400A284 RID: 41604
		private static readonly IntPtr NativeMethodInfoPtr_ProgramStateChanged_Private_Void_ExplorerDroneState_0;

		// Token: 0x0400A285 RID: 41605
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentEnergy_Public_Single_0;

		// Token: 0x0400A286 RID: 41606
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEnergy_Public_Void_Single_EnergyMode_0;

		// Token: 0x0400A287 RID: 41607
		private static readonly IntPtr NativeMethodInfoPtr_UpdateExplorerDroneEnergyMode_Public_Void_EnergyMode_0;

		// Token: 0x0400A288 RID: 41608
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0;

		// Token: 0x0400A289 RID: 41609
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOverchargedZaps_Private_Void_EnergyMode_0;

		// Token: 0x0400A28A RID: 41610
		private static readonly IntPtr NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0;

		// Token: 0x0400A28B RID: 41611
		private static readonly IntPtr NativeMethodInfoPtr_DestroyDrone_Public_Void_0;

		// Token: 0x0400A28C RID: 41612
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentExplorerDroneState_Public_Virtual_Final_New_get_ExplorerDroneState_0;

		// Token: 0x0400A28D RID: 41613
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentExplorerDroneState_Public_Virtual_Final_New_set_Void_ExplorerDroneState_0;

		// Token: 0x0400A28E RID: 41614
		private static readonly IntPtr NativeMethodInfoPtr_add_OnExplorerDroneStateChanged_Public_Virtual_Final_New_add_Void_ExplorerDroneStateChange_0;

		// Token: 0x0400A28F RID: 41615
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnExplorerDroneStateChanged_Public_Virtual_Final_New_rem_Void_ExplorerDroneStateChange_0;

		// Token: 0x0400A290 RID: 41616
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentExplorerDroneEnergyMode_Public_Virtual_Final_New_get_EnergyMode_0;

		// Token: 0x0400A291 RID: 41617
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentExplorerDroneEnergyMode_Public_Virtual_Final_New_set_Void_EnergyMode_0;

		// Token: 0x0400A292 RID: 41618
		private static readonly IntPtr NativeMethodInfoPtr_add_OnExplorerDroneEnergyModeChanged_Public_Virtual_Final_New_add_Void_ExplorerDroneEnergyModeChange_0;

		// Token: 0x0400A293 RID: 41619
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnExplorerDroneEnergyModeChanged_Public_Virtual_Final_New_rem_Void_ExplorerDroneEnergyModeChange_0;

		// Token: 0x0400A294 RID: 41620
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationPosition_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400A295 RID: 41621
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationRestingPosition_Public_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400A296 RID: 41622
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationRestingRotation_Public_Virtual_Final_New_get_Quaternion_0;

		// Token: 0x0400A297 RID: 41623
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneOperationRadius_Public_Virtual_Final_New_get_Single_0;

		// Token: 0x0400A298 RID: 41624
		private static readonly IntPtr NativeMethodInfoPtr_get_CollectionTimer_Public_Virtual_Final_New_get_Double_0;

		// Token: 0x0400A299 RID: 41625
		private static readonly IntPtr NativeMethodInfoPtr_get_SecondsUntilNextCollection_Public_Virtual_Final_New_get_Double_0;

		// Token: 0x0400A29A RID: 41626
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCollectionFinished_Public_Virtual_Final_New_add_Void_CollectionFinished_0;

		// Token: 0x0400A29B RID: 41627
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCollectionFinished_Public_Virtual_Final_New_rem_Void_CollectionFinished_0;

		// Token: 0x0400A29C RID: 41628
		private static readonly IntPtr NativeMethodInfoPtr_CollectionEventFinished_Private_Void_0;

		// Token: 0x0400A29D RID: 41629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
