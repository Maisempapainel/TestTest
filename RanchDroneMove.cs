using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C26 RID: 3110
	public class RanchDroneMove : MonoBehaviour
	{
		// Token: 0x0600FF8A RID: 65418 RVA: 0x00415DFC File Offset: 0x00413FFC
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneMove()
		{
			Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneMove");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr);
			RanchDroneMove.NativeFieldInfoPtr_FIXED_TICK_MARKER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "FIXED_TICK_MARKER");
			RanchDroneMove.NativeFieldInfoPtr__whiskerLeftHits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_whiskerLeftHits");
			RanchDroneMove.NativeFieldInfoPtr__whiskerRightHits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_whiskerRightHits");
			RanchDroneMove.NativeFieldInfoPtr__whiskerUpHits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_whiskerUpHits");
			RanchDroneMove.NativeFieldInfoPtr_SQRT_TWO = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "SQRT_TWO");
			RanchDroneMove.NativeFieldInfoPtr_TARGET_MOVE_SQR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "TARGET_MOVE_SQR");
			RanchDroneMove.NativeFieldInfoPtr__rigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_rigidbody");
			RanchDroneMove.NativeFieldInfoPtr__debugTextProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_debugTextProvider");
			RanchDroneMove.NativeFieldInfoPtr__arrivalSpline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_arrivalSpline");
			RanchDroneMove.NativeFieldInfoPtr__droneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_droneModel");
			RanchDroneMove.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_timeDir");
			RanchDroneMove.NativeFieldInfoPtr__navGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_navGraph");
			RanchDroneMove.NativeFieldInfoPtr__currTargetPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_currTargetPos");
			RanchDroneMove.NativeFieldInfoPtr__currTargetRot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_currTargetRot");
			RanchDroneMove.NativeFieldInfoPtr__hasCurrentTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_hasCurrentTarget");
			RanchDroneMove.NativeFieldInfoPtr__trueTargetOrigPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_trueTargetOrigPos");
			RanchDroneMove.NativeFieldInfoPtr__getTrueTargetCurrPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_getTrueTargetCurrPos");
			RanchDroneMove.NativeFieldInfoPtr__checkTrueTargetPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_checkTrueTargetPos");
			RanchDroneMove.NativeFieldInfoPtr__limitPitchOnArrival = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_limitPitchOnArrival");
			RanchDroneMove.NativeFieldInfoPtr__moveConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_moveConfig");
			RanchDroneMove.NativeFieldInfoPtr__currentPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_currentPath");
			RanchDroneMove.NativeFieldInfoPtr__pathingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_pathingState");
			RanchDroneMove.NativeFieldInfoPtr__debugWaypoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_debugWaypoints");
			RanchDroneMove.NativeFieldInfoPtr__splineLerpStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_splineLerpStartTime");
			RanchDroneMove.NativeFieldInfoPtr__splineLerpEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_splineLerpEndTime");
			RanchDroneMove.NativeFieldInfoPtr__shouldFaceTargetOnArrival = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, "_shouldFaceTargetOnArrival");
			RanchDroneMove.NativeMethodInfoPtr_get_MoveConfig_Public_get_RanchDroneMoveMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694512);
			RanchDroneMove.NativeMethodInfoPtr_Init_Public_Void_RanchDroneModel_RanchDroneNavGraph_Spline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694513);
			RanchDroneMove.NativeMethodInfoPtr_SetMoveConfig_Public_Void_RanchDroneMoveMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694514);
			RanchDroneMove.NativeMethodInfoPtr_FixedTick_Public_PathingState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694515);
			RanchDroneMove.NativeMethodInfoPtr_UpdateDebugText_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694516);
			RanchDroneMove.NativeMethodInfoPtr_Stop_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694517);
			RanchDroneMove.NativeMethodInfoPtr_SetPathStaticTarget_Public_Void_Vector3_Quaternion_Vector3_LinkedList_1_RanchDroneNavNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694518);
			RanchDroneMove.NativeMethodInfoPtr_MaybeGeneratePath_Public_Boolean_Vector3_byref_LinkedList_1_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694519);
			RanchDroneMove.NativeMethodInfoPtr_SetPath_Public_Void_Vector3_Quaternion_Vector3_Func_1_Nullable_1_Vector3_LinkedList_1_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694520);
			RanchDroneMove.NativeMethodInfoPtr_SetPath_Private_Void_Vector3_Quaternion_LinkedList_1_RanchDroneNavNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694521);
			RanchDroneMove.NativeMethodInfoPtr_StartPathing_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694522);
			RanchDroneMove.NativeMethodInfoPtr_Move_Private_PathingState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694523);
			RanchDroneMove.NativeMethodInfoPtr_PathingViaNodesUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694524);
			RanchDroneMove.NativeMethodInfoPtr_PathingToTargetUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694525);
			RanchDroneMove.NativeMethodInfoPtr_IsCloseEnoughToArrive_Private_Boolean_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694526);
			RanchDroneMove.NativeMethodInfoPtr_HasTrueTargetMoved_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694527);
			RanchDroneMove.NativeMethodInfoPtr_PathingBeforeArrivingUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694528);
			RanchDroneMove.NativeMethodInfoPtr_PathingArrivingUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694529);
			RanchDroneMove.NativeMethodInfoPtr_SwitchToPathingFailed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694530);
			RanchDroneMove.NativeMethodInfoPtr_SwitchToPathingArriving_Private_Void_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694531);
			RanchDroneMove.NativeMethodInfoPtr_PathTowards_Private_Void_Rigidbody_Vector3_RanchDroneMoveMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694532);
			RanchDroneMove.NativeMethodInfoPtr_GetForceAvoidance_Private_Vector3_Rigidbody_RanchDroneMoveMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694533);
			RanchDroneMove.NativeMethodInfoPtr_RotateTowards_Private_Boolean_Quaternion_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694534);
			RanchDroneMove.NativeMethodInfoPtr_ApproximatelyEquals_Public_Static_Boolean_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694535);
			RanchDroneMove.NativeMethodInfoPtr_ApproximatelyEquals_Public_Static_Boolean_Quaternion_Quaternion_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694536);
			RanchDroneMove.NativeMethodInfoPtr_GetPathingState_Public_PathingState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694537);
			RanchDroneMove.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr, 100694538);
		}

		// Token: 0x170052E1 RID: 21217
		// (get) Token: 0x0600FF8B RID: 65419 RVA: 0x00416250 File Offset: 0x00414450
		public unsafe RanchDroneMoveMetadata MoveConfig
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_get_MoveConfig_Public_get_RanchDroneMoveMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneMoveMetadata>(intPtr3) : null;
			}
		}

		// Token: 0x0600FF8C RID: 65420 RVA: 0x00416290 File Offset: 0x00414490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322066, RefRangeEnd = 322067, XrefRangeStart = 322056, XrefRangeEnd = 322066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(RanchDroneModel model, RanchDroneNavGraph navGraph, Spline spline)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(navGraph);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spline);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_Init_Public_Void_RanchDroneModel_RanchDroneNavGraph_Spline_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF8D RID: 65421 RVA: 0x004162F8 File Offset: 0x004144F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMoveConfig(RanchDroneMoveMetadata metadata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_SetMoveConfig_Public_Void_RanchDroneMoveMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF8E RID: 65422 RVA: 0x0041633C File Offset: 0x0041453C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 322068, RefRangeEnd = 322070, XrefRangeStart = 322067, XrefRangeEnd = 322068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneMove.PathingState FixedTick()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_FixedTick_Public_PathingState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FF8F RID: 65423 RVA: 0x00416378 File Offset: 0x00414578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322070, XrefRangeEnd = 322085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDebugText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_UpdateDebugText_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF90 RID: 65424 RVA: 0x004163AC File Offset: 0x004145AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 322088, RefRangeEnd = 322093, XrefRangeStart = 322085, XrefRangeEnd = 322088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop(bool disableKinematic = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref disableKinematic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_Stop_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF91 RID: 65425 RVA: 0x004163EC File Offset: 0x004145EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322094, RefRangeEnd = 322095, XrefRangeStart = 322093, XrefRangeEnd = 322094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPathStaticTarget(Vector3 targetPos, Quaternion targetRot, Vector3 trueTargetOrigPos, LinkedList<RanchDroneNavNode> path, bool shouldFaceTargetOnArrival = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trueTargetOrigPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(path);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldFaceTargetOnArrival;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_SetPathStaticTarget_Public_Void_Vector3_Quaternion_Vector3_LinkedList_1_RanchDroneNavNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF92 RID: 65426 RVA: 0x00416468 File Offset: 0x00414668
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 322099, RefRangeEnd = 322101, XrefRangeStart = 322095, XrefRangeEnd = 322099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MaybeGeneratePath(Vector3 targetPos, out LinkedList<RanchDroneNavNode> path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetPos;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_MaybeGeneratePath_Public_Boolean_Vector3_byref_LinkedList_1_RanchDroneNavNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			path = ((intPtr4 == 0) ? null : new LinkedList<RanchDroneNavNode>(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600FF93 RID: 65427 RVA: 0x004164D4 File Offset: 0x004146D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322103, RefRangeEnd = 322104, XrefRangeStart = 322101, XrefRangeEnd = 322103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPath(Vector3 targetPos, Quaternion targetRot, Vector3 trueTargetOrigPos, Func<Nullable<Vector3>> getTrueTargetCurrPos, LinkedList<RanchDroneNavNode> path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trueTargetOrigPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getTrueTargetCurrPos);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_SetPath_Public_Void_Vector3_Quaternion_Vector3_Func_1_Nullable_1_Vector3_LinkedList_1_RanchDroneNavNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF94 RID: 65428 RVA: 0x00416554 File Offset: 0x00414754
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 322110, RefRangeEnd = 322113, XrefRangeStart = 322104, XrefRangeEnd = 322110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPath(Vector3 targetPos, Quaternion targetRot, LinkedList<RanchDroneNavNode> path, bool limitPitchOnArrival = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(path);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref limitPitchOnArrival;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_SetPath_Private_Void_Vector3_Quaternion_LinkedList_1_RanchDroneNavNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF95 RID: 65429 RVA: 0x004165C0 File Offset: 0x004147C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322113, XrefRangeEnd = 322116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartPathing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_StartPathing_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF96 RID: 65430 RVA: 0x004165F4 File Offset: 0x004147F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 322068, RefRangeEnd = 322070, XrefRangeStart = 322068, XrefRangeEnd = 322070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneMove.PathingState Move()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_Move_Private_PathingState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FF97 RID: 65431 RVA: 0x00416630 File Offset: 0x00414830
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 322127, RefRangeEnd = 322129, XrefRangeStart = 322116, XrefRangeEnd = 322127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PathingViaNodesUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_PathingViaNodesUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF98 RID: 65432 RVA: 0x00416664 File Offset: 0x00414864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322129, XrefRangeEnd = 322137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PathingToTargetUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_PathingToTargetUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF99 RID: 65433 RVA: 0x00416698 File Offset: 0x00414898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322137, XrefRangeEnd = 322139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCloseEnoughToArrive(Vector3 targetPos, float arriveRadiusSqr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arriveRadiusSqr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_IsCloseEnoughToArrive_Private_Boolean_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FF9A RID: 65434 RVA: 0x004166F0 File Offset: 0x004148F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322139, XrefRangeEnd = 322143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasTrueTargetMoved()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_HasTrueTargetMoved_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FF9B RID: 65435 RVA: 0x0041672C File Offset: 0x0041492C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322143, XrefRangeEnd = 322153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PathingBeforeArrivingUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_PathingBeforeArrivingUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF9C RID: 65436 RVA: 0x00416760 File Offset: 0x00414960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322153, XrefRangeEnd = 322157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PathingArrivingUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_PathingArrivingUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF9D RID: 65437 RVA: 0x00416794 File Offset: 0x00414994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322157, XrefRangeEnd = 322160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToPathingFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_SwitchToPathingFailed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF9E RID: 65438 RVA: 0x004167C8 File Offset: 0x004149C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322172, RefRangeEnd = 322173, XrefRangeStart = 322160, XrefRangeEnd = 322172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToPathingArriving(Vector3 targetPos, Quaternion targetRot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_SwitchToPathingArriving_Private_Void_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF9F RID: 65439 RVA: 0x00416814 File Offset: 0x00414A14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 322188, RefRangeEnd = 322190, XrefRangeStart = 322173, XrefRangeEnd = 322188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PathTowards(Rigidbody body, Vector3 position, RanchDroneMoveMetadata moveConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_PathTowards_Private_Void_Rigidbody_Vector3_RanchDroneMoveMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FFA0 RID: 65440 RVA: 0x00416878 File Offset: 0x00414A78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322234, RefRangeEnd = 322235, XrefRangeStart = 322190, XrefRangeEnd = 322234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetForceAvoidance(Rigidbody body, RanchDroneMoveMetadata moveConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_GetForceAvoidance_Private_Vector3_Rigidbody_RanchDroneMoveMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FFA1 RID: 65441 RVA: 0x004168D8 File Offset: 0x00414AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322235, XrefRangeEnd = 322247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RotateTowards(Quaternion rotation, float rotSpeed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref rotation;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotSpeed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_RotateTowards_Private_Boolean_Quaternion_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FFA2 RID: 65442 RVA: 0x00416930 File Offset: 0x00414B30
		[CallerCount(0)]
		public unsafe static bool ApproximatelyEquals(Vector3 v1, Vector3 v2, float range)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref v1;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref range;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_ApproximatelyEquals_Public_Static_Boolean_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FFA3 RID: 65443 RVA: 0x0041698C File Offset: 0x00414B8C
		[CallerCount(0)]
		public unsafe static bool ApproximatelyEquals(Quaternion q1, Quaternion q2, float range)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref q1;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref q2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref range;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_ApproximatelyEquals_Public_Static_Boolean_Quaternion_Quaternion_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FFA4 RID: 65444 RVA: 0x004169E8 File Offset: 0x00414BE8
		[CallerCount(0)]
		public unsafe RanchDroneMove.PathingState GetPathingState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr_GetPathingState_Public_PathingState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FFA5 RID: 65445 RVA: 0x00416A24 File Offset: 0x00414C24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322247, XrefRangeEnd = 322258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneMove() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneMove>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMove.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FFA6 RID: 65446 RVA: 0x000898F5 File Offset: 0x00087AF5
		public RanchDroneMove(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170052C7 RID: 21191
		// (get) Token: 0x0600FFA7 RID: 65447 RVA: 0x00416A60 File Offset: 0x00414C60
		// (set) Token: 0x0600FFA8 RID: 65448 RVA: 0x000898FE File Offset: 0x00087AFE
		public unsafe static ProfilerMarker FIXED_TICK_MARKER
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneMove.NativeFieldInfoPtr_FIXED_TICK_MARKER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneMove.NativeFieldInfoPtr_FIXED_TICK_MARKER, (void*)(&value));
			}
		}

		// Token: 0x170052C8 RID: 21192
		// (get) Token: 0x0600FFA9 RID: 65449 RVA: 0x00416A7C File Offset: 0x00414C7C
		// (set) Token: 0x0600FFAA RID: 65450 RVA: 0x0008990C File Offset: 0x00087B0C
		public unsafe Il2CppStructArray<RaycastHit> _whiskerLeftHits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__whiskerLeftHits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__whiskerLeftHits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052C9 RID: 21193
		// (get) Token: 0x0600FFAB RID: 65451 RVA: 0x00416AAC File Offset: 0x00414CAC
		// (set) Token: 0x0600FFAC RID: 65452 RVA: 0x0008992B File Offset: 0x00087B2B
		public unsafe Il2CppStructArray<RaycastHit> _whiskerRightHits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__whiskerRightHits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__whiskerRightHits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052CA RID: 21194
		// (get) Token: 0x0600FFAD RID: 65453 RVA: 0x00416ADC File Offset: 0x00414CDC
		// (set) Token: 0x0600FFAE RID: 65454 RVA: 0x0008994A File Offset: 0x00087B4A
		public unsafe Il2CppStructArray<RaycastHit> _whiskerUpHits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__whiskerUpHits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__whiskerUpHits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052CB RID: 21195
		// (get) Token: 0x0600FFAF RID: 65455 RVA: 0x00416B0C File Offset: 0x00414D0C
		// (set) Token: 0x0600FFB0 RID: 65456 RVA: 0x00089969 File Offset: 0x00087B69
		public unsafe static float SQRT_TWO
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneMove.NativeFieldInfoPtr_SQRT_TWO, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneMove.NativeFieldInfoPtr_SQRT_TWO, (void*)(&value));
			}
		}

		// Token: 0x170052CC RID: 21196
		// (get) Token: 0x0600FFB1 RID: 65457 RVA: 0x00416B28 File Offset: 0x00414D28
		// (set) Token: 0x0600FFB2 RID: 65458 RVA: 0x00089977 File Offset: 0x00087B77
		public unsafe static float TARGET_MOVE_SQR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneMove.NativeFieldInfoPtr_TARGET_MOVE_SQR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneMove.NativeFieldInfoPtr_TARGET_MOVE_SQR, (void*)(&value));
			}
		}

		// Token: 0x170052CD RID: 21197
		// (get) Token: 0x0600FFB3 RID: 65459 RVA: 0x00416B44 File Offset: 0x00414D44
		// (set) Token: 0x0600FFB4 RID: 65460 RVA: 0x00089985 File Offset: 0x00087B85
		public unsafe Rigidbody _rigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__rigidbody);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__rigidbody), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052CE RID: 21198
		// (get) Token: 0x0600FFB5 RID: 65461 RVA: 0x00416B74 File Offset: 0x00414D74
		// (set) Token: 0x0600FFB6 RID: 65462 RVA: 0x000899A4 File Offset: 0x00087BA4
		public unsafe RanchDroneDebugTextProvider _debugTextProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__debugTextProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneDebugTextProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__debugTextProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052CF RID: 21199
		// (get) Token: 0x0600FFB7 RID: 65463 RVA: 0x00416BA4 File Offset: 0x00414DA4
		// (set) Token: 0x0600FFB8 RID: 65464 RVA: 0x000899C3 File Offset: 0x00087BC3
		public unsafe Spline _arrivalSpline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__arrivalSpline);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Spline>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__arrivalSpline), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052D0 RID: 21200
		// (get) Token: 0x0600FFB9 RID: 65465 RVA: 0x00416BD4 File Offset: 0x00414DD4
		// (set) Token: 0x0600FFBA RID: 65466 RVA: 0x000899E2 File Offset: 0x00087BE2
		public unsafe RanchDroneModel _droneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__droneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__droneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052D1 RID: 21201
		// (get) Token: 0x0600FFBB RID: 65467 RVA: 0x00416C04 File Offset: 0x00414E04
		// (set) Token: 0x0600FFBC RID: 65468 RVA: 0x00089A01 File Offset: 0x00087C01
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052D2 RID: 21202
		// (get) Token: 0x0600FFBD RID: 65469 RVA: 0x00416C34 File Offset: 0x00414E34
		// (set) Token: 0x0600FFBE RID: 65470 RVA: 0x00089A20 File Offset: 0x00087C20
		public unsafe RanchDroneNavGraph _navGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__navGraph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneNavGraph>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__navGraph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052D3 RID: 21203
		// (get) Token: 0x0600FFBF RID: 65471 RVA: 0x00416C64 File Offset: 0x00414E64
		// (set) Token: 0x0600FFC0 RID: 65472 RVA: 0x00089A3F File Offset: 0x00087C3F
		public unsafe Vector3 _currTargetPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__currTargetPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__currTargetPos)) = value;
			}
		}

		// Token: 0x170052D4 RID: 21204
		// (get) Token: 0x0600FFC1 RID: 65473 RVA: 0x00416C8C File Offset: 0x00414E8C
		// (set) Token: 0x0600FFC2 RID: 65474 RVA: 0x00089A5A File Offset: 0x00087C5A
		public unsafe Quaternion _currTargetRot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__currTargetRot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__currTargetRot)) = value;
			}
		}

		// Token: 0x170052D5 RID: 21205
		// (get) Token: 0x0600FFC3 RID: 65475 RVA: 0x00416CB4 File Offset: 0x00414EB4
		// (set) Token: 0x0600FFC4 RID: 65476 RVA: 0x00089A75 File Offset: 0x00087C75
		public unsafe bool _hasCurrentTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__hasCurrentTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__hasCurrentTarget)) = value;
			}
		}

		// Token: 0x170052D6 RID: 21206
		// (get) Token: 0x0600FFC5 RID: 65477 RVA: 0x00416CDC File Offset: 0x00414EDC
		// (set) Token: 0x0600FFC6 RID: 65478 RVA: 0x00089A90 File Offset: 0x00087C90
		public unsafe Vector3 _trueTargetOrigPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__trueTargetOrigPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__trueTargetOrigPos)) = value;
			}
		}

		// Token: 0x170052D7 RID: 21207
		// (get) Token: 0x0600FFC7 RID: 65479 RVA: 0x00416D04 File Offset: 0x00414F04
		// (set) Token: 0x0600FFC8 RID: 65480 RVA: 0x00089AAB File Offset: 0x00087CAB
		public unsafe Func<Nullable<Vector3>> _getTrueTargetCurrPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__getTrueTargetCurrPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Nullable<Vector3>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__getTrueTargetCurrPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052D8 RID: 21208
		// (get) Token: 0x0600FFC9 RID: 65481 RVA: 0x00416D34 File Offset: 0x00414F34
		// (set) Token: 0x0600FFCA RID: 65482 RVA: 0x00089ACA File Offset: 0x00087CCA
		public unsafe bool _checkTrueTargetPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__checkTrueTargetPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__checkTrueTargetPos)) = value;
			}
		}

		// Token: 0x170052D9 RID: 21209
		// (get) Token: 0x0600FFCB RID: 65483 RVA: 0x00416D5C File Offset: 0x00414F5C
		// (set) Token: 0x0600FFCC RID: 65484 RVA: 0x00089AE5 File Offset: 0x00087CE5
		public unsafe bool _limitPitchOnArrival
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__limitPitchOnArrival);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__limitPitchOnArrival)) = value;
			}
		}

		// Token: 0x170052DA RID: 21210
		// (get) Token: 0x0600FFCD RID: 65485 RVA: 0x00416D84 File Offset: 0x00414F84
		// (set) Token: 0x0600FFCE RID: 65486 RVA: 0x00089B00 File Offset: 0x00087D00
		public unsafe RanchDroneMoveMetadata _moveConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__moveConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMoveMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__moveConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052DB RID: 21211
		// (get) Token: 0x0600FFCF RID: 65487 RVA: 0x00416DB4 File Offset: 0x00414FB4
		// (set) Token: 0x0600FFD0 RID: 65488 RVA: 0x00089B1F File Offset: 0x00087D1F
		public unsafe LinkedList<RanchDroneNavNode> _currentPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__currentPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<RanchDroneNavNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__currentPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052DC RID: 21212
		// (get) Token: 0x0600FFD1 RID: 65489 RVA: 0x00416DE4 File Offset: 0x00414FE4
		// (set) Token: 0x0600FFD2 RID: 65490 RVA: 0x00089B3E File Offset: 0x00087D3E
		public unsafe RanchDroneMove.PathingState _pathingState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__pathingState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__pathingState)) = value;
			}
		}

		// Token: 0x170052DD RID: 21213
		// (get) Token: 0x0600FFD3 RID: 65491 RVA: 0x00416E0C File Offset: 0x0041500C
		// (set) Token: 0x0600FFD4 RID: 65492 RVA: 0x00089B59 File Offset: 0x00087D59
		public unsafe List<Transform> _debugWaypoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__debugWaypoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Transform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__debugWaypoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052DE RID: 21214
		// (get) Token: 0x0600FFD5 RID: 65493 RVA: 0x00416E3C File Offset: 0x0041503C
		// (set) Token: 0x0600FFD6 RID: 65494 RVA: 0x00089B78 File Offset: 0x00087D78
		public unsafe double _splineLerpStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__splineLerpStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__splineLerpStartTime)) = value;
			}
		}

		// Token: 0x170052DF RID: 21215
		// (get) Token: 0x0600FFD7 RID: 65495 RVA: 0x00416E64 File Offset: 0x00415064
		// (set) Token: 0x0600FFD8 RID: 65496 RVA: 0x00089B93 File Offset: 0x00087D93
		public unsafe double _splineLerpEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__splineLerpEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__splineLerpEndTime)) = value;
			}
		}

		// Token: 0x170052E0 RID: 21216
		// (get) Token: 0x0600FFD9 RID: 65497 RVA: 0x00416E8C File Offset: 0x0041508C
		// (set) Token: 0x0600FFDA RID: 65498 RVA: 0x00089BAE File Offset: 0x00087DAE
		public unsafe bool _shouldFaceTargetOnArrival
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__shouldFaceTargetOnArrival);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMove.NativeFieldInfoPtr__shouldFaceTargetOnArrival)) = value;
			}
		}

		// Token: 0x0400A5CE RID: 42446
		private static readonly IntPtr NativeFieldInfoPtr_FIXED_TICK_MARKER;

		// Token: 0x0400A5CF RID: 42447
		private static readonly IntPtr NativeFieldInfoPtr__whiskerLeftHits;

		// Token: 0x0400A5D0 RID: 42448
		private static readonly IntPtr NativeFieldInfoPtr__whiskerRightHits;

		// Token: 0x0400A5D1 RID: 42449
		private static readonly IntPtr NativeFieldInfoPtr__whiskerUpHits;

		// Token: 0x0400A5D2 RID: 42450
		private static readonly IntPtr NativeFieldInfoPtr_SQRT_TWO;

		// Token: 0x0400A5D3 RID: 42451
		private static readonly IntPtr NativeFieldInfoPtr_TARGET_MOVE_SQR;

		// Token: 0x0400A5D4 RID: 42452
		private static readonly IntPtr NativeFieldInfoPtr__rigidbody;

		// Token: 0x0400A5D5 RID: 42453
		private static readonly IntPtr NativeFieldInfoPtr__debugTextProvider;

		// Token: 0x0400A5D6 RID: 42454
		private static readonly IntPtr NativeFieldInfoPtr__arrivalSpline;

		// Token: 0x0400A5D7 RID: 42455
		private static readonly IntPtr NativeFieldInfoPtr__droneModel;

		// Token: 0x0400A5D8 RID: 42456
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A5D9 RID: 42457
		private static readonly IntPtr NativeFieldInfoPtr__navGraph;

		// Token: 0x0400A5DA RID: 42458
		private static readonly IntPtr NativeFieldInfoPtr__currTargetPos;

		// Token: 0x0400A5DB RID: 42459
		private static readonly IntPtr NativeFieldInfoPtr__currTargetRot;

		// Token: 0x0400A5DC RID: 42460
		private static readonly IntPtr NativeFieldInfoPtr__hasCurrentTarget;

		// Token: 0x0400A5DD RID: 42461
		private static readonly IntPtr NativeFieldInfoPtr__trueTargetOrigPos;

		// Token: 0x0400A5DE RID: 42462
		private static readonly IntPtr NativeFieldInfoPtr__getTrueTargetCurrPos;

		// Token: 0x0400A5DF RID: 42463
		private static readonly IntPtr NativeFieldInfoPtr__checkTrueTargetPos;

		// Token: 0x0400A5E0 RID: 42464
		private static readonly IntPtr NativeFieldInfoPtr__limitPitchOnArrival;

		// Token: 0x0400A5E1 RID: 42465
		private static readonly IntPtr NativeFieldInfoPtr__moveConfig;

		// Token: 0x0400A5E2 RID: 42466
		private static readonly IntPtr NativeFieldInfoPtr__currentPath;

		// Token: 0x0400A5E3 RID: 42467
		private static readonly IntPtr NativeFieldInfoPtr__pathingState;

		// Token: 0x0400A5E4 RID: 42468
		private static readonly IntPtr NativeFieldInfoPtr__debugWaypoints;

		// Token: 0x0400A5E5 RID: 42469
		private static readonly IntPtr NativeFieldInfoPtr__splineLerpStartTime;

		// Token: 0x0400A5E6 RID: 42470
		private static readonly IntPtr NativeFieldInfoPtr__splineLerpEndTime;

		// Token: 0x0400A5E7 RID: 42471
		private static readonly IntPtr NativeFieldInfoPtr__shouldFaceTargetOnArrival;

		// Token: 0x0400A5E8 RID: 42472
		private static readonly IntPtr NativeMethodInfoPtr_get_MoveConfig_Public_get_RanchDroneMoveMetadata_0;

		// Token: 0x0400A5E9 RID: 42473
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_RanchDroneModel_RanchDroneNavGraph_Spline_0;

		// Token: 0x0400A5EA RID: 42474
		private static readonly IntPtr NativeMethodInfoPtr_SetMoveConfig_Public_Void_RanchDroneMoveMetadata_0;

		// Token: 0x0400A5EB RID: 42475
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_PathingState_0;

		// Token: 0x0400A5EC RID: 42476
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDebugText_Private_Void_0;

		// Token: 0x0400A5ED RID: 42477
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_Boolean_0;

		// Token: 0x0400A5EE RID: 42478
		private static readonly IntPtr NativeMethodInfoPtr_SetPathStaticTarget_Public_Void_Vector3_Quaternion_Vector3_LinkedList_1_RanchDroneNavNode_Boolean_0;

		// Token: 0x0400A5EF RID: 42479
		private static readonly IntPtr NativeMethodInfoPtr_MaybeGeneratePath_Public_Boolean_Vector3_byref_LinkedList_1_RanchDroneNavNode_0;

		// Token: 0x0400A5F0 RID: 42480
		private static readonly IntPtr NativeMethodInfoPtr_SetPath_Public_Void_Vector3_Quaternion_Vector3_Func_1_Nullable_1_Vector3_LinkedList_1_RanchDroneNavNode_0;

		// Token: 0x0400A5F1 RID: 42481
		private static readonly IntPtr NativeMethodInfoPtr_SetPath_Private_Void_Vector3_Quaternion_LinkedList_1_RanchDroneNavNode_Boolean_0;

		// Token: 0x0400A5F2 RID: 42482
		private static readonly IntPtr NativeMethodInfoPtr_StartPathing_Private_Void_0;

		// Token: 0x0400A5F3 RID: 42483
		private static readonly IntPtr NativeMethodInfoPtr_Move_Private_PathingState_0;

		// Token: 0x0400A5F4 RID: 42484
		private static readonly IntPtr NativeMethodInfoPtr_PathingViaNodesUpdate_Private_Void_0;

		// Token: 0x0400A5F5 RID: 42485
		private static readonly IntPtr NativeMethodInfoPtr_PathingToTargetUpdate_Private_Void_0;

		// Token: 0x0400A5F6 RID: 42486
		private static readonly IntPtr NativeMethodInfoPtr_IsCloseEnoughToArrive_Private_Boolean_Vector3_Single_0;

		// Token: 0x0400A5F7 RID: 42487
		private static readonly IntPtr NativeMethodInfoPtr_HasTrueTargetMoved_Private_Boolean_0;

		// Token: 0x0400A5F8 RID: 42488
		private static readonly IntPtr NativeMethodInfoPtr_PathingBeforeArrivingUpdate_Private_Void_0;

		// Token: 0x0400A5F9 RID: 42489
		private static readonly IntPtr NativeMethodInfoPtr_PathingArrivingUpdate_Private_Void_0;

		// Token: 0x0400A5FA RID: 42490
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToPathingFailed_Private_Void_0;

		// Token: 0x0400A5FB RID: 42491
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToPathingArriving_Private_Void_Vector3_Quaternion_0;

		// Token: 0x0400A5FC RID: 42492
		private static readonly IntPtr NativeMethodInfoPtr_PathTowards_Private_Void_Rigidbody_Vector3_RanchDroneMoveMetadata_0;

		// Token: 0x0400A5FD RID: 42493
		private static readonly IntPtr NativeMethodInfoPtr_GetForceAvoidance_Private_Vector3_Rigidbody_RanchDroneMoveMetadata_0;

		// Token: 0x0400A5FE RID: 42494
		private static readonly IntPtr NativeMethodInfoPtr_RotateTowards_Private_Boolean_Quaternion_Single_0;

		// Token: 0x0400A5FF RID: 42495
		private static readonly IntPtr NativeMethodInfoPtr_ApproximatelyEquals_Public_Static_Boolean_Vector3_Vector3_Single_0;

		// Token: 0x0400A600 RID: 42496
		private static readonly IntPtr NativeMethodInfoPtr_ApproximatelyEquals_Public_Static_Boolean_Quaternion_Quaternion_Single_0;

		// Token: 0x0400A601 RID: 42497
		private static readonly IntPtr NativeMethodInfoPtr_GetPathingState_Public_PathingState_0;

		// Token: 0x0400A602 RID: 42498
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020017AD RID: 6061
		[OriginalName("Assembly-CSharp.dll", "", "PathingState")]
		public enum PathingState
		{
			// Token: 0x0401055B RID: 66907
			NONE,
			// Token: 0x0401055C RID: 66908
			FAILED,
			// Token: 0x0401055D RID: 66909
			PATHING_VIA_NODES,
			// Token: 0x0401055E RID: 66910
			PATHING_TO_TARGET,
			// Token: 0x0401055F RID: 66911
			PATHING_BEFORE_ARRIVING,
			// Token: 0x04010560 RID: 66912
			PATHING_ARRIVING,
			// Token: 0x04010561 RID: 66913
			PATHING_ARRIVED
		}
	}
}
