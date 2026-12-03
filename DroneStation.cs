using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.ErrorHandling;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BED RID: 3053
	public class DroneStation : SRBehaviour
	{
		// Token: 0x0600F8A4 RID: 63652 RVA: 0x00400CF8 File Offset: 0x003FEEF8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStation()
		{
			Il2CppClassPointerStore<DroneStation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStation>.NativeClassPtr);
			DroneStation.NativeFieldInfoPtr_OnEnergyEmptyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "OnEnergyEmptyChanged");
			DroneStation.NativeFieldInfoPtr_OnTaskChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "OnTaskChanged");
			DroneStation.NativeFieldInfoPtr_OnDroneExtractionStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "OnDroneExtractionStateChanged");
			DroneStation.NativeFieldInfoPtr__droneTaskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_droneTaskConfig");
			DroneStation.NativeFieldInfoPtr__debugInfoMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_debugInfoMesh");
			DroneStation.NativeFieldInfoPtr__debugBatteryText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_debugBatteryText");
			DroneStation.NativeFieldInfoPtr__fuelDepositor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_fuelDepositor");
			DroneStation.NativeFieldInfoPtr__spawnPosObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_spawnPosObj");
			DroneStation.NativeFieldInfoPtr__energyLevelConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_energyLevelConfig");
			DroneStation.NativeFieldInfoPtr__energyBarRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_energyBarRenderer");
			DroneStation.NativeFieldInfoPtr__spline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_spline");
			DroneStation.NativeFieldInfoPtr__droneArriveTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_droneArriveTransform");
			DroneStation.NativeFieldInfoPtr__droneStationAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_droneStationAnimator");
			DroneStation.NativeFieldInfoPtr__explorerDroneConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_explorerDroneConfig");
			DroneStation.NativeFieldInfoPtr__errorStringProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_errorStringProvider");
			DroneStation.NativeFieldInfoPtr__undockedHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_undockedHash");
			DroneStation.NativeFieldInfoPtr__uploadHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_uploadHash");
			DroneStation.NativeFieldInfoPtr__spawnHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_spawnHash");
			DroneStation.NativeFieldInfoPtr__energyBarMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_energyBarMaterial");
			DroneStation.NativeFieldInfoPtr__regularEnergyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_regularEnergyID");
			DroneStation.NativeFieldInfoPtr__overchargedEnergyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_overchargedEnergyID");
			DroneStation.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_model");
			DroneStation.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_gadget");
			DroneStation.NativeFieldInfoPtr__regionMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_regionMember");
			DroneStation.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_timeDir");
			DroneStation.NativeFieldInfoPtr__ranchDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_ranchDrone");
			DroneStation.NativeFieldInfoPtr__explorerDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_explorerDrone");
			DroneStation.NativeFieldInfoPtr__sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_sceneGroup");
			DroneStation.NativeFieldInfoPtr__resourceData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_resourceData");
			DroneStation.NativeFieldInfoPtr__nearbyResourceTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_nearbyResourceTypes");
			DroneStation.NativeFieldInfoPtr__lastEnergyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_lastEnergyValue");
			DroneStation.NativeFieldInfoPtr__justPlaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_justPlaced");
			DroneStation.NativeFieldInfoPtr__explorerDroneMaterialSwapGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_explorerDroneMaterialSwapGroups");
			DroneStation.NativeFieldInfoPtr__debugForceStationMismatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_debugForceStationMismatch");
			DroneStation.NativeFieldInfoPtr__errorPopupPending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "_errorPopupPending");
			DroneStation.NativeMethodInfoPtr_add_OnEnergyEmptyChanged_Public_add_Void_OnEnergyEmptyChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693853);
			DroneStation.NativeMethodInfoPtr_remove_OnEnergyEmptyChanged_Public_rem_Void_OnEnergyEmptyChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693854);
			DroneStation.NativeMethodInfoPtr_add_OnTaskChanged_Public_add_Void_OnTaskChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693855);
			DroneStation.NativeMethodInfoPtr_remove_OnTaskChanged_Public_rem_Void_OnTaskChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693856);
			DroneStation.NativeMethodInfoPtr_add_OnDroneExtractionStateChanged_Public_Virtual_Final_New_add_Void_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693857);
			DroneStation.NativeMethodInfoPtr_remove_OnDroneExtractionStateChanged_Public_Virtual_Final_New_rem_Void_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693858);
			DroneStation.NativeMethodInfoPtr_OnRuntimeInitialized_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693859);
			DroneStation.NativeMethodInfoPtr_get_DroneArriveTransform_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693860);
			DroneStation.NativeMethodInfoPtr_get_RanchDrone_Public_get_RanchDrone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693861);
			DroneStation.NativeMethodInfoPtr_get_ExplorerDrone_Public_get_ExplorerDrone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693862);
			DroneStation.NativeMethodInfoPtr_GetEnergyMode_Public_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693863);
			DroneStation.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693864);
			DroneStation.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693865);
			DroneStation.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693866);
			DroneStation.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693867);
			DroneStation.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693868);
			DroneStation.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693869);
			DroneStation.NativeMethodInfoPtr_ConfigureRanchDrone_Private_Void_RanchDrone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693870);
			DroneStation.NativeMethodInfoPtr_ConfigureExplorerDrone_Private_Void_ExplorerDrone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693871);
			DroneStation.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693872);
			DroneStation.NativeMethodInfoPtr_SetDebugInfoText_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693873);
			DroneStation.NativeMethodInfoPtr_SetDebugTextEnabled_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693874);
			DroneStation.NativeMethodInfoPtr_OnEnergyDepleteTimeChanged_Private_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693875);
			DroneStation.NativeMethodInfoPtr_UpdateEnergy_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693876);
			DroneStation.NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693877);
			DroneStation.NativeMethodInfoPtr_OnIsDroneAtStationChanged_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693878);
			DroneStation.NativeMethodInfoPtr_SetIsDroneAtStation_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693879);
			DroneStation.NativeMethodInfoPtr_SetDroneStationUploadParameter_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693880);
			DroneStation.NativeMethodInfoPtr_RegisterStationAndSpawnRanchDrone_Private_RanchDrone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693881);
			DroneStation.NativeMethodInfoPtr_RegisterStationAndSpawnExplorerDrone_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693882);
			DroneStation.NativeMethodInfoPtr_Deactivate_Private_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693883);
			DroneStation.NativeMethodInfoPtr_GetSpawnTransform_Public_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693884);
			DroneStation.NativeMethodInfoPtr_GetDroneType_Public_Virtual_Final_New_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693885);
			DroneStation.NativeMethodInfoPtr_GatherRanchPossibleTaskTargets_Public_Virtual_Final_New_List_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693886);
			DroneStation.NativeMethodInfoPtr_GatherRanchPossibleTaskSources_Public_Virtual_Final_New_List_1_DroneTaskSource_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693887);
			DroneStation.NativeMethodInfoPtr_GatherRanchPossibleTaskSinks_Public_Virtual_Final_New_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693888);
			DroneStation.NativeMethodInfoPtr_AssignRanchTask_Public_Virtual_Final_New_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693889);
			DroneStation.NativeMethodInfoPtr_GatherExplorerPossibleTaskTargets_Public_Virtual_Final_New_List_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693890);
			DroneStation.NativeMethodInfoPtr_AssignExplorerTask_Public_Virtual_Final_New_Void_DroneTaskTarget_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693891);
			DroneStation.NativeMethodInfoPtr_AssignCloudExtractionMode_Public_Virtual_Final_New_Void_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693892);
			DroneStation.NativeMethodInfoPtr_GetCurrentTaskData_Public_Virtual_Final_New_DroneTaskData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693893);
			DroneStation.NativeMethodInfoPtr_AssignTaskNone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693894);
			DroneStation.NativeMethodInfoPtr_OnGadgetPlaced_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693895);
			DroneStation.NativeMethodInfoPtr_GetGadgetRangeSize_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693896);
			DroneStation.NativeMethodInfoPtr_ShowInvalidDroneStationPopup_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693897);
			DroneStation.NativeMethodInfoPtr_GenerateAndRegisterPoints_Public_Void_ExplorerDrone_List_1_DiscoverableResourceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693898);
			DroneStation.NativeMethodInfoPtr_DeregisterPoints_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693899);
			DroneStation.NativeMethodInfoPtr_GetPoints_Public_List_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693900);
			DroneStation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, 100693901);
		}

		// Token: 0x0600F8A5 RID: 63653 RVA: 0x004013B8 File Offset: 0x003FF5B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317015, RefRangeEnd = 317016, XrefRangeStart = 317011, XrefRangeEnd = 317015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnEnergyEmptyChanged(DroneStation.OnEnergyEmptyChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_add_OnEnergyEmptyChanged_Public_add_Void_OnEnergyEmptyChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8A6 RID: 63654 RVA: 0x004013FC File Offset: 0x003FF5FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317020, RefRangeEnd = 317021, XrefRangeStart = 317016, XrefRangeEnd = 317020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnEnergyEmptyChanged(DroneStation.OnEnergyEmptyChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_remove_OnEnergyEmptyChanged_Public_rem_Void_OnEnergyEmptyChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8A7 RID: 63655 RVA: 0x00401440 File Offset: 0x003FF640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317025, RefRangeEnd = 317026, XrefRangeStart = 317021, XrefRangeEnd = 317025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnTaskChanged(DroneStation.OnTaskChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_add_OnTaskChanged_Public_add_Void_OnTaskChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8A8 RID: 63656 RVA: 0x00401484 File Offset: 0x003FF684
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317030, RefRangeEnd = 317031, XrefRangeStart = 317026, XrefRangeEnd = 317030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnTaskChanged(DroneStation.OnTaskChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_remove_OnTaskChanged_Public_rem_Void_OnTaskChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8A9 RID: 63657 RVA: 0x004014C8 File Offset: 0x003FF6C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317035, RefRangeEnd = 317037, XrefRangeStart = 317031, XrefRangeEnd = 317035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_OnDroneExtractionStateChanged(IDroneTaskAssignable.DroneExtractionStateDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_add_OnDroneExtractionStateChanged_Public_Virtual_Final_New_add_Void_DroneExtractionStateDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8AA RID: 63658 RVA: 0x0040150C File Offset: 0x003FF70C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317041, RefRangeEnd = 317043, XrefRangeStart = 317037, XrefRangeEnd = 317041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_OnDroneExtractionStateChanged(IDroneTaskAssignable.DroneExtractionStateDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_remove_OnDroneExtractionStateChanged_Public_Virtual_Final_New_rem_Void_DroneExtractionStateDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8AB RID: 63659 RVA: 0x00401550 File Offset: 0x003FF750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317043, XrefRangeEnd = 317046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnRuntimeInitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_OnRuntimeInitialized_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005037 RID: 20535
		// (get) Token: 0x0600F8AC RID: 63660 RVA: 0x00401578 File Offset: 0x003FF778
		public unsafe Transform DroneArriveTransform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_get_DroneArriveTransform_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x17005038 RID: 20536
		// (get) Token: 0x0600F8AD RID: 63661 RVA: 0x004015B8 File Offset: 0x003FF7B8
		public unsafe RanchDrone RanchDrone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_get_RanchDrone_Public_get_RanchDrone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr3) : null;
			}
		}

		// Token: 0x17005039 RID: 20537
		// (get) Token: 0x0600F8AE RID: 63662 RVA: 0x004015F8 File Offset: 0x003FF7F8
		public unsafe ExplorerDrone ExplorerDrone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_get_ExplorerDrone_Public_get_ExplorerDrone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDrone>(intPtr3) : null;
			}
		}

		// Token: 0x0600F8AF RID: 63663 RVA: 0x00401638 File Offset: 0x003FF838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317048, RefRangeEnd = 317049, XrefRangeStart = 317046, XrefRangeEnd = 317048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnergyMode GetEnergyMode(float energy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GetEnergyMode_Public_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F8B0 RID: 63664 RVA: 0x00401684 File Offset: 0x003FF884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317049, XrefRangeEnd = 317061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B1 RID: 63665 RVA: 0x004016B8 File Offset: 0x003FF8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317061, XrefRangeEnd = 317116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B2 RID: 63666 RVA: 0x004016EC File Offset: 0x003FF8EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317116, XrefRangeEnd = 317145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B3 RID: 63667 RVA: 0x00401720 File Offset: 0x003FF920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317145, XrefRangeEnd = 317163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B4 RID: 63668 RVA: 0x00401764 File Offset: 0x003FF964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317163, XrefRangeEnd = 317201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B5 RID: 63669 RVA: 0x004017A8 File Offset: 0x003FF9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317201, XrefRangeEnd = 317242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B6 RID: 63670 RVA: 0x004017DC File Offset: 0x003FF9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317242, XrefRangeEnd = 317259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureRanchDrone(RanchDrone drone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_ConfigureRanchDrone_Private_Void_RanchDrone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B7 RID: 63671 RVA: 0x00401820 File Offset: 0x003FFA20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317289, RefRangeEnd = 317290, XrefRangeStart = 317259, XrefRangeEnd = 317289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureExplorerDrone(ExplorerDrone explorerDrone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(explorerDrone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_ConfigureExplorerDrone_Private_Void_ExplorerDrone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B8 RID: 63672 RVA: 0x00401864 File Offset: 0x003FFA64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317290, XrefRangeEnd = 317291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8B9 RID: 63673 RVA: 0x00401898 File Offset: 0x003FFA98
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDebugInfoText(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_SetDebugInfoText_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8BA RID: 63674 RVA: 0x004018DC File Offset: 0x003FFADC
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDebugTextEnabled(bool isEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_SetDebugTextEnabled_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8BB RID: 63675 RVA: 0x0040191C File Offset: 0x003FFB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317291, XrefRangeEnd = 317292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnergyDepleteTimeChanged(double oldDepleteTime, double newDepleteTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldDepleteTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newDepleteTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_OnEnergyDepleteTimeChanged_Private_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8BC RID: 63676 RVA: 0x00401968 File Offset: 0x003FFB68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 317305, RefRangeEnd = 317308, XrefRangeStart = 317292, XrefRangeEnd = 317305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEnergy(bool checkIfChanged = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref checkIfChanged;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_UpdateEnergy_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8BD RID: 63677 RVA: 0x004019A8 File Offset: 0x003FFBA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317308, XrefRangeEnd = 317313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEnergyBar(EnergyMode newEnergyMode, float currEnergy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newEnergyMode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currEnergy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8BE RID: 63678 RVA: 0x004019F4 File Offset: 0x003FFBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317313, XrefRangeEnd = 317315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnIsDroneAtStationChanged(bool oldValue, bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_OnIsDroneAtStationChanged_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8BF RID: 63679 RVA: 0x00401A40 File Offset: 0x003FFC40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317319, RefRangeEnd = 317321, XrefRangeStart = 317315, XrefRangeEnd = 317319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIsDroneAtStation(bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_SetIsDroneAtStation_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8C0 RID: 63680 RVA: 0x00401A80 File Offset: 0x003FFC80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317323, RefRangeEnd = 317325, XrefRangeStart = 317321, XrefRangeEnd = 317323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDroneStationUploadParameter(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_SetDroneStationUploadParameter_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8C1 RID: 63681 RVA: 0x00401AC0 File Offset: 0x003FFCC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317325, XrefRangeEnd = 317348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDrone RegisterStationAndSpawnRanchDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_RegisterStationAndSpawnRanchDrone_Private_RanchDrone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr3) : null;
		}

		// Token: 0x0600F8C2 RID: 63682 RVA: 0x00401B00 File Offset: 0x003FFD00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317348, XrefRangeEnd = 317377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterStationAndSpawnExplorerDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_RegisterStationAndSpawnExplorerDrone_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8C3 RID: 63683 RVA: 0x00401B34 File Offset: 0x003FFD34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317377, XrefRangeEnd = 317393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Deactivate(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_Deactivate_Private_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8C4 RID: 63684 RVA: 0x00401B78 File Offset: 0x003FFD78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 317394, RefRangeEnd = 317399, XrefRangeStart = 317393, XrefRangeEnd = 317394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform GetSpawnTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GetSpawnTransform_Public_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x0600F8C5 RID: 63685 RVA: 0x00401BB8 File Offset: 0x003FFDB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317399, RefRangeEnd = 317401, XrefRangeStart = 317399, XrefRangeEnd = 317399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DroneType GetDroneType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GetDroneType_Public_Virtual_Final_New_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F8C6 RID: 63686 RVA: 0x00401BF4 File Offset: 0x003FFDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317401, XrefRangeEnd = 317402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<DroneTaskTarget> GatherRanchPossibleTaskTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GatherRanchPossibleTaskTargets_Public_Virtual_Final_New_List_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskTarget>>(intPtr3) : null;
		}

		// Token: 0x0600F8C7 RID: 63687 RVA: 0x00401C34 File Offset: 0x003FFE34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317402, XrefRangeEnd = 317403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<DroneTaskSource> GatherRanchPossibleTaskSources(DroneTaskTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GatherRanchPossibleTaskSources_Public_Virtual_Final_New_List_1_DroneTaskSource_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskSource>>(intPtr3) : null;
		}

		// Token: 0x0600F8C8 RID: 63688 RVA: 0x00401C84 File Offset: 0x003FFE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317403, XrefRangeEnd = 317404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<DroneTaskSink> GatherRanchPossibleTaskSinks(DroneTaskTarget target, DroneTaskSourceType taskSourceType = DroneTaskSourceType.NONE)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskSourceType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GatherRanchPossibleTaskSinks_Public_Virtual_Final_New_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskSink>>(intPtr3) : null;
		}

		// Token: 0x0600F8C9 RID: 63689 RVA: 0x00401CE4 File Offset: 0x003FFEE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317441, RefRangeEnd = 317442, XrefRangeStart = 317404, XrefRangeEnd = 317441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AssignRanchTask(DroneTaskTarget target, DroneTaskSource source, DroneTaskSink sink, bool sendAnalytics = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sink);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendAnalytics;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_AssignRanchTask_Public_Virtual_Final_New_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8CA RID: 63690 RVA: 0x00401D58 File Offset: 0x003FFF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317442, XrefRangeEnd = 317453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<DroneTaskTarget> GatherExplorerPossibleTaskTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GatherExplorerPossibleTaskTargets_Public_Virtual_Final_New_List_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTaskTarget>>(intPtr3) : null;
		}

		// Token: 0x0600F8CB RID: 63691 RVA: 0x00401D98 File Offset: 0x003FFF98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317453, XrefRangeEnd = 317492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AssignExplorerTask(DroneTaskTarget target, bool sendAnalytics = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sendAnalytics;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_AssignExplorerTask_Public_Virtual_Final_New_Void_DroneTaskTarget_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8CC RID: 63692 RVA: 0x00401DE8 File Offset: 0x003FFFE8
		[CallerCount(0)]
		public unsafe virtual void AssignCloudExtractionMode(bool extracting, IdentifiableType type, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref extracting;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_AssignCloudExtractionMode_Public_Virtual_Final_New_Void_Boolean_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8CD RID: 63693 RVA: 0x00401E48 File Offset: 0x00400048
		[CallerCount(0)]
		public unsafe virtual DroneTaskData GetCurrentTaskData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GetCurrentTaskData_Public_Virtual_Final_New_DroneTaskData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskData>(intPtr3) : null;
		}

		// Token: 0x0600F8CE RID: 63694 RVA: 0x00401E88 File Offset: 0x00400088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317492, XrefRangeEnd = 317511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignTaskNone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_AssignTaskNone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8CF RID: 63695 RVA: 0x00401EBC File Offset: 0x004000BC
		[CallerCount(0)]
		public unsafe virtual void OnGadgetPlaced()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_OnGadgetPlaced_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8D0 RID: 63696 RVA: 0x00401EF0 File Offset: 0x004000F0
		[CallerCount(0)]
		public unsafe virtual float GetGadgetRangeSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GetGadgetRangeSize_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F8D1 RID: 63697 RVA: 0x00401F2C File Offset: 0x0040012C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317511, XrefRangeEnd = 317543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowInvalidDroneStationPopup(SceneGroup sceneGroup, Action<SceneLoadErrorData> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_ShowInvalidDroneStationPopup_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8D2 RID: 63698 RVA: 0x00401F80 File Offset: 0x00400180
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317547, RefRangeEnd = 317548, XrefRangeStart = 317543, XrefRangeEnd = 317547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateAndRegisterPoints(ExplorerDrone explorerDrone, List<DiscoverableResourceData> nearbyResources)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(explorerDrone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GenerateAndRegisterPoints_Public_Void_ExplorerDrone_List_1_DiscoverableResourceData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8D3 RID: 63699 RVA: 0x00401FD4 File Offset: 0x004001D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317548, XrefRangeEnd = 317552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterPoints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_DeregisterPoints_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8D4 RID: 63700 RVA: 0x00402008 File Offset: 0x00400208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317556, RefRangeEnd = 317557, XrefRangeStart = 317552, XrefRangeEnd = 317556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Vector3> GetPoints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr_GetPoints_Public_List_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr3) : null;
		}

		// Token: 0x0600F8D5 RID: 63701 RVA: 0x00402048 File Offset: 0x00400248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317557, XrefRangeEnd = 317594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStation() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F8D6 RID: 63702 RVA: 0x00085863 File Offset: 0x00083A63
		public DroneStation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005014 RID: 20500
		// (get) Token: 0x0600F8D7 RID: 63703 RVA: 0x00402084 File Offset: 0x00400284
		// (set) Token: 0x0600F8D8 RID: 63704 RVA: 0x0008586C File Offset: 0x00083A6C
		public unsafe DroneStation.OnEnergyEmptyChangedDelegate OnEnergyEmptyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr_OnEnergyEmptyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation.OnEnergyEmptyChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr_OnEnergyEmptyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005015 RID: 20501
		// (get) Token: 0x0600F8D9 RID: 63705 RVA: 0x004020B4 File Offset: 0x004002B4
		// (set) Token: 0x0600F8DA RID: 63706 RVA: 0x0008588B File Offset: 0x00083A8B
		public unsafe DroneStation.OnTaskChangedDelegate OnTaskChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr_OnTaskChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation.OnTaskChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr_OnTaskChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005016 RID: 20502
		// (get) Token: 0x0600F8DB RID: 63707 RVA: 0x004020E4 File Offset: 0x004002E4
		// (set) Token: 0x0600F8DC RID: 63708 RVA: 0x000858AA File Offset: 0x00083AAA
		public unsafe IDroneTaskAssignable.DroneExtractionStateDelegate OnDroneExtractionStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr_OnDroneExtractionStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneTaskAssignable.DroneExtractionStateDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr_OnDroneExtractionStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005017 RID: 20503
		// (get) Token: 0x0600F8DD RID: 63709 RVA: 0x00402114 File Offset: 0x00400314
		// (set) Token: 0x0600F8DE RID: 63710 RVA: 0x000858C9 File Offset: 0x00083AC9
		public unsafe DroneTaskConfig _droneTaskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__droneTaskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__droneTaskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005018 RID: 20504
		// (get) Token: 0x0600F8DF RID: 63711 RVA: 0x00402144 File Offset: 0x00400344
		// (set) Token: 0x0600F8E0 RID: 63712 RVA: 0x000858E8 File Offset: 0x00083AE8
		public unsafe TMP_Text _debugInfoMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__debugInfoMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__debugInfoMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005019 RID: 20505
		// (get) Token: 0x0600F8E1 RID: 63713 RVA: 0x00402174 File Offset: 0x00400374
		// (set) Token: 0x0600F8E2 RID: 63714 RVA: 0x00085907 File Offset: 0x00083B07
		public unsafe TMP_Text _debugBatteryText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__debugBatteryText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__debugBatteryText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700501A RID: 20506
		// (get) Token: 0x0600F8E3 RID: 63715 RVA: 0x004021A4 File Offset: 0x004003A4
		// (set) Token: 0x0600F8E4 RID: 63716 RVA: 0x00085926 File Offset: 0x00083B26
		public unsafe DroneFuelDepositor _fuelDepositor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__fuelDepositor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFuelDepositor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__fuelDepositor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700501B RID: 20507
		// (get) Token: 0x0600F8E5 RID: 63717 RVA: 0x004021D4 File Offset: 0x004003D4
		// (set) Token: 0x0600F8E6 RID: 63718 RVA: 0x00085945 File Offset: 0x00083B45
		public unsafe GameObject _spawnPosObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__spawnPosObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__spawnPosObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700501C RID: 20508
		// (get) Token: 0x0600F8E7 RID: 63719 RVA: 0x00402204 File Offset: 0x00400404
		// (set) Token: 0x0600F8E8 RID: 63720 RVA: 0x00085964 File Offset: 0x00083B64
		public unsafe DroneEnergyLevelConfig _energyLevelConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__energyLevelConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneEnergyLevelConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__energyLevelConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700501D RID: 20509
		// (get) Token: 0x0600F8E9 RID: 63721 RVA: 0x00402234 File Offset: 0x00400434
		// (set) Token: 0x0600F8EA RID: 63722 RVA: 0x00085983 File Offset: 0x00083B83
		public unsafe Renderer _energyBarRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__energyBarRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__energyBarRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700501E RID: 20510
		// (get) Token: 0x0600F8EB RID: 63723 RVA: 0x00402264 File Offset: 0x00400464
		// (set) Token: 0x0600F8EC RID: 63724 RVA: 0x000859A2 File Offset: 0x00083BA2
		public unsafe Spline _spline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__spline);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Spline>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__spline), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700501F RID: 20511
		// (get) Token: 0x0600F8ED RID: 63725 RVA: 0x00402294 File Offset: 0x00400494
		// (set) Token: 0x0600F8EE RID: 63726 RVA: 0x000859C1 File Offset: 0x00083BC1
		public unsafe Transform _droneArriveTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__droneArriveTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__droneArriveTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005020 RID: 20512
		// (get) Token: 0x0600F8EF RID: 63727 RVA: 0x004022C4 File Offset: 0x004004C4
		// (set) Token: 0x0600F8F0 RID: 63728 RVA: 0x000859E0 File Offset: 0x00083BE0
		public unsafe Animator _droneStationAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__droneStationAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__droneStationAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005021 RID: 20513
		// (get) Token: 0x0600F8F1 RID: 63729 RVA: 0x004022F4 File Offset: 0x004004F4
		// (set) Token: 0x0600F8F2 RID: 63730 RVA: 0x000859FF File Offset: 0x00083BFF
		public unsafe ExplorerDroneConfig _explorerDroneConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__explorerDroneConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__explorerDroneConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005022 RID: 20514
		// (get) Token: 0x0600F8F3 RID: 63731 RVA: 0x00402324 File Offset: 0x00400524
		// (set) Token: 0x0600F8F4 RID: 63732 RVA: 0x00085A1E File Offset: 0x00083C1E
		public unsafe ErrorStringProvider _errorStringProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__errorStringProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ErrorStringProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__errorStringProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005023 RID: 20515
		// (get) Token: 0x0600F8F5 RID: 63733 RVA: 0x00402354 File Offset: 0x00400554
		// (set) Token: 0x0600F8F6 RID: 63734 RVA: 0x00085A3D File Offset: 0x00083C3D
		public unsafe int _undockedHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__undockedHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__undockedHash)) = value;
			}
		}

		// Token: 0x17005024 RID: 20516
		// (get) Token: 0x0600F8F7 RID: 63735 RVA: 0x0040237C File Offset: 0x0040057C
		// (set) Token: 0x0600F8F8 RID: 63736 RVA: 0x00085A58 File Offset: 0x00083C58
		public unsafe int _uploadHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__uploadHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__uploadHash)) = value;
			}
		}

		// Token: 0x17005025 RID: 20517
		// (get) Token: 0x0600F8F9 RID: 63737 RVA: 0x004023A4 File Offset: 0x004005A4
		// (set) Token: 0x0600F8FA RID: 63738 RVA: 0x00085A73 File Offset: 0x00083C73
		public unsafe int _spawnHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__spawnHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__spawnHash)) = value;
			}
		}

		// Token: 0x17005026 RID: 20518
		// (get) Token: 0x0600F8FB RID: 63739 RVA: 0x004023CC File Offset: 0x004005CC
		// (set) Token: 0x0600F8FC RID: 63740 RVA: 0x00085A8E File Offset: 0x00083C8E
		public unsafe Material _energyBarMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__energyBarMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__energyBarMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005027 RID: 20519
		// (get) Token: 0x0600F8FD RID: 63741 RVA: 0x004023FC File Offset: 0x004005FC
		// (set) Token: 0x0600F8FE RID: 63742 RVA: 0x00085AAD File Offset: 0x00083CAD
		public unsafe int _regularEnergyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__regularEnergyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__regularEnergyID)) = value;
			}
		}

		// Token: 0x17005028 RID: 20520
		// (get) Token: 0x0600F8FF RID: 63743 RVA: 0x00402424 File Offset: 0x00400624
		// (set) Token: 0x0600F900 RID: 63744 RVA: 0x00085AC8 File Offset: 0x00083CC8
		public unsafe int _overchargedEnergyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__overchargedEnergyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__overchargedEnergyID)) = value;
			}
		}

		// Token: 0x17005029 RID: 20521
		// (get) Token: 0x0600F901 RID: 63745 RVA: 0x0040244C File Offset: 0x0040064C
		// (set) Token: 0x0600F902 RID: 63746 RVA: 0x00085AE3 File Offset: 0x00083CE3
		public unsafe DroneStationGadgetModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700502A RID: 20522
		// (get) Token: 0x0600F903 RID: 63747 RVA: 0x0040247C File Offset: 0x0040067C
		// (set) Token: 0x0600F904 RID: 63748 RVA: 0x00085B02 File Offset: 0x00083D02
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700502B RID: 20523
		// (get) Token: 0x0600F905 RID: 63749 RVA: 0x004024AC File Offset: 0x004006AC
		// (set) Token: 0x0600F906 RID: 63750 RVA: 0x00085B21 File Offset: 0x00083D21
		public unsafe RegionMember _regionMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__regionMember);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__regionMember), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700502C RID: 20524
		// (get) Token: 0x0600F907 RID: 63751 RVA: 0x004024DC File Offset: 0x004006DC
		// (set) Token: 0x0600F908 RID: 63752 RVA: 0x00085B40 File Offset: 0x00083D40
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700502D RID: 20525
		// (get) Token: 0x0600F909 RID: 63753 RVA: 0x0040250C File Offset: 0x0040070C
		// (set) Token: 0x0600F90A RID: 63754 RVA: 0x00085B5F File Offset: 0x00083D5F
		public unsafe RanchDrone _ranchDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__ranchDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__ranchDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700502E RID: 20526
		// (get) Token: 0x0600F90B RID: 63755 RVA: 0x0040253C File Offset: 0x0040073C
		// (set) Token: 0x0600F90C RID: 63756 RVA: 0x00085B7E File Offset: 0x00083D7E
		public unsafe ExplorerDrone _explorerDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__explorerDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__explorerDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700502F RID: 20527
		// (get) Token: 0x0600F90D RID: 63757 RVA: 0x0040256C File Offset: 0x0040076C
		// (set) Token: 0x0600F90E RID: 63758 RVA: 0x00085B9D File Offset: 0x00083D9D
		public unsafe SceneGroup _sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005030 RID: 20528
		// (get) Token: 0x0600F90F RID: 63759 RVA: 0x0040259C File Offset: 0x0040079C
		// (set) Token: 0x0600F910 RID: 63760 RVA: 0x00085BBC File Offset: 0x00083DBC
		public unsafe List<DiscoverableResourceData> _resourceData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__resourceData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DiscoverableResourceData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__resourceData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005031 RID: 20529
		// (get) Token: 0x0600F911 RID: 63761 RVA: 0x004025CC File Offset: 0x004007CC
		// (set) Token: 0x0600F912 RID: 63762 RVA: 0x00085BDB File Offset: 0x00083DDB
		public unsafe List<IdentifiableType> _nearbyResourceTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__nearbyResourceTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__nearbyResourceTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005032 RID: 20530
		// (get) Token: 0x0600F913 RID: 63763 RVA: 0x004025FC File Offset: 0x004007FC
		// (set) Token: 0x0600F914 RID: 63764 RVA: 0x00085BFA File Offset: 0x00083DFA
		public unsafe float _lastEnergyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__lastEnergyValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__lastEnergyValue)) = value;
			}
		}

		// Token: 0x17005033 RID: 20531
		// (get) Token: 0x0600F915 RID: 63765 RVA: 0x00402624 File Offset: 0x00400824
		// (set) Token: 0x0600F916 RID: 63766 RVA: 0x00085C15 File Offset: 0x00083E15
		public unsafe bool _justPlaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__justPlaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__justPlaced)) = value;
			}
		}

		// Token: 0x17005034 RID: 20532
		// (get) Token: 0x0600F917 RID: 63767 RVA: 0x0040264C File Offset: 0x0040084C
		// (set) Token: 0x0600F918 RID: 63768 RVA: 0x00085C30 File Offset: 0x00083E30
		public unsafe List<DroneStation.MaterialSwapGroup> _explorerDroneMaterialSwapGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__explorerDroneMaterialSwapGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneStation.MaterialSwapGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.NativeFieldInfoPtr__explorerDroneMaterialSwapGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005035 RID: 20533
		// (get) Token: 0x0600F919 RID: 63769 RVA: 0x0040267C File Offset: 0x0040087C
		// (set) Token: 0x0600F91A RID: 63770 RVA: 0x00085C4F File Offset: 0x00083E4F
		public unsafe static bool _debugForceStationMismatch
		{
			get
			{
				bool result;
				IL2CPP.il2cpp_field_static_get_value(DroneStation.NativeFieldInfoPtr__debugForceStationMismatch, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStation.NativeFieldInfoPtr__debugForceStationMismatch, (void*)(&value));
			}
		}

		// Token: 0x17005036 RID: 20534
		// (get) Token: 0x0600F91B RID: 63771 RVA: 0x00402698 File Offset: 0x00400898
		// (set) Token: 0x0600F91C RID: 63772 RVA: 0x00085C5D File Offset: 0x00083E5D
		public unsafe static bool _errorPopupPending
		{
			get
			{
				bool result;
				IL2CPP.il2cpp_field_static_get_value(DroneStation.NativeFieldInfoPtr__errorPopupPending, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStation.NativeFieldInfoPtr__errorPopupPending, (void*)(&value));
			}
		}

		// Token: 0x0400A160 RID: 41312
		private static readonly IntPtr NativeFieldInfoPtr_OnEnergyEmptyChanged;

		// Token: 0x0400A161 RID: 41313
		private static readonly IntPtr NativeFieldInfoPtr_OnTaskChanged;

		// Token: 0x0400A162 RID: 41314
		private static readonly IntPtr NativeFieldInfoPtr_OnDroneExtractionStateChanged;

		// Token: 0x0400A163 RID: 41315
		private static readonly IntPtr NativeFieldInfoPtr__droneTaskConfig;

		// Token: 0x0400A164 RID: 41316
		private static readonly IntPtr NativeFieldInfoPtr__debugInfoMesh;

		// Token: 0x0400A165 RID: 41317
		private static readonly IntPtr NativeFieldInfoPtr__debugBatteryText;

		// Token: 0x0400A166 RID: 41318
		private static readonly IntPtr NativeFieldInfoPtr__fuelDepositor;

		// Token: 0x0400A167 RID: 41319
		private static readonly IntPtr NativeFieldInfoPtr__spawnPosObj;

		// Token: 0x0400A168 RID: 41320
		private static readonly IntPtr NativeFieldInfoPtr__energyLevelConfig;

		// Token: 0x0400A169 RID: 41321
		private static readonly IntPtr NativeFieldInfoPtr__energyBarRenderer;

		// Token: 0x0400A16A RID: 41322
		private static readonly IntPtr NativeFieldInfoPtr__spline;

		// Token: 0x0400A16B RID: 41323
		private static readonly IntPtr NativeFieldInfoPtr__droneArriveTransform;

		// Token: 0x0400A16C RID: 41324
		private static readonly IntPtr NativeFieldInfoPtr__droneStationAnimator;

		// Token: 0x0400A16D RID: 41325
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneConfig;

		// Token: 0x0400A16E RID: 41326
		private static readonly IntPtr NativeFieldInfoPtr__errorStringProvider;

		// Token: 0x0400A16F RID: 41327
		private static readonly IntPtr NativeFieldInfoPtr__undockedHash;

		// Token: 0x0400A170 RID: 41328
		private static readonly IntPtr NativeFieldInfoPtr__uploadHash;

		// Token: 0x0400A171 RID: 41329
		private static readonly IntPtr NativeFieldInfoPtr__spawnHash;

		// Token: 0x0400A172 RID: 41330
		private static readonly IntPtr NativeFieldInfoPtr__energyBarMaterial;

		// Token: 0x0400A173 RID: 41331
		private static readonly IntPtr NativeFieldInfoPtr__regularEnergyID;

		// Token: 0x0400A174 RID: 41332
		private static readonly IntPtr NativeFieldInfoPtr__overchargedEnergyID;

		// Token: 0x0400A175 RID: 41333
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A176 RID: 41334
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x0400A177 RID: 41335
		private static readonly IntPtr NativeFieldInfoPtr__regionMember;

		// Token: 0x0400A178 RID: 41336
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A179 RID: 41337
		private static readonly IntPtr NativeFieldInfoPtr__ranchDrone;

		// Token: 0x0400A17A RID: 41338
		private static readonly IntPtr NativeFieldInfoPtr__explorerDrone;

		// Token: 0x0400A17B RID: 41339
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroup;

		// Token: 0x0400A17C RID: 41340
		private static readonly IntPtr NativeFieldInfoPtr__resourceData;

		// Token: 0x0400A17D RID: 41341
		private static readonly IntPtr NativeFieldInfoPtr__nearbyResourceTypes;

		// Token: 0x0400A17E RID: 41342
		private static readonly IntPtr NativeFieldInfoPtr__lastEnergyValue;

		// Token: 0x0400A17F RID: 41343
		private static readonly IntPtr NativeFieldInfoPtr__justPlaced;

		// Token: 0x0400A180 RID: 41344
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneMaterialSwapGroups;

		// Token: 0x0400A181 RID: 41345
		private static readonly IntPtr NativeFieldInfoPtr__debugForceStationMismatch;

		// Token: 0x0400A182 RID: 41346
		private static readonly IntPtr NativeFieldInfoPtr__errorPopupPending;

		// Token: 0x0400A183 RID: 41347
		private static readonly IntPtr NativeMethodInfoPtr_add_OnEnergyEmptyChanged_Public_add_Void_OnEnergyEmptyChangedDelegate_0;

		// Token: 0x0400A184 RID: 41348
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnEnergyEmptyChanged_Public_rem_Void_OnEnergyEmptyChangedDelegate_0;

		// Token: 0x0400A185 RID: 41349
		private static readonly IntPtr NativeMethodInfoPtr_add_OnTaskChanged_Public_add_Void_OnTaskChangedDelegate_0;

		// Token: 0x0400A186 RID: 41350
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnTaskChanged_Public_rem_Void_OnTaskChangedDelegate_0;

		// Token: 0x0400A187 RID: 41351
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDroneExtractionStateChanged_Public_Virtual_Final_New_add_Void_DroneExtractionStateDelegate_0;

		// Token: 0x0400A188 RID: 41352
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDroneExtractionStateChanged_Public_Virtual_Final_New_rem_Void_DroneExtractionStateDelegate_0;

		// Token: 0x0400A189 RID: 41353
		private static readonly IntPtr NativeMethodInfoPtr_OnRuntimeInitialized_Private_Static_Void_0;

		// Token: 0x0400A18A RID: 41354
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneArriveTransform_Public_get_Transform_0;

		// Token: 0x0400A18B RID: 41355
		private static readonly IntPtr NativeMethodInfoPtr_get_RanchDrone_Public_get_RanchDrone_0;

		// Token: 0x0400A18C RID: 41356
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDrone_Public_get_ExplorerDrone_0;

		// Token: 0x0400A18D RID: 41357
		private static readonly IntPtr NativeMethodInfoPtr_GetEnergyMode_Public_EnergyMode_Single_0;

		// Token: 0x0400A18E RID: 41358
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A18F RID: 41359
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400A190 RID: 41360
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A191 RID: 41361
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x0400A192 RID: 41362
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x0400A193 RID: 41363
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

		// Token: 0x0400A194 RID: 41364
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureRanchDrone_Private_Void_RanchDrone_0;

		// Token: 0x0400A195 RID: 41365
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureExplorerDrone_Private_Void_ExplorerDrone_0;

		// Token: 0x0400A196 RID: 41366
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A197 RID: 41367
		private static readonly IntPtr NativeMethodInfoPtr_SetDebugInfoText_Public_Void_String_0;

		// Token: 0x0400A198 RID: 41368
		private static readonly IntPtr NativeMethodInfoPtr_SetDebugTextEnabled_Public_Void_Boolean_0;

		// Token: 0x0400A199 RID: 41369
		private static readonly IntPtr NativeMethodInfoPtr_OnEnergyDepleteTimeChanged_Private_Void_Double_Double_0;

		// Token: 0x0400A19A RID: 41370
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEnergy_Private_Void_Boolean_0;

		// Token: 0x0400A19B RID: 41371
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEnergyBar_Public_Void_EnergyMode_Single_0;

		// Token: 0x0400A19C RID: 41372
		private static readonly IntPtr NativeMethodInfoPtr_OnIsDroneAtStationChanged_Private_Void_Boolean_Boolean_0;

		// Token: 0x0400A19D RID: 41373
		private static readonly IntPtr NativeMethodInfoPtr_SetIsDroneAtStation_Public_Void_Boolean_0;

		// Token: 0x0400A19E RID: 41374
		private static readonly IntPtr NativeMethodInfoPtr_SetDroneStationUploadParameter_Public_Void_Boolean_0;

		// Token: 0x0400A19F RID: 41375
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStationAndSpawnRanchDrone_Private_RanchDrone_0;

		// Token: 0x0400A1A0 RID: 41376
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStationAndSpawnExplorerDrone_Private_Void_0;

		// Token: 0x0400A1A1 RID: 41377
		private static readonly IntPtr NativeMethodInfoPtr_Deactivate_Private_Void_GadgetModel_0;

		// Token: 0x0400A1A2 RID: 41378
		private static readonly IntPtr NativeMethodInfoPtr_GetSpawnTransform_Public_Transform_0;

		// Token: 0x0400A1A3 RID: 41379
		private static readonly IntPtr NativeMethodInfoPtr_GetDroneType_Public_Virtual_Final_New_DroneType_0;

		// Token: 0x0400A1A4 RID: 41380
		private static readonly IntPtr NativeMethodInfoPtr_GatherRanchPossibleTaskTargets_Public_Virtual_Final_New_List_1_DroneTaskTarget_0;

		// Token: 0x0400A1A5 RID: 41381
		private static readonly IntPtr NativeMethodInfoPtr_GatherRanchPossibleTaskSources_Public_Virtual_Final_New_List_1_DroneTaskSource_DroneTaskTarget_0;

		// Token: 0x0400A1A6 RID: 41382
		private static readonly IntPtr NativeMethodInfoPtr_GatherRanchPossibleTaskSinks_Public_Virtual_Final_New_List_1_DroneTaskSink_DroneTaskTarget_DroneTaskSourceType_0;

		// Token: 0x0400A1A7 RID: 41383
		private static readonly IntPtr NativeMethodInfoPtr_AssignRanchTask_Public_Virtual_Final_New_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_Boolean_0;

		// Token: 0x0400A1A8 RID: 41384
		private static readonly IntPtr NativeMethodInfoPtr_GatherExplorerPossibleTaskTargets_Public_Virtual_Final_New_List_1_DroneTaskTarget_0;

		// Token: 0x0400A1A9 RID: 41385
		private static readonly IntPtr NativeMethodInfoPtr_AssignExplorerTask_Public_Virtual_Final_New_Void_DroneTaskTarget_Boolean_0;

		// Token: 0x0400A1AA RID: 41386
		private static readonly IntPtr NativeMethodInfoPtr_AssignCloudExtractionMode_Public_Virtual_Final_New_Void_Boolean_IdentifiableType_Int32_0;

		// Token: 0x0400A1AB RID: 41387
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTaskData_Public_Virtual_Final_New_DroneTaskData_0;

		// Token: 0x0400A1AC RID: 41388
		private static readonly IntPtr NativeMethodInfoPtr_AssignTaskNone_Public_Void_0;

		// Token: 0x0400A1AD RID: 41389
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetPlaced_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A1AE RID: 41390
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetRangeSize_Public_Virtual_Final_New_Single_0;

		// Token: 0x0400A1AF RID: 41391
		private static readonly IntPtr NativeMethodInfoPtr_ShowInvalidDroneStationPopup_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x0400A1B0 RID: 41392
		private static readonly IntPtr NativeMethodInfoPtr_GenerateAndRegisterPoints_Public_Void_ExplorerDrone_List_1_DiscoverableResourceData_0;

		// Token: 0x0400A1B1 RID: 41393
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterPoints_Private_Void_0;

		// Token: 0x0400A1B2 RID: 41394
		private static readonly IntPtr NativeMethodInfoPtr_GetPoints_Public_List_1_Vector3_0;

		// Token: 0x0400A1B3 RID: 41395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001782 RID: 6018
		public sealed class OnEnergyEmptyChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019312 RID: 103186 RVA: 0x005E28F0 File Offset: 0x005E0AF0
			// Note: this type is marked as 'beforefieldinit'.
			static OnEnergyEmptyChangedDelegate()
			{
				Il2CppClassPointerStore<DroneStation.OnEnergyEmptyChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "OnEnergyEmptyChangedDelegate");
				DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnEnergyEmptyChangedDelegate>.NativeClassPtr, 100693902);
				DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnEnergyEmptyChangedDelegate>.NativeClassPtr, 100693903);
				DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnEnergyEmptyChangedDelegate>.NativeClassPtr, 100693904);
				DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnEnergyEmptyChangedDelegate>.NativeClassPtr, 100693905);
			}

			// Token: 0x06019313 RID: 103187 RVA: 0x005E2964 File Offset: 0x005E0B64
			[CallerCount(242)]
			[CachedScanResults(RefRangeStart = 92230, RefRangeEnd = 92472, XrefRangeStart = 92230, XrefRangeEnd = 92472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnEnergyEmptyChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStation.OnEnergyEmptyChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019314 RID: 103188 RVA: 0x005E29C0 File Offset: 0x005E0BC0
			[CallerCount(0)]
			public unsafe void Invoke(bool isEmpty)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref isEmpty;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019315 RID: 103189 RVA: 0x005E2A00 File Offset: 0x005E0C00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(bool isEmpty, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref isEmpty;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019316 RID: 103190 RVA: 0x005E2A70 File Offset: 0x005E0C70
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnEnergyEmptyChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019317 RID: 103191 RVA: 0x000D2AF2 File Offset: 0x000D0CF2
			public OnEnergyEmptyChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019318 RID: 103192 RVA: 0x000D2AFB File Offset: 0x000D0CFB
			public static implicit operator DroneStation.OnEnergyEmptyChangedDelegate(Action<bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<DroneStation.OnEnergyEmptyChangedDelegate>(A_0);
			}

			// Token: 0x06019319 RID: 103193 RVA: 0x000D2B03 File Offset: 0x000D0D03
			public static DroneStation.OnEnergyEmptyChangedDelegate operator +(DroneStation.OnEnergyEmptyChangedDelegate A_0, DroneStation.OnEnergyEmptyChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DroneStation.OnEnergyEmptyChangedDelegate>();
			}

			// Token: 0x0601931A RID: 103194 RVA: 0x000D2B11 File Offset: 0x000D0D11
			public static DroneStation.OnEnergyEmptyChangedDelegate operator -(DroneStation.OnEnergyEmptyChangedDelegate A_0, DroneStation.OnEnergyEmptyChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<DroneStation.OnEnergyEmptyChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010470 RID: 66672
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010471 RID: 66673
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0;

			// Token: 0x04010472 RID: 66674
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0;

			// Token: 0x04010473 RID: 66675
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001783 RID: 6019
		public sealed class OnTaskChangedDelegate : MulticastDelegate
		{
			// Token: 0x0601931B RID: 103195 RVA: 0x005E2AB4 File Offset: 0x005E0CB4
			// Note: this type is marked as 'beforefieldinit'.
			static OnTaskChangedDelegate()
			{
				Il2CppClassPointerStore<DroneStation.OnTaskChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "OnTaskChangedDelegate");
				DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnTaskChangedDelegate>.NativeClassPtr, 100693906);
				DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnTaskChangedDelegate>.NativeClassPtr, 100693907);
				DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneTask_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnTaskChangedDelegate>.NativeClassPtr, 100693908);
				DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.OnTaskChangedDelegate>.NativeClassPtr, 100693909);
			}

			// Token: 0x0601931C RID: 103196 RVA: 0x005E2B28 File Offset: 0x005E0D28
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47076, XrefRangeEnd = 47356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnTaskChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStation.OnTaskChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601931D RID: 103197 RVA: 0x005E2B84 File Offset: 0x005E0D84
			[CallerCount(0)]
			public unsafe void Invoke(DroneTask task)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601931E RID: 103198 RVA: 0x005E2BC8 File Offset: 0x005E0DC8
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(DroneTask task, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneTask_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0601931F RID: 103199 RVA: 0x005E2C3C File Offset: 0x005E0E3C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.OnTaskChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019320 RID: 103200 RVA: 0x000D2B22 File Offset: 0x000D0D22
			public OnTaskChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019321 RID: 103201 RVA: 0x000D2B2B File Offset: 0x000D0D2B
			public static implicit operator DroneStation.OnTaskChangedDelegate(Action<DroneTask> A_0)
			{
				return DelegateSupport.ConvertDelegate<DroneStation.OnTaskChangedDelegate>(A_0);
			}

			// Token: 0x06019322 RID: 103202 RVA: 0x000D2B33 File Offset: 0x000D0D33
			public static DroneStation.OnTaskChangedDelegate operator +(DroneStation.OnTaskChangedDelegate A_0, DroneStation.OnTaskChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DroneStation.OnTaskChangedDelegate>();
			}

			// Token: 0x06019323 RID: 103203 RVA: 0x000D2B41 File Offset: 0x000D0D41
			public static DroneStation.OnTaskChangedDelegate operator -(DroneStation.OnTaskChangedDelegate A_0, DroneStation.OnTaskChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<DroneStation.OnTaskChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010474 RID: 66676
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010475 RID: 66677
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DroneTask_0;

			// Token: 0x04010476 RID: 66678
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_DroneTask_AsyncCallback_Object_0;

			// Token: 0x04010477 RID: 66679
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001784 RID: 6020
		[Serializable]
		public class MaterialSwapGroup : Il2CppSystem.Object
		{
			// Token: 0x06019324 RID: 103204 RVA: 0x005E2C80 File Offset: 0x005E0E80
			// Note: this type is marked as 'beforefieldinit'.
			static MaterialSwapGroup()
			{
				Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneStation>.NativeClassPtr, "MaterialSwapGroup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr);
				DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_RenderersToSwap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr, "RenderersToSwap");
				DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_RendererMaterialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr, "RendererMaterialIndex");
				DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_MaterialToSwapTo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr, "MaterialToSwapTo");
				DroneStation.MaterialSwapGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr, 100693910);
			}

			// Token: 0x06019325 RID: 103205 RVA: 0x005E2CFC File Offset: 0x005E0EFC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MaterialSwapGroup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStation.MaterialSwapGroup>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStation.MaterialSwapGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019326 RID: 103206 RVA: 0x000D2B52 File Offset: 0x000D0D52
			public MaterialSwapGroup(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080E8 RID: 33000
			// (get) Token: 0x06019327 RID: 103207 RVA: 0x005E2D38 File Offset: 0x005E0F38
			// (set) Token: 0x06019328 RID: 103208 RVA: 0x000D2B5B File Offset: 0x000D0D5B
			public unsafe List<Renderer> RenderersToSwap
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_RenderersToSwap);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Renderer>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_RenderersToSwap), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080E9 RID: 33001
			// (get) Token: 0x06019329 RID: 103209 RVA: 0x005E2D68 File Offset: 0x005E0F68
			// (set) Token: 0x0601932A RID: 103210 RVA: 0x000D2B7A File Offset: 0x000D0D7A
			public unsafe int RendererMaterialIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_RendererMaterialIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_RendererMaterialIndex)) = value;
				}
			}

			// Token: 0x170080EA RID: 33002
			// (get) Token: 0x0601932B RID: 103211 RVA: 0x005E2D90 File Offset: 0x005E0F90
			// (set) Token: 0x0601932C RID: 103212 RVA: 0x000D2B95 File Offset: 0x000D0D95
			public unsafe Material MaterialToSwapTo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_MaterialToSwapTo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStation.MaterialSwapGroup.NativeFieldInfoPtr_MaterialToSwapTo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010478 RID: 66680
			private static readonly IntPtr NativeFieldInfoPtr_RenderersToSwap;

			// Token: 0x04010479 RID: 66681
			private static readonly IntPtr NativeFieldInfoPtr_RendererMaterialIndex;

			// Token: 0x0401047A RID: 66682
			private static readonly IntPtr NativeFieldInfoPtr_MaterialToSwapTo;

			// Token: 0x0401047B RID: 66683
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
