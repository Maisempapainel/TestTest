using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Drone.Cloud;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C05 RID: 3077
	public class ExplorerDroneProgram : Object
	{
		// Token: 0x0600FB79 RID: 64377 RVA: 0x004095B4 File Offset: 0x004077B4
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneProgram()
		{
			Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDroneProgram");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr);
			ExplorerDroneProgram.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_id");
			ExplorerDroneProgram.NativeFieldInfoPtr__director = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_director");
			ExplorerDroneProgram.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_stationModel");
			ExplorerDroneProgram.NativeFieldInfoPtr__droneCloudModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_droneCloudModel");
			ExplorerDroneProgram.NativeFieldInfoPtr__taskData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_taskData");
			ExplorerDroneProgram.NativeFieldInfoPtr__nearbyResourceCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_nearbyResourceCounts");
			ExplorerDroneProgram.NativeFieldInfoPtr__filteredResourceCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_filteredResourceCounts");
			ExplorerDroneProgram.NativeFieldInfoPtr__nextResourceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_nextResourceTime");
			ExplorerDroneProgram.NativeFieldInfoPtr__nextResourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_nextResourceType");
			ExplorerDroneProgram.NativeFieldInfoPtr__timeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "_timeDirector");
			ExplorerDroneProgram.NativeFieldInfoPtr__NextGatherDuration_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "<NextGatherDuration>k__BackingField");
			ExplorerDroneProgram.NativeFieldInfoPtr__State_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "<State>k__BackingField");
			ExplorerDroneProgram.NativeFieldInfoPtr_OnStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "OnStateChanged");
			ExplorerDroneProgram.NativeFieldInfoPtr_OnCollectionFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "OnCollectionFinished");
			ExplorerDroneProgram.NativeMethodInfoPtr_get_NextResourceTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694126);
			ExplorerDroneProgram.NativeMethodInfoPtr_get_NextGatherDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694127);
			ExplorerDroneProgram.NativeMethodInfoPtr_set_NextGatherDuration_Private_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694128);
			ExplorerDroneProgram.NativeMethodInfoPtr_get_State_Public_get_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694129);
			ExplorerDroneProgram.NativeMethodInfoPtr_set_State_Private_set_Void_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694130);
			ExplorerDroneProgram.NativeMethodInfoPtr_add_OnStateChanged_Public_add_Void_StateChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694131);
			ExplorerDroneProgram.NativeMethodInfoPtr_remove_OnStateChanged_Public_rem_Void_StateChanged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694132);
			ExplorerDroneProgram.NativeMethodInfoPtr_add_OnCollectionFinished_Public_add_Void_CollectionFinished_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694133);
			ExplorerDroneProgram.NativeMethodInfoPtr_remove_OnCollectionFinished_Public_rem_Void_CollectionFinished_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694134);
			ExplorerDroneProgram.NativeMethodInfoPtr__ctor_Private_Void_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694135);
			ExplorerDroneProgram.NativeMethodInfoPtr_CreateNew_Public_Static_ExplorerDroneProgram_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694136);
			ExplorerDroneProgram.NativeMethodInfoPtr_CreateFromSavedData_Public_Static_ExplorerDroneProgram_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_IdentifiableType_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694137);
			ExplorerDroneProgram.NativeMethodInfoPtr_SetNearbyResources_Public_Void_Dictionary_2_IdentifiableType_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694138);
			ExplorerDroneProgram.NativeMethodInfoPtr_TaskUpdated_Public_Void_DroneTaskData_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694139);
			ExplorerDroneProgram.NativeMethodInfoPtr_EnergyDepletionTimeChanged_Private_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694140);
			ExplorerDroneProgram.NativeMethodInfoPtr_PlanNextResource_Private_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694141);
			ExplorerDroneProgram.NativeMethodInfoPtr_SetNoProgram_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694142);
			ExplorerDroneProgram.NativeMethodInfoPtr_SetNoTarget_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694143);
			ExplorerDroneProgram.NativeMethodInfoPtr_SetState_Private_Void_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694144);
			ExplorerDroneProgram.NativeMethodInfoPtr_GetTaskTarget_Private_DroneTaskTarget_DroneTaskData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694145);
			ExplorerDroneProgram.NativeMethodInfoPtr_FilterResourceList_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694146);
			ExplorerDroneProgram.NativeMethodInfoPtr_Update_Public_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694147);
			ExplorerDroneProgram.NativeMethodInfoPtr_Pull_Public_Void_byref_IdentifiableType_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694148);
			ExplorerDroneProgram.NativeMethodInfoPtr_Push_Public_Void_IdentifiableType_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694149);
			ExplorerDroneProgram.NativeMethodInfoPtr__PlanNextResource_b__34_0_Private_Double_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, 100694150);
		}

		// Token: 0x1700513C RID: 20796
		// (get) Token: 0x0600FB7A RID: 64378 RVA: 0x004098F0 File Offset: 0x00407AF0
		public unsafe double NextResourceTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_get_NextResourceTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700513D RID: 20797
		// (get) Token: 0x0600FB7B RID: 64379 RVA: 0x0040992C File Offset: 0x00407B2C
		// (set) Token: 0x0600FB7C RID: 64380 RVA: 0x00409968 File Offset: 0x00407B68
		public unsafe double NextGatherDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_get_NextGatherDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_set_NextGatherDuration_Private_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700513E RID: 20798
		// (get) Token: 0x0600FB7D RID: 64381 RVA: 0x004099A8 File Offset: 0x00407BA8
		// (set) Token: 0x0600FB7E RID: 64382 RVA: 0x004099E4 File Offset: 0x00407BE4
		public unsafe IExplorerDroneInterface.ExplorerDroneState State
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_get_State_Public_get_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 109035, RefRangeEnd = 109045, XrefRangeStart = 109035, XrefRangeEnd = 109045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_set_State_Private_set_Void_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FB7F RID: 64383 RVA: 0x00409A24 File Offset: 0x00407C24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 319560, RefRangeEnd = 319562, XrefRangeStart = 319556, XrefRangeEnd = 319560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnStateChanged(ExplorerDroneProgram.StateChanged value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_add_OnStateChanged_Public_add_Void_StateChanged_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB80 RID: 64384 RVA: 0x00409A68 File Offset: 0x00407C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319562, XrefRangeEnd = 319566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnStateChanged(ExplorerDroneProgram.StateChanged value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_remove_OnStateChanged_Public_rem_Void_StateChanged_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB81 RID: 64385 RVA: 0x00409AAC File Offset: 0x00407CAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 319570, RefRangeEnd = 319572, XrefRangeStart = 319566, XrefRangeEnd = 319570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnCollectionFinished(ExplorerDroneProgram.CollectionFinished value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_add_OnCollectionFinished_Public_add_Void_CollectionFinished_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB82 RID: 64386 RVA: 0x00409AF0 File Offset: 0x00407CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319572, XrefRangeEnd = 319576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnCollectionFinished(ExplorerDroneProgram.CollectionFinished value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_remove_OnCollectionFinished_Public_rem_Void_CollectionFinished_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB83 RID: 64387 RVA: 0x00409B34 File Offset: 0x00407D34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 319595, RefRangeEnd = 319597, XrefRangeStart = 319576, XrefRangeEnd = 319595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneProgram(DroneDirector director, TimeDirector timeDirector, DroneStationGadgetModel stationModel, DroneTaskData taskData, Dictionary<IdentifiableType, int> nearbyResourceCounts) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResourceCounts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr__ctor_Private_Void_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB84 RID: 64388 RVA: 0x00409BCC File Offset: 0x00407DCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319611, RefRangeEnd = 319612, XrefRangeStart = 319597, XrefRangeEnd = 319611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExplorerDroneProgram CreateNew(DroneDirector director, TimeDirector timeDirector, DroneStationGadgetModel stationModel, DroneTaskData taskData, Dictionary<IdentifiableType, int> nearbyResourceCounts)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResourceCounts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_CreateNew_Public_Static_ExplorerDroneProgram_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneProgram>(intPtr3) : null;
		}

		// Token: 0x0600FB85 RID: 64389 RVA: 0x00409C5C File Offset: 0x00407E5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319631, RefRangeEnd = 319632, XrefRangeStart = 319612, XrefRangeEnd = 319631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExplorerDroneProgram CreateFromSavedData(DroneDirector director, TimeDirector timeDirector, DroneStationGadgetModel stationModel, DroneTaskData taskData, Dictionary<IdentifiableType, int> nearbyResourceCounts, IdentifiableType nextCollectingType, double nextCollectingTime)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResourceCounts);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nextCollectingType);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextCollectingTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_CreateFromSavedData_Public_Static_ExplorerDroneProgram_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_IdentifiableType_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneProgram>(intPtr3) : null;
		}

		// Token: 0x0600FB86 RID: 64390 RVA: 0x00409D0C File Offset: 0x00407F0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319642, RefRangeEnd = 319643, XrefRangeStart = 319632, XrefRangeEnd = 319642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNearbyResources(Dictionary<IdentifiableType, int> nearbyResourceCounts, double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nearbyResourceCounts);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_SetNearbyResources_Public_Void_Dictionary_2_IdentifiableType_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB87 RID: 64391 RVA: 0x00409D5C File Offset: 0x00407F5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319652, RefRangeEnd = 319653, XrefRangeStart = 319643, XrefRangeEnd = 319652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TaskUpdated(DroneTaskData newTaskData, double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newTaskData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_TaskUpdated_Public_Void_DroneTaskData_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB88 RID: 64392 RVA: 0x00409DAC File Offset: 0x00407FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319653, XrefRangeEnd = 319662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnergyDepletionTimeChanged(double oldDepletionTime, double newDepletionTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldDepletionTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newDepletionTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_EnergyDepletionTimeChanged_Private_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB89 RID: 64393 RVA: 0x00409DF8 File Offset: 0x00407FF8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 319692, RefRangeEnd = 319696, XrefRangeStart = 319662, XrefRangeEnd = 319692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PlanNextResource(double fromTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref fromTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_PlanNextResource_Private_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FB8A RID: 64394 RVA: 0x00409E44 File Offset: 0x00408044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319696, XrefRangeEnd = 319697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNoProgram()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_SetNoProgram_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB8B RID: 64395 RVA: 0x00409E78 File Offset: 0x00408078
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319707, RefRangeEnd = 319708, XrefRangeStart = 319697, XrefRangeEnd = 319707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNoTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_SetNoTarget_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB8C RID: 64396 RVA: 0x00409EAC File Offset: 0x004080AC
		[CallerCount(0)]
		public unsafe void SetState(IExplorerDroneInterface.ExplorerDroneState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_SetState_Private_Void_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB8D RID: 64397 RVA: 0x00409EEC File Offset: 0x004080EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 319713, RefRangeEnd = 319716, XrefRangeStart = 319708, XrefRangeEnd = 319713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskTarget GetTaskTarget(DroneTaskData task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_GetTaskTarget_Private_DroneTaskTarget_DroneTaskData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr3) : null;
		}

		// Token: 0x0600FB8E RID: 64398 RVA: 0x00409F3C File Offset: 0x0040813C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 319742, RefRangeEnd = 319745, XrefRangeStart = 319716, XrefRangeEnd = 319742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FilterResourceList()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_FilterResourceList_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB8F RID: 64399 RVA: 0x00409F70 File Offset: 0x00408170
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 319761, RefRangeEnd = 319762, XrefRangeStart = 319745, XrefRangeEnd = 319761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(double worldTime, double deltaWorldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref worldTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaWorldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_Update_Public_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB90 RID: 64400 RVA: 0x00409FBC File Offset: 0x004081BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319762, XrefRangeEnd = 319763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out IdentifiableType nextCollectingType, out double nextCollectingTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextCollectingTime;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_Pull_Public_Void_byref_IdentifiableType_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			nextCollectingType = ((intPtr4 == 0) ? null : new IdentifiableType(intPtr4));
		}

		// Token: 0x0600FB91 RID: 64401 RVA: 0x0040A01C File Offset: 0x0040821C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319763, XrefRangeEnd = 319768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(IdentifiableType nextCollectingType, double nextCollectingTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nextCollectingType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextCollectingTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr_Push_Public_Void_IdentifiableType_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FB92 RID: 64402 RVA: 0x0040A06C File Offset: 0x0040826C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319768, XrefRangeEnd = 319770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double _PlanNextResource_b__34_0(KeyValuePair<IdentifiableType, int> kvp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kvp));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.NativeMethodInfoPtr__PlanNextResource_b__34_0_Private_Double_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FB93 RID: 64403 RVA: 0x0008735A File Offset: 0x0008555A
		public ExplorerDroneProgram(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700512E RID: 20782
		// (get) Token: 0x0600FB94 RID: 64404 RVA: 0x0040A0C0 File Offset: 0x004082C0
		// (set) Token: 0x0600FB95 RID: 64405 RVA: 0x00087363 File Offset: 0x00085563
		public unsafe string _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700512F RID: 20783
		// (get) Token: 0x0600FB96 RID: 64406 RVA: 0x0040A0E8 File Offset: 0x004082E8
		// (set) Token: 0x0600FB97 RID: 64407 RVA: 0x00087382 File Offset: 0x00085582
		public unsafe DroneDirector _director
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__director);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__director), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005130 RID: 20784
		// (get) Token: 0x0600FB98 RID: 64408 RVA: 0x0040A118 File Offset: 0x00408318
		// (set) Token: 0x0600FB99 RID: 64409 RVA: 0x000873A1 File Offset: 0x000855A1
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005131 RID: 20785
		// (get) Token: 0x0600FB9A RID: 64410 RVA: 0x0040A148 File Offset: 0x00408348
		// (set) Token: 0x0600FB9B RID: 64411 RVA: 0x000873C0 File Offset: 0x000855C0
		public unsafe DroneCloudModel _droneCloudModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__droneCloudModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__droneCloudModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005132 RID: 20786
		// (get) Token: 0x0600FB9C RID: 64412 RVA: 0x0040A178 File Offset: 0x00408378
		// (set) Token: 0x0600FB9D RID: 64413 RVA: 0x000873DF File Offset: 0x000855DF
		public unsafe DroneTaskData _taskData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__taskData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__taskData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005133 RID: 20787
		// (get) Token: 0x0600FB9E RID: 64414 RVA: 0x0040A1A8 File Offset: 0x004083A8
		// (set) Token: 0x0600FB9F RID: 64415 RVA: 0x000873FE File Offset: 0x000855FE
		public unsafe Dictionary<IdentifiableType, int> _nearbyResourceCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__nearbyResourceCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__nearbyResourceCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005134 RID: 20788
		// (get) Token: 0x0600FBA0 RID: 64416 RVA: 0x0040A1D8 File Offset: 0x004083D8
		// (set) Token: 0x0600FBA1 RID: 64417 RVA: 0x0008741D File Offset: 0x0008561D
		public unsafe Dictionary<IdentifiableType, int> _filteredResourceCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__filteredResourceCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__filteredResourceCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005135 RID: 20789
		// (get) Token: 0x0600FBA2 RID: 64418 RVA: 0x0040A208 File Offset: 0x00408408
		// (set) Token: 0x0600FBA3 RID: 64419 RVA: 0x0008743C File Offset: 0x0008563C
		public unsafe double _nextResourceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__nextResourceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__nextResourceTime)) = value;
			}
		}

		// Token: 0x17005136 RID: 20790
		// (get) Token: 0x0600FBA4 RID: 64420 RVA: 0x0040A230 File Offset: 0x00408430
		// (set) Token: 0x0600FBA5 RID: 64421 RVA: 0x00087457 File Offset: 0x00085657
		public unsafe IdentifiableType _nextResourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__nextResourceType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__nextResourceType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005137 RID: 20791
		// (get) Token: 0x0600FBA6 RID: 64422 RVA: 0x0040A260 File Offset: 0x00408460
		// (set) Token: 0x0600FBA7 RID: 64423 RVA: 0x00087476 File Offset: 0x00085676
		public unsafe TimeDirector _timeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__timeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__timeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005138 RID: 20792
		// (get) Token: 0x0600FBA8 RID: 64424 RVA: 0x0040A290 File Offset: 0x00408490
		// (set) Token: 0x0600FBA9 RID: 64425 RVA: 0x00087495 File Offset: 0x00085695
		public unsafe double _NextGatherDuration_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__NextGatherDuration_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__NextGatherDuration_k__BackingField)) = value;
			}
		}

		// Token: 0x17005139 RID: 20793
		// (get) Token: 0x0600FBAA RID: 64426 RVA: 0x0040A2B8 File Offset: 0x004084B8
		// (set) Token: 0x0600FBAB RID: 64427 RVA: 0x000874B0 File Offset: 0x000856B0
		public unsafe IExplorerDroneInterface.ExplorerDroneState _State_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__State_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr__State_k__BackingField)) = value;
			}
		}

		// Token: 0x1700513A RID: 20794
		// (get) Token: 0x0600FBAC RID: 64428 RVA: 0x0040A2E0 File Offset: 0x004084E0
		// (set) Token: 0x0600FBAD RID: 64429 RVA: 0x000874CB File Offset: 0x000856CB
		public unsafe ExplorerDroneProgram.StateChanged OnStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr_OnStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneProgram.StateChanged>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr_OnStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700513B RID: 20795
		// (get) Token: 0x0600FBAE RID: 64430 RVA: 0x0040A310 File Offset: 0x00408510
		// (set) Token: 0x0600FBAF RID: 64431 RVA: 0x000874EA File Offset: 0x000856EA
		public unsafe ExplorerDroneProgram.CollectionFinished OnCollectionFinished
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr_OnCollectionFinished);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneProgram.CollectionFinished>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneProgram.NativeFieldInfoPtr_OnCollectionFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A343 RID: 41795
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x0400A344 RID: 41796
		private static readonly IntPtr NativeFieldInfoPtr__director;

		// Token: 0x0400A345 RID: 41797
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A346 RID: 41798
		private static readonly IntPtr NativeFieldInfoPtr__droneCloudModel;

		// Token: 0x0400A347 RID: 41799
		private static readonly IntPtr NativeFieldInfoPtr__taskData;

		// Token: 0x0400A348 RID: 41800
		private static readonly IntPtr NativeFieldInfoPtr__nearbyResourceCounts;

		// Token: 0x0400A349 RID: 41801
		private static readonly IntPtr NativeFieldInfoPtr__filteredResourceCounts;

		// Token: 0x0400A34A RID: 41802
		private static readonly IntPtr NativeFieldInfoPtr__nextResourceTime;

		// Token: 0x0400A34B RID: 41803
		private static readonly IntPtr NativeFieldInfoPtr__nextResourceType;

		// Token: 0x0400A34C RID: 41804
		private static readonly IntPtr NativeFieldInfoPtr__timeDirector;

		// Token: 0x0400A34D RID: 41805
		private static readonly IntPtr NativeFieldInfoPtr__NextGatherDuration_k__BackingField;

		// Token: 0x0400A34E RID: 41806
		private static readonly IntPtr NativeFieldInfoPtr__State_k__BackingField;

		// Token: 0x0400A34F RID: 41807
		private static readonly IntPtr NativeFieldInfoPtr_OnStateChanged;

		// Token: 0x0400A350 RID: 41808
		private static readonly IntPtr NativeFieldInfoPtr_OnCollectionFinished;

		// Token: 0x0400A351 RID: 41809
		private static readonly IntPtr NativeMethodInfoPtr_get_NextResourceTime_Public_get_Double_0;

		// Token: 0x0400A352 RID: 41810
		private static readonly IntPtr NativeMethodInfoPtr_get_NextGatherDuration_Public_get_Double_0;

		// Token: 0x0400A353 RID: 41811
		private static readonly IntPtr NativeMethodInfoPtr_set_NextGatherDuration_Private_set_Void_Double_0;

		// Token: 0x0400A354 RID: 41812
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_get_ExplorerDroneState_0;

		// Token: 0x0400A355 RID: 41813
		private static readonly IntPtr NativeMethodInfoPtr_set_State_Private_set_Void_ExplorerDroneState_0;

		// Token: 0x0400A356 RID: 41814
		private static readonly IntPtr NativeMethodInfoPtr_add_OnStateChanged_Public_add_Void_StateChanged_0;

		// Token: 0x0400A357 RID: 41815
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnStateChanged_Public_rem_Void_StateChanged_0;

		// Token: 0x0400A358 RID: 41816
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCollectionFinished_Public_add_Void_CollectionFinished_0;

		// Token: 0x0400A359 RID: 41817
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCollectionFinished_Public_rem_Void_CollectionFinished_0;

		// Token: 0x0400A35A RID: 41818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_0;

		// Token: 0x0400A35B RID: 41819
		private static readonly IntPtr NativeMethodInfoPtr_CreateNew_Public_Static_ExplorerDroneProgram_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_0;

		// Token: 0x0400A35C RID: 41820
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromSavedData_Public_Static_ExplorerDroneProgram_DroneDirector_TimeDirector_DroneStationGadgetModel_DroneTaskData_Dictionary_2_IdentifiableType_Int32_IdentifiableType_Double_0;

		// Token: 0x0400A35D RID: 41821
		private static readonly IntPtr NativeMethodInfoPtr_SetNearbyResources_Public_Void_Dictionary_2_IdentifiableType_Int32_Double_0;

		// Token: 0x0400A35E RID: 41822
		private static readonly IntPtr NativeMethodInfoPtr_TaskUpdated_Public_Void_DroneTaskData_Double_0;

		// Token: 0x0400A35F RID: 41823
		private static readonly IntPtr NativeMethodInfoPtr_EnergyDepletionTimeChanged_Private_Void_Double_Double_0;

		// Token: 0x0400A360 RID: 41824
		private static readonly IntPtr NativeMethodInfoPtr_PlanNextResource_Private_Boolean_Double_0;

		// Token: 0x0400A361 RID: 41825
		private static readonly IntPtr NativeMethodInfoPtr_SetNoProgram_Private_Void_0;

		// Token: 0x0400A362 RID: 41826
		private static readonly IntPtr NativeMethodInfoPtr_SetNoTarget_Private_Void_0;

		// Token: 0x0400A363 RID: 41827
		private static readonly IntPtr NativeMethodInfoPtr_SetState_Private_Void_ExplorerDroneState_0;

		// Token: 0x0400A364 RID: 41828
		private static readonly IntPtr NativeMethodInfoPtr_GetTaskTarget_Private_DroneTaskTarget_DroneTaskData_0;

		// Token: 0x0400A365 RID: 41829
		private static readonly IntPtr NativeMethodInfoPtr_FilterResourceList_Private_Void_0;

		// Token: 0x0400A366 RID: 41830
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_Double_Double_0;

		// Token: 0x0400A367 RID: 41831
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_IdentifiableType_byref_Double_0;

		// Token: 0x0400A368 RID: 41832
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_IdentifiableType_Double_0;

		// Token: 0x0400A369 RID: 41833
		private static readonly IntPtr NativeMethodInfoPtr__PlanNextResource_b__34_0_Private_Double_KeyValuePair_2_IdentifiableType_Int32_0;

		// Token: 0x02001792 RID: 6034
		public sealed class StateChanged : MulticastDelegate
		{
			// Token: 0x060193AB RID: 103339 RVA: 0x005E4400 File Offset: 0x005E2600
			// Note: this type is marked as 'beforefieldinit'.
			static StateChanged()
			{
				Il2CppClassPointerStore<ExplorerDroneProgram.StateChanged>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "StateChanged");
				ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.StateChanged>.NativeClassPtr, 100694151);
				ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.StateChanged>.NativeClassPtr, 100694152);
				ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ExplorerDroneState_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.StateChanged>.NativeClassPtr, 100694153);
				ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.StateChanged>.NativeClassPtr, 100694154);
			}

			// Token: 0x060193AC RID: 103340 RVA: 0x005E4474 File Offset: 0x005E2674
			[CallerCount(260)]
			[CachedScanResults(RefRangeStart = 92478, RefRangeEnd = 92738, XrefRangeStart = 92478, XrefRangeEnd = 92738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StateChanged(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneProgram.StateChanged>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193AD RID: 103341 RVA: 0x005E44D0 File Offset: 0x005E26D0
			[CallerCount(0)]
			public unsafe void Invoke(IExplorerDroneInterface.ExplorerDroneState state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ExplorerDroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193AE RID: 103342 RVA: 0x005E4510 File Offset: 0x005E2710
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319552, XrefRangeEnd = 319556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IExplorerDroneInterface.ExplorerDroneState state, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref state;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ExplorerDroneState_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060193AF RID: 103343 RVA: 0x005E4580 File Offset: 0x005E2780
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.StateChanged.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193B0 RID: 103344 RVA: 0x000D2F9A File Offset: 0x000D119A
			public StateChanged(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060193B1 RID: 103345 RVA: 0x000D2FA3 File Offset: 0x000D11A3
			public static implicit operator ExplorerDroneProgram.StateChanged(Action<IExplorerDroneInterface.ExplorerDroneState> A_0)
			{
				return DelegateSupport.ConvertDelegate<ExplorerDroneProgram.StateChanged>(A_0);
			}

			// Token: 0x060193B2 RID: 103346 RVA: 0x000D2FAB File Offset: 0x000D11AB
			public static ExplorerDroneProgram.StateChanged operator +(ExplorerDroneProgram.StateChanged A_0, ExplorerDroneProgram.StateChanged A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ExplorerDroneProgram.StateChanged>();
			}

			// Token: 0x060193B3 RID: 103347 RVA: 0x000D2FB9 File Offset: 0x000D11B9
			public static ExplorerDroneProgram.StateChanged operator -(ExplorerDroneProgram.StateChanged A_0, ExplorerDroneProgram.StateChanged A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ExplorerDroneProgram.StateChanged>();
				}
				return result;
			}

			// Token: 0x040104C7 RID: 66759
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040104C8 RID: 66760
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ExplorerDroneState_0;

			// Token: 0x040104C9 RID: 66761
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ExplorerDroneState_AsyncCallback_Object_0;

			// Token: 0x040104CA RID: 66762
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001793 RID: 6035
		public sealed class CollectionFinished : MulticastDelegate
		{
			// Token: 0x060193B4 RID: 103348 RVA: 0x005E45C4 File Offset: 0x005E27C4
			// Note: this type is marked as 'beforefieldinit'.
			static CollectionFinished()
			{
				Il2CppClassPointerStore<ExplorerDroneProgram.CollectionFinished>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneProgram>.NativeClassPtr, "CollectionFinished");
				ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.CollectionFinished>.NativeClassPtr, 100694155);
				ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.CollectionFinished>.NativeClassPtr, 100694156);
				ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.CollectionFinished>.NativeClassPtr, 100694157);
				ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneProgram.CollectionFinished>.NativeClassPtr, 100694158);
			}

			// Token: 0x060193B5 RID: 103349 RVA: 0x005E4638 File Offset: 0x005E2838
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CollectionFinished(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneProgram.CollectionFinished>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193B6 RID: 103350 RVA: 0x005E4694 File Offset: 0x005E2894
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193B7 RID: 103351 RVA: 0x005E46C8 File Offset: 0x005E28C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060193B8 RID: 103352 RVA: 0x005E472C File Offset: 0x005E292C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneProgram.CollectionFinished.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193B9 RID: 103353 RVA: 0x000D2FCA File Offset: 0x000D11CA
			public CollectionFinished(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060193BA RID: 103354 RVA: 0x000D2FD3 File Offset: 0x000D11D3
			public static implicit operator ExplorerDroneProgram.CollectionFinished(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<ExplorerDroneProgram.CollectionFinished>(A_0);
			}

			// Token: 0x060193BB RID: 103355 RVA: 0x000D2FDB File Offset: 0x000D11DB
			public static ExplorerDroneProgram.CollectionFinished operator +(ExplorerDroneProgram.CollectionFinished A_0, ExplorerDroneProgram.CollectionFinished A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ExplorerDroneProgram.CollectionFinished>();
			}

			// Token: 0x060193BC RID: 103356 RVA: 0x000D2FE9 File Offset: 0x000D11E9
			public static ExplorerDroneProgram.CollectionFinished operator -(ExplorerDroneProgram.CollectionFinished A_0, ExplorerDroneProgram.CollectionFinished A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ExplorerDroneProgram.CollectionFinished>();
				}
				return result;
			}

			// Token: 0x040104CB RID: 66763
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040104CC RID: 66764
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x040104CD RID: 66765
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x040104CE RID: 66766
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
