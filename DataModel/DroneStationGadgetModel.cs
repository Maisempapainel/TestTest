using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D11 RID: 3345
	public class DroneStationGadgetModel : GadgetModel
	{
		// Token: 0x06011362 RID: 70498 RVA: 0x00458F88 File Offset: 0x00457188
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationGadgetModel()
		{
			Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "DroneStationGadgetModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr);
			DroneStationGadgetModel.NativeFieldInfoPtr_MAX_ENERGY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "MAX_ENERGY");
			DroneStationGadgetModel.NativeFieldInfoPtr_ENERGY_ADD_THRESHOLD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "ENERGY_ADD_THRESHOLD");
			DroneStationGadgetModel.NativeFieldInfoPtr_ENERGY_OVERCHARGE_THRESH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "ENERGY_OVERCHARGE_THRESH");
			DroneStationGadgetModel.NativeFieldInfoPtr_EMPTY_THRESH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "EMPTY_THRESH");
			DroneStationGadgetModel.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_type");
			DroneStationGadgetModel.NativeFieldInfoPtr__energyDepleteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_energyDepleteTime");
			DroneStationGadgetModel.NativeFieldInfoPtr__isDroneAtStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_isDroneAtStation");
			DroneStationGadgetModel.NativeFieldInfoPtr__cloudPendingExtractionQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_cloudPendingExtractionQueue");
			DroneStationGadgetModel.NativeFieldInfoPtr__taskData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_taskData");
			DroneStationGadgetModel.NativeFieldInfoPtr__program = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_program");
			DroneStationGadgetModel.NativeFieldInfoPtr_Zones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "Zones");
			DroneStationGadgetModel.NativeFieldInfoPtr__Initialized_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "<Initialized>k__BackingField");
			DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramPush = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_pendingProgramPush");
			DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramCollectionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_pendingProgramCollectionTime");
			DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramCollectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, "_pendingProgramCollectionType");
			DroneStationGadgetModel.NativeMethodInfoPtr_get_TaskData_Public_get_DroneTaskData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100696998);
			DroneStationGadgetModel.NativeMethodInfoPtr_get_Program_Public_get_ExplorerDroneProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100696999);
			DroneStationGadgetModel.NativeMethodInfoPtr_get_Type_Public_get_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697000);
			DroneStationGadgetModel.NativeMethodInfoPtr_set_Type_Public_set_Void_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697001);
			DroneStationGadgetModel.NativeMethodInfoPtr_get_EnergyDepleteTime_Public_get_ObservableValue_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697002);
			DroneStationGadgetModel.NativeMethodInfoPtr_set_EnergyDepleteTime_Public_set_Void_ObservableValue_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697003);
			DroneStationGadgetModel.NativeMethodInfoPtr_get_IsDroneAtStation_Public_get_ObservableValue_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697004);
			DroneStationGadgetModel.NativeMethodInfoPtr_set_IsDroneAtStation_Public_set_Void_ObservableValue_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697005);
			DroneStationGadgetModel.NativeMethodInfoPtr_get_CloudPendingExtractionQueue_Public_get_Queue_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697006);
			DroneStationGadgetModel.NativeMethodInfoPtr_set_CloudPendingExtractionQueue_Public_set_Void_Queue_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697007);
			DroneStationGadgetModel.NativeMethodInfoPtr_get_Initialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697008);
			DroneStationGadgetModel.NativeMethodInfoPtr_set_Initialized_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697009);
			DroneStationGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697010);
			DroneStationGadgetModel.NativeMethodInfoPtr_InitializeForRancher_Public_Void_DroneDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697011);
			DroneStationGadgetModel.NativeMethodInfoPtr_InitializeForExplorer_Public_Void_DroneDirector_TimeDirector_Dictionary_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697012);
			DroneStationGadgetModel.NativeMethodInfoPtr_SetTaskData_Public_Void_DroneTaskData_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697013);
			DroneStationGadgetModel.NativeMethodInfoPtr_UpdateProgram_Public_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697014);
			DroneStationGadgetModel.NativeMethodInfoPtr_UpdateZones_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697015);
			DroneStationGadgetModel.NativeMethodInfoPtr_UpdateResources_Public_Void_Dictionary_2_IdentifiableType_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697016);
			DroneStationGadgetModel.NativeMethodInfoPtr_Push_Public_Void_Double_Boolean_SByte_List_1_Int32_List_1_Int32_DroneTaskData_Double_Int32_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697017);
			DroneStationGadgetModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_byref_Boolean_byref_SByte_byref_List_1_Int32_byref_List_1_Int32_byref_DroneTaskData_byref_Double_byref_Int32_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697018);
			DroneStationGadgetModel.NativeMethodInfoPtr_AddEnergy_Public_Void_TimeDirector_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697019);
			DroneStationGadgetModel.NativeMethodInfoPtr_SetEnergy_Public_Void_TimeDirector_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697020);
			DroneStationGadgetModel.NativeMethodInfoPtr_IsEnergyFull_Public_Boolean_TimeDirector_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697021);
			DroneStationGadgetModel.NativeMethodInfoPtr_IsEnergyEmpty_Public_Boolean_TimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697022);
			DroneStationGadgetModel.NativeMethodInfoPtr_WillEnergyBeEmptyAt_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697023);
			DroneStationGadgetModel.NativeMethodInfoPtr_GetEnergyDepleteTime_Public_Static_Double_TimeDirector_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697024);
			DroneStationGadgetModel.NativeMethodInfoPtr_GetCurrEnergy_Public_Single_TimeDirector_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697025);
			DroneStationGadgetModel.NativeMethodInfoPtr_GetEnergyAtTime_Public_Single_Double_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697026);
			DroneStationGadgetModel.NativeMethodInfoPtr_DepletionTimeToEnergy_Public_Static_Single_Double_Double_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr, 100697027);
		}

		// Token: 0x1700593A RID: 22842
		// (get) Token: 0x06011363 RID: 70499 RVA: 0x0045933C File Offset: 0x0045753C
		public unsafe DroneTaskData TaskData
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59708, RefRangeEnd = 59709, XrefRangeStart = 59708, XrefRangeEnd = 59709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_TaskData_Public_get_DroneTaskData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskData>(intPtr3) : null;
			}
		}

		// Token: 0x1700593B RID: 22843
		// (get) Token: 0x06011364 RID: 70500 RVA: 0x0045937C File Offset: 0x0045757C
		public unsafe ExplorerDroneProgram Program
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_Program_Public_get_ExplorerDroneProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneProgram>(intPtr3) : null;
			}
		}

		// Token: 0x1700593C RID: 22844
		// (get) Token: 0x06011365 RID: 70501 RVA: 0x004593BC File Offset: 0x004575BC
		// (set) Token: 0x06011366 RID: 70502 RVA: 0x004593F8 File Offset: 0x004575F8
		public unsafe DroneType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_Type_Public_get_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_set_Type_Public_set_Void_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700593D RID: 22845
		// (get) Token: 0x06011367 RID: 70503 RVA: 0x00459438 File Offset: 0x00457638
		// (set) Token: 0x06011368 RID: 70504 RVA: 0x00459478 File Offset: 0x00457678
		public unsafe ObservableValue<double> EnergyDepleteTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_EnergyDepleteTime_Public_get_ObservableValue_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<double>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_set_EnergyDepleteTime_Public_set_Void_ObservableValue_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700593E RID: 22846
		// (get) Token: 0x06011369 RID: 70505 RVA: 0x004594BC File Offset: 0x004576BC
		// (set) Token: 0x0601136A RID: 70506 RVA: 0x004594FC File Offset: 0x004576FC
		public unsafe ObservableValue<bool> IsDroneAtStation
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 49279, RefRangeEnd = 49286, XrefRangeStart = 49279, XrefRangeEnd = 49286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_IsDroneAtStation_Public_get_ObservableValue_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<bool>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_set_IsDroneAtStation_Public_set_Void_ObservableValue_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700593F RID: 22847
		// (get) Token: 0x0601136B RID: 70507 RVA: 0x00459540 File Offset: 0x00457740
		// (set) Token: 0x0601136C RID: 70508 RVA: 0x00459580 File Offset: 0x00457780
		public unsafe Queue<IdentifiableType> CloudPendingExtractionQueue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_CloudPendingExtractionQueue_Public_get_Queue_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_set_CloudPendingExtractionQueue_Public_set_Void_Queue_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005940 RID: 22848
		// (get) Token: 0x0601136D RID: 70509 RVA: 0x004595C4 File Offset: 0x004577C4
		// (set) Token: 0x0601136E RID: 70510 RVA: 0x00459600 File Offset: 0x00457800
		public unsafe bool Initialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_get_Initialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_set_Initialized_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0601136F RID: 70511 RVA: 0x00459640 File Offset: 0x00457840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344364, XrefRangeEnd = 344393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationGadgetModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationGadgetModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011370 RID: 70512 RVA: 0x004596C8 File Offset: 0x004578C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 344399, RefRangeEnd = 344402, XrefRangeStart = 344393, XrefRangeEnd = 344399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeForRancher(DroneDirector droneDirector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDirector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_InitializeForRancher_Public_Void_DroneDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011371 RID: 70513 RVA: 0x0045970C File Offset: 0x0045790C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 344413, RefRangeEnd = 344416, XrefRangeStart = 344402, XrefRangeEnd = 344413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeForExplorer(DroneDirector droneDirector, TimeDirector timeDirector, Dictionary<IdentifiableType, int> nearbyResourceCounts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDirector);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nearbyResourceCounts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_InitializeForExplorer_Public_Void_DroneDirector_TimeDirector_Dictionary_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011372 RID: 70514 RVA: 0x00459774 File Offset: 0x00457974
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344418, RefRangeEnd = 344420, XrefRangeStart = 344416, XrefRangeEnd = 344418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTaskData(DroneTaskData newData, double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_SetTaskData_Public_Void_DroneTaskData_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011373 RID: 70515 RVA: 0x004597C4 File Offset: 0x004579C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344422, RefRangeEnd = 344423, XrefRangeStart = 344420, XrefRangeEnd = 344422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateProgram(double worldTime, double deltaWorldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref worldTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaWorldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_UpdateProgram_Public_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011374 RID: 70516 RVA: 0x00459810 File Offset: 0x00457A10
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 344449, RefRangeEnd = 344455, XrefRangeStart = 344423, XrefRangeEnd = 344449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateZones(GameObject gadgetObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_UpdateZones_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011375 RID: 70517 RVA: 0x00459854 File Offset: 0x00457A54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344457, RefRangeEnd = 344459, XrefRangeStart = 344455, XrefRangeEnd = 344457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateResources(Dictionary<IdentifiableType, int> areaResources, double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(areaResources);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_UpdateResources_Public_Void_Dictionary_2_IdentifiableType_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011376 RID: 70518 RVA: 0x004598A4 File Offset: 0x00457AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344459, XrefRangeEnd = 344513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(double energyDepleteTime, bool isDroneAtStation, sbyte droneType, List<int> cloudPendingExtractionQueue, List<int> zones, DroneTaskData droneTaskData, double nextCollectingTime, int nextCollectingTypeId, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energyDepleteTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDroneAtStation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref droneType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cloudPendingExtractionQueue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zones);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneTaskData);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextCollectingTime;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextCollectingTypeId;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_Push_Public_Void_Double_Boolean_SByte_List_1_Int32_List_1_Int32_DroneTaskData_Double_Int32_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011377 RID: 70519 RVA: 0x00459968 File Offset: 0x00457B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344513, XrefRangeEnd = 344542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out double energyDepleteTime, out bool isDroneAtStation, out sbyte droneType, out List<int> cloudPendingExtractionQueue, out List<int> zones, out DroneTaskData taskData, out double nextCollectingTime, out int nextCollectingTypeId, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &energyDepleteTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isDroneAtStation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &droneType;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextCollectingTime;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextCollectingTypeId;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_byref_Boolean_byref_SByte_byref_List_1_Int32_byref_List_1_Int32_byref_DroneTaskData_byref_Double_byref_Int32_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			cloudPendingExtractionQueue = ((intPtr6 == 0) ? null : new List<int>(intPtr6));
			IntPtr intPtr7 = intPtr2;
			zones = ((intPtr7 == 0) ? null : new List<int>(intPtr7));
			IntPtr intPtr8 = intPtr3;
			taskData = ((intPtr8 == 0) ? null : new DroneTaskData(intPtr8));
		}

		// Token: 0x06011378 RID: 70520 RVA: 0x00459A60 File Offset: 0x00457C60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344548, RefRangeEnd = 344549, XrefRangeStart = 344542, XrefRangeEnd = 344548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddEnergy(TimeDirector timeDir, float energyDepletedPerHour, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_AddEnergy_Public_Void_TimeDirector_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011379 RID: 70521 RVA: 0x00459AC0 File Offset: 0x00457CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344549, XrefRangeEnd = 344554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEnergy(TimeDirector timeDir, float energyDepletedPerHour, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_SetEnergy_Public_Void_TimeDirector_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601137A RID: 70522 RVA: 0x00459B20 File Offset: 0x00457D20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344555, RefRangeEnd = 344556, XrefRangeStart = 344554, XrefRangeEnd = 344555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEnergyFull(TimeDirector timeDir, float energyDepletedPerHour)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_IsEnergyFull_Public_Boolean_TimeDirector_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601137B RID: 70523 RVA: 0x00459B7C File Offset: 0x00457D7C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 344557, RefRangeEnd = 344562, XrefRangeStart = 344556, XrefRangeEnd = 344557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEnergyEmpty(TimeDirector timeDir)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_IsEnergyEmpty_Public_Boolean_TimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601137C RID: 70524 RVA: 0x00459BCC File Offset: 0x00457DCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344563, RefRangeEnd = 344564, XrefRangeStart = 344562, XrefRangeEnd = 344563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WillEnergyBeEmptyAt(double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_WillEnergyBeEmptyAt_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601137D RID: 70525 RVA: 0x00459C18 File Offset: 0x00457E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344564, XrefRangeEnd = 344566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetEnergyDepleteTime(TimeDirector timeDir, float energyDepletedPerHour, float energyValue)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_GetEnergyDepleteTime_Public_Static_Double_TimeDirector_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601137E RID: 70526 RVA: 0x00459C78 File Offset: 0x00457E78
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 344567, RefRangeEnd = 344574, XrefRangeStart = 344566, XrefRangeEnd = 344567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetCurrEnergy(TimeDirector timeDir, float energyDepletedPerHour)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_GetCurrEnergy_Public_Single_TimeDirector_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601137F RID: 70527 RVA: 0x00459CD4 File Offset: 0x00457ED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344575, RefRangeEnd = 344577, XrefRangeStart = 344574, XrefRangeEnd = 344575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetEnergyAtTime(double currTime, float energyDepletedPerHour)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_GetEnergyAtTime_Public_Single_Double_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011380 RID: 70528 RVA: 0x00459D2C File Offset: 0x00457F2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344577, RefRangeEnd = 344579, XrefRangeStart = 344577, XrefRangeEnd = 344577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DepletionTimeToEnergy(double depletionTime, double worldTime, float energyDepletedPerHour)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref depletionTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyDepletedPerHour;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationGadgetModel.NativeMethodInfoPtr_DepletionTimeToEnergy_Public_Static_Single_Double_Double_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011381 RID: 70529 RVA: 0x00093DB7 File Offset: 0x00091FB7
		public DroneStationGadgetModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700592B RID: 22827
		// (get) Token: 0x06011382 RID: 70530 RVA: 0x00459D88 File Offset: 0x00457F88
		// (set) Token: 0x06011383 RID: 70531 RVA: 0x00093DC0 File Offset: 0x00091FC0
		public unsafe static float MAX_ENERGY
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationGadgetModel.NativeFieldInfoPtr_MAX_ENERGY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationGadgetModel.NativeFieldInfoPtr_MAX_ENERGY, (void*)(&value));
			}
		}

		// Token: 0x1700592C RID: 22828
		// (get) Token: 0x06011384 RID: 70532 RVA: 0x00459DA4 File Offset: 0x00457FA4
		// (set) Token: 0x06011385 RID: 70533 RVA: 0x00093DCE File Offset: 0x00091FCE
		public unsafe static float ENERGY_ADD_THRESHOLD
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationGadgetModel.NativeFieldInfoPtr_ENERGY_ADD_THRESHOLD, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationGadgetModel.NativeFieldInfoPtr_ENERGY_ADD_THRESHOLD, (void*)(&value));
			}
		}

		// Token: 0x1700592D RID: 22829
		// (get) Token: 0x06011386 RID: 70534 RVA: 0x00459DC0 File Offset: 0x00457FC0
		// (set) Token: 0x06011387 RID: 70535 RVA: 0x00093DDC File Offset: 0x00091FDC
		public unsafe static float ENERGY_OVERCHARGE_THRESH
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationGadgetModel.NativeFieldInfoPtr_ENERGY_OVERCHARGE_THRESH, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationGadgetModel.NativeFieldInfoPtr_ENERGY_OVERCHARGE_THRESH, (void*)(&value));
			}
		}

		// Token: 0x1700592E RID: 22830
		// (get) Token: 0x06011388 RID: 70536 RVA: 0x00459DDC File Offset: 0x00457FDC
		// (set) Token: 0x06011389 RID: 70537 RVA: 0x00093DEA File Offset: 0x00091FEA
		public unsafe static float EMPTY_THRESH
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationGadgetModel.NativeFieldInfoPtr_EMPTY_THRESH, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationGadgetModel.NativeFieldInfoPtr_EMPTY_THRESH, (void*)(&value));
			}
		}

		// Token: 0x1700592F RID: 22831
		// (get) Token: 0x0601138A RID: 70538 RVA: 0x00459DF8 File Offset: 0x00457FF8
		// (set) Token: 0x0601138B RID: 70539 RVA: 0x00093DF8 File Offset: 0x00091FF8
		public unsafe DroneType _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x17005930 RID: 22832
		// (get) Token: 0x0601138C RID: 70540 RVA: 0x00459E20 File Offset: 0x00458020
		// (set) Token: 0x0601138D RID: 70541 RVA: 0x00093E13 File Offset: 0x00092013
		public unsafe ObservableValue<double> _energyDepleteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__energyDepleteTime);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__energyDepleteTime), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005931 RID: 22833
		// (get) Token: 0x0601138E RID: 70542 RVA: 0x00459E50 File Offset: 0x00458050
		// (set) Token: 0x0601138F RID: 70543 RVA: 0x00093E32 File Offset: 0x00092032
		public unsafe ObservableValue<bool> _isDroneAtStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__isDroneAtStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__isDroneAtStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005932 RID: 22834
		// (get) Token: 0x06011390 RID: 70544 RVA: 0x00459E80 File Offset: 0x00458080
		// (set) Token: 0x06011391 RID: 70545 RVA: 0x00093E51 File Offset: 0x00092051
		public unsafe Queue<IdentifiableType> _cloudPendingExtractionQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__cloudPendingExtractionQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__cloudPendingExtractionQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005933 RID: 22835
		// (get) Token: 0x06011392 RID: 70546 RVA: 0x00459EB0 File Offset: 0x004580B0
		// (set) Token: 0x06011393 RID: 70547 RVA: 0x00093E70 File Offset: 0x00092070
		public unsafe DroneTaskData _taskData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__taskData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__taskData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005934 RID: 22836
		// (get) Token: 0x06011394 RID: 70548 RVA: 0x00459EE0 File Offset: 0x004580E0
		// (set) Token: 0x06011395 RID: 70549 RVA: 0x00093E8F File Offset: 0x0009208F
		public unsafe ExplorerDroneProgram _program
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__program);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneProgram>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__program), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005935 RID: 22837
		// (get) Token: 0x06011396 RID: 70550 RVA: 0x00459F10 File Offset: 0x00458110
		// (set) Token: 0x06011397 RID: 70551 RVA: 0x00093EAE File Offset: 0x000920AE
		public unsafe List<ZoneDefinition> Zones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr_Zones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ZoneDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr_Zones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005936 RID: 22838
		// (get) Token: 0x06011398 RID: 70552 RVA: 0x00459F40 File Offset: 0x00458140
		// (set) Token: 0x06011399 RID: 70553 RVA: 0x00093ECD File Offset: 0x000920CD
		public unsafe bool _Initialized_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__Initialized_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__Initialized_k__BackingField)) = value;
			}
		}

		// Token: 0x17005937 RID: 22839
		// (get) Token: 0x0601139A RID: 70554 RVA: 0x00459F68 File Offset: 0x00458168
		// (set) Token: 0x0601139B RID: 70555 RVA: 0x00093EE8 File Offset: 0x000920E8
		public unsafe bool _pendingProgramPush
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramPush);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramPush)) = value;
			}
		}

		// Token: 0x17005938 RID: 22840
		// (get) Token: 0x0601139C RID: 70556 RVA: 0x00459F90 File Offset: 0x00458190
		// (set) Token: 0x0601139D RID: 70557 RVA: 0x00093F03 File Offset: 0x00092103
		public unsafe double _pendingProgramCollectionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramCollectionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramCollectionTime)) = value;
			}
		}

		// Token: 0x17005939 RID: 22841
		// (get) Token: 0x0601139E RID: 70558 RVA: 0x00459FB8 File Offset: 0x004581B8
		// (set) Token: 0x0601139F RID: 70559 RVA: 0x00093F1E File Offset: 0x0009211E
		public unsafe IdentifiableType _pendingProgramCollectionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramCollectionType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationGadgetModel.NativeFieldInfoPtr__pendingProgramCollectionType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B2A1 RID: 45729
		private static readonly IntPtr NativeFieldInfoPtr_MAX_ENERGY;

		// Token: 0x0400B2A2 RID: 45730
		private static readonly IntPtr NativeFieldInfoPtr_ENERGY_ADD_THRESHOLD;

		// Token: 0x0400B2A3 RID: 45731
		private static readonly IntPtr NativeFieldInfoPtr_ENERGY_OVERCHARGE_THRESH;

		// Token: 0x0400B2A4 RID: 45732
		private static readonly IntPtr NativeFieldInfoPtr_EMPTY_THRESH;

		// Token: 0x0400B2A5 RID: 45733
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x0400B2A6 RID: 45734
		private static readonly IntPtr NativeFieldInfoPtr__energyDepleteTime;

		// Token: 0x0400B2A7 RID: 45735
		private static readonly IntPtr NativeFieldInfoPtr__isDroneAtStation;

		// Token: 0x0400B2A8 RID: 45736
		private static readonly IntPtr NativeFieldInfoPtr__cloudPendingExtractionQueue;

		// Token: 0x0400B2A9 RID: 45737
		private static readonly IntPtr NativeFieldInfoPtr__taskData;

		// Token: 0x0400B2AA RID: 45738
		private static readonly IntPtr NativeFieldInfoPtr__program;

		// Token: 0x0400B2AB RID: 45739
		private static readonly IntPtr NativeFieldInfoPtr_Zones;

		// Token: 0x0400B2AC RID: 45740
		private static readonly IntPtr NativeFieldInfoPtr__Initialized_k__BackingField;

		// Token: 0x0400B2AD RID: 45741
		private static readonly IntPtr NativeFieldInfoPtr__pendingProgramPush;

		// Token: 0x0400B2AE RID: 45742
		private static readonly IntPtr NativeFieldInfoPtr__pendingProgramCollectionTime;

		// Token: 0x0400B2AF RID: 45743
		private static readonly IntPtr NativeFieldInfoPtr__pendingProgramCollectionType;

		// Token: 0x0400B2B0 RID: 45744
		private static readonly IntPtr NativeMethodInfoPtr_get_TaskData_Public_get_DroneTaskData_0;

		// Token: 0x0400B2B1 RID: 45745
		private static readonly IntPtr NativeMethodInfoPtr_get_Program_Public_get_ExplorerDroneProgram_0;

		// Token: 0x0400B2B2 RID: 45746
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_DroneType_0;

		// Token: 0x0400B2B3 RID: 45747
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Public_set_Void_DroneType_0;

		// Token: 0x0400B2B4 RID: 45748
		private static readonly IntPtr NativeMethodInfoPtr_get_EnergyDepleteTime_Public_get_ObservableValue_1_Double_0;

		// Token: 0x0400B2B5 RID: 45749
		private static readonly IntPtr NativeMethodInfoPtr_set_EnergyDepleteTime_Public_set_Void_ObservableValue_1_Double_0;

		// Token: 0x0400B2B6 RID: 45750
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDroneAtStation_Public_get_ObservableValue_1_Boolean_0;

		// Token: 0x0400B2B7 RID: 45751
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDroneAtStation_Public_set_Void_ObservableValue_1_Boolean_0;

		// Token: 0x0400B2B8 RID: 45752
		private static readonly IntPtr NativeMethodInfoPtr_get_CloudPendingExtractionQueue_Public_get_Queue_1_IdentifiableType_0;

		// Token: 0x0400B2B9 RID: 45753
		private static readonly IntPtr NativeMethodInfoPtr_set_CloudPendingExtractionQueue_Public_set_Void_Queue_1_IdentifiableType_0;

		// Token: 0x0400B2BA RID: 45754
		private static readonly IntPtr NativeMethodInfoPtr_get_Initialized_Public_get_Boolean_0;

		// Token: 0x0400B2BB RID: 45755
		private static readonly IntPtr NativeMethodInfoPtr_set_Initialized_Private_set_Void_Boolean_0;

		// Token: 0x0400B2BC RID: 45756
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B2BD RID: 45757
		private static readonly IntPtr NativeMethodInfoPtr_InitializeForRancher_Public_Void_DroneDirector_0;

		// Token: 0x0400B2BE RID: 45758
		private static readonly IntPtr NativeMethodInfoPtr_InitializeForExplorer_Public_Void_DroneDirector_TimeDirector_Dictionary_2_IdentifiableType_Int32_0;

		// Token: 0x0400B2BF RID: 45759
		private static readonly IntPtr NativeMethodInfoPtr_SetTaskData_Public_Void_DroneTaskData_Double_0;

		// Token: 0x0400B2C0 RID: 45760
		private static readonly IntPtr NativeMethodInfoPtr_UpdateProgram_Public_Void_Double_Double_0;

		// Token: 0x0400B2C1 RID: 45761
		private static readonly IntPtr NativeMethodInfoPtr_UpdateZones_Public_Void_GameObject_0;

		// Token: 0x0400B2C2 RID: 45762
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResources_Public_Void_Dictionary_2_IdentifiableType_Int32_Double_0;

		// Token: 0x0400B2C3 RID: 45763
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Double_Boolean_SByte_List_1_Int32_List_1_Int32_DroneTaskData_Double_Int32_ILoadReferenceTranslation_0;

		// Token: 0x0400B2C4 RID: 45764
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Double_byref_Boolean_byref_SByte_byref_List_1_Int32_byref_List_1_Int32_byref_DroneTaskData_byref_Double_byref_Int32_ISaveReferenceTranslation_0;

		// Token: 0x0400B2C5 RID: 45765
		private static readonly IntPtr NativeMethodInfoPtr_AddEnergy_Public_Void_TimeDirector_Single_Single_0;

		// Token: 0x0400B2C6 RID: 45766
		private static readonly IntPtr NativeMethodInfoPtr_SetEnergy_Public_Void_TimeDirector_Single_Single_0;

		// Token: 0x0400B2C7 RID: 45767
		private static readonly IntPtr NativeMethodInfoPtr_IsEnergyFull_Public_Boolean_TimeDirector_Single_0;

		// Token: 0x0400B2C8 RID: 45768
		private static readonly IntPtr NativeMethodInfoPtr_IsEnergyEmpty_Public_Boolean_TimeDirector_0;

		// Token: 0x0400B2C9 RID: 45769
		private static readonly IntPtr NativeMethodInfoPtr_WillEnergyBeEmptyAt_Public_Boolean_Double_0;

		// Token: 0x0400B2CA RID: 45770
		private static readonly IntPtr NativeMethodInfoPtr_GetEnergyDepleteTime_Public_Static_Double_TimeDirector_Single_Single_0;

		// Token: 0x0400B2CB RID: 45771
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrEnergy_Public_Single_TimeDirector_Single_0;

		// Token: 0x0400B2CC RID: 45772
		private static readonly IntPtr NativeMethodInfoPtr_GetEnergyAtTime_Public_Single_Double_Single_0;

		// Token: 0x0400B2CD RID: 45773
		private static readonly IntPtr NativeMethodInfoPtr_DepletionTimeToEnergy_Public_Static_Single_Double_Double_Single_0;
	}
}
