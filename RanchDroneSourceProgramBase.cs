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
	// Token: 0x02000C34 RID: 3124
	public class RanchDroneSourceProgramBase<TSource> : Il2CppSystem.Object where TSource : class
	{
		// Token: 0x06010130 RID: 65840 RVA: 0x0041C8F0 File Offset: 0x0041AAF0
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramBase()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr);
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "TICK_BEHAVIOR_MARKER");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__idleStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_idleStateHash");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_drone");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__ranchMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_ranchMetadata");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__droneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_droneModel");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_moveController");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_timeDir");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_stationModel");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__programState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_programState");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__remainingItemCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_remainingItemCount");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__gatherTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_gatherTime");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__sinkPrograms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_sinkPrograms");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_source");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__existingPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_existingPath");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__forceCancel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "_forceCancel");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__CanTarget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "<CanTarget>k__BackingField");
			RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__IsCompatible_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "<IsCompatible>k__BackingField");
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnBeforeFirstAction_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694872);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnFirstAction_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694873);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnAction_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694874);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694875);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_CanTarget_Public_Virtual_Final_New_get_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694876);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_set_CanTarget_Public_Virtual_Final_New_set_Void_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694877);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_IsCompatible_Public_Virtual_Final_New_get_Predicate_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694878);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_set_IsCompatible_Public_Virtual_Final_New_set_Void_Predicate_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694879);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetSources_Protected_Abstract_Virtual_New_IEnumerable_1_TSource_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694880);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetGameObject_Protected_Abstract_Virtual_New_GameObject_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694881);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Abstract_Virtual_New_get_BooleanParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694882);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694883);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr__ctor_Protected_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694884);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_Selected_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694885);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_Deselected_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694886);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_FixedTick_Public_Virtual_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694887);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_SwitchToPathing_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694888);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnComplete_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694889);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnCancel_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694890);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_CanCancel_Protected_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694891);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_SetSinkPrograms_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694892);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetAvailableSinkSpace_Protected_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694893);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_HasAvailableSinkSpace_Protected_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694894);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_HasAvailableSinkSpace_Protected_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694895);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetPosition_Protected_Nullable_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694896);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetPosition_Protected_Abstract_Virtual_New_Nullable_1_Vector3_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694897);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_Relevancy_Public_Virtual_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694898);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GeneratePath_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694899);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_IsSourceValid_Private_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694900);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetFastForwardGroups_Public_Abstract_Virtual_New_IEnumerable_1_GatherGroup_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694901);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetOrientations_Protected_Abstract_Virtual_New_IEnumerable_1_Orientation_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694902);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetOrientations_Public_Virtual_Final_New_IEnumerable_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694903);
			RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, 100694904);
		}

		// Token: 0x06010131 RID: 65841 RVA: 0x0041CD44 File Offset: 0x0041AF44
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnBeforeFirstAction_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010132 RID: 65842 RVA: 0x0041CD80 File Offset: 0x0041AF80
		[CallerCount(0)]
		public unsafe virtual void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnFirstAction_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010133 RID: 65843 RVA: 0x0041CDBC File Offset: 0x0041AFBC
		[CallerCount(0)]
		public unsafe virtual bool OnAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnAction_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010134 RID: 65844 RVA: 0x0041CE04 File Offset: 0x0041B004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324055, XrefRangeEnd = 324062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005357 RID: 21335
		// (get) Token: 0x06010135 RID: 65845 RVA: 0x0041CE40 File Offset: 0x0041B040
		// (set) Token: 0x06010136 RID: 65846 RVA: 0x0041CE80 File Offset: 0x0041B080
		public unsafe virtual Predicate<IdentifiableType> CanTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_CanTarget_Public_Virtual_Final_New_get_Predicate_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_set_CanTarget_Public_Virtual_Final_New_set_Void_Predicate_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005358 RID: 21336
		// (get) Token: 0x06010137 RID: 65847 RVA: 0x0041CEC4 File Offset: 0x0041B0C4
		// (set) Token: 0x06010138 RID: 65848 RVA: 0x0041CF04 File Offset: 0x0041B104
		public unsafe virtual Predicate<DroneTaskTarget> IsCompatible
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_IsCompatible_Public_Virtual_Final_New_get_Predicate_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_set_IsCompatible_Public_Virtual_Final_New_set_Void_Predicate_1_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06010139 RID: 65849 RVA: 0x0041CF48 File Offset: 0x0041B148
		[CallerCount(0)]
		public unsafe virtual IEnumerable<TSource> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetSources_Protected_Abstract_Virtual_New_IEnumerable_1_TSource_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TSource>>(intPtr3) : null;
		}

		// Token: 0x0601013A RID: 65850 RVA: 0x0041CFA4 File Offset: 0x0041B1A4
		[CallerCount(0)]
		public unsafe virtual GameObject GetTargetGameObject(TSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSource ptr4;
			if (!typeof(TSource).IsValueType)
			{
				TSource tsource = source;
				if (!(tsource is string))
				{
					ref TSource ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsource as string);
				}
			}
			else
			{
				ptr4 = ref source;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetGameObject_Protected_Abstract_Virtual_New_GameObject_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x17005359 RID: 21337
		// (get) Token: 0x0601013B RID: 65851 RVA: 0x0041D04C File Offset: 0x0041B24C
		public unsafe virtual QuantumDroneAnimator.BooleanParameter ActionAnimParam
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Abstract_Virtual_New_get_BooleanParameter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700535A RID: 21338
		// (get) Token: 0x0601013C RID: 65852 RVA: 0x0041D094 File Offset: 0x0041B294
		public unsafe virtual int ActionLoopAnimHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0601013D RID: 65853 RVA: 0x0041D0DC File Offset: 0x0041B2DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 324087, RefRangeEnd = 324089, XrefRangeStart = 324062, XrefRangeEnd = 324087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramBase(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr__ctor_Protected_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601013E RID: 65854 RVA: 0x0041D174 File Offset: 0x0041B374
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 324110, RefRangeEnd = 324112, XrefRangeStart = 324089, XrefRangeEnd = 324110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_Selected_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601013F RID: 65855 RVA: 0x0041D1B0 File Offset: 0x0041B3B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 324147, RefRangeEnd = 324150, XrefRangeStart = 324112, XrefRangeEnd = 324147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_Deselected_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010140 RID: 65856 RVA: 0x0041D1EC File Offset: 0x0041B3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324150, XrefRangeEnd = 324171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_FixedTick_Public_Virtual_New_Boolean_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010141 RID: 65857 RVA: 0x0041D240 File Offset: 0x0041B440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324171, XrefRangeEnd = 324172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToPathing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_SwitchToPathing_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010142 RID: 65858 RVA: 0x0041D274 File Offset: 0x0041B474
		[CallerCount(0)]
		public unsafe virtual void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnComplete_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010143 RID: 65859 RVA: 0x0041D2B0 File Offset: 0x0041B4B0
		[CallerCount(0)]
		public unsafe virtual void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_OnCancel_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010144 RID: 65860 RVA: 0x0041D2EC File Offset: 0x0041B4EC
		[CallerCount(0)]
		public unsafe virtual bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_CanCancel_Protected_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010145 RID: 65861 RVA: 0x0041D334 File Offset: 0x0041B534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetSinkPrograms(Il2CppReferenceArray<IRanchDroneSinkProgram> programs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(programs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_SetSinkPrograms_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010146 RID: 65862 RVA: 0x0041D378 File Offset: 0x0041B578
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 324184, RefRangeEnd = 324187, XrefRangeStart = 324172, XrefRangeEnd = 324184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetAvailableSinkSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetAvailableSinkSpace_Protected_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010147 RID: 65863 RVA: 0x0041D3C8 File Offset: 0x0041B5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324187, XrefRangeEnd = 324199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAvailableSinkSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_HasAvailableSinkSpace_Protected_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010148 RID: 65864 RVA: 0x0041D418 File Offset: 0x0041B618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324199, XrefRangeEnd = 324204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAvailableSinkSpace(IdentifiableType id, int minimum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_HasAvailableSinkSpace_Protected_Boolean_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010149 RID: 65865 RVA: 0x0041D474 File Offset: 0x0041B674
		[CallerCount(0)]
		public unsafe Nullable<Vector3> GetTargetPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetPosition_Protected_Nullable_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new Nullable<Vector3>(pointer);
		}

		// Token: 0x0601014A RID: 65866 RVA: 0x0041D4AC File Offset: 0x0041B6AC
		[CallerCount(0)]
		public unsafe virtual Nullable<Vector3> GetTargetPosition(TSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSource ptr4;
			if (!typeof(TSource).IsValueType)
			{
				TSource tsource = source;
				if (!(tsource is string))
				{
					ref TSource ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsource as string);
				}
			}
			else
			{
				ptr4 = ref source;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetPosition_Protected_Abstract_Virtual_New_Nullable_1_Vector3_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new Nullable<Vector3>(pointer);
		}

		// Token: 0x0601014B RID: 65867 RVA: 0x0041D54C File Offset: 0x0041B74C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324240, RefRangeEnd = 324241, XrefRangeStart = 324204, XrefRangeEnd = 324240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Relevancy(bool readOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_Relevancy_Public_Virtual_New_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601014C RID: 65868 RVA: 0x0041D5A0 File Offset: 0x0041B7A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324264, RefRangeEnd = 324265, XrefRangeStart = 324241, XrefRangeEnd = 324264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GeneratePath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GeneratePath_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601014D RID: 65869 RVA: 0x0041D5DC File Offset: 0x0041B7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324265, XrefRangeEnd = 324284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSourceValid(IdentifiableType sourceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_IsSourceValid_Private_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601014E RID: 65870 RVA: 0x0041D62C File Offset: 0x0041B82C
		[CallerCount(0)]
		public unsafe virtual IEnumerable<DroneFastForwarder.GatherGroup> GetFastForwardGroups(double startTime, double endTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetFastForwardGroups_Public_Abstract_Virtual_New_IEnumerable_1_GatherGroup_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
		}

		// Token: 0x0601014F RID: 65871 RVA: 0x0041D694 File Offset: 0x0041B894
		[CallerCount(0)]
		public unsafe virtual IEnumerable<Orientation> GetTargetOrientations(TSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSource ptr4;
			if (!typeof(TSource).IsValueType)
			{
				TSource tsource = source;
				if (!(tsource is string))
				{
					ref TSource ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsource as string);
				}
			}
			else
			{
				ptr4 = ref source;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetOrientations_Protected_Abstract_Virtual_New_IEnumerable_1_Orientation_TSource_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010150 RID: 65872 RVA: 0x0041D73C File Offset: 0x0041B93C
		[CallerCount(0)]
		public unsafe virtual IEnumerable<Orientation> GetTargetOrientations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetTargetOrientations_Public_Virtual_Final_New_IEnumerable_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010151 RID: 65873 RVA: 0x0041D77C File Offset: 0x0041B97C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324286, RefRangeEnd = 324287, XrefRangeStart = 324284, XrefRangeEnd = 324286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramBase<TSource>.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06010152 RID: 65874 RVA: 0x0008A478 File Offset: 0x00088678
		public RanchDroneSourceProgramBase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005346 RID: 21318
		// (get) Token: 0x06010153 RID: 65875 RVA: 0x0041D7C0 File Offset: 0x0041B9C0
		// (set) Token: 0x06010154 RID: 65876 RVA: 0x0008A481 File Offset: 0x00088681
		public unsafe static ProfilerMarker TICK_BEHAVIOR_MARKER
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER, (void*)(&value));
			}
		}

		// Token: 0x17005347 RID: 21319
		// (get) Token: 0x06010155 RID: 65877 RVA: 0x0041D7DC File Offset: 0x0041B9DC
		// (set) Token: 0x06010156 RID: 65878 RVA: 0x0008A48F File Offset: 0x0008868F
		public unsafe int _idleStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__idleStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__idleStateHash)) = value;
			}
		}

		// Token: 0x17005348 RID: 21320
		// (get) Token: 0x06010157 RID: 65879 RVA: 0x0041D804 File Offset: 0x0041BA04
		// (set) Token: 0x06010158 RID: 65880 RVA: 0x0008A4AA File Offset: 0x000886AA
		public unsafe RanchDrone _drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005349 RID: 21321
		// (get) Token: 0x06010159 RID: 65881 RVA: 0x0041D834 File Offset: 0x0041BA34
		// (set) Token: 0x0601015A RID: 65882 RVA: 0x0008A4C9 File Offset: 0x000886C9
		public unsafe RanchMetadata _ranchMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__ranchMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__ranchMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700534A RID: 21322
		// (get) Token: 0x0601015B RID: 65883 RVA: 0x0041D864 File Offset: 0x0041BA64
		// (set) Token: 0x0601015C RID: 65884 RVA: 0x0008A4E8 File Offset: 0x000886E8
		public unsafe RanchDroneModel _droneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__droneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__droneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700534B RID: 21323
		// (get) Token: 0x0601015D RID: 65885 RVA: 0x0041D894 File Offset: 0x0041BA94
		// (set) Token: 0x0601015E RID: 65886 RVA: 0x0008A507 File Offset: 0x00088707
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700534C RID: 21324
		// (get) Token: 0x0601015F RID: 65887 RVA: 0x0041D8C4 File Offset: 0x0041BAC4
		// (set) Token: 0x06010160 RID: 65888 RVA: 0x0008A526 File Offset: 0x00088726
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700534D RID: 21325
		// (get) Token: 0x06010161 RID: 65889 RVA: 0x0041D8F4 File Offset: 0x0041BAF4
		// (set) Token: 0x06010162 RID: 65890 RVA: 0x0008A545 File Offset: 0x00088745
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700534E RID: 21326
		// (get) Token: 0x06010163 RID: 65891 RVA: 0x0041D924 File Offset: 0x0041BB24
		// (set) Token: 0x06010164 RID: 65892 RVA: 0x0008A564 File Offset: 0x00088764
		public unsafe RanchDroneSourceProgramBase<TSource>.SourceProgramState _programState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__programState);
				return *intPtr;
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__programState), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.SourceProgramState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700534F RID: 21327
		// (get) Token: 0x06010165 RID: 65893 RVA: 0x0041D94C File Offset: 0x0041BB4C
		// (set) Token: 0x06010166 RID: 65894 RVA: 0x0008A592 File Offset: 0x00088792
		public unsafe int _remainingItemCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__remainingItemCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__remainingItemCount)) = value;
			}
		}

		// Token: 0x17005350 RID: 21328
		// (get) Token: 0x06010167 RID: 65895 RVA: 0x0041D974 File Offset: 0x0041BB74
		// (set) Token: 0x06010168 RID: 65896 RVA: 0x0008A5AD File Offset: 0x000887AD
		public unsafe double _gatherTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__gatherTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__gatherTime)) = value;
			}
		}

		// Token: 0x17005351 RID: 21329
		// (get) Token: 0x06010169 RID: 65897 RVA: 0x0041D99C File Offset: 0x0041BB9C
		// (set) Token: 0x0601016A RID: 65898 RVA: 0x0008A5C8 File Offset: 0x000887C8
		public unsafe Il2CppReferenceArray<IRanchDroneSinkProgram> _sinkPrograms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__sinkPrograms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSinkProgram>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__sinkPrograms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005352 RID: 21330
		// (get) Token: 0x0601016B RID: 65899 RVA: 0x0041D9CC File Offset: 0x0041BBCC
		// (set) Token: 0x0601016C RID: 65900 RVA: 0x0041D9F4 File Offset: 0x0041BBF4
		public unsafe TSource _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__source);
				return IL2CPP.PointerToValueGeneric<TSource>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__source);
				Type typeFromHandle = typeof(TSource);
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

		// Token: 0x17005353 RID: 21331
		// (get) Token: 0x0601016D RID: 65901 RVA: 0x0041DA9C File Offset: 0x0041BC9C
		// (set) Token: 0x0601016E RID: 65902 RVA: 0x0008A5E7 File Offset: 0x000887E7
		public unsafe LinkedList<RanchDroneNavNode> _existingPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__existingPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedList<RanchDroneNavNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__existingPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005354 RID: 21332
		// (get) Token: 0x0601016F RID: 65903 RVA: 0x0041DACC File Offset: 0x0041BCCC
		// (set) Token: 0x06010170 RID: 65904 RVA: 0x0008A606 File Offset: 0x00088806
		public unsafe bool _forceCancel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__forceCancel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__forceCancel)) = value;
			}
		}

		// Token: 0x17005355 RID: 21333
		// (get) Token: 0x06010171 RID: 65905 RVA: 0x0041DAF4 File Offset: 0x0041BCF4
		// (set) Token: 0x06010172 RID: 65906 RVA: 0x0008A621 File Offset: 0x00088821
		public unsafe Predicate<IdentifiableType> _CanTarget_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__CanTarget_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__CanTarget_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005356 RID: 21334
		// (get) Token: 0x06010173 RID: 65907 RVA: 0x0041DB24 File Offset: 0x0041BD24
		// (set) Token: 0x06010174 RID: 65908 RVA: 0x0008A640 File Offset: 0x00088840
		public unsafe Predicate<DroneTaskTarget> _IsCompatible_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__IsCompatible_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.NativeFieldInfoPtr__IsCompatible_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A6F3 RID: 42739
		private static readonly IntPtr NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER;

		// Token: 0x0400A6F4 RID: 42740
		private static readonly IntPtr NativeFieldInfoPtr__idleStateHash;

		// Token: 0x0400A6F5 RID: 42741
		private static readonly IntPtr NativeFieldInfoPtr__drone;

		// Token: 0x0400A6F6 RID: 42742
		private static readonly IntPtr NativeFieldInfoPtr__ranchMetadata;

		// Token: 0x0400A6F7 RID: 42743
		private static readonly IntPtr NativeFieldInfoPtr__droneModel;

		// Token: 0x0400A6F8 RID: 42744
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A6F9 RID: 42745
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A6FA RID: 42746
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A6FB RID: 42747
		private static readonly IntPtr NativeFieldInfoPtr__programState;

		// Token: 0x0400A6FC RID: 42748
		private static readonly IntPtr NativeFieldInfoPtr__remainingItemCount;

		// Token: 0x0400A6FD RID: 42749
		private static readonly IntPtr NativeFieldInfoPtr__gatherTime;

		// Token: 0x0400A6FE RID: 42750
		private static readonly IntPtr NativeFieldInfoPtr__sinkPrograms;

		// Token: 0x0400A6FF RID: 42751
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x0400A700 RID: 42752
		private static readonly IntPtr NativeFieldInfoPtr__existingPath;

		// Token: 0x0400A701 RID: 42753
		private static readonly IntPtr NativeFieldInfoPtr__forceCancel;

		// Token: 0x0400A702 RID: 42754
		private static readonly IntPtr NativeFieldInfoPtr__CanTarget_k__BackingField;

		// Token: 0x0400A703 RID: 42755
		private static readonly IntPtr NativeFieldInfoPtr__IsCompatible_k__BackingField;

		// Token: 0x0400A704 RID: 42756
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeFirstAction_Protected_Virtual_New_Void_0;

		// Token: 0x0400A705 RID: 42757
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A706 RID: 42758
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400A707 RID: 42759
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_New_Void_0;

		// Token: 0x0400A708 RID: 42760
		private static readonly IntPtr NativeMethodInfoPtr_get_CanTarget_Public_Virtual_Final_New_get_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A709 RID: 42761
		private static readonly IntPtr NativeMethodInfoPtr_set_CanTarget_Public_Virtual_Final_New_set_Void_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A70A RID: 42762
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompatible_Public_Virtual_Final_New_get_Predicate_1_DroneTaskTarget_0;

		// Token: 0x0400A70B RID: 42763
		private static readonly IntPtr NativeMethodInfoPtr_set_IsCompatible_Public_Virtual_Final_New_set_Void_Predicate_1_DroneTaskTarget_0;

		// Token: 0x0400A70C RID: 42764
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Abstract_Virtual_New_IEnumerable_1_TSource_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A70D RID: 42765
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Abstract_Virtual_New_GameObject_TSource_0;

		// Token: 0x0400A70E RID: 42766
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionAnimParam_Protected_Abstract_Virtual_New_get_BooleanParameter_0;

		// Token: 0x0400A70F RID: 42767
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x0400A710 RID: 42768
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0;

		// Token: 0x0400A711 RID: 42769
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_New_Void_0;

		// Token: 0x0400A712 RID: 42770
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_New_Void_0;

		// Token: 0x0400A713 RID: 42771
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Virtual_New_Boolean_Single_0;

		// Token: 0x0400A714 RID: 42772
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToPathing_Private_Void_0;

		// Token: 0x0400A715 RID: 42773
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A716 RID: 42774
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A717 RID: 42775
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_New_Boolean_0;

		// Token: 0x0400A718 RID: 42776
		private static readonly IntPtr NativeMethodInfoPtr_SetSinkPrograms_Public_Virtual_Final_New_Void_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0;

		// Token: 0x0400A719 RID: 42777
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSinkSpace_Protected_Int32_IdentifiableType_0;

		// Token: 0x0400A71A RID: 42778
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSinkSpace_Protected_Boolean_IdentifiableType_0;

		// Token: 0x0400A71B RID: 42779
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSinkSpace_Protected_Boolean_IdentifiableType_Int32_0;

		// Token: 0x0400A71C RID: 42780
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetPosition_Protected_Nullable_1_Vector3_0;

		// Token: 0x0400A71D RID: 42781
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetPosition_Protected_Abstract_Virtual_New_Nullable_1_Vector3_TSource_0;

		// Token: 0x0400A71E RID: 42782
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_New_Boolean_Boolean_0;

		// Token: 0x0400A71F RID: 42783
		private static readonly IntPtr NativeMethodInfoPtr_GeneratePath_Protected_Boolean_0;

		// Token: 0x0400A720 RID: 42784
		private static readonly IntPtr NativeMethodInfoPtr_IsSourceValid_Private_Boolean_IdentifiableType_0;

		// Token: 0x0400A721 RID: 42785
		private static readonly IntPtr NativeMethodInfoPtr_GetFastForwardGroups_Public_Abstract_Virtual_New_IEnumerable_1_GatherGroup_Double_Double_0;

		// Token: 0x0400A722 RID: 42786
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Abstract_Virtual_New_IEnumerable_1_Orientation_TSource_0;

		// Token: 0x0400A723 RID: 42787
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Public_Virtual_Final_New_IEnumerable_1_Orientation_0;

		// Token: 0x0400A724 RID: 42788
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_New_String_0;

		// Token: 0x020017D8 RID: 6104
		[OriginalName("Assembly-CSharp.dll", "", "SourceProgramState")]
		public enum SourceProgramState
		{
			// Token: 0x0401066A RID: 67178
			NONE,
			// Token: 0x0401066B RID: 67179
			FAILED,
			// Token: 0x0401066C RID: 67180
			PATHING,
			// Token: 0x0401066D RID: 67181
			FIRST_ACTION,
			// Token: 0x0401066E RID: 67182
			ACTION_LOOP,
			// Token: 0x0401066F RID: 67183
			COMPLETE
		}

		// Token: 0x020017D9 RID: 6105
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramBase`1+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601961A RID: 103962 RVA: 0x005EB6A4 File Offset: 0x005E98A4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr);
				RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9__34_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr, "<>9__34_0");
				RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9__36_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr, "<>9__36_0");
				RanchDroneSourceProgramBase<TSource>.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr, 100694907);
				RanchDroneSourceProgramBase<TSource>.__c.NativeMethodInfoPtr___ctor_b__34_0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr, 100694908);
				RanchDroneSourceProgramBase<TSource>.__c.NativeMethodInfoPtr__Deselected_b__36_0_Internal_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr, 100694909);
			}

			// Token: 0x0601961B RID: 103963 RVA: 0x005EB784 File Offset: 0x005E9984
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601961C RID: 103964 RVA: 0x005EB7C0 File Offset: 0x005E99C0
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__34_0(DroneTaskTarget _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c.NativeMethodInfoPtr___ctor_b__34_0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601961D RID: 103965 RVA: 0x005EB810 File Offset: 0x005E9A10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324034, XrefRangeEnd = 324041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Deselected_b__36_0(GameObject g)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(g);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c.NativeMethodInfoPtr__Deselected_b__36_0_Internal_Boolean_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601961E RID: 103966 RVA: 0x000D4290 File Offset: 0x000D2490
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081B4 RID: 33204
			// (get) Token: 0x0601961F RID: 103967 RVA: 0x005EB860 File Offset: 0x005E9A60
			// (set) Token: 0x06019620 RID: 103968 RVA: 0x000D4299 File Offset: 0x000D2499
			public unsafe static RanchDroneSourceProgramBase<TSource>.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramBase<TSource>.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081B5 RID: 33205
			// (get) Token: 0x06019621 RID: 103969 RVA: 0x005EB888 File Offset: 0x005E9A88
			// (set) Token: 0x06019622 RID: 103970 RVA: 0x000D42AB File Offset: 0x000D24AB
			public unsafe static Predicate<DroneTaskTarget> __9__34_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9__34_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9__34_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081B6 RID: 33206
			// (get) Token: 0x06019623 RID: 103971 RVA: 0x005EB8B0 File Offset: 0x005E9AB0
			// (set) Token: 0x06019624 RID: 103972 RVA: 0x000D42BD File Offset: 0x000D24BD
			public unsafe static Predicate<GameObject> __9__36_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9__36_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<GameObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramBase<TSource>.__c.NativeFieldInfoPtr___9__36_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010670 RID: 67184
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010671 RID: 67185
			private static readonly IntPtr NativeFieldInfoPtr___9__34_0;

			// Token: 0x04010672 RID: 67186
			private static readonly IntPtr NativeFieldInfoPtr___9__36_0;

			// Token: 0x04010673 RID: 67187
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010674 RID: 67188
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__34_0_Internal_Boolean_DroneTaskTarget_0;

			// Token: 0x04010675 RID: 67189
			private static readonly IntPtr NativeMethodInfoPtr__Deselected_b__36_0_Internal_Boolean_GameObject_0;
		}

		// Token: 0x020017DA RID: 6106
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramBase`1+<>c__DisplayClass43_0")]
		public sealed class __c__DisplayClass43_0 : Il2CppSystem.Object
		{
			// Token: 0x06019625 RID: 103973 RVA: 0x005EB8D8 File Offset: 0x005E9AD8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass43_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "<>c__DisplayClass43_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0>.NativeClassPtr);
				RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0>.NativeClassPtr, "id");
				RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0>.NativeClassPtr, 100694910);
				RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeMethodInfoPtr__GetAvailableSinkSpace_b__0_Internal_Int32_Int32_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0>.NativeClassPtr, 100694911);
			}

			// Token: 0x06019626 RID: 103974 RVA: 0x005EB97C File Offset: 0x005E9B7C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass43_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019627 RID: 103975 RVA: 0x005EB9B8 File Offset: 0x005E9BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324041, XrefRangeEnd = 324044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetAvailableSinkSpace_b__0(int c, IRanchDroneSinkProgram d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref c;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeMethodInfoPtr__GetAvailableSinkSpace_b__0_Internal_Int32_Int32_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019628 RID: 103976 RVA: 0x000D42CF File Offset: 0x000D24CF
			public __c__DisplayClass43_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081B7 RID: 33207
			// (get) Token: 0x06019629 RID: 103977 RVA: 0x005EBA14 File Offset: 0x005E9C14
			// (set) Token: 0x0601962A RID: 103978 RVA: 0x000D42D8 File Offset: 0x000D24D8
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass43_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010676 RID: 67190
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010677 RID: 67191
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010678 RID: 67192
			private static readonly IntPtr NativeMethodInfoPtr__GetAvailableSinkSpace_b__0_Internal_Int32_Int32_IRanchDroneSinkProgram_0;
		}

		// Token: 0x020017DB RID: 6107
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramBase`1+<>c__DisplayClass44_0")]
		public sealed class __c__DisplayClass44_0 : Il2CppSystem.Object
		{
			// Token: 0x0601962B RID: 103979 RVA: 0x005EBA44 File Offset: 0x005E9C44
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass44_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>>.NativeClassPtr, "<>c__DisplayClass44_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0>.NativeClassPtr);
				RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0>.NativeClassPtr, "id");
				RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0>.NativeClassPtr, 100694912);
				RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeMethodInfoPtr__HasAvailableSinkSpace_b__0_Internal_Boolean_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0>.NativeClassPtr, 100694913);
			}

			// Token: 0x0601962C RID: 103980 RVA: 0x005EBAE8 File Offset: 0x005E9CE8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass44_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601962D RID: 103981 RVA: 0x005EBB24 File Offset: 0x005E9D24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324044, XrefRangeEnd = 324055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _HasAvailableSinkSpace_b__0(IRanchDroneSinkProgram d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeMethodInfoPtr__HasAvailableSinkSpace_b__0_Internal_Boolean_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601962E RID: 103982 RVA: 0x000D42F7 File Offset: 0x000D24F7
			public __c__DisplayClass44_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081B8 RID: 33208
			// (get) Token: 0x0601962F RID: 103983 RVA: 0x005EBB74 File Offset: 0x005E9D74
			// (set) Token: 0x06019630 RID: 103984 RVA: 0x000D4300 File Offset: 0x000D2500
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramBase<TSource>.__c__DisplayClass44_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010679 RID: 67193
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0401067A RID: 67194
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401067B RID: 67195
			private static readonly IntPtr NativeMethodInfoPtr__HasAvailableSinkSpace_b__0_Internal_Boolean_IRanchDroneSinkProgram_0;
		}
	}
}
