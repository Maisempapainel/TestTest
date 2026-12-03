using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C1C RID: 3100
	public class RanchDrone : Identifiable
	{
		// Token: 0x0600FDA0 RID: 64928 RVA: 0x00410910 File Offset: 0x0040EB10
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDrone()
		{
			Il2CppClassPointerStore<RanchDrone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDrone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr);
			RanchDrone.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_stationModel");
			RanchDrone.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_model");
			RanchDrone.NativeFieldInfoPtr__rigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_rigidbody");
			RanchDrone.NativeFieldInfoPtr__ranchDroneConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_ranchDroneConfig");
			RanchDrone.NativeFieldInfoPtr__energyLevelConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_energyLevelConfig");
			RanchDrone.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_moveController");
			RanchDrone.NativeFieldInfoPtr__ammoSlotDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_ammoSlotDefinition");
			RanchDrone.NativeFieldInfoPtr__debugTextProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_debugTextProvider");
			RanchDrone.NativeFieldInfoPtr__energyBarRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_energyBarRenderer");
			RanchDrone.NativeFieldInfoPtr__overchargedZapGameObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_overchargedZapGameObjects");
			RanchDrone.NativeFieldInfoPtr__dynamicSourceSpherecastResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_dynamicSourceSpherecastResults");
			RanchDrone.NativeFieldInfoPtr__energyBarMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_energyBarMaterial");
			RanchDrone.NativeFieldInfoPtr__regularEnergyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_regularEnergyID");
			RanchDrone.NativeFieldInfoPtr__overchargedEnergyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_overchargedEnergyID");
			RanchDrone.NativeFieldInfoPtr__landAtStationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_landAtStationId");
			RanchDrone.NativeFieldInfoPtr__spawnId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_spawnId");
			RanchDrone.NativeFieldInfoPtr__idleId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_idleId");
			RanchDrone.NativeFieldInfoPtr__droneDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_droneDirector");
			RanchDrone.NativeFieldInfoPtr__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_droneStation");
			RanchDrone.NativeFieldInfoPtr__ranchMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_ranchMetadata");
			RanchDrone.NativeFieldInfoPtr__plexer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_plexer");
			RanchDrone.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_timeDir");
			RanchDrone.NativeFieldInfoPtr__gadgetDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_gadgetDir");
			RanchDrone.NativeFieldInfoPtr__econDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_econDir");
			RanchDrone.NativeFieldInfoPtr__taskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_taskConfig");
			RanchDrone.NativeFieldInfoPtr__droneAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_droneAnimator");
			RanchDrone.NativeFieldInfoPtr__ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_ammo");
			RanchDrone.NativeFieldInfoPtr__ranchDataProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_ranchDataProvider");
			RanchDrone.NativeFieldInfoPtr__audioController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_audioController");
			RanchDrone.NativeFieldInfoPtr_SOURCE_BLOCKLIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "SOURCE_BLOCKLIST");
			RanchDrone.NativeFieldInfoPtr_LANDPLOT_GRAYLIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "LANDPLOT_GRAYLIST");
			RanchDrone.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_initialized");
			RanchDrone.NativeFieldInfoPtr__justPlaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_justPlaced");
			RanchDrone.NativeFieldInfoPtr__debugFrozen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_debugFrozen");
			RanchDrone.NativeFieldInfoPtr__lastEnergyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "_lastEnergyMode");
			RanchDrone.NativeFieldInfoPtr_SCStartPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "SCStartPoint");
			RanchDrone.NativeFieldInfoPtr_SCDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "SCDir");
			RanchDrone.NativeFieldInfoPtr_SCMaxDist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "SCMaxDist");
			RanchDrone.NativeFieldInfoPtr_SCRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "SCRadius");
			RanchDrone.NativeFieldInfoPtr_SCHitPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "SCHitPoint");
			RanchDrone.NativeMethodInfoPtr_get_JustPlaced_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694381);
			RanchDrone.NativeMethodInfoPtr_set_JustPlaced_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694382);
			RanchDrone.NativeMethodInfoPtr_get_IsAnimatingToAtStation_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694383);
			RanchDrone.NativeMethodInfoPtr_get_Ammo_Public_get_AmmoSlotManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694384);
			RanchDrone.NativeMethodInfoPtr_get_DroneAnimator_Public_get_QuantumDroneAnimator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694385);
			RanchDrone.NativeMethodInfoPtr_get_Plexer_Public_get_DroneBehaviorPlexer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694386);
			RanchDrone.NativeMethodInfoPtr_get_EnergyDepleteTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694387);
			RanchDrone.NativeMethodInfoPtr_get_Config_Public_get_RanchDroneConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694388);
			RanchDrone.NativeMethodInfoPtr_get_DynamicSourceSpherecastResults_Public_get_Il2CppStructArray_1_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694389);
			RanchDrone.NativeMethodInfoPtr_get_AudioController_Public_get_QuantumDroneAudioController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694390);
			RanchDrone.NativeMethodInfoPtr_get_AudioMetadata_Public_get_RanchDroneAudioMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694391);
			RanchDrone.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694392);
			RanchDrone.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694393);
			RanchDrone.NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694394);
			RanchDrone.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694395);
			RanchDrone.NativeMethodInfoPtr_Init_Public_Void_DroneStation_RanchMetadata_DroneRanchDataProvider_DroneTaskConfig_Spline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694396);
			RanchDrone.NativeMethodInfoPtr_InitStart_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694397);
			RanchDrone.NativeMethodInfoPtr_OnIsDroneAtStationValueChanged_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694398);
			RanchDrone.NativeMethodInfoPtr_GatherTargetTasks_Public_List_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694399);
			RanchDrone.NativeMethodInfoPtr_GatherSourceTasks_Public_List_1_DroneTaskSource_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694400);
			RanchDrone.NativeMethodInfoPtr_GatherSinkTasks_Public_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694401);
			RanchDrone.NativeMethodInfoPtr_GatherTargetTask_Public_DroneTaskTarget_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694402);
			RanchDrone.NativeMethodInfoPtr_GatherSourceTask_Public_DroneTaskSource_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694403);
			RanchDrone.NativeMethodInfoPtr_GatherSinkTask_Public_DroneTaskSink_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694404);
			RanchDrone.NativeMethodInfoPtr_AssignTask_Public_Void_DroneTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694405);
			RanchDrone.NativeMethodInfoPtr_GetCurrentEnergy_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694406);
			RanchDrone.NativeMethodInfoPtr_OnEnergyModeChanged_Private_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694407);
			RanchDrone.NativeMethodInfoPtr_UpdateEnergy_Public_Void_Single_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694408);
			RanchDrone.NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694409);
			RanchDrone.NativeMethodInfoPtr_UpdateOverchargedZaps_Private_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694410);
			RanchDrone.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694411);
			RanchDrone.NativeMethodInfoPtr_ResetToStation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694412);
			RanchDrone.NativeMethodInfoPtr_MoveDroneToStation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694413);
			RanchDrone.NativeMethodInfoPtr_RegistryFixedUpdate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694414);
			RanchDrone.NativeMethodInfoPtr_UpdateDebugText_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694415);
			RanchDrone.NativeMethodInfoPtr_GetTaskData_Public_DroneTaskData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694416);
			RanchDrone.NativeMethodInfoPtr_GetModel_Public_RanchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694417);
			RanchDrone.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694418);
			RanchDrone.NativeMethodInfoPtr_DestroyDrone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694419);
			RanchDrone.NativeMethodInfoPtr_ForceResting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694420);
			RanchDrone.NativeMethodInfoPtr_ForceDumpAmmoAndDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694421);
			RanchDrone.NativeMethodInfoPtr_UpdateDroneSFX_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694422);
			RanchDrone.NativeMethodInfoPtr_GetCatchUpActionDur_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694423);
			RanchDrone.NativeMethodInfoPtr_OnActionDumpAmmo_Public_Static_Boolean_RanchDrone_RanchDroneModel_TimeDirector_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694424);
			RanchDrone.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694425);
			RanchDrone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, 100694426);
		}

		// Token: 0x17005221 RID: 21025
		// (get) Token: 0x0600FDA1 RID: 64929 RVA: 0x00410FF8 File Offset: 0x0040F1F8
		// (set) Token: 0x0600FDA2 RID: 64930 RVA: 0x00411034 File Offset: 0x0040F234
		public unsafe bool JustPlaced
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_JustPlaced_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_set_JustPlaced_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005222 RID: 21026
		// (get) Token: 0x0600FDA3 RID: 64931 RVA: 0x00411074 File Offset: 0x0040F274
		public unsafe bool IsAnimatingToAtStation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320894, XrefRangeEnd = 320899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_IsAnimatingToAtStation_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005223 RID: 21027
		// (get) Token: 0x0600FDA4 RID: 64932 RVA: 0x004110B0 File Offset: 0x0040F2B0
		public unsafe AmmoSlotManager Ammo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_Ammo_Public_get_AmmoSlotManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoSlotManager>(intPtr3) : null;
			}
		}

		// Token: 0x17005224 RID: 21028
		// (get) Token: 0x0600FDA5 RID: 64933 RVA: 0x004110F0 File Offset: 0x0040F2F0
		public unsafe QuantumDroneAnimator DroneAnimator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_DroneAnimator_Public_get_QuantumDroneAnimator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<QuantumDroneAnimator>(intPtr3) : null;
			}
		}

		// Token: 0x17005225 RID: 21029
		// (get) Token: 0x0600FDA6 RID: 64934 RVA: 0x00411130 File Offset: 0x0040F330
		public unsafe DroneBehaviorPlexer Plexer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_Plexer_Public_get_DroneBehaviorPlexer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneBehaviorPlexer>(intPtr3) : null;
			}
		}

		// Token: 0x17005226 RID: 21030
		// (get) Token: 0x0600FDA7 RID: 64935 RVA: 0x00411170 File Offset: 0x0040F370
		public unsafe double EnergyDepleteTime
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 320900, RefRangeEnd = 320904, XrefRangeStart = 320899, XrefRangeEnd = 320900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_EnergyDepleteTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005227 RID: 21031
		// (get) Token: 0x0600FDA8 RID: 64936 RVA: 0x004111AC File Offset: 0x0040F3AC
		public unsafe RanchDroneConfig Config
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_Config_Public_get_RanchDroneConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneConfig>(intPtr3) : null;
			}
		}

		// Token: 0x17005228 RID: 21032
		// (get) Token: 0x0600FDA9 RID: 64937 RVA: 0x004111EC File Offset: 0x0040F3EC
		public unsafe Il2CppStructArray<RaycastHit> DynamicSourceSpherecastResults
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59708, RefRangeEnd = 59709, XrefRangeStart = 59708, XrefRangeEnd = 59709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_DynamicSourceSpherecastResults_Public_get_Il2CppStructArray_1_RaycastHit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
			}
		}

		// Token: 0x17005229 RID: 21033
		// (get) Token: 0x0600FDAA RID: 64938 RVA: 0x0041122C File Offset: 0x0040F42C
		public unsafe QuantumDroneAudioController AudioController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_AudioController_Public_get_QuantumDroneAudioController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<QuantumDroneAudioController>(intPtr3) : null;
			}
		}

		// Token: 0x1700522A RID: 21034
		// (get) Token: 0x0600FDAB RID: 64939 RVA: 0x0041126C File Offset: 0x0040F46C
		public unsafe RanchDroneAudioMetadata AudioMetadata
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 320904, RefRangeEnd = 320907, XrefRangeStart = 320904, XrefRangeEnd = 320904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_get_AudioMetadata_Public_get_RanchDroneAudioMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneAudioMetadata>(intPtr3) : null;
			}
		}

		// Token: 0x0600FDAC RID: 64940 RVA: 0x004112AC File Offset: 0x0040F4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320907, XrefRangeEnd = 320922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(RanchDroneModel model, DroneTaskConfig taskConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneTaskConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDAD RID: 64941 RVA: 0x00411300 File Offset: 0x0040F500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320922, XrefRangeEnd = 320936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDrone.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDAE RID: 64942 RVA: 0x0041133C File Offset: 0x0040F53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320936, XrefRangeEnd = 320939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDrone.NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDAF RID: 64943 RVA: 0x00411378 File Offset: 0x0040F578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320939, XrefRangeEnd = 320949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(RanchDroneModel model, DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDB0 RID: 64944 RVA: 0x004113CC File Offset: 0x0040F5CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 321005, RefRangeEnd = 321007, XrefRangeStart = 320949, XrefRangeEnd = 321005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(DroneStation droneStation, RanchMetadata ranchMetadata, DroneRanchDataProvider ranchDataProvider, DroneTaskConfig taskConfig, Spline spline)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchDataProvider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spline);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_Init_Public_Void_DroneStation_RanchMetadata_DroneRanchDataProvider_DroneTaskConfig_Spline_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDB1 RID: 64945 RVA: 0x00411458 File Offset: 0x0040F658
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 321016, RefRangeEnd = 321018, XrefRangeStart = 321007, XrefRangeEnd = 321016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStart(bool justPlaced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref justPlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_InitStart_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDB2 RID: 64946 RVA: 0x00411498 File Offset: 0x0040F698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321018, XrefRangeEnd = 321019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnIsDroneAtStationValueChanged(bool _, bool atStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref _;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atStation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_OnIsDroneAtStationValueChanged_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDB3 RID: 64947 RVA: 0x004114E4 File Offset: 0x0040F6E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321122, RefRangeEnd = 321123, XrefRangeStart = 321019, XrefRangeEnd = 321122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneTaskTarget> GatherTargetTasks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GatherTargetTasks_Public_List_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskTarget>>(intPtr3) : null;
		}

		// Token: 0x0600FDB4 RID: 64948 RVA: 0x00411524 File Offset: 0x0040F724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321199, RefRangeEnd = 321200, XrefRangeStart = 321123, XrefRangeEnd = 321199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneTaskSource> GatherSourceTasks(DroneTaskTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GatherSourceTasks_Public_List_1_DroneTaskSource_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskSource>>(intPtr3) : null;
		}

		// Token: 0x0600FDB5 RID: 64949 RVA: 0x00411574 File Offset: 0x0040F774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321261, RefRangeEnd = 321262, XrefRangeStart = 321200, XrefRangeEnd = 321261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneTaskSink> GatherSinkTasks(DroneTaskTarget target, DroneTaskSourceType taskSourceType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskSourceType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GatherSinkTasks_Public_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskSink>>(intPtr3) : null;
		}

		// Token: 0x0600FDB6 RID: 64950 RVA: 0x004115D4 File Offset: 0x0040F7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321262, XrefRangeEnd = 321269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskTarget GatherTargetTask(DroneTaskTargetType targetType, IdentifiableType singleIdentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(singleIdentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GatherTargetTask_Public_DroneTaskTarget_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr3) : null;
		}

		// Token: 0x0600FDB7 RID: 64951 RVA: 0x00411634 File Offset: 0x0040F834
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 321316, RefRangeEnd = 321327, XrefRangeStart = 321269, XrefRangeEnd = 321316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSource GatherSourceTask(DroneTaskSourceType sourceType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref sourceType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GatherSourceTask_Public_DroneTaskSource_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr3) : null;
		}

		// Token: 0x0600FDB8 RID: 64952 RVA: 0x00411680 File Offset: 0x0040F880
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 321372, RefRangeEnd = 321380, XrefRangeStart = 321327, XrefRangeEnd = 321372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSink GatherSinkTask(DroneTaskSinkType sinkType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref sinkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GatherSinkTask_Public_DroneTaskSink_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr3) : null;
		}

		// Token: 0x0600FDB9 RID: 64953 RVA: 0x004116CC File Offset: 0x0040F8CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321382, RefRangeEnd = 321383, XrefRangeStart = 321380, XrefRangeEnd = 321382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignTask(DroneTask task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_AssignTask_Public_Void_DroneTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDBA RID: 64954 RVA: 0x00411710 File Offset: 0x0040F910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321383, XrefRangeEnd = 321388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetCurrentEnergy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GetCurrentEnergy_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FDBB RID: 64955 RVA: 0x0041174C File Offset: 0x0040F94C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321388, XrefRangeEnd = 321397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnergyModeChanged(EnergyMode newVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_OnEnergyModeChanged_Private_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDBC RID: 64956 RVA: 0x0041178C File Offset: 0x0040F98C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321413, RefRangeEnd = 321414, XrefRangeStart = 321397, XrefRangeEnd = 321413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEnergy(float currEnergy, EnergyMode currEnergyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currEnergy;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currEnergyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_UpdateEnergy_Public_Void_Single_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDBD RID: 64957 RVA: 0x004117D8 File Offset: 0x0040F9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321414, XrefRangeEnd = 321419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEnergyBar(EnergyMode newEnergyMode, float currEnergy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newEnergyMode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currEnergy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDBE RID: 64958 RVA: 0x00411824 File Offset: 0x0040FA24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321434, RefRangeEnd = 321435, XrefRangeStart = 321419, XrefRangeEnd = 321434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateOverchargedZaps(EnergyMode newEnergyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newEnergyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_UpdateOverchargedZaps_Private_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDBF RID: 64959 RVA: 0x00411864 File Offset: 0x0040FA64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321435, XrefRangeEnd = 321436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ActorId GetActorId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDrone.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FDC0 RID: 64960 RVA: 0x004118AC File Offset: 0x0040FAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321439, RefRangeEnd = 321440, XrefRangeStart = 321436, XrefRangeEnd = 321439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetToStation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_ResetToStation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC1 RID: 64961 RVA: 0x004118E0 File Offset: 0x0040FAE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 321455, RefRangeEnd = 321458, XrefRangeStart = 321440, XrefRangeEnd = 321455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveDroneToStation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_MoveDroneToStation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC2 RID: 64962 RVA: 0x00411914 File Offset: 0x0040FB14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321458, XrefRangeEnd = 321460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegistryFixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_RegistryFixedUpdate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC3 RID: 64963 RVA: 0x00411948 File Offset: 0x0040FB48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321460, XrefRangeEnd = 321498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDebugText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_UpdateDebugText_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC4 RID: 64964 RVA: 0x0041197C File Offset: 0x0040FB7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321498, RefRangeEnd = 321499, XrefRangeStart = 321498, XrefRangeEnd = 321498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskData GetTaskData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GetTaskData_Public_DroneTaskData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskData>(intPtr3) : null;
		}

		// Token: 0x0600FDC5 RID: 64965 RVA: 0x004119BC File Offset: 0x0040FBBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneModel GetModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GetModel_Public_RanchDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr3) : null;
		}

		// Token: 0x0600FDC6 RID: 64966 RVA: 0x004119FC File Offset: 0x0040FBFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321499, XrefRangeEnd = 321511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDrone.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC7 RID: 64967 RVA: 0x00411A38 File Offset: 0x0040FC38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 321524, RefRangeEnd = 321526, XrefRangeStart = 321511, XrefRangeEnd = 321524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_DestroyDrone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC8 RID: 64968 RVA: 0x00411A6C File Offset: 0x0040FC6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321531, RefRangeEnd = 321532, XrefRangeStart = 321526, XrefRangeEnd = 321531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceResting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_ForceResting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDC9 RID: 64969 RVA: 0x00411AA0 File Offset: 0x0040FCA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321534, RefRangeEnd = 321535, XrefRangeStart = 321532, XrefRangeEnd = 321534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceDumpAmmoAndDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_ForceDumpAmmoAndDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDCA RID: 64970 RVA: 0x00411AD4 File Offset: 0x0040FCD4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 321538, RefRangeEnd = 321541, XrefRangeStart = 321535, XrefRangeEnd = 321538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDroneSFX(bool droneIsActive)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneIsActive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_UpdateDroneSFX_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDCB RID: 64971 RVA: 0x00411B14 File Offset: 0x0040FD14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 321550, RefRangeEnd = 321553, XrefRangeStart = 321541, XrefRangeEnd = 321550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetCatchUpActionDur(double currentTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currentTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_GetCatchUpActionDur_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FDCC RID: 64972 RVA: 0x00411B60 File Offset: 0x0040FD60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 321558, RefRangeEnd = 321560, XrefRangeStart = 321553, XrefRangeEnd = 321558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool OnActionDumpAmmo(RanchDrone drone, RanchDroneModel droneModel, TimeDirector timeDir, ref double nextDumpTime)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextDumpTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_OnActionDumpAmmo_Public_Static_Boolean_RanchDrone_RanchDroneModel_TimeDirector_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FDCD RID: 64973 RVA: 0x00411BD4 File Offset: 0x0040FDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321560, XrefRangeEnd = 321582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDrawGizmos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDCE RID: 64974 RVA: 0x00411C08 File Offset: 0x0040FE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321582, XrefRangeEnd = 321612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDrone() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FDCF RID: 64975 RVA: 0x000884A5 File Offset: 0x000866A5
		public RanchDrone(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170051F9 RID: 20985
		// (get) Token: 0x0600FDD0 RID: 64976 RVA: 0x00411C44 File Offset: 0x0040FE44
		// (set) Token: 0x0600FDD1 RID: 64977 RVA: 0x000884AE File Offset: 0x000866AE
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051FA RID: 20986
		// (get) Token: 0x0600FDD2 RID: 64978 RVA: 0x00411C74 File Offset: 0x0040FE74
		// (set) Token: 0x0600FDD3 RID: 64979 RVA: 0x000884CD File Offset: 0x000866CD
		public unsafe RanchDroneModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051FB RID: 20987
		// (get) Token: 0x0600FDD4 RID: 64980 RVA: 0x00411CA4 File Offset: 0x0040FEA4
		// (set) Token: 0x0600FDD5 RID: 64981 RVA: 0x000884EC File Offset: 0x000866EC
		public unsafe Rigidbody _rigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__rigidbody);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__rigidbody), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051FC RID: 20988
		// (get) Token: 0x0600FDD6 RID: 64982 RVA: 0x00411CD4 File Offset: 0x0040FED4
		// (set) Token: 0x0600FDD7 RID: 64983 RVA: 0x0008850B File Offset: 0x0008670B
		public unsafe RanchDroneConfig _ranchDroneConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ranchDroneConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ranchDroneConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051FD RID: 20989
		// (get) Token: 0x0600FDD8 RID: 64984 RVA: 0x00411D04 File Offset: 0x0040FF04
		// (set) Token: 0x0600FDD9 RID: 64985 RVA: 0x0008852A File Offset: 0x0008672A
		public unsafe DroneEnergyLevelConfig _energyLevelConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__energyLevelConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneEnergyLevelConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__energyLevelConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051FE RID: 20990
		// (get) Token: 0x0600FDDA RID: 64986 RVA: 0x00411D34 File Offset: 0x0040FF34
		// (set) Token: 0x0600FDDB RID: 64987 RVA: 0x00088549 File Offset: 0x00086749
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051FF RID: 20991
		// (get) Token: 0x0600FDDC RID: 64988 RVA: 0x00411D64 File Offset: 0x0040FF64
		// (set) Token: 0x0600FDDD RID: 64989 RVA: 0x00088568 File Offset: 0x00086768
		public unsafe AmmoSlotDefinition _ammoSlotDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ammoSlotDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoSlotDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ammoSlotDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005200 RID: 20992
		// (get) Token: 0x0600FDDE RID: 64990 RVA: 0x00411D94 File Offset: 0x0040FF94
		// (set) Token: 0x0600FDDF RID: 64991 RVA: 0x00088587 File Offset: 0x00086787
		public unsafe RanchDroneDebugTextProvider _debugTextProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__debugTextProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneDebugTextProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__debugTextProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005201 RID: 20993
		// (get) Token: 0x0600FDE0 RID: 64992 RVA: 0x00411DC4 File Offset: 0x0040FFC4
		// (set) Token: 0x0600FDE1 RID: 64993 RVA: 0x000885A6 File Offset: 0x000867A6
		public unsafe Renderer _energyBarRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__energyBarRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__energyBarRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005202 RID: 20994
		// (get) Token: 0x0600FDE2 RID: 64994 RVA: 0x00411DF4 File Offset: 0x0040FFF4
		// (set) Token: 0x0600FDE3 RID: 64995 RVA: 0x000885C5 File Offset: 0x000867C5
		public unsafe List<GameObject> _overchargedZapGameObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__overchargedZapGameObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__overchargedZapGameObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005203 RID: 20995
		// (get) Token: 0x0600FDE4 RID: 64996 RVA: 0x00411E24 File Offset: 0x00410024
		// (set) Token: 0x0600FDE5 RID: 64997 RVA: 0x000885E4 File Offset: 0x000867E4
		public unsafe Il2CppStructArray<RaycastHit> _dynamicSourceSpherecastResults
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__dynamicSourceSpherecastResults);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__dynamicSourceSpherecastResults), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005204 RID: 20996
		// (get) Token: 0x0600FDE6 RID: 64998 RVA: 0x00411E54 File Offset: 0x00410054
		// (set) Token: 0x0600FDE7 RID: 64999 RVA: 0x00088603 File Offset: 0x00086803
		public unsafe Material _energyBarMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__energyBarMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__energyBarMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005205 RID: 20997
		// (get) Token: 0x0600FDE8 RID: 65000 RVA: 0x00411E84 File Offset: 0x00410084
		// (set) Token: 0x0600FDE9 RID: 65001 RVA: 0x00088622 File Offset: 0x00086822
		public unsafe int _regularEnergyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__regularEnergyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__regularEnergyID)) = value;
			}
		}

		// Token: 0x17005206 RID: 20998
		// (get) Token: 0x0600FDEA RID: 65002 RVA: 0x00411EAC File Offset: 0x004100AC
		// (set) Token: 0x0600FDEB RID: 65003 RVA: 0x0008863D File Offset: 0x0008683D
		public unsafe int _overchargedEnergyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__overchargedEnergyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__overchargedEnergyID)) = value;
			}
		}

		// Token: 0x17005207 RID: 20999
		// (get) Token: 0x0600FDEC RID: 65004 RVA: 0x00411ED4 File Offset: 0x004100D4
		// (set) Token: 0x0600FDED RID: 65005 RVA: 0x00088658 File Offset: 0x00086858
		public unsafe int _landAtStationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__landAtStationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__landAtStationId)) = value;
			}
		}

		// Token: 0x17005208 RID: 21000
		// (get) Token: 0x0600FDEE RID: 65006 RVA: 0x00411EFC File Offset: 0x004100FC
		// (set) Token: 0x0600FDEF RID: 65007 RVA: 0x00088673 File Offset: 0x00086873
		public unsafe int _spawnId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__spawnId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__spawnId)) = value;
			}
		}

		// Token: 0x17005209 RID: 21001
		// (get) Token: 0x0600FDF0 RID: 65008 RVA: 0x00411F24 File Offset: 0x00410124
		// (set) Token: 0x0600FDF1 RID: 65009 RVA: 0x0008868E File Offset: 0x0008688E
		public unsafe int _idleId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__idleId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__idleId)) = value;
			}
		}

		// Token: 0x1700520A RID: 21002
		// (get) Token: 0x0600FDF2 RID: 65010 RVA: 0x00411F4C File Offset: 0x0041014C
		// (set) Token: 0x0600FDF3 RID: 65011 RVA: 0x000886A9 File Offset: 0x000868A9
		public unsafe DroneDirector _droneDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__droneDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__droneDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700520B RID: 21003
		// (get) Token: 0x0600FDF4 RID: 65012 RVA: 0x00411F7C File Offset: 0x0041017C
		// (set) Token: 0x0600FDF5 RID: 65013 RVA: 0x000886C8 File Offset: 0x000868C8
		public unsafe DroneStation _droneStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__droneStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700520C RID: 21004
		// (get) Token: 0x0600FDF6 RID: 65014 RVA: 0x00411FAC File Offset: 0x004101AC
		// (set) Token: 0x0600FDF7 RID: 65015 RVA: 0x000886E7 File Offset: 0x000868E7
		public unsafe RanchMetadata _ranchMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ranchMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ranchMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700520D RID: 21005
		// (get) Token: 0x0600FDF8 RID: 65016 RVA: 0x00411FDC File Offset: 0x004101DC
		// (set) Token: 0x0600FDF9 RID: 65017 RVA: 0x00088706 File Offset: 0x00086906
		public unsafe DroneBehaviorPlexer _plexer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__plexer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneBehaviorPlexer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__plexer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700520E RID: 21006
		// (get) Token: 0x0600FDFA RID: 65018 RVA: 0x0041200C File Offset: 0x0041020C
		// (set) Token: 0x0600FDFB RID: 65019 RVA: 0x00088725 File Offset: 0x00086925
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700520F RID: 21007
		// (get) Token: 0x0600FDFC RID: 65020 RVA: 0x0041203C File Offset: 0x0041023C
		// (set) Token: 0x0600FDFD RID: 65021 RVA: 0x00088744 File Offset: 0x00086944
		public unsafe GadgetDirector _gadgetDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__gadgetDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__gadgetDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005210 RID: 21008
		// (get) Token: 0x0600FDFE RID: 65022 RVA: 0x0041206C File Offset: 0x0041026C
		// (set) Token: 0x0600FDFF RID: 65023 RVA: 0x00088763 File Offset: 0x00086963
		public unsafe PlortEconomyDirector _econDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__econDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortEconomyDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__econDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005211 RID: 21009
		// (get) Token: 0x0600FE00 RID: 65024 RVA: 0x0041209C File Offset: 0x0041029C
		// (set) Token: 0x0600FE01 RID: 65025 RVA: 0x00088782 File Offset: 0x00086982
		public unsafe DroneTaskConfig _taskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__taskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__taskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005212 RID: 21010
		// (get) Token: 0x0600FE02 RID: 65026 RVA: 0x004120CC File Offset: 0x004102CC
		// (set) Token: 0x0600FE03 RID: 65027 RVA: 0x000887A1 File Offset: 0x000869A1
		public unsafe QuantumDroneAnimator _droneAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__droneAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAnimator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__droneAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005213 RID: 21011
		// (get) Token: 0x0600FE04 RID: 65028 RVA: 0x004120FC File Offset: 0x004102FC
		// (set) Token: 0x0600FE05 RID: 65029 RVA: 0x000887C0 File Offset: 0x000869C0
		public unsafe AmmoSlotManager _ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoSlotManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005214 RID: 21012
		// (get) Token: 0x0600FE06 RID: 65030 RVA: 0x0041212C File Offset: 0x0041032C
		// (set) Token: 0x0600FE07 RID: 65031 RVA: 0x000887DF File Offset: 0x000869DF
		public unsafe DroneRanchDataProvider _ranchDataProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ranchDataProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneRanchDataProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__ranchDataProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005215 RID: 21013
		// (get) Token: 0x0600FE08 RID: 65032 RVA: 0x0041215C File Offset: 0x0041035C
		// (set) Token: 0x0600FE09 RID: 65033 RVA: 0x000887FE File Offset: 0x000869FE
		public unsafe QuantumDroneAudioController _audioController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__audioController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAudioController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__audioController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005216 RID: 21014
		// (get) Token: 0x0600FE0A RID: 65034 RVA: 0x0041218C File Offset: 0x0041038C
		// (set) Token: 0x0600FE0B RID: 65035 RVA: 0x0008881D File Offset: 0x00086A1D
		public unsafe static HashSet<GameObject> SOURCE_BLOCKLIST
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RanchDrone.NativeFieldInfoPtr_SOURCE_BLOCKLIST, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GameObject>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDrone.NativeFieldInfoPtr_SOURCE_BLOCKLIST, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005217 RID: 21015
		// (get) Token: 0x0600FE0C RID: 65036 RVA: 0x004121B4 File Offset: 0x004103B4
		// (set) Token: 0x0600FE0D RID: 65037 RVA: 0x0008882F File Offset: 0x00086A2F
		public unsafe static ReferenceCount<int> LANDPLOT_GRAYLIST
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RanchDrone.NativeFieldInfoPtr_LANDPLOT_GRAYLIST, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReferenceCount<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDrone.NativeFieldInfoPtr_LANDPLOT_GRAYLIST, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005218 RID: 21016
		// (get) Token: 0x0600FE0E RID: 65038 RVA: 0x004121DC File Offset: 0x004103DC
		// (set) Token: 0x0600FE0F RID: 65039 RVA: 0x00088841 File Offset: 0x00086A41
		public unsafe bool _initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__initialized)) = value;
			}
		}

		// Token: 0x17005219 RID: 21017
		// (get) Token: 0x0600FE10 RID: 65040 RVA: 0x00412204 File Offset: 0x00410404
		// (set) Token: 0x0600FE11 RID: 65041 RVA: 0x0008885C File Offset: 0x00086A5C
		public unsafe bool _justPlaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__justPlaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__justPlaced)) = value;
			}
		}

		// Token: 0x1700521A RID: 21018
		// (get) Token: 0x0600FE12 RID: 65042 RVA: 0x0041222C File Offset: 0x0041042C
		// (set) Token: 0x0600FE13 RID: 65043 RVA: 0x00088877 File Offset: 0x00086A77
		public unsafe bool _debugFrozen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__debugFrozen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__debugFrozen)) = value;
			}
		}

		// Token: 0x1700521B RID: 21019
		// (get) Token: 0x0600FE14 RID: 65044 RVA: 0x00412254 File Offset: 0x00410454
		// (set) Token: 0x0600FE15 RID: 65045 RVA: 0x00088892 File Offset: 0x00086A92
		public unsafe EnergyMode _lastEnergyMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__lastEnergyMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr__lastEnergyMode)) = value;
			}
		}

		// Token: 0x1700521C RID: 21020
		// (get) Token: 0x0600FE16 RID: 65046 RVA: 0x0041227C File Offset: 0x0041047C
		// (set) Token: 0x0600FE17 RID: 65047 RVA: 0x000888AD File Offset: 0x00086AAD
		public unsafe Vector3 SCStartPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCStartPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCStartPoint)) = value;
			}
		}

		// Token: 0x1700521D RID: 21021
		// (get) Token: 0x0600FE18 RID: 65048 RVA: 0x004122A4 File Offset: 0x004104A4
		// (set) Token: 0x0600FE19 RID: 65049 RVA: 0x000888C8 File Offset: 0x00086AC8
		public unsafe Vector3 SCDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCDir);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCDir)) = value;
			}
		}

		// Token: 0x1700521E RID: 21022
		// (get) Token: 0x0600FE1A RID: 65050 RVA: 0x004122CC File Offset: 0x004104CC
		// (set) Token: 0x0600FE1B RID: 65051 RVA: 0x000888E3 File Offset: 0x00086AE3
		public unsafe float SCMaxDist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCMaxDist);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCMaxDist)) = value;
			}
		}

		// Token: 0x1700521F RID: 21023
		// (get) Token: 0x0600FE1C RID: 65052 RVA: 0x004122F4 File Offset: 0x004104F4
		// (set) Token: 0x0600FE1D RID: 65053 RVA: 0x000888FE File Offset: 0x00086AFE
		public unsafe float SCRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCRadius)) = value;
			}
		}

		// Token: 0x17005220 RID: 21024
		// (get) Token: 0x0600FE1E RID: 65054 RVA: 0x0041231C File Offset: 0x0041051C
		// (set) Token: 0x0600FE1F RID: 65055 RVA: 0x00088919 File Offset: 0x00086B19
		public unsafe Vector3 SCHitPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCHitPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.NativeFieldInfoPtr_SCHitPoint)) = value;
			}
		}

		// Token: 0x0400A4AA RID: 42154
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A4AB RID: 42155
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A4AC RID: 42156
		private static readonly IntPtr NativeFieldInfoPtr__rigidbody;

		// Token: 0x0400A4AD RID: 42157
		private static readonly IntPtr NativeFieldInfoPtr__ranchDroneConfig;

		// Token: 0x0400A4AE RID: 42158
		private static readonly IntPtr NativeFieldInfoPtr__energyLevelConfig;

		// Token: 0x0400A4AF RID: 42159
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A4B0 RID: 42160
		private static readonly IntPtr NativeFieldInfoPtr__ammoSlotDefinition;

		// Token: 0x0400A4B1 RID: 42161
		private static readonly IntPtr NativeFieldInfoPtr__debugTextProvider;

		// Token: 0x0400A4B2 RID: 42162
		private static readonly IntPtr NativeFieldInfoPtr__energyBarRenderer;

		// Token: 0x0400A4B3 RID: 42163
		private static readonly IntPtr NativeFieldInfoPtr__overchargedZapGameObjects;

		// Token: 0x0400A4B4 RID: 42164
		private static readonly IntPtr NativeFieldInfoPtr__dynamicSourceSpherecastResults;

		// Token: 0x0400A4B5 RID: 42165
		private static readonly IntPtr NativeFieldInfoPtr__energyBarMaterial;

		// Token: 0x0400A4B6 RID: 42166
		private static readonly IntPtr NativeFieldInfoPtr__regularEnergyID;

		// Token: 0x0400A4B7 RID: 42167
		private static readonly IntPtr NativeFieldInfoPtr__overchargedEnergyID;

		// Token: 0x0400A4B8 RID: 42168
		private static readonly IntPtr NativeFieldInfoPtr__landAtStationId;

		// Token: 0x0400A4B9 RID: 42169
		private static readonly IntPtr NativeFieldInfoPtr__spawnId;

		// Token: 0x0400A4BA RID: 42170
		private static readonly IntPtr NativeFieldInfoPtr__idleId;

		// Token: 0x0400A4BB RID: 42171
		private static readonly IntPtr NativeFieldInfoPtr__droneDirector;

		// Token: 0x0400A4BC RID: 42172
		private static readonly IntPtr NativeFieldInfoPtr__droneStation;

		// Token: 0x0400A4BD RID: 42173
		private static readonly IntPtr NativeFieldInfoPtr__ranchMetadata;

		// Token: 0x0400A4BE RID: 42174
		private static readonly IntPtr NativeFieldInfoPtr__plexer;

		// Token: 0x0400A4BF RID: 42175
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A4C0 RID: 42176
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDir;

		// Token: 0x0400A4C1 RID: 42177
		private static readonly IntPtr NativeFieldInfoPtr__econDir;

		// Token: 0x0400A4C2 RID: 42178
		private static readonly IntPtr NativeFieldInfoPtr__taskConfig;

		// Token: 0x0400A4C3 RID: 42179
		private static readonly IntPtr NativeFieldInfoPtr__droneAnimator;

		// Token: 0x0400A4C4 RID: 42180
		private static readonly IntPtr NativeFieldInfoPtr__ammo;

		// Token: 0x0400A4C5 RID: 42181
		private static readonly IntPtr NativeFieldInfoPtr__ranchDataProvider;

		// Token: 0x0400A4C6 RID: 42182
		private static readonly IntPtr NativeFieldInfoPtr__audioController;

		// Token: 0x0400A4C7 RID: 42183
		private static readonly IntPtr NativeFieldInfoPtr_SOURCE_BLOCKLIST;

		// Token: 0x0400A4C8 RID: 42184
		private static readonly IntPtr NativeFieldInfoPtr_LANDPLOT_GRAYLIST;

		// Token: 0x0400A4C9 RID: 42185
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x0400A4CA RID: 42186
		private static readonly IntPtr NativeFieldInfoPtr__justPlaced;

		// Token: 0x0400A4CB RID: 42187
		private static readonly IntPtr NativeFieldInfoPtr__debugFrozen;

		// Token: 0x0400A4CC RID: 42188
		private static readonly IntPtr NativeFieldInfoPtr__lastEnergyMode;

		// Token: 0x0400A4CD RID: 42189
		private static readonly IntPtr NativeFieldInfoPtr_SCStartPoint;

		// Token: 0x0400A4CE RID: 42190
		private static readonly IntPtr NativeFieldInfoPtr_SCDir;

		// Token: 0x0400A4CF RID: 42191
		private static readonly IntPtr NativeFieldInfoPtr_SCMaxDist;

		// Token: 0x0400A4D0 RID: 42192
		private static readonly IntPtr NativeFieldInfoPtr_SCRadius;

		// Token: 0x0400A4D1 RID: 42193
		private static readonly IntPtr NativeFieldInfoPtr_SCHitPoint;

		// Token: 0x0400A4D2 RID: 42194
		private static readonly IntPtr NativeMethodInfoPtr_get_JustPlaced_Public_get_Boolean_0;

		// Token: 0x0400A4D3 RID: 42195
		private static readonly IntPtr NativeMethodInfoPtr_set_JustPlaced_Public_set_Void_Boolean_0;

		// Token: 0x0400A4D4 RID: 42196
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAnimatingToAtStation_Public_get_Boolean_0;

		// Token: 0x0400A4D5 RID: 42197
		private static readonly IntPtr NativeMethodInfoPtr_get_Ammo_Public_get_AmmoSlotManager_0;

		// Token: 0x0400A4D6 RID: 42198
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneAnimator_Public_get_QuantumDroneAnimator_0;

		// Token: 0x0400A4D7 RID: 42199
		private static readonly IntPtr NativeMethodInfoPtr_get_Plexer_Public_get_DroneBehaviorPlexer_0;

		// Token: 0x0400A4D8 RID: 42200
		private static readonly IntPtr NativeMethodInfoPtr_get_EnergyDepleteTime_Public_get_Double_0;

		// Token: 0x0400A4D9 RID: 42201
		private static readonly IntPtr NativeMethodInfoPtr_get_Config_Public_get_RanchDroneConfig_0;

		// Token: 0x0400A4DA RID: 42202
		private static readonly IntPtr NativeMethodInfoPtr_get_DynamicSourceSpherecastResults_Public_get_Il2CppStructArray_1_RaycastHit_0;

		// Token: 0x0400A4DB RID: 42203
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioController_Public_get_QuantumDroneAudioController_0;

		// Token: 0x0400A4DC RID: 42204
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioMetadata_Public_get_RanchDroneAudioMetadata_0;

		// Token: 0x0400A4DD RID: 42205
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneTaskConfig_0;

		// Token: 0x0400A4DE RID: 42206
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_Void_0;

		// Token: 0x0400A4DF RID: 42207
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0;

		// Token: 0x0400A4E0 RID: 42208
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneStationGadgetModel_0;

		// Token: 0x0400A4E1 RID: 42209
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_DroneStation_RanchMetadata_DroneRanchDataProvider_DroneTaskConfig_Spline_0;

		// Token: 0x0400A4E2 RID: 42210
		private static readonly IntPtr NativeMethodInfoPtr_InitStart_Public_Void_Boolean_0;

		// Token: 0x0400A4E3 RID: 42211
		private static readonly IntPtr NativeMethodInfoPtr_OnIsDroneAtStationValueChanged_Private_Void_Boolean_Boolean_0;

		// Token: 0x0400A4E4 RID: 42212
		private static readonly IntPtr NativeMethodInfoPtr_GatherTargetTasks_Public_List_1_DroneTaskTarget_0;

		// Token: 0x0400A4E5 RID: 42213
		private static readonly IntPtr NativeMethodInfoPtr_GatherSourceTasks_Public_List_1_DroneTaskSource_DroneTaskTarget_0;

		// Token: 0x0400A4E6 RID: 42214
		private static readonly IntPtr NativeMethodInfoPtr_GatherSinkTasks_Public_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0;

		// Token: 0x0400A4E7 RID: 42215
		private static readonly IntPtr NativeMethodInfoPtr_GatherTargetTask_Public_DroneTaskTarget_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x0400A4E8 RID: 42216
		private static readonly IntPtr NativeMethodInfoPtr_GatherSourceTask_Public_DroneTaskSource_DroneTaskSourceType_0;

		// Token: 0x0400A4E9 RID: 42217
		private static readonly IntPtr NativeMethodInfoPtr_GatherSinkTask_Public_DroneTaskSink_DroneTaskSinkType_0;

		// Token: 0x0400A4EA RID: 42218
		private static readonly IntPtr NativeMethodInfoPtr_AssignTask_Public_Void_DroneTask_0;

		// Token: 0x0400A4EB RID: 42219
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentEnergy_Public_Single_0;

		// Token: 0x0400A4EC RID: 42220
		private static readonly IntPtr NativeMethodInfoPtr_OnEnergyModeChanged_Private_Void_EnergyMode_0;

		// Token: 0x0400A4ED RID: 42221
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEnergy_Public_Void_Single_EnergyMode_0;

		// Token: 0x0400A4EE RID: 42222
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0;

		// Token: 0x0400A4EF RID: 42223
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOverchargedZaps_Private_Void_EnergyMode_0;

		// Token: 0x0400A4F0 RID: 42224
		private static readonly IntPtr NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0;

		// Token: 0x0400A4F1 RID: 42225
		private static readonly IntPtr NativeMethodInfoPtr_ResetToStation_Public_Void_0;

		// Token: 0x0400A4F2 RID: 42226
		private static readonly IntPtr NativeMethodInfoPtr_MoveDroneToStation_Public_Void_0;

		// Token: 0x0400A4F3 RID: 42227
		private static readonly IntPtr NativeMethodInfoPtr_RegistryFixedUpdate_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A4F4 RID: 42228
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDebugText_Private_Void_0;

		// Token: 0x0400A4F5 RID: 42229
		private static readonly IntPtr NativeMethodInfoPtr_GetTaskData_Public_DroneTaskData_0;

		// Token: 0x0400A4F6 RID: 42230
		private static readonly IntPtr NativeMethodInfoPtr_GetModel_Public_RanchDroneModel_0;

		// Token: 0x0400A4F7 RID: 42231
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x0400A4F8 RID: 42232
		private static readonly IntPtr NativeMethodInfoPtr_DestroyDrone_Public_Void_0;

		// Token: 0x0400A4F9 RID: 42233
		private static readonly IntPtr NativeMethodInfoPtr_ForceResting_Public_Void_0;

		// Token: 0x0400A4FA RID: 42234
		private static readonly IntPtr NativeMethodInfoPtr_ForceDumpAmmoAndDestroy_Public_Void_0;

		// Token: 0x0400A4FB RID: 42235
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDroneSFX_Private_Void_Boolean_0;

		// Token: 0x0400A4FC RID: 42236
		private static readonly IntPtr NativeMethodInfoPtr_GetCatchUpActionDur_Public_Double_Double_0;

		// Token: 0x0400A4FD RID: 42237
		private static readonly IntPtr NativeMethodInfoPtr_OnActionDumpAmmo_Public_Static_Boolean_RanchDrone_RanchDroneModel_TimeDirector_byref_Double_0;

		// Token: 0x0400A4FE RID: 42238
		private static readonly IntPtr NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0;

		// Token: 0x0400A4FF RID: 42239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020017A5 RID: 6053
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDrone+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601942E RID: 103470 RVA: 0x005E5ACC File Offset: 0x005E3CCC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr);
				RanchDrone.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, "<>9");
				RanchDrone.__c.NativeFieldInfoPtr___9__67_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, "<>9__67_0");
				RanchDrone.__c.NativeFieldInfoPtr___9__67_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, "<>9__67_1");
				RanchDrone.__c.NativeFieldInfoPtr___9__67_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, "<>9__67_2");
				RanchDrone.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, 100694429);
				RanchDrone.__c.NativeMethodInfoPtr__GatherSourceTask_b__67_0_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, 100694430);
				RanchDrone.__c.NativeMethodInfoPtr__GatherSourceTask_b__67_1_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, 100694431);
				RanchDrone.__c.NativeMethodInfoPtr__GatherSourceTask_b__67_2_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr, 100694432);
			}

			// Token: 0x0601942F RID: 103471 RVA: 0x005E5B98 File Offset: 0x005E3D98
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDrone.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019430 RID: 103472 RVA: 0x005E5BD4 File Offset: 0x005E3DD4
			[CallerCount(0)]
			public unsafe GameObjectActorModelIdentifiableIndex _GatherSourceTask_b__67_0(CellDirector c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c.NativeMethodInfoPtr__GatherSourceTask_b__67_0_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObjectActorModelIdentifiableIndex>(intPtr3) : null;
			}

			// Token: 0x06019431 RID: 103473 RVA: 0x005E5C24 File Offset: 0x005E3E24
			[CallerCount(0)]
			public unsafe GameObjectActorModelIdentifiableIndex _GatherSourceTask_b__67_1(CellDirector c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c.NativeMethodInfoPtr__GatherSourceTask_b__67_1_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObjectActorModelIdentifiableIndex>(intPtr3) : null;
			}

			// Token: 0x06019432 RID: 103474 RVA: 0x005E5C74 File Offset: 0x005E3E74
			[CallerCount(0)]
			public unsafe GameObjectActorModelIdentifiableIndex _GatherSourceTask_b__67_2(CellDirector c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c.NativeMethodInfoPtr__GatherSourceTask_b__67_2_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObjectActorModelIdentifiableIndex>(intPtr3) : null;
			}

			// Token: 0x06019433 RID: 103475 RVA: 0x000D339F File Offset: 0x000D159F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008127 RID: 33063
			// (get) Token: 0x06019434 RID: 103476 RVA: 0x005E5CC4 File Offset: 0x005E3EC4
			// (set) Token: 0x06019435 RID: 103477 RVA: 0x000D33A8 File Offset: 0x000D15A8
			public unsafe static RanchDrone.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDrone.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDrone.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008128 RID: 33064
			// (get) Token: 0x06019436 RID: 103478 RVA: 0x005E5CEC File Offset: 0x005E3EEC
			// (set) Token: 0x06019437 RID: 103479 RVA: 0x000D33BA File Offset: 0x000D15BA
			public unsafe static Func<CellDirector, GameObjectActorModelIdentifiableIndex> __9__67_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDrone.__c.NativeFieldInfoPtr___9__67_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CellDirector, GameObjectActorModelIdentifiableIndex>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDrone.__c.NativeFieldInfoPtr___9__67_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008129 RID: 33065
			// (get) Token: 0x06019438 RID: 103480 RVA: 0x005E5D14 File Offset: 0x005E3F14
			// (set) Token: 0x06019439 RID: 103481 RVA: 0x000D33CC File Offset: 0x000D15CC
			public unsafe static Func<CellDirector, GameObjectActorModelIdentifiableIndex> __9__67_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDrone.__c.NativeFieldInfoPtr___9__67_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CellDirector, GameObjectActorModelIdentifiableIndex>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDrone.__c.NativeFieldInfoPtr___9__67_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700812A RID: 33066
			// (get) Token: 0x0601943A RID: 103482 RVA: 0x005E5D3C File Offset: 0x005E3F3C
			// (set) Token: 0x0601943B RID: 103483 RVA: 0x000D33DE File Offset: 0x000D15DE
			public unsafe static Func<CellDirector, GameObjectActorModelIdentifiableIndex> __9__67_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDrone.__c.NativeFieldInfoPtr___9__67_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CellDirector, GameObjectActorModelIdentifiableIndex>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDrone.__c.NativeFieldInfoPtr___9__67_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010533 RID: 66867
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010534 RID: 66868
			private static readonly IntPtr NativeFieldInfoPtr___9__67_0;

			// Token: 0x04010535 RID: 66869
			private static readonly IntPtr NativeFieldInfoPtr___9__67_1;

			// Token: 0x04010536 RID: 66870
			private static readonly IntPtr NativeFieldInfoPtr___9__67_2;

			// Token: 0x04010537 RID: 66871
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010538 RID: 66872
			private static readonly IntPtr NativeMethodInfoPtr__GatherSourceTask_b__67_0_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0;

			// Token: 0x04010539 RID: 66873
			private static readonly IntPtr NativeMethodInfoPtr__GatherSourceTask_b__67_1_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0;

			// Token: 0x0401053A RID: 66874
			private static readonly IntPtr NativeMethodInfoPtr__GatherSourceTask_b__67_2_Internal_GameObjectActorModelIdentifiableIndex_CellDirector_0;
		}

		// Token: 0x020017A6 RID: 6054
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDrone+<>c__DisplayClass64_0")]
		public sealed class __c__DisplayClass64_0 : Il2CppSystem.Object
		{
			// Token: 0x0601943C RID: 103484 RVA: 0x005E5D64 File Offset: 0x005E3F64
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass64_0()
			{
				Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "<>c__DisplayClass64_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr);
				RanchDrone.__c__DisplayClass64_0.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr, "target");
				RanchDrone.__c__DisplayClass64_0.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr, "<>9__1");
				RanchDrone.__c__DisplayClass64_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr, 100694433);
				RanchDrone.__c__DisplayClass64_0.NativeMethodInfoPtr__GatherSourceTasks_b__0_Internal_Boolean_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr, 100694434);
				RanchDrone.__c__DisplayClass64_0.NativeMethodInfoPtr__GatherSourceTasks_b__1_Internal_Boolean_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr, 100694435);
			}

			// Token: 0x0601943D RID: 103485 RVA: 0x005E5DF4 File Offset: 0x005E3FF4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass64_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass64_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c__DisplayClass64_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601943E RID: 103486 RVA: 0x005E5E30 File Offset: 0x005E4030
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320865, XrefRangeEnd = 320876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GatherSourceTasks_b__0(DroneTaskSource s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c__DisplayClass64_0.NativeMethodInfoPtr__GatherSourceTasks_b__0_Internal_Boolean_DroneTaskSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601943F RID: 103487 RVA: 0x005E5E80 File Offset: 0x005E4080
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320876, XrefRangeEnd = 320880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GatherSourceTasks_b__1(IRanchDroneSourceProgram p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c__DisplayClass64_0.NativeMethodInfoPtr__GatherSourceTasks_b__1_Internal_Boolean_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019440 RID: 103488 RVA: 0x000D33F0 File Offset: 0x000D15F0
			public __c__DisplayClass64_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700812B RID: 33067
			// (get) Token: 0x06019441 RID: 103489 RVA: 0x005E5ED0 File Offset: 0x005E40D0
			// (set) Token: 0x06019442 RID: 103490 RVA: 0x000D33F9 File Offset: 0x000D15F9
			public unsafe DroneTaskTarget target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass64_0.NativeFieldInfoPtr_target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass64_0.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700812C RID: 33068
			// (get) Token: 0x06019443 RID: 103491 RVA: 0x005E5F00 File Offset: 0x005E4100
			// (set) Token: 0x06019444 RID: 103492 RVA: 0x000D3418 File Offset: 0x000D1618
			public unsafe Func<IRanchDroneSourceProgram, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass64_0.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IRanchDroneSourceProgram, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass64_0.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401053B RID: 66875
			private static readonly IntPtr NativeFieldInfoPtr_target;

			// Token: 0x0401053C RID: 66876
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x0401053D RID: 66877
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401053E RID: 66878
			private static readonly IntPtr NativeMethodInfoPtr__GatherSourceTasks_b__0_Internal_Boolean_DroneTaskSource_0;

			// Token: 0x0401053F RID: 66879
			private static readonly IntPtr NativeMethodInfoPtr__GatherSourceTasks_b__1_Internal_Boolean_IRanchDroneSourceProgram_0;
		}

		// Token: 0x020017A7 RID: 6055
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDrone+<>c__DisplayClass65_0")]
		public sealed class __c__DisplayClass65_0 : Il2CppSystem.Object
		{
			// Token: 0x06019445 RID: 103493 RVA: 0x005E5F30 File Offset: 0x005E4130
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass65_0()
			{
				Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDrone>.NativeClassPtr, "<>c__DisplayClass65_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr);
				RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr, "target");
				RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr_taskSourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr, "taskSourceType");
				RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr, "<>9__1");
				RanchDrone.__c__DisplayClass65_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr, 100694436);
				RanchDrone.__c__DisplayClass65_0.NativeMethodInfoPtr__GatherSinkTasks_b__0_Internal_Boolean_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr, 100694437);
				RanchDrone.__c__DisplayClass65_0.NativeMethodInfoPtr__GatherSinkTasks_b__1_Internal_Boolean_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr, 100694438);
			}

			// Token: 0x06019446 RID: 103494 RVA: 0x005E5FD4 File Offset: 0x005E41D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass65_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDrone.__c__DisplayClass65_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c__DisplayClass65_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019447 RID: 103495 RVA: 0x005E6010 File Offset: 0x005E4210
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320880, XrefRangeEnd = 320890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GatherSinkTasks_b__0(DroneTaskSink s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c__DisplayClass65_0.NativeMethodInfoPtr__GatherSinkTasks_b__0_Internal_Boolean_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019448 RID: 103496 RVA: 0x005E6060 File Offset: 0x005E4260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320890, XrefRangeEnd = 320894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GatherSinkTasks_b__1(IRanchDroneSinkProgram p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDrone.__c__DisplayClass65_0.NativeMethodInfoPtr__GatherSinkTasks_b__1_Internal_Boolean_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019449 RID: 103497 RVA: 0x000D3437 File Offset: 0x000D1637
			public __c__DisplayClass65_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700812D RID: 33069
			// (get) Token: 0x0601944A RID: 103498 RVA: 0x005E60B0 File Offset: 0x005E42B0
			// (set) Token: 0x0601944B RID: 103499 RVA: 0x000D3440 File Offset: 0x000D1640
			public unsafe DroneTaskTarget target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr_target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700812E RID: 33070
			// (get) Token: 0x0601944C RID: 103500 RVA: 0x005E60E0 File Offset: 0x005E42E0
			// (set) Token: 0x0601944D RID: 103501 RVA: 0x000D345F File Offset: 0x000D165F
			public unsafe DroneTaskSourceType taskSourceType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr_taskSourceType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr_taskSourceType)) = value;
				}
			}

			// Token: 0x1700812F RID: 33071
			// (get) Token: 0x0601944E RID: 103502 RVA: 0x005E6108 File Offset: 0x005E4308
			// (set) Token: 0x0601944F RID: 103503 RVA: 0x000D347A File Offset: 0x000D167A
			public unsafe Func<IRanchDroneSinkProgram, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IRanchDroneSinkProgram, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDrone.__c__DisplayClass65_0.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010540 RID: 66880
			private static readonly IntPtr NativeFieldInfoPtr_target;

			// Token: 0x04010541 RID: 66881
			private static readonly IntPtr NativeFieldInfoPtr_taskSourceType;

			// Token: 0x04010542 RID: 66882
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x04010543 RID: 66883
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010544 RID: 66884
			private static readonly IntPtr NativeMethodInfoPtr__GatherSinkTasks_b__0_Internal_Boolean_DroneTaskSink_0;

			// Token: 0x04010545 RID: 66885
			private static readonly IntPtr NativeMethodInfoPtr__GatherSinkTasks_b__1_Internal_Boolean_IRanchDroneSinkProgram_0;
		}
	}
}
