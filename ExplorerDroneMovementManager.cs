using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C03 RID: 3075
	public class ExplorerDroneMovementManager : MonoBehaviour
	{
		// Token: 0x0600FAD1 RID: 64209 RVA: 0x00407774 File Offset: 0x00405974
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneMovementManager()
		{
			Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDroneMovementManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr);
			ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleDirectionLengthPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_pathHandleDirectionLengthPercentage");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleNormalDistanceMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_pathHandleNormalDistanceMin");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleNormalDistanceMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_pathHandleNormalDistanceMax");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleAngleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_pathHandleAngleMin");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleAngleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_pathHandleAngleMax");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__droneRigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_droneRigidbody");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__newPointDistanceFromStationMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_newPointDistanceFromStationMask");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__energyModeToMoveMetaData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_energyModeToMoveMetaData");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__currentExplorerDroneMoveMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_currentExplorerDroneMoveMetadata");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__actionAnimationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_actionAnimationTime");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherProbability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_gatherProbability");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__acquisitionEventDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_acquisitionEventDuration");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__flourishMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_flourishMetadata");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__aboveDroneStationPointDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_aboveDroneStationPointDistance");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__previousPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_previousPositions");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__movementSpline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_movementSpline");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__evenlyDistributedPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_evenlyDistributedPoints");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__currentSplineT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_currentSplineT");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__currentTeleportPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_currentTeleportPercentage");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__currentMovementFlourishPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_currentMovementFlourishPercentage");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__currentTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_currentTarget");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__isReturningToStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_isReturningToStation");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__returnToStationTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_returnToStationTimer");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__returnToStationDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_returnToStationDuration");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__scanningTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_scanningTimer");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_gatherTimer");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__droneAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_droneAnimator");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__minFlourishTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_minFlourishTimer");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__shouldPerformIdleFlourish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_shouldPerformIdleFlourish");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__hasPerformedMovementFlourish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_hasPerformedMovementFlourish");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__audioController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_audioController");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__waitUntilOneOfTheseStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_waitUntilOneOfTheseStates");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__idleStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_idleStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__moveStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_moveStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__teleportStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_teleportStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherLoopStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_gatherLoopStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__uploadLoopStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_uploadLoopStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__backflipStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_backflipStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__spinStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_spinStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__celebrateStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_celebrateStateHash");
			ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentStartPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "CurrentStartPoint");
			ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentEndPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "CurrentEndPoint");
			ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentExplorerDroneCollectingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "CurrentExplorerDroneCollectingState");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__explorerDroneInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_explorerDroneInterface");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_droneStation");
			ExplorerDroneMovementManager.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "_stationModel");
			ExplorerDroneMovementManager.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694053);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_Enable_Public_Void_IExplorerDroneInterface_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694054);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_Disable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694055);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_Init_Public_Void_IExplorerDroneInterface_DroneStationGadgetModel_DroneStation_Spline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694056);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_SetStartingState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694057);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_IsInIdleFlourish_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694058);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694059);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_ShouldHeadBackForAcquisitionEvent_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694060);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_DroneMovementUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694061);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_DroneTeleportationUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694062);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_OnDestinationArrival_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694063);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_GenerateNewPathAndBeginMoving_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694064);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_SetNewDestination_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694065);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_StartScan_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694066);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_ScanUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694067);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_StartGather_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694068);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_GatherUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694069);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_StartAcquisitionEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694070);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_AcquisitionUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694071);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_StartReturnToStation_Private_Void_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694072);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_ReturnToDroneStationUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694073);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_SetDroneAtStation_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694074);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_GetScaledTeleportDuration_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694075);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_StopCurrentAnimationState_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694076);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_OnStateChanged_Private_Void_ExplorerDroneState_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694077);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_OnEnergyModeChanged_Private_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694078);
			ExplorerDroneMovementManager.NativeMethodInfoPtr_OnCollectionFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694079);
			ExplorerDroneMovementManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694080);
			ExplorerDroneMovementManager.NativeMethodInfoPtr__SetStartingState_b__52_0_Private_Boolean_ExplorerDroneMoveMetaDataEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694081);
			ExplorerDroneMovementManager.NativeMethodInfoPtr__FixedUpdate_b__54_0_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694082);
			ExplorerDroneMovementManager.NativeMethodInfoPtr__OnEnergyModeChanged_b__73_1_Private_Boolean_ExplorerDroneMoveMetaDataEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, 100694083);
		}

		// Token: 0x0600FAD2 RID: 64210 RVA: 0x00407DA8 File Offset: 0x00405FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318356, XrefRangeEnd = 318369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAD3 RID: 64211 RVA: 0x00407DDC File Offset: 0x00405FDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318403, RefRangeEnd = 318404, XrefRangeStart = 318369, XrefRangeEnd = 318403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enable(IExplorerDroneInterface explorerDroneInterface)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(explorerDroneInterface);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_Enable_Public_Void_IExplorerDroneInterface_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAD4 RID: 64212 RVA: 0x00407E20 File Offset: 0x00406020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318438, RefRangeEnd = 318439, XrefRangeStart = 318404, XrefRangeEnd = 318438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Disable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_Disable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAD5 RID: 64213 RVA: 0x00407E54 File Offset: 0x00406054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318439, XrefRangeEnd = 318447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(IExplorerDroneInterface explorerDroneInterface, DroneStationGadgetModel stationModel, DroneStation droneStation, Spline movementSpline)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(explorerDroneInterface);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(movementSpline);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_Init_Public_Void_IExplorerDroneInterface_DroneStationGadgetModel_DroneStation_Spline_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAD6 RID: 64214 RVA: 0x00407ED0 File Offset: 0x004060D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318484, RefRangeEnd = 318485, XrefRangeStart = 318447, XrefRangeEnd = 318484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStartingState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_SetStartingState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAD7 RID: 64215 RVA: 0x00407F04 File Offset: 0x00406104
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 318492, RefRangeEnd = 318495, XrefRangeStart = 318485, XrefRangeEnd = 318492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsInIdleFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_IsInIdleFlourish_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FAD8 RID: 64216 RVA: 0x00407F40 File Offset: 0x00406140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318495, XrefRangeEnd = 318541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAD9 RID: 64217 RVA: 0x00407F74 File Offset: 0x00406174
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 318546, RefRangeEnd = 318549, XrefRangeStart = 318541, XrefRangeEnd = 318546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldHeadBackForAcquisitionEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_ShouldHeadBackForAcquisitionEvent_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FADA RID: 64218 RVA: 0x00407FB0 File Offset: 0x004061B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318549, XrefRangeEnd = 318564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DroneMovementUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_DroneMovementUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FADB RID: 64219 RVA: 0x00407FF0 File Offset: 0x004061F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318564, XrefRangeEnd = 318568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DroneTeleportationUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_DroneTeleportationUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FADC RID: 64220 RVA: 0x00408030 File Offset: 0x00406230
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318572, RefRangeEnd = 318574, XrefRangeStart = 318568, XrefRangeEnd = 318572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestinationArrival()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_OnDestinationArrival_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FADD RID: 64221 RVA: 0x00408064 File Offset: 0x00406264
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 318589, RefRangeEnd = 318594, XrefRangeStart = 318574, XrefRangeEnd = 318589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateNewPathAndBeginMoving()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_GenerateNewPathAndBeginMoving_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FADE RID: 64222 RVA: 0x00408098 File Offset: 0x00406298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318721, RefRangeEnd = 318722, XrefRangeStart = 318594, XrefRangeEnd = 318721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNewDestination()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_SetNewDestination_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FADF RID: 64223 RVA: 0x004080CC File Offset: 0x004062CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318722, XrefRangeEnd = 318723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartScan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_StartScan_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE0 RID: 64224 RVA: 0x00408100 File Offset: 0x00406300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318723, XrefRangeEnd = 318730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_ScanUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE1 RID: 64225 RVA: 0x00408140 File Offset: 0x00406340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318730, XrefRangeEnd = 318731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_StartGather_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE2 RID: 64226 RVA: 0x00408174 File Offset: 0x00406374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318731, XrefRangeEnd = 318738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GatherUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_GatherUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE3 RID: 64227 RVA: 0x004081B4 File Offset: 0x004063B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318741, RefRangeEnd = 318743, XrefRangeStart = 318738, XrefRangeEnd = 318741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartAcquisitionEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_StartAcquisitionEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE4 RID: 64228 RVA: 0x004081E8 File Offset: 0x004063E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318743, XrefRangeEnd = 318746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcquisitionUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_AcquisitionUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE5 RID: 64229 RVA: 0x00408228 File Offset: 0x00406428
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318757, RefRangeEnd = 318759, XrefRangeStart = 318746, XrefRangeEnd = 318757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartReturnToStation(float travelDuration, bool shouldRestAtStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref travelDuration;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldRestAtStation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_StartReturnToStation_Private_Void_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE6 RID: 64230 RVA: 0x00408274 File Offset: 0x00406474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318759, XrefRangeEnd = 318762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReturnToDroneStationUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_ReturnToDroneStationUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE7 RID: 64231 RVA: 0x004082B4 File Offset: 0x004064B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 318796, RefRangeEnd = 318799, XrefRangeStart = 318762, XrefRangeEnd = 318796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDroneAtStation(bool shouldRestAtStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref shouldRestAtStation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_SetDroneAtStation_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAE8 RID: 64232 RVA: 0x004082F4 File Offset: 0x004064F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 318808, RefRangeEnd = 318810, XrefRangeStart = 318799, XrefRangeEnd = 318808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetScaledTeleportDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_GetScaledTeleportDuration_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FAE9 RID: 64233 RVA: 0x00408330 File Offset: 0x00406530
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 318816, RefRangeEnd = 318823, XrefRangeStart = 318810, XrefRangeEnd = 318816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopCurrentAnimationState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_StopCurrentAnimationState_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAEA RID: 64234 RVA: 0x00408364 File Offset: 0x00406564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318823, XrefRangeEnd = 318828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnStateChanged(IExplorerDroneInterface.ExplorerDroneState newState, DroneTaskTarget newTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newState;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_OnStateChanged_Private_Void_ExplorerDroneState_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAEB RID: 64235 RVA: 0x004083B4 File Offset: 0x004065B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318828, XrefRangeEnd = 318874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnergyModeChanged(EnergyMode newMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_OnEnergyModeChanged_Private_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAEC RID: 64236 RVA: 0x004083F4 File Offset: 0x004065F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318874, XrefRangeEnd = 318891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollectionFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr_OnCollectionFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAED RID: 64237 RVA: 0x00408428 File Offset: 0x00406628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318891, XrefRangeEnd = 318947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneMovementManager() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAEE RID: 64238 RVA: 0x00408464 File Offset: 0x00406664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318947, XrefRangeEnd = 318950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _SetStartingState_b__52_0(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr__SetStartingState_b__52_0_Private_Boolean_ExplorerDroneMoveMetaDataEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FAEF RID: 64239 RVA: 0x004084B4 File Offset: 0x004066B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318950, XrefRangeEnd = 318955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _FixedUpdate_b__54_0(int x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref x;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr__FixedUpdate_b__54_0_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FAF0 RID: 64240 RVA: 0x00408500 File Offset: 0x00406700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318955, XrefRangeEnd = 318958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _OnEnergyModeChanged_b__73_1(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.NativeMethodInfoPtr__OnEnergyModeChanged_b__73_1_Private_Boolean_ExplorerDroneMoveMetaDataEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FAF1 RID: 64241 RVA: 0x00086C86 File Offset: 0x00084E86
		public ExplorerDroneMovementManager(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170050F0 RID: 20720
		// (get) Token: 0x0600FAF2 RID: 64242 RVA: 0x00408550 File Offset: 0x00406750
		// (set) Token: 0x0600FAF3 RID: 64243 RVA: 0x00086C8F File Offset: 0x00084E8F
		public unsafe float _pathHandleDirectionLengthPercentage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleDirectionLengthPercentage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleDirectionLengthPercentage)) = value;
			}
		}

		// Token: 0x170050F1 RID: 20721
		// (get) Token: 0x0600FAF4 RID: 64244 RVA: 0x00408578 File Offset: 0x00406778
		// (set) Token: 0x0600FAF5 RID: 64245 RVA: 0x00086CAA File Offset: 0x00084EAA
		public unsafe float _pathHandleNormalDistanceMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleNormalDistanceMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleNormalDistanceMin)) = value;
			}
		}

		// Token: 0x170050F2 RID: 20722
		// (get) Token: 0x0600FAF6 RID: 64246 RVA: 0x004085A0 File Offset: 0x004067A0
		// (set) Token: 0x0600FAF7 RID: 64247 RVA: 0x00086CC5 File Offset: 0x00084EC5
		public unsafe float _pathHandleNormalDistanceMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleNormalDistanceMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleNormalDistanceMax)) = value;
			}
		}

		// Token: 0x170050F3 RID: 20723
		// (get) Token: 0x0600FAF8 RID: 64248 RVA: 0x004085C8 File Offset: 0x004067C8
		// (set) Token: 0x0600FAF9 RID: 64249 RVA: 0x00086CE0 File Offset: 0x00084EE0
		public unsafe float _pathHandleAngleMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleAngleMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleAngleMin)) = value;
			}
		}

		// Token: 0x170050F4 RID: 20724
		// (get) Token: 0x0600FAFA RID: 64250 RVA: 0x004085F0 File Offset: 0x004067F0
		// (set) Token: 0x0600FAFB RID: 64251 RVA: 0x00086CFB File Offset: 0x00084EFB
		public unsafe float _pathHandleAngleMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleAngleMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__pathHandleAngleMax)) = value;
			}
		}

		// Token: 0x170050F5 RID: 20725
		// (get) Token: 0x0600FAFC RID: 64252 RVA: 0x00408618 File Offset: 0x00406818
		// (set) Token: 0x0600FAFD RID: 64253 RVA: 0x00086D16 File Offset: 0x00084F16
		public unsafe Rigidbody _droneRigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__droneRigidbody);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__droneRigidbody), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050F6 RID: 20726
		// (get) Token: 0x0600FAFE RID: 64254 RVA: 0x00408648 File Offset: 0x00406848
		// (set) Token: 0x0600FAFF RID: 64255 RVA: 0x00086D35 File Offset: 0x00084F35
		public unsafe AnimationCurve _newPointDistanceFromStationMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__newPointDistanceFromStationMask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__newPointDistanceFromStationMask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050F7 RID: 20727
		// (get) Token: 0x0600FB00 RID: 64256 RVA: 0x00408678 File Offset: 0x00406878
		// (set) Token: 0x0600FB01 RID: 64257 RVA: 0x00086D54 File Offset: 0x00084F54
		public unsafe List<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry> _energyModeToMoveMetaData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__energyModeToMoveMetaData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__energyModeToMoveMetaData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050F8 RID: 20728
		// (get) Token: 0x0600FB02 RID: 64258 RVA: 0x004086A8 File Offset: 0x004068A8
		// (set) Token: 0x0600FB03 RID: 64259 RVA: 0x00086D73 File Offset: 0x00084F73
		public unsafe ExplorerDroneMoveMetadata _currentExplorerDroneMoveMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentExplorerDroneMoveMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneMoveMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentExplorerDroneMoveMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050F9 RID: 20729
		// (get) Token: 0x0600FB04 RID: 64260 RVA: 0x004086D8 File Offset: 0x004068D8
		// (set) Token: 0x0600FB05 RID: 64261 RVA: 0x00086D92 File Offset: 0x00084F92
		public unsafe float _actionAnimationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__actionAnimationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__actionAnimationTime)) = value;
			}
		}

		// Token: 0x170050FA RID: 20730
		// (get) Token: 0x0600FB06 RID: 64262 RVA: 0x00408700 File Offset: 0x00406900
		// (set) Token: 0x0600FB07 RID: 64263 RVA: 0x00086DAD File Offset: 0x00084FAD
		public unsafe float _gatherProbability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherProbability);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherProbability)) = value;
			}
		}

		// Token: 0x170050FB RID: 20731
		// (get) Token: 0x0600FB08 RID: 64264 RVA: 0x00408728 File Offset: 0x00406928
		// (set) Token: 0x0600FB09 RID: 64265 RVA: 0x00086DC8 File Offset: 0x00084FC8
		public unsafe double _acquisitionEventDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__acquisitionEventDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__acquisitionEventDuration)) = value;
			}
		}

		// Token: 0x170050FC RID: 20732
		// (get) Token: 0x0600FB0A RID: 64266 RVA: 0x00408750 File Offset: 0x00406950
		// (set) Token: 0x0600FB0B RID: 64267 RVA: 0x00086DE3 File Offset: 0x00084FE3
		public unsafe QuantumDroneFlourishMetadata _flourishMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__flourishMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneFlourishMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__flourishMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050FD RID: 20733
		// (get) Token: 0x0600FB0C RID: 64268 RVA: 0x00408780 File Offset: 0x00406980
		// (set) Token: 0x0600FB0D RID: 64269 RVA: 0x00086E02 File Offset: 0x00085002
		public unsafe float _aboveDroneStationPointDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__aboveDroneStationPointDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__aboveDroneStationPointDistance)) = value;
			}
		}

		// Token: 0x170050FE RID: 20734
		// (get) Token: 0x0600FB0E RID: 64270 RVA: 0x004087A8 File Offset: 0x004069A8
		// (set) Token: 0x0600FB0F RID: 64271 RVA: 0x00086E1D File Offset: 0x0008501D
		public unsafe Queue<Vector3> _previousPositions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__previousPositions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__previousPositions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050FF RID: 20735
		// (get) Token: 0x0600FB10 RID: 64272 RVA: 0x004087D8 File Offset: 0x004069D8
		// (set) Token: 0x0600FB11 RID: 64273 RVA: 0x00086E3C File Offset: 0x0008503C
		public unsafe Spline _movementSpline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__movementSpline);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Spline>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__movementSpline), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005100 RID: 20736
		// (get) Token: 0x0600FB12 RID: 64274 RVA: 0x00408808 File Offset: 0x00406A08
		// (set) Token: 0x0600FB13 RID: 64275 RVA: 0x00086E5B File Offset: 0x0008505B
		public unsafe List<BezierCurve.Point> _evenlyDistributedPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__evenlyDistributedPoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BezierCurve.Point>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__evenlyDistributedPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005101 RID: 20737
		// (get) Token: 0x0600FB14 RID: 64276 RVA: 0x00408838 File Offset: 0x00406A38
		// (set) Token: 0x0600FB15 RID: 64277 RVA: 0x00086E7A File Offset: 0x0008507A
		public unsafe float _currentSplineT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentSplineT);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentSplineT)) = value;
			}
		}

		// Token: 0x17005102 RID: 20738
		// (get) Token: 0x0600FB16 RID: 64278 RVA: 0x00408860 File Offset: 0x00406A60
		// (set) Token: 0x0600FB17 RID: 64279 RVA: 0x00086E95 File Offset: 0x00085095
		public unsafe float _currentTeleportPercentage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentTeleportPercentage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentTeleportPercentage)) = value;
			}
		}

		// Token: 0x17005103 RID: 20739
		// (get) Token: 0x0600FB18 RID: 64280 RVA: 0x00408888 File Offset: 0x00406A88
		// (set) Token: 0x0600FB19 RID: 64281 RVA: 0x00086EB0 File Offset: 0x000850B0
		public unsafe float _currentMovementFlourishPercentage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentMovementFlourishPercentage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentMovementFlourishPercentage)) = value;
			}
		}

		// Token: 0x17005104 RID: 20740
		// (get) Token: 0x0600FB1A RID: 64282 RVA: 0x004088B0 File Offset: 0x00406AB0
		// (set) Token: 0x0600FB1B RID: 64283 RVA: 0x00086ECB File Offset: 0x000850CB
		public unsafe DroneTaskTarget _currentTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__currentTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005105 RID: 20741
		// (get) Token: 0x0600FB1C RID: 64284 RVA: 0x004088E0 File Offset: 0x00406AE0
		// (set) Token: 0x0600FB1D RID: 64285 RVA: 0x00086EEA File Offset: 0x000850EA
		public ValueTuple<bool, bool> _isReturningToStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__isReturningToStation);
				return new ValueTuple<bool, bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTuple<bool, bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__isReturningToStation), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTuple<bool, bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005106 RID: 20742
		// (get) Token: 0x0600FB1E RID: 64286 RVA: 0x00408910 File Offset: 0x00406B10
		// (set) Token: 0x0600FB1F RID: 64287 RVA: 0x00086F18 File Offset: 0x00085118
		public unsafe float _returnToStationTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__returnToStationTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__returnToStationTimer)) = value;
			}
		}

		// Token: 0x17005107 RID: 20743
		// (get) Token: 0x0600FB20 RID: 64288 RVA: 0x00408938 File Offset: 0x00406B38
		// (set) Token: 0x0600FB21 RID: 64289 RVA: 0x00086F33 File Offset: 0x00085133
		public unsafe float _returnToStationDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__returnToStationDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__returnToStationDuration)) = value;
			}
		}

		// Token: 0x17005108 RID: 20744
		// (get) Token: 0x0600FB22 RID: 64290 RVA: 0x00408960 File Offset: 0x00406B60
		// (set) Token: 0x0600FB23 RID: 64291 RVA: 0x00086F4E File Offset: 0x0008514E
		public unsafe float _scanningTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__scanningTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__scanningTimer)) = value;
			}
		}

		// Token: 0x17005109 RID: 20745
		// (get) Token: 0x0600FB24 RID: 64292 RVA: 0x00408988 File Offset: 0x00406B88
		// (set) Token: 0x0600FB25 RID: 64293 RVA: 0x00086F69 File Offset: 0x00085169
		public unsafe float _gatherTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherTimer)) = value;
			}
		}

		// Token: 0x1700510A RID: 20746
		// (get) Token: 0x0600FB26 RID: 64294 RVA: 0x004089B0 File Offset: 0x00406BB0
		// (set) Token: 0x0600FB27 RID: 64295 RVA: 0x00086F84 File Offset: 0x00085184
		public unsafe QuantumDroneAnimator _droneAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__droneAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAnimator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__droneAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700510B RID: 20747
		// (get) Token: 0x0600FB28 RID: 64296 RVA: 0x004089E0 File Offset: 0x00406BE0
		// (set) Token: 0x0600FB29 RID: 64297 RVA: 0x00086FA3 File Offset: 0x000851A3
		public unsafe float _minFlourishTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__minFlourishTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__minFlourishTimer)) = value;
			}
		}

		// Token: 0x1700510C RID: 20748
		// (get) Token: 0x0600FB2A RID: 64298 RVA: 0x00408A08 File Offset: 0x00406C08
		// (set) Token: 0x0600FB2B RID: 64299 RVA: 0x00086FBE File Offset: 0x000851BE
		public unsafe bool _shouldPerformIdleFlourish
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__shouldPerformIdleFlourish);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__shouldPerformIdleFlourish)) = value;
			}
		}

		// Token: 0x1700510D RID: 20749
		// (get) Token: 0x0600FB2C RID: 64300 RVA: 0x00408A30 File Offset: 0x00406C30
		// (set) Token: 0x0600FB2D RID: 64301 RVA: 0x00086FD9 File Offset: 0x000851D9
		public unsafe bool _hasPerformedMovementFlourish
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__hasPerformedMovementFlourish);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__hasPerformedMovementFlourish)) = value;
			}
		}

		// Token: 0x1700510E RID: 20750
		// (get) Token: 0x0600FB2E RID: 64302 RVA: 0x00408A58 File Offset: 0x00406C58
		// (set) Token: 0x0600FB2F RID: 64303 RVA: 0x00086FF4 File Offset: 0x000851F4
		public unsafe QuantumDroneAudioController _audioController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__audioController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAudioController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__audioController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700510F RID: 20751
		// (get) Token: 0x0600FB30 RID: 64304 RVA: 0x00408A88 File Offset: 0x00406C88
		// (set) Token: 0x0600FB31 RID: 64305 RVA: 0x00087013 File Offset: 0x00085213
		public unsafe List<int> _waitUntilOneOfTheseStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__waitUntilOneOfTheseStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__waitUntilOneOfTheseStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005110 RID: 20752
		// (get) Token: 0x0600FB32 RID: 64306 RVA: 0x00408AB8 File Offset: 0x00406CB8
		// (set) Token: 0x0600FB33 RID: 64307 RVA: 0x00087032 File Offset: 0x00085232
		public unsafe int _idleStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__idleStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__idleStateHash)) = value;
			}
		}

		// Token: 0x17005111 RID: 20753
		// (get) Token: 0x0600FB34 RID: 64308 RVA: 0x00408AE0 File Offset: 0x00406CE0
		// (set) Token: 0x0600FB35 RID: 64309 RVA: 0x0008704D File Offset: 0x0008524D
		public unsafe int _moveStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__moveStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__moveStateHash)) = value;
			}
		}

		// Token: 0x17005112 RID: 20754
		// (get) Token: 0x0600FB36 RID: 64310 RVA: 0x00408B08 File Offset: 0x00406D08
		// (set) Token: 0x0600FB37 RID: 64311 RVA: 0x00087068 File Offset: 0x00085268
		public unsafe int _teleportStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__teleportStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__teleportStateHash)) = value;
			}
		}

		// Token: 0x17005113 RID: 20755
		// (get) Token: 0x0600FB38 RID: 64312 RVA: 0x00408B30 File Offset: 0x00406D30
		// (set) Token: 0x0600FB39 RID: 64313 RVA: 0x00087083 File Offset: 0x00085283
		public unsafe int _gatherLoopStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherLoopStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__gatherLoopStateHash)) = value;
			}
		}

		// Token: 0x17005114 RID: 20756
		// (get) Token: 0x0600FB3A RID: 64314 RVA: 0x00408B58 File Offset: 0x00406D58
		// (set) Token: 0x0600FB3B RID: 64315 RVA: 0x0008709E File Offset: 0x0008529E
		public unsafe int _uploadLoopStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__uploadLoopStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__uploadLoopStateHash)) = value;
			}
		}

		// Token: 0x17005115 RID: 20757
		// (get) Token: 0x0600FB3C RID: 64316 RVA: 0x00408B80 File Offset: 0x00406D80
		// (set) Token: 0x0600FB3D RID: 64317 RVA: 0x000870B9 File Offset: 0x000852B9
		public unsafe int _backflipStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__backflipStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__backflipStateHash)) = value;
			}
		}

		// Token: 0x17005116 RID: 20758
		// (get) Token: 0x0600FB3E RID: 64318 RVA: 0x00408BA8 File Offset: 0x00406DA8
		// (set) Token: 0x0600FB3F RID: 64319 RVA: 0x000870D4 File Offset: 0x000852D4
		public unsafe int _spinStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__spinStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__spinStateHash)) = value;
			}
		}

		// Token: 0x17005117 RID: 20759
		// (get) Token: 0x0600FB40 RID: 64320 RVA: 0x00408BD0 File Offset: 0x00406DD0
		// (set) Token: 0x0600FB41 RID: 64321 RVA: 0x000870EF File Offset: 0x000852EF
		public unsafe int _celebrateStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__celebrateStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__celebrateStateHash)) = value;
			}
		}

		// Token: 0x17005118 RID: 20760
		// (get) Token: 0x0600FB42 RID: 64322 RVA: 0x00408BF8 File Offset: 0x00406DF8
		// (set) Token: 0x0600FB43 RID: 64323 RVA: 0x0008710A File Offset: 0x0008530A
		public unsafe Vector3 CurrentStartPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentStartPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentStartPoint)) = value;
			}
		}

		// Token: 0x17005119 RID: 20761
		// (get) Token: 0x0600FB44 RID: 64324 RVA: 0x00408C20 File Offset: 0x00406E20
		// (set) Token: 0x0600FB45 RID: 64325 RVA: 0x00087125 File Offset: 0x00085325
		public unsafe Vector3 CurrentEndPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentEndPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentEndPoint)) = value;
			}
		}

		// Token: 0x1700511A RID: 20762
		// (get) Token: 0x0600FB46 RID: 64326 RVA: 0x00408C48 File Offset: 0x00406E48
		// (set) Token: 0x0600FB47 RID: 64327 RVA: 0x00087140 File Offset: 0x00085340
		public unsafe ExplorerDroneMovementManager.ExplorerDroneCollectingState CurrentExplorerDroneCollectingState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentExplorerDroneCollectingState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr_CurrentExplorerDroneCollectingState)) = value;
			}
		}

		// Token: 0x1700511B RID: 20763
		// (get) Token: 0x0600FB48 RID: 64328 RVA: 0x00408C70 File Offset: 0x00406E70
		// (set) Token: 0x0600FB49 RID: 64329 RVA: 0x0008715B File Offset: 0x0008535B
		public unsafe IExplorerDroneInterface _explorerDroneInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__explorerDroneInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExplorerDroneInterface>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__explorerDroneInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700511C RID: 20764
		// (get) Token: 0x0600FB4A RID: 64330 RVA: 0x00408CA0 File Offset: 0x00406EA0
		// (set) Token: 0x0600FB4B RID: 64331 RVA: 0x0008717A File Offset: 0x0008537A
		public unsafe DroneStation _droneStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__droneStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700511D RID: 20765
		// (get) Token: 0x0600FB4C RID: 64332 RVA: 0x00408CD0 File Offset: 0x00406ED0
		// (set) Token: 0x0600FB4D RID: 64333 RVA: 0x00087199 File Offset: 0x00085399
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A2DC RID: 41692
		private static readonly IntPtr NativeFieldInfoPtr__pathHandleDirectionLengthPercentage;

		// Token: 0x0400A2DD RID: 41693
		private static readonly IntPtr NativeFieldInfoPtr__pathHandleNormalDistanceMin;

		// Token: 0x0400A2DE RID: 41694
		private static readonly IntPtr NativeFieldInfoPtr__pathHandleNormalDistanceMax;

		// Token: 0x0400A2DF RID: 41695
		private static readonly IntPtr NativeFieldInfoPtr__pathHandleAngleMin;

		// Token: 0x0400A2E0 RID: 41696
		private static readonly IntPtr NativeFieldInfoPtr__pathHandleAngleMax;

		// Token: 0x0400A2E1 RID: 41697
		private static readonly IntPtr NativeFieldInfoPtr__droneRigidbody;

		// Token: 0x0400A2E2 RID: 41698
		private static readonly IntPtr NativeFieldInfoPtr__newPointDistanceFromStationMask;

		// Token: 0x0400A2E3 RID: 41699
		private static readonly IntPtr NativeFieldInfoPtr__energyModeToMoveMetaData;

		// Token: 0x0400A2E4 RID: 41700
		private static readonly IntPtr NativeFieldInfoPtr__currentExplorerDroneMoveMetadata;

		// Token: 0x0400A2E5 RID: 41701
		private static readonly IntPtr NativeFieldInfoPtr__actionAnimationTime;

		// Token: 0x0400A2E6 RID: 41702
		private static readonly IntPtr NativeFieldInfoPtr__gatherProbability;

		// Token: 0x0400A2E7 RID: 41703
		private static readonly IntPtr NativeFieldInfoPtr__acquisitionEventDuration;

		// Token: 0x0400A2E8 RID: 41704
		private static readonly IntPtr NativeFieldInfoPtr__flourishMetadata;

		// Token: 0x0400A2E9 RID: 41705
		private static readonly IntPtr NativeFieldInfoPtr__aboveDroneStationPointDistance;

		// Token: 0x0400A2EA RID: 41706
		private static readonly IntPtr NativeFieldInfoPtr__previousPositions;

		// Token: 0x0400A2EB RID: 41707
		private static readonly IntPtr NativeFieldInfoPtr__movementSpline;

		// Token: 0x0400A2EC RID: 41708
		private static readonly IntPtr NativeFieldInfoPtr__evenlyDistributedPoints;

		// Token: 0x0400A2ED RID: 41709
		private static readonly IntPtr NativeFieldInfoPtr__currentSplineT;

		// Token: 0x0400A2EE RID: 41710
		private static readonly IntPtr NativeFieldInfoPtr__currentTeleportPercentage;

		// Token: 0x0400A2EF RID: 41711
		private static readonly IntPtr NativeFieldInfoPtr__currentMovementFlourishPercentage;

		// Token: 0x0400A2F0 RID: 41712
		private static readonly IntPtr NativeFieldInfoPtr__currentTarget;

		// Token: 0x0400A2F1 RID: 41713
		private static readonly IntPtr NativeFieldInfoPtr__isReturningToStation;

		// Token: 0x0400A2F2 RID: 41714
		private static readonly IntPtr NativeFieldInfoPtr__returnToStationTimer;

		// Token: 0x0400A2F3 RID: 41715
		private static readonly IntPtr NativeFieldInfoPtr__returnToStationDuration;

		// Token: 0x0400A2F4 RID: 41716
		private static readonly IntPtr NativeFieldInfoPtr__scanningTimer;

		// Token: 0x0400A2F5 RID: 41717
		private static readonly IntPtr NativeFieldInfoPtr__gatherTimer;

		// Token: 0x0400A2F6 RID: 41718
		private static readonly IntPtr NativeFieldInfoPtr__droneAnimator;

		// Token: 0x0400A2F7 RID: 41719
		private static readonly IntPtr NativeFieldInfoPtr__minFlourishTimer;

		// Token: 0x0400A2F8 RID: 41720
		private static readonly IntPtr NativeFieldInfoPtr__shouldPerformIdleFlourish;

		// Token: 0x0400A2F9 RID: 41721
		private static readonly IntPtr NativeFieldInfoPtr__hasPerformedMovementFlourish;

		// Token: 0x0400A2FA RID: 41722
		private static readonly IntPtr NativeFieldInfoPtr__audioController;

		// Token: 0x0400A2FB RID: 41723
		private static readonly IntPtr NativeFieldInfoPtr__waitUntilOneOfTheseStates;

		// Token: 0x0400A2FC RID: 41724
		private static readonly IntPtr NativeFieldInfoPtr__idleStateHash;

		// Token: 0x0400A2FD RID: 41725
		private static readonly IntPtr NativeFieldInfoPtr__moveStateHash;

		// Token: 0x0400A2FE RID: 41726
		private static readonly IntPtr NativeFieldInfoPtr__teleportStateHash;

		// Token: 0x0400A2FF RID: 41727
		private static readonly IntPtr NativeFieldInfoPtr__gatherLoopStateHash;

		// Token: 0x0400A300 RID: 41728
		private static readonly IntPtr NativeFieldInfoPtr__uploadLoopStateHash;

		// Token: 0x0400A301 RID: 41729
		private static readonly IntPtr NativeFieldInfoPtr__backflipStateHash;

		// Token: 0x0400A302 RID: 41730
		private static readonly IntPtr NativeFieldInfoPtr__spinStateHash;

		// Token: 0x0400A303 RID: 41731
		private static readonly IntPtr NativeFieldInfoPtr__celebrateStateHash;

		// Token: 0x0400A304 RID: 41732
		private static readonly IntPtr NativeFieldInfoPtr_CurrentStartPoint;

		// Token: 0x0400A305 RID: 41733
		private static readonly IntPtr NativeFieldInfoPtr_CurrentEndPoint;

		// Token: 0x0400A306 RID: 41734
		private static readonly IntPtr NativeFieldInfoPtr_CurrentExplorerDroneCollectingState;

		// Token: 0x0400A307 RID: 41735
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneInterface;

		// Token: 0x0400A308 RID: 41736
		private static readonly IntPtr NativeFieldInfoPtr__droneStation;

		// Token: 0x0400A309 RID: 41737
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A30A RID: 41738
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400A30B RID: 41739
		private static readonly IntPtr NativeMethodInfoPtr_Enable_Public_Void_IExplorerDroneInterface_0;

		// Token: 0x0400A30C RID: 41740
		private static readonly IntPtr NativeMethodInfoPtr_Disable_Public_Void_0;

		// Token: 0x0400A30D RID: 41741
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_IExplorerDroneInterface_DroneStationGadgetModel_DroneStation_Spline_0;

		// Token: 0x0400A30E RID: 41742
		private static readonly IntPtr NativeMethodInfoPtr_SetStartingState_Private_Void_0;

		// Token: 0x0400A30F RID: 41743
		private static readonly IntPtr NativeMethodInfoPtr_IsInIdleFlourish_Private_Boolean_0;

		// Token: 0x0400A310 RID: 41744
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x0400A311 RID: 41745
		private static readonly IntPtr NativeMethodInfoPtr_ShouldHeadBackForAcquisitionEvent_Private_Boolean_0;

		// Token: 0x0400A312 RID: 41746
		private static readonly IntPtr NativeMethodInfoPtr_DroneMovementUpdate_Private_Void_Single_0;

		// Token: 0x0400A313 RID: 41747
		private static readonly IntPtr NativeMethodInfoPtr_DroneTeleportationUpdate_Private_Void_Single_0;

		// Token: 0x0400A314 RID: 41748
		private static readonly IntPtr NativeMethodInfoPtr_OnDestinationArrival_Private_Void_0;

		// Token: 0x0400A315 RID: 41749
		private static readonly IntPtr NativeMethodInfoPtr_GenerateNewPathAndBeginMoving_Private_Void_0;

		// Token: 0x0400A316 RID: 41750
		private static readonly IntPtr NativeMethodInfoPtr_SetNewDestination_Private_Void_0;

		// Token: 0x0400A317 RID: 41751
		private static readonly IntPtr NativeMethodInfoPtr_StartScan_Private_Void_0;

		// Token: 0x0400A318 RID: 41752
		private static readonly IntPtr NativeMethodInfoPtr_ScanUpdate_Private_Void_Single_0;

		// Token: 0x0400A319 RID: 41753
		private static readonly IntPtr NativeMethodInfoPtr_StartGather_Private_Void_0;

		// Token: 0x0400A31A RID: 41754
		private static readonly IntPtr NativeMethodInfoPtr_GatherUpdate_Private_Void_Single_0;

		// Token: 0x0400A31B RID: 41755
		private static readonly IntPtr NativeMethodInfoPtr_StartAcquisitionEvent_Private_Void_0;

		// Token: 0x0400A31C RID: 41756
		private static readonly IntPtr NativeMethodInfoPtr_AcquisitionUpdate_Private_Void_Single_0;

		// Token: 0x0400A31D RID: 41757
		private static readonly IntPtr NativeMethodInfoPtr_StartReturnToStation_Private_Void_Single_Boolean_0;

		// Token: 0x0400A31E RID: 41758
		private static readonly IntPtr NativeMethodInfoPtr_ReturnToDroneStationUpdate_Private_Void_Single_0;

		// Token: 0x0400A31F RID: 41759
		private static readonly IntPtr NativeMethodInfoPtr_SetDroneAtStation_Public_Void_Boolean_0;

		// Token: 0x0400A320 RID: 41760
		private static readonly IntPtr NativeMethodInfoPtr_GetScaledTeleportDuration_Private_Single_0;

		// Token: 0x0400A321 RID: 41761
		private static readonly IntPtr NativeMethodInfoPtr_StopCurrentAnimationState_Public_Void_0;

		// Token: 0x0400A322 RID: 41762
		private static readonly IntPtr NativeMethodInfoPtr_OnStateChanged_Private_Void_ExplorerDroneState_DroneTaskTarget_0;

		// Token: 0x0400A323 RID: 41763
		private static readonly IntPtr NativeMethodInfoPtr_OnEnergyModeChanged_Private_Void_EnergyMode_0;

		// Token: 0x0400A324 RID: 41764
		private static readonly IntPtr NativeMethodInfoPtr_OnCollectionFinished_Private_Void_0;

		// Token: 0x0400A325 RID: 41765
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400A326 RID: 41766
		private static readonly IntPtr NativeMethodInfoPtr__SetStartingState_b__52_0_Private_Boolean_ExplorerDroneMoveMetaDataEntry_0;

		// Token: 0x0400A327 RID: 41767
		private static readonly IntPtr NativeMethodInfoPtr__FixedUpdate_b__54_0_Private_Boolean_Int32_0;

		// Token: 0x0400A328 RID: 41768
		private static readonly IntPtr NativeMethodInfoPtr__OnEnergyModeChanged_b__73_1_Private_Boolean_ExplorerDroneMoveMetaDataEntry_0;

		// Token: 0x0200178A RID: 6026
		[Serializable]
		public class ExplorerDroneMoveMetaDataEntry : Il2CppSystem.Object
		{
			// Token: 0x0601935A RID: 103258 RVA: 0x005E3488 File Offset: 0x005E1688
			// Note: this type is marked as 'beforefieldinit'.
			static ExplorerDroneMoveMetaDataEntry()
			{
				Il2CppClassPointerStore<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "ExplorerDroneMoveMetaDataEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>.NativeClassPtr);
				ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeFieldInfoPtr_EnergyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>.NativeClassPtr, "EnergyMode");
				ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeFieldInfoPtr_MoveMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>.NativeClassPtr, "MoveMetadata");
				ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>.NativeClassPtr, 100694084);
			}

			// Token: 0x0601935B RID: 103259 RVA: 0x005E34F0 File Offset: 0x005E16F0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExplorerDroneMoveMetaDataEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601935C RID: 103260 RVA: 0x000D2D41 File Offset: 0x000D0F41
			public ExplorerDroneMoveMetaDataEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080F6 RID: 33014
			// (get) Token: 0x0601935D RID: 103261 RVA: 0x005E352C File Offset: 0x005E172C
			// (set) Token: 0x0601935E RID: 103262 RVA: 0x000D2D4A File Offset: 0x000D0F4A
			public unsafe EnergyMode EnergyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeFieldInfoPtr_EnergyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeFieldInfoPtr_EnergyMode)) = value;
				}
			}

			// Token: 0x170080F7 RID: 33015
			// (get) Token: 0x0601935F RID: 103263 RVA: 0x005E3554 File Offset: 0x005E1754
			// (set) Token: 0x06019360 RID: 103264 RVA: 0x000D2D65 File Offset: 0x000D0F65
			public unsafe ExplorerDroneMoveMetadata MoveMetadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeFieldInfoPtr_MoveMetadata);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneMoveMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry.NativeFieldInfoPtr_MoveMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010490 RID: 66704
			private static readonly IntPtr NativeFieldInfoPtr_EnergyMode;

			// Token: 0x04010491 RID: 66705
			private static readonly IntPtr NativeFieldInfoPtr_MoveMetadata;

			// Token: 0x04010492 RID: 66706
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200178B RID: 6027
		[OriginalName("Assembly-CSharp.dll", "", "ExplorerDroneCollectingState")]
		public enum ExplorerDroneCollectingState
		{
			// Token: 0x04010494 RID: 66708
			IDLE,
			// Token: 0x04010495 RID: 66709
			MOVING,
			// Token: 0x04010496 RID: 66710
			TELEPORTING,
			// Token: 0x04010497 RID: 66711
			SCANNING,
			// Token: 0x04010498 RID: 66712
			GATHERING,
			// Token: 0x04010499 RID: 66713
			ACQUISITION
		}

		// Token: 0x0200178C RID: 6028
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ExplorerDroneMovementManager+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019361 RID: 103265 RVA: 0x005E3584 File Offset: 0x005E1784
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr);
				ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr, "<>9");
				ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9__52_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr, "<>9__52_1");
				ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9__73_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr, "<>9__73_0");
				ExplorerDroneMovementManager.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr, 100694086);
				ExplorerDroneMovementManager.__c.NativeMethodInfoPtr__SetStartingState_b__52_1_Internal_Boolean_ExplorerDroneMoveMetaDataEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr, 100694087);
				ExplorerDroneMovementManager.__c.NativeMethodInfoPtr__OnEnergyModeChanged_b__73_0_Internal_Boolean_ExplorerDroneMoveMetaDataEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr, 100694088);
			}

			// Token: 0x06019362 RID: 103266 RVA: 0x005E3628 File Offset: 0x005E1828
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019363 RID: 103267 RVA: 0x005E3664 File Offset: 0x005E1864
			[CallerCount(0)]
			public unsafe bool _SetStartingState_b__52_1(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.__c.NativeMethodInfoPtr__SetStartingState_b__52_1_Internal_Boolean_ExplorerDroneMoveMetaDataEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019364 RID: 103268 RVA: 0x005E36B4 File Offset: 0x005E18B4
			[CallerCount(0)]
			public unsafe bool _OnEnergyModeChanged_b__73_0(ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.__c.NativeMethodInfoPtr__OnEnergyModeChanged_b__73_0_Internal_Boolean_ExplorerDroneMoveMetaDataEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019365 RID: 103269 RVA: 0x000D2D84 File Offset: 0x000D0F84
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080F8 RID: 33016
			// (get) Token: 0x06019366 RID: 103270 RVA: 0x005E3704 File Offset: 0x005E1904
			// (set) Token: 0x06019367 RID: 103271 RVA: 0x000D2D8D File Offset: 0x000D0F8D
			public unsafe static ExplorerDroneMovementManager.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneMovementManager.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080F9 RID: 33017
			// (get) Token: 0x06019368 RID: 103272 RVA: 0x005E372C File Offset: 0x005E192C
			// (set) Token: 0x06019369 RID: 103273 RVA: 0x000D2D9F File Offset: 0x000D0F9F
			public unsafe static Func<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry, bool> __9__52_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9__52_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9__52_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080FA RID: 33018
			// (get) Token: 0x0601936A RID: 103274 RVA: 0x005E3754 File Offset: 0x005E1954
			// (set) Token: 0x0601936B RID: 103275 RVA: 0x000D2DB1 File Offset: 0x000D0FB1
			public unsafe static Func<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry, bool> __9__73_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9__73_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ExplorerDroneMovementManager.ExplorerDroneMoveMetaDataEntry, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExplorerDroneMovementManager.__c.NativeFieldInfoPtr___9__73_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401049A RID: 66714
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401049B RID: 66715
			private static readonly IntPtr NativeFieldInfoPtr___9__52_1;

			// Token: 0x0401049C RID: 66716
			private static readonly IntPtr NativeFieldInfoPtr___9__73_0;

			// Token: 0x0401049D RID: 66717
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401049E RID: 66718
			private static readonly IntPtr NativeMethodInfoPtr__SetStartingState_b__52_1_Internal_Boolean_ExplorerDroneMoveMetaDataEntry_0;

			// Token: 0x0401049F RID: 66719
			private static readonly IntPtr NativeMethodInfoPtr__OnEnergyModeChanged_b__73_0_Internal_Boolean_ExplorerDroneMoveMetaDataEntry_0;
		}

		// Token: 0x0200178D RID: 6029
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ExplorerDroneMovementManager+<>c__DisplayClass60_0")]
		public sealed class __c__DisplayClass60_0 : Il2CppSystem.Object
		{
			// Token: 0x0601936C RID: 103276 RVA: 0x005E377C File Offset: 0x005E197C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass60_0()
			{
				Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneMovementManager>.NativeClassPtr, "<>c__DisplayClass60_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr);
				ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeFieldInfoPtr_positionsCopy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr, "positionsCopy");
				ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr, 100694089);
				ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeMethodInfoPtr__SetNewDestination_b__0_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr, 100694090);
				ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeMethodInfoPtr__SetNewDestination_b__1_Internal_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr, 100694091);
			}

			// Token: 0x0601936D RID: 103277 RVA: 0x005E37F8 File Offset: 0x005E19F8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass60_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneMovementManager.__c__DisplayClass60_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601936E RID: 103278 RVA: 0x005E3834 File Offset: 0x005E1A34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318350, XrefRangeEnd = 318353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SetNewDestination_b__0(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeMethodInfoPtr__SetNewDestination_b__0_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601936F RID: 103279 RVA: 0x005E3874 File Offset: 0x005E1A74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318353, XrefRangeEnd = 318356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SetNewDestination_b__1(Vector3 x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeMethodInfoPtr__SetNewDestination_b__1_Internal_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019370 RID: 103280 RVA: 0x000D2DC3 File Offset: 0x000D0FC3
			public __c__DisplayClass60_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080FB RID: 33019
			// (get) Token: 0x06019371 RID: 103281 RVA: 0x005E38B4 File Offset: 0x005E1AB4
			// (set) Token: 0x06019372 RID: 103282 RVA: 0x000D2DCC File Offset: 0x000D0FCC
			public unsafe List<Vector3> positionsCopy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeFieldInfoPtr_positionsCopy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMovementManager.__c__DisplayClass60_0.NativeFieldInfoPtr_positionsCopy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040104A0 RID: 66720
			private static readonly IntPtr NativeFieldInfoPtr_positionsCopy;

			// Token: 0x040104A1 RID: 66721
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040104A2 RID: 66722
			private static readonly IntPtr NativeMethodInfoPtr__SetNewDestination_b__0_Internal_Void_Vector3_0;

			// Token: 0x040104A3 RID: 66723
			private static readonly IntPtr NativeMethodInfoPtr__SetNewDestination_b__1_Internal_Void_Vector3_0;
		}
	}
}
