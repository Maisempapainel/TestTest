using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C41 RID: 3137
	public class RanchDroneSourceProgramSiloStorage : RanchDroneSourceProgramBase<RanchMetadata.StorageMetadata>
	{
		// Token: 0x060101F9 RID: 66041 RVA: 0x0042031C File Offset: 0x0041E51C
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramSiloStorage()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramSiloStorage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr);
			RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__gatherStartAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, "_gatherStartAnimHash");
			RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__gatherLoopAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, "_gatherLoopAnimHash");
			RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, "_orientation");
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695052);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695053);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695054);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695055);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695056);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnAction_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695057);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695058);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695059);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695060);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695061);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetTargetPosition_Protected_Virtual_Nullable_1_Vector3_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695062);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695063);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_get_ProgramState_Public_get_SourceProgramState_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695064);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695065);
			RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, 100695066);
		}

		// Token: 0x17005375 RID: 21365
		// (get) Token: 0x060101FA RID: 66042 RVA: 0x004204B4 File Offset: 0x0041E6B4
		public unsafe override QuantumDroneAnimator.BooleanParameter ActionAnimParam
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005376 RID: 21366
		// (get) Token: 0x060101FB RID: 66043 RVA: 0x004204FC File Offset: 0x0041E6FC
		public unsafe override int ActionLoopAnimHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060101FC RID: 66044 RVA: 0x00420544 File Offset: 0x0041E744
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 325568, RefRangeEnd = 325572, XrefRangeStart = 325537, XrefRangeEnd = 325568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramSiloStorage(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101FD RID: 66045 RVA: 0x004205DC File Offset: 0x0041E7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325572, XrefRangeEnd = 325579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101FE RID: 66046 RVA: 0x00420618 File Offset: 0x0041E818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325579, XrefRangeEnd = 325596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101FF RID: 66047 RVA: 0x00420654 File Offset: 0x0041E854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325596, XrefRangeEnd = 325598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnAction_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010200 RID: 66048 RVA: 0x0042069C File Offset: 0x0041E89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325598, XrefRangeEnd = 325600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010201 RID: 66049 RVA: 0x004206D8 File Offset: 0x0041E8D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010202 RID: 66050 RVA: 0x00420714 File Offset: 0x0041E914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325600, XrefRangeEnd = 325602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010203 RID: 66051 RVA: 0x0042075C File Offset: 0x0041E95C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325602, XrefRangeEnd = 325607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(RanchMetadata.StorageMetadata source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_StorageMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06010204 RID: 66052 RVA: 0x004207B8 File Offset: 0x0041E9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325607, XrefRangeEnd = 325612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<Vector3> GetTargetPosition(RanchMetadata.StorageMetadata source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetTargetPosition_Protected_Virtual_Nullable_1_Vector3_StorageMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new Nullable<Vector3>(pointer);
		}

		// Token: 0x06010205 RID: 66053 RVA: 0x0042080C File Offset: 0x0041EA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325612, XrefRangeEnd = 325631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<DroneFastForwarder.GatherGroup> GetFastForwardGroups(double startTime, double endTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
		}

		// Token: 0x17005377 RID: 21367
		// (get) Token: 0x06010206 RID: 66054 RVA: 0x00420874 File Offset: 0x0041EA74
		public unsafe RanchDroneSourceProgramBase<RanchMetadata.StorageMetadata>.SourceProgramState ProgramState
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 99471, RefRangeEnd = 99475, XrefRangeStart = 99471, XrefRangeEnd = 99475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_get_ProgramState_Public_get_SourceProgramState_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06010207 RID: 66055 RVA: 0x004208B0 File Offset: 0x0041EAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325631, XrefRangeEnd = 325638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(RanchMetadata.StorageMetadata source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_StorageMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010208 RID: 66056 RVA: 0x0042090C File Offset: 0x0041EB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325638, XrefRangeEnd = 325640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSiloStorage.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010209 RID: 66057 RVA: 0x0008A934 File Offset: 0x00088B34
		public RanchDroneSourceProgramSiloStorage(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005372 RID: 21362
		// (get) Token: 0x0601020A RID: 66058 RVA: 0x00420948 File Offset: 0x0041EB48
		// (set) Token: 0x0601020B RID: 66059 RVA: 0x0008A93D File Offset: 0x00088B3D
		public unsafe int _gatherStartAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__gatherStartAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__gatherStartAnimHash)) = value;
			}
		}

		// Token: 0x17005373 RID: 21363
		// (get) Token: 0x0601020C RID: 66060 RVA: 0x00420970 File Offset: 0x0041EB70
		// (set) Token: 0x0601020D RID: 66061 RVA: 0x0008A958 File Offset: 0x00088B58
		public unsafe int _gatherLoopAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__gatherLoopAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__gatherLoopAnimHash)) = value;
			}
		}

		// Token: 0x17005374 RID: 21364
		// (get) Token: 0x0601020E RID: 66062 RVA: 0x00420998 File Offset: 0x0041EB98
		// (set) Token: 0x0601020F RID: 66063 RVA: 0x0008A973 File Offset: 0x00088B73
		public unsafe CatcherOrientation _orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__orientation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CatcherOrientation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage.NativeFieldInfoPtr__orientation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A77C RID: 42876
		private static readonly IntPtr NativeFieldInfoPtr__gatherStartAnimHash;

		// Token: 0x0400A77D RID: 42877
		private static readonly IntPtr NativeFieldInfoPtr__gatherLoopAnimHash;

		// Token: 0x0400A77E RID: 42878
		private static readonly IntPtr NativeFieldInfoPtr__orientation;

		// Token: 0x0400A77F RID: 42879
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0;

		// Token: 0x0400A780 RID: 42880
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0;

		// Token: 0x0400A781 RID: 42881
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0;

		// Token: 0x0400A782 RID: 42882
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A783 RID: 42883
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A784 RID: 42884
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Protected_Virtual_Boolean_0;

		// Token: 0x0400A785 RID: 42885
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A786 RID: 42886
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A787 RID: 42887
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A788 RID: 42888
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_StorageMetadata_0;

		// Token: 0x0400A789 RID: 42889
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetPosition_Protected_Virtual_Nullable_1_Vector3_StorageMetadata_0;

		// Token: 0x0400A78A RID: 42890
		private static readonly IntPtr NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0;

		// Token: 0x0400A78B RID: 42891
		private static readonly IntPtr NativeMethodInfoPtr_get_ProgramState_Public_get_SourceProgramState_StorageMetadata_0;

		// Token: 0x0400A78C RID: 42892
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_StorageMetadata_0;

		// Token: 0x0400A78D RID: 42893
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0;

		// Token: 0x020017F4 RID: 6132
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramSiloStorage+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601970D RID: 104205 RVA: 0x005EE4B8 File Offset: 0x005EC6B8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr);
				RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr, "<>9__6_0");
				RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr, "<>9__16_0");
				RanchDroneSourceProgramSiloStorage.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr, 100695068);
				RanchDroneSourceProgramSiloStorage.__c.NativeMethodInfoPtr___ctor_b__6_0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr, 100695069);
				RanchDroneSourceProgramSiloStorage.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__16_0_Internal_Storage_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr, 100695070);
			}

			// Token: 0x0601970E RID: 104206 RVA: 0x005EE55C File Offset: 0x005EC75C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601970F RID: 104207 RVA: 0x005EE598 File Offset: 0x005EC798
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__6_0(DroneTaskTarget _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage.__c.NativeMethodInfoPtr___ctor_b__6_0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019710 RID: 104208 RVA: 0x005EE5E8 File Offset: 0x005EC7E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325515, XrefRangeEnd = 325519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DroneFastForwarder.GatherGroup.Storage _GetFastForwardGroups_b__16_0(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__16_0_Internal_Storage_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneFastForwarder.GatherGroup.Storage>(intPtr3) : null;
			}

			// Token: 0x06019711 RID: 104209 RVA: 0x000D4941 File Offset: 0x000D2B41
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081F0 RID: 33264
			// (get) Token: 0x06019712 RID: 104210 RVA: 0x005EE638 File Offset: 0x005EC838
			// (set) Token: 0x06019713 RID: 104211 RVA: 0x000D494A File Offset: 0x000D2B4A
			public unsafe static RanchDroneSourceProgramSiloStorage.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramSiloStorage.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081F1 RID: 33265
			// (get) Token: 0x06019714 RID: 104212 RVA: 0x005EE660 File Offset: 0x005EC860
			// (set) Token: 0x06019715 RID: 104213 RVA: 0x000D495C File Offset: 0x000D2B5C
			public unsafe static Predicate<DroneTaskTarget> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081F2 RID: 33266
			// (get) Token: 0x06019716 RID: 104214 RVA: 0x005EE688 File Offset: 0x005EC888
			// (set) Token: 0x06019717 RID: 104215 RVA: 0x000D496E File Offset: 0x000D2B6E
			public unsafe static Func<RanchMetadata.StorageMetadata, DroneFastForwarder.GatherGroup.Storage> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.StorageMetadata, DroneFastForwarder.GatherGroup.Storage>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramSiloStorage.__c.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106F6 RID: 67318
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040106F7 RID: 67319
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x040106F8 RID: 67320
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x040106F9 RID: 67321
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106FA RID: 67322
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__6_0_Internal_Boolean_DroneTaskTarget_0;

			// Token: 0x040106FB RID: 67323
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__16_0_Internal_Storage_StorageMetadata_0;
		}

		// Token: 0x020017F5 RID: 6133
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramSiloStorage+<GetTargetOrientations>d__19")]
		public sealed class _GetTargetOrientations_d__19 : Il2CppSystem.Object
		{
			// Token: 0x06019718 RID: 104216 RVA: 0x005EE6B0 File Offset: 0x005EC8B0
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientations_d__19()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage>.NativeClassPtr, "<GetTargetOrientations>d__19");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, "<>1__state");
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, "<>2__current");
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, "<>4__this");
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, "source");
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, "<>3__source");
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695071);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695072);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695073);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695074);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695075);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695076);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695077);
				RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr, 100695078);
			}

			// Token: 0x06019719 RID: 104217 RVA: 0x005EE7F4 File Offset: 0x005EC9F4
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientations_d__19(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601971A RID: 104218 RVA: 0x005EE83C File Offset: 0x005ECA3C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601971B RID: 104219 RVA: 0x005EE870 File Offset: 0x005ECA70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325519, XrefRangeEnd = 325523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170081F9 RID: 33273
			// (get) Token: 0x0601971C RID: 104220 RVA: 0x005EE8AC File Offset: 0x005ECAAC
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x0601971D RID: 104221 RVA: 0x005EE8EC File Offset: 0x005ECAEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325523, XrefRangeEnd = 325528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170081FA RID: 33274
			// (get) Token: 0x0601971E RID: 104222 RVA: 0x005EE920 File Offset: 0x005ECB20
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601971F RID: 104223 RVA: 0x005EE960 File Offset: 0x005ECB60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325528, XrefRangeEnd = 325537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x06019720 RID: 104224 RVA: 0x005EE9A0 File Offset: 0x005ECBA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06019721 RID: 104225 RVA: 0x000D4980 File Offset: 0x000D2B80
			public _GetTargetOrientations_d__19(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081F3 RID: 33267
			// (get) Token: 0x06019722 RID: 104226 RVA: 0x005EE9E0 File Offset: 0x005ECBE0
			// (set) Token: 0x06019723 RID: 104227 RVA: 0x000D4989 File Offset: 0x000D2B89
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170081F4 RID: 33268
			// (get) Token: 0x06019724 RID: 104228 RVA: 0x005EEA08 File Offset: 0x005ECC08
			// (set) Token: 0x06019725 RID: 104229 RVA: 0x000D49A4 File Offset: 0x000D2BA4
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081F5 RID: 33269
			// (get) Token: 0x06019726 RID: 104230 RVA: 0x005EEA38 File Offset: 0x005ECC38
			// (set) Token: 0x06019727 RID: 104231 RVA: 0x000D49C3 File Offset: 0x000D2BC3
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170081F6 RID: 33270
			// (get) Token: 0x06019728 RID: 104232 RVA: 0x005EEA60 File Offset: 0x005ECC60
			// (set) Token: 0x06019729 RID: 104233 RVA: 0x000D49DE File Offset: 0x000D2BDE
			public unsafe RanchDroneSourceProgramSiloStorage __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramSiloStorage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081F7 RID: 33271
			// (get) Token: 0x0601972A RID: 104234 RVA: 0x005EEA90 File Offset: 0x005ECC90
			// (set) Token: 0x0601972B RID: 104235 RVA: 0x000D49FD File Offset: 0x000D2BFD
			public unsafe RanchMetadata.StorageMetadata source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.StorageMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081F8 RID: 33272
			// (get) Token: 0x0601972C RID: 104236 RVA: 0x005EEAC0 File Offset: 0x005ECCC0
			// (set) Token: 0x0601972D RID: 104237 RVA: 0x000D4A1C File Offset: 0x000D2C1C
			public unsafe RanchMetadata.StorageMetadata __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.StorageMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSiloStorage._GetTargetOrientations_d__19.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106FC RID: 67324
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040106FD RID: 67325
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040106FE RID: 67326
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040106FF RID: 67327
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010700 RID: 67328
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04010701 RID: 67329
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x04010702 RID: 67330
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010703 RID: 67331
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010704 RID: 67332
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010705 RID: 67333
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x04010706 RID: 67334
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010707 RID: 67335
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010708 RID: 67336
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x04010709 RID: 67337
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
