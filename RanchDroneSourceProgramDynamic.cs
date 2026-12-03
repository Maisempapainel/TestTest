using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C37 RID: 3127
	public class RanchDroneSourceProgramDynamic : RanchDroneSourceProgramBase<Identifiable>
	{
		// Token: 0x06010190 RID: 65936 RVA: 0x0041E208 File Offset: 0x0041C408
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramDynamic()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramDynamic");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr);
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__scanLoopAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_scanLoopAnimHash");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__cellObjIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_cellObjIndices");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__cachedSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_cachedSources");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__nextActionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_nextActionTime");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__finishActionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_finishActionTime");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_state");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__sourceIdentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_sourceIdentType");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__maxPickupLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_maxPickupLeft");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__pickupVfxObjs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "_pickupVfxObjs");
			RanchDroneSourceProgramDynamic.NativeFieldInfoPtr_PICKUP_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "PICKUP_MASK");
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694932);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694933);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694934);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_Selected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694935);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694936);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnBeforeFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694937);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694938);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnAction_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694939);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694940);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694941);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694942);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_MaybePickUp_Private_Void_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694943);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694944);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694945);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetTargetPosition_Protected_Virtual_Nullable_1_Vector3_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694946);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694947);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_SourcePredicate_Protected_Boolean_Entry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694948);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_New_Boolean_LandPlotMetadata_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694949);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_SourcePredicate_Protected_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694950);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_ResourcePredicate_Public_Static_Boolean_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694951);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetMaxPickup_Protected_Virtual_New_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694952);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnSourceRegionsChanged_Private_Void_List_1_Region_List_1_Region_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694953);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694954);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_ConeFindTarget_Private_Identifiable_Vector3_Vector3_Single_Single_IdentifiableType_Predicate_1_GameObject_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694955);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_ScanForObjectsInCone_Private_Void_Vector3_Vector3_Single_Single_IdentifiableType_Predicate_1_GameObject_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694956);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnObjectScanned_Private_Void_Identifiable_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694957);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_PickupTarget_Private_GameObject_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694958);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694959);
			RanchDroneSourceProgramDynamic.NativeMethodInfoPtr__GetSources_b__24_0_Private_Int32_Entry_Entry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, 100694960);
		}

		// Token: 0x1700536D RID: 21357
		// (get) Token: 0x06010191 RID: 65937 RVA: 0x0041E544 File Offset: 0x0041C744
		public unsafe override QuantumDroneAnimator.BooleanParameter ActionAnimParam
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700536E RID: 21358
		// (get) Token: 0x06010192 RID: 65938 RVA: 0x0041E58C File Offset: 0x0041C78C
		public unsafe override int ActionLoopAnimHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06010193 RID: 65939 RVA: 0x0041E5D4 File Offset: 0x0041C7D4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 324454, RefRangeEnd = 324462, XrefRangeStart = 324430, XrefRangeEnd = 324454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramDynamic(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IEnumerable<GameObjectActorModelIdentifiableIndex> cellObjIndices) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellObjIndices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010194 RID: 65940 RVA: 0x0041E67C File Offset: 0x0041C87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324462, XrefRangeEnd = 324483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_Selected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010195 RID: 65941 RVA: 0x0041E6B8 File Offset: 0x0041C8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324483, XrefRangeEnd = 324511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010196 RID: 65942 RVA: 0x0041E6F4 File Offset: 0x0041C8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324511, XrefRangeEnd = 324520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnBeforeFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnBeforeFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010197 RID: 65943 RVA: 0x0041E730 File Offset: 0x0041C930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324520, XrefRangeEnd = 324523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010198 RID: 65944 RVA: 0x0041E76C File Offset: 0x0041C96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324523, XrefRangeEnd = 324553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnAction_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010199 RID: 65945 RVA: 0x0041E7B4 File Offset: 0x0041C9B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324553, XrefRangeEnd = 324561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601019A RID: 65946 RVA: 0x0041E7FC File Offset: 0x0041C9FC
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601019B RID: 65947 RVA: 0x0041E838 File Offset: 0x0041CA38
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601019C RID: 65948 RVA: 0x0041E874 File Offset: 0x0041CA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324561, XrefRangeEnd = 324573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaybePickUp(Identifiable targetIdentifiable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetIdentifiable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_MaybePickUp_Private_Void_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601019D RID: 65949 RVA: 0x0041E8B8 File Offset: 0x0041CAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324573, XrefRangeEnd = 324638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Identifiable> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
		}

		// Token: 0x0601019E RID: 65950 RVA: 0x0041E914 File Offset: 0x0041CB14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324638, XrefRangeEnd = 324642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(Identifiable source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Identifiable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0601019F RID: 65951 RVA: 0x0041E970 File Offset: 0x0041CB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324642, XrefRangeEnd = 324647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<Vector3> GetTargetPosition(Identifiable source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetTargetPosition_Protected_Virtual_Nullable_1_Vector3_Identifiable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new Nullable<Vector3>(pointer);
		}

		// Token: 0x060101A0 RID: 65952 RVA: 0x0041E9C4 File Offset: 0x0041CBC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324700, RefRangeEnd = 324701, XrefRangeStart = 324647, XrefRangeEnd = 324700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<DroneFastForwarder.GatherGroup> GetFastForwardGroups(double startTime, double endTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
		}

		// Token: 0x060101A1 RID: 65953 RVA: 0x0041EA2C File Offset: 0x0041CC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324701, XrefRangeEnd = 324703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SourcePredicate(GameObjectActorModelIdentifiableIndex.Entry identEntry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(identEntry));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_SourcePredicate_Protected_Boolean_Entry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101A2 RID: 65954 RVA: 0x0041EA80 File Offset: 0x0041CC80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324724, RefRangeEnd = 324725, XrefRangeStart = 324703, XrefRangeEnd = 324724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool SourcePredicate(RanchMetadata.LandPlotMetadata metadata, GameObject source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_New_Boolean_LandPlotMetadata_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101A3 RID: 65955 RVA: 0x0041EAEC File Offset: 0x0041CCEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324725, XrefRangeEnd = 324746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SourcePredicate(GameObject source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_SourcePredicate_Protected_Boolean_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101A4 RID: 65956 RVA: 0x0041EB3C File Offset: 0x0041CD3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 324746, RefRangeEnd = 324748, XrefRangeStart = 324746, XrefRangeEnd = 324746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ResourcePredicate(ResourceCycle.State resourceState)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref resourceState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_ResourcePredicate_Public_Static_Boolean_State_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101A5 RID: 65957 RVA: 0x0041EB7C File Offset: 0x0041CD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324748, XrefRangeEnd = 324753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetMaxPickup(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetMaxPickup_Protected_Virtual_New_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101A6 RID: 65958 RVA: 0x0041EBD4 File Offset: 0x0041CDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324753, XrefRangeEnd = 324768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSourceRegionsChanged(List<Region> left, List<Region> joined)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(joined);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnSourceRegionsChanged_Private_Void_List_1_Region_List_1_Region_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101A7 RID: 65959 RVA: 0x0041EC28 File Offset: 0x0041CE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324768, XrefRangeEnd = 324770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(Identifiable source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060101A8 RID: 65960 RVA: 0x0041EC84 File Offset: 0x0041CE84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324790, RefRangeEnd = 324791, XrefRangeStart = 324770, XrefRangeEnd = 324790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Identifiable ConeFindTarget(Vector3 startPos, Vector3 dir, float maxDist, float radius, IdentifiableType acceptType, Predicate<GameObject> predicate, float coneAngle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDist;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coneAngle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_ConeFindTarget_Private_Identifiable_Vector3_Vector3_Single_Single_IdentifiableType_Predicate_1_GameObject_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Identifiable>(intPtr3) : null;
		}

		// Token: 0x060101A9 RID: 65961 RVA: 0x0041ED30 File Offset: 0x0041CF30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324814, RefRangeEnd = 324815, XrefRangeStart = 324791, XrefRangeEnd = 324814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanForObjectsInCone(Vector3 startPos, Vector3 dir, float maxDist, float radius, IdentifiableType acceptType, Predicate<GameObject> predicate, float coneAngle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startPos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDist;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coneAngle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_ScanForObjectsInCone_Private_Void_Vector3_Vector3_Single_Single_IdentifiableType_Predicate_1_GameObject_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101AA RID: 65962 RVA: 0x0041EDCC File Offset: 0x0041CFCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324826, RefRangeEnd = 324827, XrefRangeStart = 324815, XrefRangeEnd = 324826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnObjectScanned(Identifiable identifiable, float delayTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identifiable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_OnObjectScanned_Private_Void_Identifiable_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101AB RID: 65963 RVA: 0x0041EE1C File Offset: 0x0041D01C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324861, RefRangeEnd = 324862, XrefRangeStart = 324827, XrefRangeEnd = 324861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject PickupTarget(Identifiable targetIdent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetIdent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_PickupTarget_Private_GameObject_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060101AC RID: 65964 RVA: 0x0041EE6C File Offset: 0x0041D06C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324862, XrefRangeEnd = 324871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramDynamic.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060101AD RID: 65965 RVA: 0x0041EEB0 File Offset: 0x0041D0B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324871, XrefRangeEnd = 324872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int _GetSources_b__24_0(GameObjectActorModelIdentifiableIndex.Entry s1, GameObjectActorModelIdentifiableIndex.Entry s2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s1));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s2));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.NativeMethodInfoPtr__GetSources_b__24_0_Private_Int32_Entry_Entry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101AE RID: 65966 RVA: 0x0008A75D File Offset: 0x0008895D
		public RanchDroneSourceProgramDynamic(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005363 RID: 21347
		// (get) Token: 0x060101AF RID: 65967 RVA: 0x0041EF1C File Offset: 0x0041D11C
		// (set) Token: 0x060101B0 RID: 65968 RVA: 0x0008A766 File Offset: 0x00088966
		public unsafe int _scanLoopAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__scanLoopAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__scanLoopAnimHash)) = value;
			}
		}

		// Token: 0x17005364 RID: 21348
		// (get) Token: 0x060101B1 RID: 65969 RVA: 0x0041EF44 File Offset: 0x0041D144
		// (set) Token: 0x060101B2 RID: 65970 RVA: 0x0008A781 File Offset: 0x00088981
		public unsafe IEnumerable<GameObjectActorModelIdentifiableIndex> _cellObjIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__cellObjIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<GameObjectActorModelIdentifiableIndex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__cellObjIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005365 RID: 21349
		// (get) Token: 0x060101B3 RID: 65971 RVA: 0x0041EF74 File Offset: 0x0041D174
		// (set) Token: 0x060101B4 RID: 65972 RVA: 0x0008A7A0 File Offset: 0x000889A0
		public unsafe List<GameObjectActorModelIdentifiableIndex.Entry> _cachedSources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__cachedSources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObjectActorModelIdentifiableIndex.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__cachedSources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005366 RID: 21350
		// (get) Token: 0x060101B5 RID: 65973 RVA: 0x0041EFA4 File Offset: 0x0041D1A4
		// (set) Token: 0x060101B6 RID: 65974 RVA: 0x0008A7BF File Offset: 0x000889BF
		public unsafe float _nextActionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__nextActionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__nextActionTime)) = value;
			}
		}

		// Token: 0x17005367 RID: 21351
		// (get) Token: 0x060101B7 RID: 65975 RVA: 0x0041EFCC File Offset: 0x0041D1CC
		// (set) Token: 0x060101B8 RID: 65976 RVA: 0x0008A7DA File Offset: 0x000889DA
		public unsafe float _finishActionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__finishActionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__finishActionTime)) = value;
			}
		}

		// Token: 0x17005368 RID: 21352
		// (get) Token: 0x060101B9 RID: 65977 RVA: 0x0041EFF4 File Offset: 0x0041D1F4
		// (set) Token: 0x060101BA RID: 65978 RVA: 0x0008A7F5 File Offset: 0x000889F5
		public unsafe RanchDroneSourceProgramDynamic.DynamicProgramState _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17005369 RID: 21353
		// (get) Token: 0x060101BB RID: 65979 RVA: 0x0041F01C File Offset: 0x0041D21C
		// (set) Token: 0x060101BC RID: 65980 RVA: 0x0008A810 File Offset: 0x00088A10
		public unsafe IdentifiableType _sourceIdentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__sourceIdentType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__sourceIdentType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700536A RID: 21354
		// (get) Token: 0x060101BD RID: 65981 RVA: 0x0041F04C File Offset: 0x0041D24C
		// (set) Token: 0x060101BE RID: 65982 RVA: 0x0008A82F File Offset: 0x00088A2F
		public unsafe int _maxPickupLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__maxPickupLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__maxPickupLeft)) = value;
			}
		}

		// Token: 0x1700536B RID: 21355
		// (get) Token: 0x060101BF RID: 65983 RVA: 0x0041F074 File Offset: 0x0041D274
		// (set) Token: 0x060101C0 RID: 65984 RVA: 0x0008A84A File Offset: 0x00088A4A
		public unsafe List<GameObject> _pickupVfxObjs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__pickupVfxObjs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr__pickupVfxObjs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700536C RID: 21356
		// (get) Token: 0x060101C1 RID: 65985 RVA: 0x0041F0A4 File Offset: 0x0041D2A4
		// (set) Token: 0x060101C2 RID: 65986 RVA: 0x0008A869 File Offset: 0x00088A69
		public unsafe static int PICKUP_MASK
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr_PICKUP_MASK, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramDynamic.NativeFieldInfoPtr_PICKUP_MASK, (void*)(&value));
			}
		}

		// Token: 0x0400A734 RID: 42804
		private static readonly IntPtr NativeFieldInfoPtr__scanLoopAnimHash;

		// Token: 0x0400A735 RID: 42805
		private static readonly IntPtr NativeFieldInfoPtr__cellObjIndices;

		// Token: 0x0400A736 RID: 42806
		private static readonly IntPtr NativeFieldInfoPtr__cachedSources;

		// Token: 0x0400A737 RID: 42807
		private static readonly IntPtr NativeFieldInfoPtr__nextActionTime;

		// Token: 0x0400A738 RID: 42808
		private static readonly IntPtr NativeFieldInfoPtr__finishActionTime;

		// Token: 0x0400A739 RID: 42809
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400A73A RID: 42810
		private static readonly IntPtr NativeFieldInfoPtr__sourceIdentType;

		// Token: 0x0400A73B RID: 42811
		private static readonly IntPtr NativeFieldInfoPtr__maxPickupLeft;

		// Token: 0x0400A73C RID: 42812
		private static readonly IntPtr NativeFieldInfoPtr__pickupVfxObjs;

		// Token: 0x0400A73D RID: 42813
		private static readonly IntPtr NativeFieldInfoPtr_PICKUP_MASK;

		// Token: 0x0400A73E RID: 42814
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0;

		// Token: 0x0400A73F RID: 42815
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0;

		// Token: 0x0400A740 RID: 42816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0;

		// Token: 0x0400A741 RID: 42817
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_Void_0;

		// Token: 0x0400A742 RID: 42818
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A743 RID: 42819
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A744 RID: 42820
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A745 RID: 42821
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Protected_Virtual_Boolean_0;

		// Token: 0x0400A746 RID: 42822
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A747 RID: 42823
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A748 RID: 42824
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A749 RID: 42825
		private static readonly IntPtr NativeMethodInfoPtr_MaybePickUp_Private_Void_Identifiable_0;

		// Token: 0x0400A74A RID: 42826
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A74B RID: 42827
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Identifiable_0;

		// Token: 0x0400A74C RID: 42828
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetPosition_Protected_Virtual_Nullable_1_Vector3_Identifiable_0;

		// Token: 0x0400A74D RID: 42829
		private static readonly IntPtr NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0;

		// Token: 0x0400A74E RID: 42830
		private static readonly IntPtr NativeMethodInfoPtr_SourcePredicate_Protected_Boolean_Entry_0;

		// Token: 0x0400A74F RID: 42831
		private static readonly IntPtr NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_New_Boolean_LandPlotMetadata_GameObject_0;

		// Token: 0x0400A750 RID: 42832
		private static readonly IntPtr NativeMethodInfoPtr_SourcePredicate_Protected_Boolean_GameObject_0;

		// Token: 0x0400A751 RID: 42833
		private static readonly IntPtr NativeMethodInfoPtr_ResourcePredicate_Public_Static_Boolean_State_0;

		// Token: 0x0400A752 RID: 42834
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxPickup_Protected_Virtual_New_Int32_IdentifiableType_0;

		// Token: 0x0400A753 RID: 42835
		private static readonly IntPtr NativeMethodInfoPtr_OnSourceRegionsChanged_Private_Void_List_1_Region_List_1_Region_0;

		// Token: 0x0400A754 RID: 42836
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0;

		// Token: 0x0400A755 RID: 42837
		private static readonly IntPtr NativeMethodInfoPtr_ConeFindTarget_Private_Identifiable_Vector3_Vector3_Single_Single_IdentifiableType_Predicate_1_GameObject_Single_0;

		// Token: 0x0400A756 RID: 42838
		private static readonly IntPtr NativeMethodInfoPtr_ScanForObjectsInCone_Private_Void_Vector3_Vector3_Single_Single_IdentifiableType_Predicate_1_GameObject_Single_0;

		// Token: 0x0400A757 RID: 42839
		private static readonly IntPtr NativeMethodInfoPtr_OnObjectScanned_Private_Void_Identifiable_Single_0;

		// Token: 0x0400A758 RID: 42840
		private static readonly IntPtr NativeMethodInfoPtr_PickupTarget_Private_GameObject_Identifiable_0;

		// Token: 0x0400A759 RID: 42841
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_String_0;

		// Token: 0x0400A75A RID: 42842
		private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__24_0_Private_Int32_Entry_Entry_0;

		// Token: 0x020017E0 RID: 6112
		[OriginalName("Assembly-CSharp.dll", "", "DynamicProgramState")]
		public enum DynamicProgramState
		{
			// Token: 0x0401068F RID: 67215
			FIND,
			// Token: 0x04010690 RID: 67216
			COLLECT
		}

		// Token: 0x020017E1 RID: 6113
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramDynamic+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019653 RID: 104019 RVA: 0x005EC20C File Offset: 0x005EA40C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr);
				RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__24_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, "<>9__24_1");
				RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, "<>9__27_0");
				RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, "<>9__27_1");
				RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, "<>9__27_2");
				RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, 100694962);
				RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetSources_b__24_1_Internal_Identifiable_Entry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, 100694963);
				RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__27_0_Internal_IdentifiableType_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, 100694964);
				RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__27_1_Internal_Dynamic_IGrouping_2_IdentifiableType_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, 100694965);
				RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__27_2_Internal_Boolean_Dynamic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr, 100694966);
			}

			// Token: 0x06019654 RID: 104020 RVA: 0x005EC300 File Offset: 0x005EA500
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramDynamic.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019655 RID: 104021 RVA: 0x005EC33C File Offset: 0x005EA53C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324420, XrefRangeEnd = 324424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Identifiable _GetSources_b__24_1(GameObjectActorModelIdentifiableIndex.Entry s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetSources_b__24_1_Internal_Identifiable_Entry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Identifiable>(intPtr3) : null;
			}

			// Token: 0x06019656 RID: 104022 RVA: 0x005EC394 File Offset: 0x005EA594
			[CallerCount(0)]
			public unsafe IdentifiableType _GetFastForwardGroups_b__27_0(Identifiable source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__27_0_Internal_IdentifiableType_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x06019657 RID: 104023 RVA: 0x005EC3E4 File Offset: 0x005EA5E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324424, XrefRangeEnd = 324428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DroneFastForwarder.GatherGroup.Dynamic _GetFastForwardGroups_b__27_1(IGrouping<IdentifiableType, Identifiable> group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__27_1_Internal_Dynamic_IGrouping_2_IdentifiableType_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneFastForwarder.GatherGroup.Dynamic>(intPtr3) : null;
			}

			// Token: 0x06019658 RID: 104024 RVA: 0x005EC434 File Offset: 0x005EA634
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324428, XrefRangeEnd = 324430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetFastForwardGroups_b__27_2(DroneFastForwarder.GatherGroup.Dynamic group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramDynamic.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__27_2_Internal_Boolean_Dynamic_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019659 RID: 104025 RVA: 0x000D4421 File Offset: 0x000D2621
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081C1 RID: 33217
			// (get) Token: 0x0601965A RID: 104026 RVA: 0x005EC484 File Offset: 0x005EA684
			// (set) Token: 0x0601965B RID: 104027 RVA: 0x000D442A File Offset: 0x000D262A
			public unsafe static RanchDroneSourceProgramDynamic.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramDynamic.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081C2 RID: 33218
			// (get) Token: 0x0601965C RID: 104028 RVA: 0x005EC4AC File Offset: 0x005EA6AC
			// (set) Token: 0x0601965D RID: 104029 RVA: 0x000D443C File Offset: 0x000D263C
			public unsafe static Func<GameObjectActorModelIdentifiableIndex.Entry, Identifiable> __9__24_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__24_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GameObjectActorModelIdentifiableIndex.Entry, Identifiable>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__24_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081C3 RID: 33219
			// (get) Token: 0x0601965E RID: 104030 RVA: 0x005EC4D4 File Offset: 0x005EA6D4
			// (set) Token: 0x0601965F RID: 104031 RVA: 0x000D444E File Offset: 0x000D264E
			public unsafe static Func<Identifiable, IdentifiableType> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Identifiable, IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081C4 RID: 33220
			// (get) Token: 0x06019660 RID: 104032 RVA: 0x005EC4FC File Offset: 0x005EA6FC
			// (set) Token: 0x06019661 RID: 104033 RVA: 0x000D4460 File Offset: 0x000D2660
			public unsafe static Func<IGrouping<IdentifiableType, Identifiable>, DroneFastForwarder.GatherGroup.Dynamic> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGrouping<IdentifiableType, Identifiable>, DroneFastForwarder.GatherGroup.Dynamic>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081C5 RID: 33221
			// (get) Token: 0x06019662 RID: 104034 RVA: 0x005EC524 File Offset: 0x005EA724
			// (set) Token: 0x06019663 RID: 104035 RVA: 0x000D4472 File Offset: 0x000D2672
			public unsafe static Func<DroneFastForwarder.GatherGroup.Dynamic, bool> __9__27_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DroneFastForwarder.GatherGroup.Dynamic, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramDynamic.__c.NativeFieldInfoPtr___9__27_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010691 RID: 67217
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010692 RID: 67218
			private static readonly IntPtr NativeFieldInfoPtr___9__24_1;

			// Token: 0x04010693 RID: 67219
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x04010694 RID: 67220
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x04010695 RID: 67221
			private static readonly IntPtr NativeFieldInfoPtr___9__27_2;

			// Token: 0x04010696 RID: 67222
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010697 RID: 67223
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__24_1_Internal_Identifiable_Entry_0;

			// Token: 0x04010698 RID: 67224
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__27_0_Internal_IdentifiableType_Identifiable_0;

			// Token: 0x04010699 RID: 67225
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__27_1_Internal_Dynamic_IGrouping_2_IdentifiableType_Identifiable_0;

			// Token: 0x0401069A RID: 67226
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__27_2_Internal_Boolean_Dynamic_0;
		}
	}
}
