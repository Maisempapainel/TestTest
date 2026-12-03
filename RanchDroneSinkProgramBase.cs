using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C2B RID: 3115
	public class RanchDroneSinkProgramBase<TSink> : Il2CppSystem.Object where TSink : class
	{
		// Token: 0x06010051 RID: 65617 RVA: 0x00418484 File Offset: 0x00416684
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramBase()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSink>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr);
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "TICK_BEHAVIOR_MARKER");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr_MAX_AVAIL_TO_REPORT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "MAX_AVAIL_TO_REPORT");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__depositLoopAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_depositLoopAnimHash");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_sink");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__existingPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_existingPath");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_drone");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_timeDir");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__droneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_droneModel");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__ranchMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_ranchMetadata");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_moveController");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__programState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_programState");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__depositTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_depositTime");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "_overflow");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__CanTarget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "<CanTarget>k__BackingField");
			RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__IsCompatible_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "<IsCompatible>k__BackingField");
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_New_get_BooleanParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694591);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694592);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ShouldFaceTargetOnArrival_Protected_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694593);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_CanTarget_Public_Virtual_Final_New_get_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694594);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_set_CanTarget_Public_Virtual_Final_New_set_Void_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694595);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_IsCompatible_Public_Virtual_Final_New_get_Predicate_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694596);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_set_IsCompatible_Public_Virtual_Final_New_set_Void_Predicate_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694597);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ProgramState_Public_get_SourceProgramState_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694598);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnAction_Deposit_Protected_Abstract_Virtual_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694599);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetAvailableSpace_Public_Abstract_Virtual_New_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694600);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_HasAvailableSpace_Public_Abstract_Virtual_New_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694601);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_FastForward_Public_Abstract_Virtual_New_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694602);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetSinks_Protected_Abstract_Virtual_New_IEnumerable_1_TSink_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694603);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Prioritize_Protected_Abstract_Virtual_New_IEnumerable_1_TSink_IEnumerable_1_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694604);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetTargetGameObject_Protected_Abstract_Virtual_New_GameObject_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694605);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetTargetOrientations_Protected_Abstract_Virtual_New_IEnumerable_1_Orientation_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694606);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetTargetOrientations_Public_Virtual_Final_New_IEnumerable_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694607);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694608);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Selected_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694609);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Deselected_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694610);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_FixedTick_Public_Virtual_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694611);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnFirstAction_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694612);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnComplete_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694613);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnCancel_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694614);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_CanCancel_Protected_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694615);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnAction_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694616);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Relevancy_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694617);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694618);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GeneratePath_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694619);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_IsNull_Private_Static_Boolean_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694620);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694621);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694622);
			RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr__OnAction_b__47_0_Private_Boolean_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, 100694624);
		}

		// Token: 0x17005327 RID: 21287
		// (get) Token: 0x06010052 RID: 65618 RVA: 0x004188B0 File Offset: 0x00416AB0
		public unsafe virtual QuantumDroneAnimator.BooleanParameter ActionAnimParam
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 247037, RefRangeEnd = 247059, XrefRangeStart = 247037, XrefRangeEnd = 247059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_New_get_BooleanParameter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005328 RID: 21288
		// (get) Token: 0x06010053 RID: 65619 RVA: 0x004188F8 File Offset: 0x00416AF8
		public unsafe virtual int ActionLoopAnimHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005329 RID: 21289
		// (get) Token: 0x06010054 RID: 65620 RVA: 0x00418940 File Offset: 0x00416B40
		public unsafe virtual bool ShouldFaceTargetOnArrival
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ShouldFaceTargetOnArrival_Protected_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700532A RID: 21290
		// (get) Token: 0x06010055 RID: 65621 RVA: 0x00418988 File Offset: 0x00416B88
		// (set) Token: 0x06010056 RID: 65622 RVA: 0x004189C8 File Offset: 0x00416BC8
		public unsafe virtual Predicate<IdentifiableType> CanTarget
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_CanTarget_Public_Virtual_Final_New_get_Predicate_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_set_CanTarget_Public_Virtual_Final_New_set_Void_Predicate_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700532B RID: 21291
		// (get) Token: 0x06010057 RID: 65623 RVA: 0x00418A0C File Offset: 0x00416C0C
		// (set) Token: 0x06010058 RID: 65624 RVA: 0x00418A4C File Offset: 0x00416C4C
		public unsafe virtual Predicate<DroneTaskTarget> IsCompatible
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 46230, RefRangeEnd = 46231, XrefRangeStart = 46230, XrefRangeEnd = 46231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_IsCompatible_Public_Virtual_Final_New_get_Predicate_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_set_IsCompatible_Public_Virtual_Final_New_set_Void_Predicate_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700532C RID: 21292
		// (get) Token: 0x06010059 RID: 65625 RVA: 0x00418A90 File Offset: 0x00416C90
		public unsafe RanchDroneSinkProgramBase<TSink>.SourceProgramState ProgramState
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 91030, RefRangeEnd = 91034, XrefRangeStart = 91030, XrefRangeEnd = 91034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_get_ProgramState_Public_get_SourceProgramState_TSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0601005A RID: 65626 RVA: 0x00418ACC File Offset: 0x00416CCC
		[CallerCount(0)]
		public unsafe virtual bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnAction_Deposit_Protected_Abstract_Virtual_New_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601005B RID: 65627 RVA: 0x00418B20 File Offset: 0x00416D20
		[CallerCount(0)]
		public unsafe virtual int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetAvailableSpace_Public_Abstract_Virtual_New_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601005C RID: 65628 RVA: 0x00418B78 File Offset: 0x00416D78
		[CallerCount(0)]
		public unsafe virtual bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_HasAvailableSpace_Public_Abstract_Virtual_New_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601005D RID: 65629 RVA: 0x00418BD0 File Offset: 0x00416DD0
		[CallerCount(0)]
		public unsafe virtual IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType groupID, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(groupID);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_FastForward_Public_Abstract_Virtual_New_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x0601005E RID: 65630 RVA: 0x00418C58 File Offset: 0x00416E58
		[CallerCount(0)]
		public unsafe virtual IEnumerable<TSink> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetSinks_Protected_Abstract_Virtual_New_IEnumerable_1_TSink_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSink>>(intPtr3) : null;
		}

		// Token: 0x0601005F RID: 65631 RVA: 0x00418CC4 File Offset: 0x00416EC4
		[CallerCount(0)]
		public unsafe virtual IEnumerable<TSink> Prioritize(IEnumerable<TSink> sinks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Prioritize_Protected_Abstract_Virtual_New_IEnumerable_1_TSink_IEnumerable_1_TSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSink>>(intPtr3) : null;
		}

		// Token: 0x06010060 RID: 65632 RVA: 0x00418D20 File Offset: 0x00416F20
		[CallerCount(0)]
		public unsafe virtual GameObject GetTargetGameObject(TSink sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSink ptr4;
			if (!typeof(TSink).IsValueType)
			{
				TSink tsink = sink;
				if (!(tsink is string))
				{
					ref TSink ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsink as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsink as string);
				}
			}
			else
			{
				ptr4 = ref sink;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetTargetGameObject_Protected_Abstract_Virtual_New_GameObject_TSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06010061 RID: 65633 RVA: 0x00418DC8 File Offset: 0x00416FC8
		[CallerCount(0)]
		public unsafe virtual IEnumerable<Orientation> GetTargetOrientations(TSink sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSink ptr4;
			if (!typeof(TSink).IsValueType)
			{
				TSink tsink = sink;
				if (!(tsink is string))
				{
					ref TSink ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsink as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsink as string);
				}
			}
			else
			{
				ptr4 = ref sink;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetTargetOrientations_Protected_Abstract_Virtual_New_IEnumerable_1_Orientation_TSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010062 RID: 65634 RVA: 0x00418E70 File Offset: 0x00417070
		[CallerCount(0)]
		public unsafe virtual IEnumerable<Orientation> GetTargetOrientations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetTargetOrientations_Public_Virtual_Final_New_IEnumerable_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010063 RID: 65635 RVA: 0x00418EB0 File Offset: 0x004170B0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 322601, RefRangeEnd = 322607, XrefRangeStart = 322577, XrefRangeEnd = 322601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramBase(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010064 RID: 65636 RVA: 0x00418F34 File Offset: 0x00417134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322607, XrefRangeEnd = 322608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Selected_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010065 RID: 65637 RVA: 0x00418F70 File Offset: 0x00417170
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 322613, RefRangeEnd = 322618, XrefRangeStart = 322608, XrefRangeEnd = 322613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Deselected_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010066 RID: 65638 RVA: 0x00418FAC File Offset: 0x004171AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322618, XrefRangeEnd = 322643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_FixedTick_Public_Virtual_New_Boolean_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010067 RID: 65639 RVA: 0x00419000 File Offset: 0x00417200
		[CallerCount(0)]
		public unsafe virtual void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnFirstAction_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010068 RID: 65640 RVA: 0x0041903C File Offset: 0x0041723C
		[CallerCount(0)]
		public unsafe virtual void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnComplete_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010069 RID: 65641 RVA: 0x00419078 File Offset: 0x00417278
		[CallerCount(0)]
		public unsafe virtual void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnCancel_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601006A RID: 65642 RVA: 0x004190B4 File Offset: 0x004172B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322644, RefRangeEnd = 322645, XrefRangeStart = 322643, XrefRangeEnd = 322644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_CanCancel_Protected_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601006B RID: 65643 RVA: 0x004190FC File Offset: 0x004172FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322645, XrefRangeEnd = 322651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OnAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnAction_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601006C RID: 65644 RVA: 0x00419138 File Offset: 0x00417338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322651, XrefRangeEnd = 322655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Relevancy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Relevancy_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601006D RID: 65645 RVA: 0x00419174 File Offset: 0x00417374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322655, XrefRangeEnd = 322662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Relevancy(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601006E RID: 65646 RVA: 0x004191C0 File Offset: 0x004173C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322680, RefRangeEnd = 322681, XrefRangeStart = 322662, XrefRangeEnd = 322680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GeneratePath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GeneratePath_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601006F RID: 65647 RVA: 0x004191FC File Offset: 0x004173FC
		[CallerCount(0)]
		public unsafe static bool IsNull(TSink sink)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSink ptr4;
			if (!typeof(TSink).IsValueType)
			{
				TSink tsink = sink;
				if (!(tsink is string))
				{
					ref TSink ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsink as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsink as string);
				}
			}
			else
			{
				ptr4 = ref sink;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_IsNull_Private_Static_Boolean_TSink_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010070 RID: 65648 RVA: 0x00419288 File Offset: 0x00417488
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010071 RID: 65649 RVA: 0x004192C4 File Offset: 0x004174C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322681, XrefRangeEnd = 322683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06010072 RID: 65650 RVA: 0x00419308 File Offset: 0x00417508
		[CallerCount(0)]
		public unsafe bool _OnAction_b__47_0(TSink d)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSink ptr4;
			if (!typeof(TSink).IsValueType)
			{
				TSink tsink = d;
				if (!(tsink is string))
				{
					ref TSink ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsink as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsink as string);
				}
			}
			else
			{
				ptr4 = ref d;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.NativeMethodInfoPtr__OnAction_b__47_0_Private_Boolean_TSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010073 RID: 65651 RVA: 0x0008A00B File Offset: 0x0008820B
		public RanchDroneSinkProgramBase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005318 RID: 21272
		// (get) Token: 0x06010074 RID: 65652 RVA: 0x004193A0 File Offset: 0x004175A0
		// (set) Token: 0x06010075 RID: 65653 RVA: 0x0008A014 File Offset: 0x00088214
		public unsafe static ProfilerMarker TICK_BEHAVIOR_MARKER
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER, (void*)(&value));
			}
		}

		// Token: 0x17005319 RID: 21273
		// (get) Token: 0x06010076 RID: 65654 RVA: 0x004193BC File Offset: 0x004175BC
		// (set) Token: 0x06010077 RID: 65655 RVA: 0x0008A022 File Offset: 0x00088222
		public unsafe int MAX_AVAIL_TO_REPORT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr_MAX_AVAIL_TO_REPORT);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr_MAX_AVAIL_TO_REPORT)) = value;
			}
		}

		// Token: 0x1700531A RID: 21274
		// (get) Token: 0x06010078 RID: 65656 RVA: 0x004193E4 File Offset: 0x004175E4
		// (set) Token: 0x06010079 RID: 65657 RVA: 0x0008A03D File Offset: 0x0008823D
		public unsafe int _depositLoopAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__depositLoopAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__depositLoopAnimHash)) = value;
			}
		}

		// Token: 0x1700531B RID: 21275
		// (get) Token: 0x0601007A RID: 65658 RVA: 0x0041940C File Offset: 0x0041760C
		// (set) Token: 0x0601007B RID: 65659 RVA: 0x00419434 File Offset: 0x00417634
		public unsafe TSink _sink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__sink);
				return IL2CPP.PointerToValueGeneric<TSink>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__sink);
				Type typeFromHandle = typeof(TSink);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x1700531C RID: 21276
		// (get) Token: 0x0601007C RID: 65660 RVA: 0x004194DC File Offset: 0x004176DC
		// (set) Token: 0x0601007D RID: 65661 RVA: 0x0008A058 File Offset: 0x00088258
		public unsafe LinkedList<RanchDroneNavNode> _existingPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__existingPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<RanchDroneNavNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__existingPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700531D RID: 21277
		// (get) Token: 0x0601007E RID: 65662 RVA: 0x0041950C File Offset: 0x0041770C
		// (set) Token: 0x0601007F RID: 65663 RVA: 0x0008A077 File Offset: 0x00088277
		public unsafe RanchDrone _drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700531E RID: 21278
		// (get) Token: 0x06010080 RID: 65664 RVA: 0x0041953C File Offset: 0x0041773C
		// (set) Token: 0x06010081 RID: 65665 RVA: 0x0008A096 File Offset: 0x00088296
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700531F RID: 21279
		// (get) Token: 0x06010082 RID: 65666 RVA: 0x0041956C File Offset: 0x0041776C
		// (set) Token: 0x06010083 RID: 65667 RVA: 0x0008A0B5 File Offset: 0x000882B5
		public unsafe RanchDroneModel _droneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__droneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__droneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005320 RID: 21280
		// (get) Token: 0x06010084 RID: 65668 RVA: 0x0041959C File Offset: 0x0041779C
		// (set) Token: 0x06010085 RID: 65669 RVA: 0x0008A0D4 File Offset: 0x000882D4
		public unsafe RanchMetadata _ranchMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__ranchMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__ranchMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005321 RID: 21281
		// (get) Token: 0x06010086 RID: 65670 RVA: 0x004195CC File Offset: 0x004177CC
		// (set) Token: 0x06010087 RID: 65671 RVA: 0x0008A0F3 File Offset: 0x000882F3
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005322 RID: 21282
		// (get) Token: 0x06010088 RID: 65672 RVA: 0x004195FC File Offset: 0x004177FC
		// (set) Token: 0x06010089 RID: 65673 RVA: 0x0008A112 File Offset: 0x00088312
		public unsafe RanchDroneSinkProgramBase<TSink>.SourceProgramState _programState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__programState);
				return *intPtr;
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__programState), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.SourceProgramState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005323 RID: 21283
		// (get) Token: 0x0601008A RID: 65674 RVA: 0x00419624 File Offset: 0x00417824
		// (set) Token: 0x0601008B RID: 65675 RVA: 0x0008A140 File Offset: 0x00088340
		public unsafe double _depositTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__depositTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__depositTime)) = value;
			}
		}

		// Token: 0x17005324 RID: 21284
		// (get) Token: 0x0601008C RID: 65676 RVA: 0x0041964C File Offset: 0x0041784C
		// (set) Token: 0x0601008D RID: 65677 RVA: 0x0008A15B File Offset: 0x0008835B
		public unsafe bool _overflow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__overflow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__overflow)) = value;
			}
		}

		// Token: 0x17005325 RID: 21285
		// (get) Token: 0x0601008E RID: 65678 RVA: 0x00419674 File Offset: 0x00417874
		// (set) Token: 0x0601008F RID: 65679 RVA: 0x0008A176 File Offset: 0x00088376
		public unsafe Predicate<IdentifiableType> _CanTarget_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__CanTarget_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__CanTarget_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005326 RID: 21286
		// (get) Token: 0x06010090 RID: 65680 RVA: 0x004196A4 File Offset: 0x004178A4
		// (set) Token: 0x06010091 RID: 65681 RVA: 0x0008A195 File Offset: 0x00088395
		public unsafe Predicate<DroneTaskTarget> _IsCompatible_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__IsCompatible_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramBase<TSink>.NativeFieldInfoPtr__IsCompatible_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A64B RID: 42571
		private static readonly IntPtr NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER;

		// Token: 0x0400A64C RID: 42572
		private static readonly IntPtr NativeFieldInfoPtr_MAX_AVAIL_TO_REPORT;

		// Token: 0x0400A64D RID: 42573
		private static readonly IntPtr NativeFieldInfoPtr__depositLoopAnimHash;

		// Token: 0x0400A64E RID: 42574
		private static readonly IntPtr NativeFieldInfoPtr__sink;

		// Token: 0x0400A64F RID: 42575
		private static readonly IntPtr NativeFieldInfoPtr__existingPath;

		// Token: 0x0400A650 RID: 42576
		private static readonly IntPtr NativeFieldInfoPtr__drone;

		// Token: 0x0400A651 RID: 42577
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A652 RID: 42578
		private static readonly IntPtr NativeFieldInfoPtr__droneModel;

		// Token: 0x0400A653 RID: 42579
		private static readonly IntPtr NativeFieldInfoPtr__ranchMetadata;

		// Token: 0x0400A654 RID: 42580
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A655 RID: 42581
		private static readonly IntPtr NativeFieldInfoPtr__programState;

		// Token: 0x0400A656 RID: 42582
		private static readonly IntPtr NativeFieldInfoPtr__depositTime;

		// Token: 0x0400A657 RID: 42583
		private static readonly IntPtr NativeFieldInfoPtr__overflow;

		// Token: 0x0400A658 RID: 42584
		private static readonly IntPtr NativeFieldInfoPtr__CanTarget_k__BackingField;

		// Token: 0x0400A659 RID: 42585
		private static readonly IntPtr NativeFieldInfoPtr__IsCompatible_k__BackingField;

		// Token: 0x0400A65A RID: 42586
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_New_get_BooleanParameter_0;

		// Token: 0x0400A65B RID: 42587
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_New_get_Int32_0;

		// Token: 0x0400A65C RID: 42588
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldFaceTargetOnArrival_Protected_Virtual_New_get_Boolean_0;

		// Token: 0x0400A65D RID: 42589
		private static readonly IntPtr NativeMethodInfoPtr_get_CanTarget_Public_Virtual_Final_New_get_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A65E RID: 42590
		private static readonly IntPtr NativeMethodInfoPtr_set_CanTarget_Public_Virtual_Final_New_set_Void_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A65F RID: 42591
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompatible_Public_Virtual_Final_New_get_Predicate_1_DroneTaskTarget_0;

		// Token: 0x0400A660 RID: 42592
		private static readonly IntPtr NativeMethodInfoPtr_set_IsCompatible_Public_Virtual_Final_New_set_Void_Predicate_1_DroneTaskTarget_0;

		// Token: 0x0400A661 RID: 42593
		private static readonly IntPtr NativeMethodInfoPtr_get_ProgramState_Public_get_SourceProgramState_TSink_0;

		// Token: 0x0400A662 RID: 42594
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Abstract_Virtual_New_Boolean_Boolean_0;

		// Token: 0x0400A663 RID: 42595
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Abstract_Virtual_New_Int32_IdentifiableType_0;

		// Token: 0x0400A664 RID: 42596
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Abstract_Virtual_New_Boolean_IdentifiableType_0;

		// Token: 0x0400A665 RID: 42597
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Abstract_Virtual_New_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A666 RID: 42598
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Abstract_Virtual_New_IEnumerable_1_TSink_IdentifiableType_Boolean_0;

		// Token: 0x0400A667 RID: 42599
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Abstract_Virtual_New_IEnumerable_1_TSink_IEnumerable_1_TSink_0;

		// Token: 0x0400A668 RID: 42600
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Abstract_Virtual_New_GameObject_TSink_0;

		// Token: 0x0400A669 RID: 42601
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Abstract_Virtual_New_IEnumerable_1_Orientation_TSink_0;

		// Token: 0x0400A66A RID: 42602
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Public_Virtual_Final_New_IEnumerable_1_Orientation_0;

		// Token: 0x0400A66B RID: 42603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0;

		// Token: 0x0400A66C RID: 42604
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_New_Void_0;

		// Token: 0x0400A66D RID: 42605
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_New_Void_0;

		// Token: 0x0400A66E RID: 42606
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Virtual_New_Boolean_Single_0;

		// Token: 0x0400A66F RID: 42607
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A670 RID: 42608
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A671 RID: 42609
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A672 RID: 42610
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_New_Boolean_0;

		// Token: 0x0400A673 RID: 42611
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Private_Boolean_0;

		// Token: 0x0400A674 RID: 42612
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Boolean_0;

		// Token: 0x0400A675 RID: 42613
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0;

		// Token: 0x0400A676 RID: 42614
		private static readonly IntPtr NativeMethodInfoPtr_GeneratePath_Private_Boolean_0;

		// Token: 0x0400A677 RID: 42615
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Private_Static_Boolean_TSink_0;

		// Token: 0x0400A678 RID: 42616
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_New_Void_0;

		// Token: 0x0400A679 RID: 42617
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_New_String_0;

		// Token: 0x0400A67A RID: 42618
		private static readonly IntPtr NativeMethodInfoPtr__OnAction_b__47_0_Private_Boolean_TSink_0;

		// Token: 0x020017B6 RID: 6070
		[OriginalName("Assembly-CSharp.dll", "", "SourceProgramState")]
		public enum SourceProgramState
		{
			// Token: 0x04010582 RID: 66946
			NONE,
			// Token: 0x04010583 RID: 66947
			FAILED,
			// Token: 0x04010584 RID: 66948
			PATHING,
			// Token: 0x04010585 RID: 66949
			FIRST_ACTION,
			// Token: 0x04010586 RID: 66950
			ACTION_LOOP,
			// Token: 0x04010587 RID: 66951
			COMPLETE
		}

		// Token: 0x020017B7 RID: 6071
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramBase`1+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019492 RID: 103570 RVA: 0x005E6CD8 File Offset: 0x005E4ED8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSink>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr);
				RanchDroneSinkProgramBase<TSink>.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramBase<TSink>.__c.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr, "<>9__39_0");
				RanchDroneSinkProgramBase<TSink>.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr, 100694626);
				RanchDroneSinkProgramBase<TSink>.__c.NativeMethodInfoPtr___ctor_b__39_0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr, 100694627);
			}

			// Token: 0x06019493 RID: 103571 RVA: 0x005E6D90 File Offset: 0x005E4F90
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramBase<TSink>.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019494 RID: 103572 RVA: 0x005E6DCC File Offset: 0x005E4FCC
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__39_0(DroneTaskTarget _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramBase<TSink>.__c.NativeMethodInfoPtr___ctor_b__39_0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019495 RID: 103573 RVA: 0x000D3659 File Offset: 0x000D1859
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700813F RID: 33087
			// (get) Token: 0x06019496 RID: 103574 RVA: 0x005E6E1C File Offset: 0x005E501C
			// (set) Token: 0x06019497 RID: 103575 RVA: 0x000D3662 File Offset: 0x000D1862
			public unsafe static RanchDroneSinkProgramBase<TSink>.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramBase<TSink>.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramBase<TSink>.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramBase<TSink>.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008140 RID: 33088
			// (get) Token: 0x06019498 RID: 103576 RVA: 0x005E6E44 File Offset: 0x005E5044
			// (set) Token: 0x06019499 RID: 103577 RVA: 0x000D3674 File Offset: 0x000D1874
			public unsafe static Predicate<DroneTaskTarget> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramBase<TSink>.__c.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramBase<TSink>.__c.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010588 RID: 66952
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010589 RID: 66953
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x0401058A RID: 66954
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401058B RID: 66955
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__39_0_Internal_Boolean_DroneTaskTarget_0;
		}
	}
}
