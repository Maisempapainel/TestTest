using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x0200089E RID: 2206
	public class DroneProgramViewModel : Object
	{
		// Token: 0x0600B310 RID: 45840 RVA: 0x00322454 File Offset: 0x00320654
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramViewModel()
		{
			Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr);
			DroneProgramViewModel.NativeFieldInfoPtr_ProgramChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "ProgramChanged");
			DroneProgramViewModel.NativeFieldInfoPtr_SelectionsApplied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "SelectionsApplied");
			DroneProgramViewModel.NativeFieldInfoPtr__taskAssignable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_taskAssignable");
			DroneProgramViewModel.NativeFieldInfoPtr__taskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_taskConfig");
			DroneProgramViewModel.NativeFieldInfoPtr__definitionSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_definitionSource");
			DroneProgramViewModel.NativeFieldInfoPtr__station = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_station");
			DroneProgramViewModel.NativeFieldInfoPtr__timeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_timeDirector");
			DroneProgramViewModel.NativeFieldInfoPtr__droneDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_droneDirector");
			DroneProgramViewModel.NativeFieldInfoPtr__targetToAcquire = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_targetToAcquire");
			DroneProgramViewModel.NativeFieldInfoPtr__sourceOfTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_sourceOfTarget");
			DroneProgramViewModel.NativeFieldInfoPtr__destinationForTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_destinationForTarget");
			DroneProgramViewModel.NativeFieldInfoPtr__requestApplySelections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "_requestApplySelections");
			DroneProgramViewModel.NativeMethodInfoPtr_add_ProgramChanged_Public_add_Void_Action_1_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685256);
			DroneProgramViewModel.NativeMethodInfoPtr_remove_ProgramChanged_Public_rem_Void_Action_1_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685257);
			DroneProgramViewModel.NativeMethodInfoPtr_add_SelectionsApplied_Public_add_Void_Action_1_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685258);
			DroneProgramViewModel.NativeMethodInfoPtr_remove_SelectionsApplied_Public_rem_Void_Action_1_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685259);
			DroneProgramViewModel.NativeMethodInfoPtr_get_DroneTaskAssignable_Public_get_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685260);
			DroneProgramViewModel.NativeMethodInfoPtr_get_DroneType_Public_get_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685261);
			DroneProgramViewModel.NativeMethodInfoPtr_get_TargetToAcquire_Public_get_DroneProgramTargetViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685262);
			DroneProgramViewModel.NativeMethodInfoPtr_get_SourceOfTarget_Public_get_DroneProgramSourceViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685263);
			DroneProgramViewModel.NativeMethodInfoPtr_get_DestinationForTarget_Public_get_DroneProgramDestinationViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685264);
			DroneProgramViewModel.NativeMethodInfoPtr_get_SceneGroup_Public_get_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685265);
			DroneProgramViewModel.NativeMethodInfoPtr_get_StationGadgetModel_Public_get_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685266);
			DroneProgramViewModel.NativeMethodInfoPtr_get_FirstZone_Public_get_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685267);
			DroneProgramViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_Func_2_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685268);
			DroneProgramViewModel.NativeMethodInfoPtr_HasAnyChanges_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685269);
			DroneProgramViewModel.NativeMethodInfoPtr_HasAnyValuesNotNone_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685270);
			DroneProgramViewModel.NativeMethodInfoPtr_RequestApplySelections_Public_Boolean_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685271);
			DroneProgramViewModel.NativeMethodInfoPtr_CheckCurrentAppliedProgramIsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685272);
			DroneProgramViewModel.NativeMethodInfoPtr_CheckCurrentSelectedProgramIsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685273);
			DroneProgramViewModel.NativeMethodInfoPtr_ApplySelections_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685274);
			DroneProgramViewModel.NativeMethodInfoPtr_GetFuelLevel_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685275);
			DroneProgramViewModel.NativeMethodInfoPtr_IsNull_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685276);
			DroneProgramViewModel.NativeMethodInfoPtr_GatherTargetOptions_Private_List_1_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685277);
			DroneProgramViewModel.NativeMethodInfoPtr_GatherSourceOptions_Private_List_1_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685278);
			DroneProgramViewModel.NativeMethodInfoPtr_GatherDestinationOptions_Private_List_1_DroneDestinationOptionEntry_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685279);
			DroneProgramViewModel.NativeMethodInfoPtr_RevertChangesToLastAppliedProgram_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685280);
			DroneProgramViewModel.NativeMethodInfoPtr_ClearAllOptions_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685281);
			DroneProgramViewModel.NativeMethodInfoPtr_BindToSubViewModelEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685282);
			DroneProgramViewModel.NativeMethodInfoPtr_UnbindFromSubViewModelEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685283);
			DroneProgramViewModel.NativeMethodInfoPtr_GetTaskTargetFromStation_Private_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685284);
			DroneProgramViewModel.NativeMethodInfoPtr_DoesDroneHoldDifferentCargoFromCurrentSelection_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685285);
			DroneProgramViewModel.NativeMethodInfoPtr_DoesDroneHoldAnyCargo_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685286);
			DroneProgramViewModel.NativeMethodInfoPtr_DoesDroneHoldDifferentCargo_Public_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685287);
			DroneProgramViewModel.NativeMethodInfoPtr_MakeTaskSourceNone_Private_Static_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685288);
			DroneProgramViewModel.NativeMethodInfoPtr_MakeTaskSinkNone_Private_Static_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685289);
			DroneProgramViewModel.NativeMethodInfoPtr_TryFindSourceProgram_Private_DroneTaskSource_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685290);
			DroneProgramViewModel.NativeMethodInfoPtr_TryFindSinkProgram_Private_DroneTaskSink_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685291);
			DroneProgramViewModel.NativeMethodInfoPtr_NotifyProgramChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685292);
			DroneProgramViewModel.NativeMethodInfoPtr_HandleDestinationChanged_Private_Void_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685293);
			DroneProgramViewModel.NativeMethodInfoPtr_HandleSourceChanged_Private_Void_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685294);
			DroneProgramViewModel.NativeMethodInfoPtr_HandleTargetChanged_Private_Void_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685295);
			DroneProgramViewModel.NativeMethodInfoPtr_EnsureSourceIsValid_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685296);
			DroneProgramViewModel.NativeMethodInfoPtr_EnsureSinkIsValid_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685297);
			DroneProgramViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneProgramViewModel_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, 100685298);
		}

		// Token: 0x0600B311 RID: 45841 RVA: 0x003228D0 File Offset: 0x00320AD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227461, XrefRangeEnd = 227466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ProgramChanged(Action<DroneProgramViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_add_ProgramChanged_Public_add_Void_Action_1_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B312 RID: 45842 RVA: 0x00322914 File Offset: 0x00320B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227466, XrefRangeEnd = 227471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ProgramChanged(Action<DroneProgramViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_remove_ProgramChanged_Public_rem_Void_Action_1_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B313 RID: 45843 RVA: 0x00322958 File Offset: 0x00320B58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227476, RefRangeEnd = 227479, XrefRangeStart = 227471, XrefRangeEnd = 227476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SelectionsApplied(Action<DroneProgramViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_add_SelectionsApplied_Public_add_Void_Action_1_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B314 RID: 45844 RVA: 0x0032299C File Offset: 0x00320B9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227484, RefRangeEnd = 227487, XrefRangeStart = 227479, XrefRangeEnd = 227484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SelectionsApplied(Action<DroneProgramViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_remove_SelectionsApplied_Public_rem_Void_Action_1_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003845 RID: 14405
		// (get) Token: 0x0600B315 RID: 45845 RVA: 0x003229E0 File Offset: 0x00320BE0
		public unsafe IDroneTaskAssignable DroneTaskAssignable
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_DroneTaskAssignable_Public_get_IDroneTaskAssignable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneTaskAssignable>(intPtr3) : null;
			}
		}

		// Token: 0x17003846 RID: 14406
		// (get) Token: 0x0600B316 RID: 45846 RVA: 0x00322A20 File Offset: 0x00320C20
		public unsafe DroneType DroneType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227487, XrefRangeEnd = 227490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_DroneType_Public_get_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17003847 RID: 14407
		// (get) Token: 0x0600B317 RID: 45847 RVA: 0x00322A5C File Offset: 0x00320C5C
		public unsafe DroneProgramTargetViewModel TargetToAcquire
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_TargetToAcquire_Public_get_DroneProgramTargetViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneProgramTargetViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x17003848 RID: 14408
		// (get) Token: 0x0600B318 RID: 45848 RVA: 0x00322A9C File Offset: 0x00320C9C
		public unsafe DroneProgramSourceViewModel SourceOfTarget
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_SourceOfTarget_Public_get_DroneProgramSourceViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneProgramSourceViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x17003849 RID: 14409
		// (get) Token: 0x0600B319 RID: 45849 RVA: 0x00322ADC File Offset: 0x00320CDC
		public unsafe DroneProgramDestinationViewModel DestinationForTarget
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_DestinationForTarget_Public_get_DroneProgramDestinationViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneProgramDestinationViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x1700384A RID: 14410
		// (get) Token: 0x0600B31A RID: 45850 RVA: 0x00322B1C File Offset: 0x00320D1C
		public unsafe SceneGroup SceneGroup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_SceneGroup_Public_get_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
			}
		}

		// Token: 0x1700384B RID: 14411
		// (get) Token: 0x0600B31B RID: 45851 RVA: 0x00322B5C File Offset: 0x00320D5C
		public unsafe DroneStationGadgetModel StationGadgetModel
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_StationGadgetModel_Public_get_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr3) : null;
			}
		}

		// Token: 0x1700384C RID: 14412
		// (get) Token: 0x0600B31C RID: 45852 RVA: 0x00322B9C File Offset: 0x00320D9C
		public unsafe ZoneDefinition FirstZone
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227490, XrefRangeEnd = 227494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_get_FirstZone_Public_get_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x0600B31D RID: 45853 RVA: 0x00322BDC File Offset: 0x00320DDC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 227592, RefRangeEnd = 227597, XrefRangeStart = 227494, XrefRangeEnd = 227592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramViewModel(IDroneTaskAssignable droneTaskAssignable, DroneTaskConfig taskConfig, IDroneUIDefinitionSource definitionSource, Func<Action, bool> requestApply) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneTaskAssignable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(definitionSource);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestApply);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_Func_2_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B31E RID: 45854 RVA: 0x00322C60 File Offset: 0x00320E60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 227600, RefRangeEnd = 227601, XrefRangeStart = 227597, XrefRangeEnd = 227600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAnyChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_HasAnyChanges_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B31F RID: 45855 RVA: 0x00322C9C File Offset: 0x00320E9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227607, RefRangeEnd = 227610, XrefRangeStart = 227601, XrefRangeEnd = 227607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAnyValuesNotNone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_HasAnyValuesNotNone_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B320 RID: 45856 RVA: 0x00322CD8 File Offset: 0x00320ED8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 227622, RefRangeEnd = 227626, XrefRangeStart = 227610, XrefRangeEnd = 227622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequestApplySelections(Action additionalCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(additionalCallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_RequestApplySelections_Public_Boolean_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B321 RID: 45857 RVA: 0x00322D28 File Offset: 0x00320F28
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 227632, RefRangeEnd = 227636, XrefRangeStart = 227626, XrefRangeEnd = 227632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCurrentAppliedProgramIsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_CheckCurrentAppliedProgramIsValid_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B322 RID: 45858 RVA: 0x00322D64 File Offset: 0x00320F64
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 227642, RefRangeEnd = 227647, XrefRangeStart = 227636, XrefRangeEnd = 227642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCurrentSelectedProgramIsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_CheckCurrentSelectedProgramIsValid_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B323 RID: 45859 RVA: 0x00322DA0 File Offset: 0x00320FA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 227659, RefRangeEnd = 227660, XrefRangeStart = 227647, XrefRangeEnd = 227659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySelections()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_ApplySelections_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B324 RID: 45860 RVA: 0x00322DD4 File Offset: 0x00320FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227660, XrefRangeEnd = 227662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetFuelLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_GetFuelLevel_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B325 RID: 45861 RVA: 0x00322E10 File Offset: 0x00321010
		[CallerCount(0)]
		public unsafe static bool IsNull(Object obj)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_IsNull_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B326 RID: 45862 RVA: 0x00322E54 File Offset: 0x00321054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227708, RefRangeEnd = 227710, XrefRangeStart = 227662, XrefRangeEnd = 227708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneTargetOptionEntry> GatherTargetOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_GatherTargetOptions_Private_List_1_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneTargetOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B327 RID: 45863 RVA: 0x00322E94 File Offset: 0x00321094
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 227757, RefRangeEnd = 227762, XrefRangeStart = 227710, XrefRangeEnd = 227757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneSourceOptionEntry> GatherSourceOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_GatherSourceOptions_Private_List_1_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneSourceOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B328 RID: 45864 RVA: 0x00322ED4 File Offset: 0x003210D4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 227809, RefRangeEnd = 227815, XrefRangeStart = 227762, XrefRangeEnd = 227809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DroneDestinationOptionEntry> GatherDestinationOptions(DroneTaskSourceType taskSourceType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref taskSourceType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_GatherDestinationOptions_Private_List_1_DroneDestinationOptionEntry_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DroneDestinationOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B329 RID: 45865 RVA: 0x00322F20 File Offset: 0x00321120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227815, XrefRangeEnd = 227898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RevertChangesToLastAppliedProgram()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_RevertChangesToLastAppliedProgram_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B32A RID: 45866 RVA: 0x00322F5C File Offset: 0x0032115C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 227939, RefRangeEnd = 227940, XrefRangeStart = 227898, XrefRangeEnd = 227939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ClearAllOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_ClearAllOptions_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B32B RID: 45867 RVA: 0x00322F98 File Offset: 0x00321198
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227960, RefRangeEnd = 227963, XrefRangeStart = 227940, XrefRangeEnd = 227960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindToSubViewModelEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_BindToSubViewModelEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B32C RID: 45868 RVA: 0x00322FCC File Offset: 0x003211CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227983, RefRangeEnd = 227985, XrefRangeStart = 227963, XrefRangeEnd = 227983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindFromSubViewModelEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_UnbindFromSubViewModelEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B32D RID: 45869 RVA: 0x00323000 File Offset: 0x00321200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227985, XrefRangeEnd = 227993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskTarget GetTaskTargetFromStation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_GetTaskTargetFromStation_Private_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr3) : null;
		}

		// Token: 0x0600B32E RID: 45870 RVA: 0x00323040 File Offset: 0x00321240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227993, XrefRangeEnd = 227996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesDroneHoldDifferentCargoFromCurrentSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_DoesDroneHoldDifferentCargoFromCurrentSelection_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B32F RID: 45871 RVA: 0x0032307C File Offset: 0x0032127C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227996, XrefRangeEnd = 227999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesDroneHoldAnyCargo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_DoesDroneHoldAnyCargo_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B330 RID: 45872 RVA: 0x003230B8 File Offset: 0x003212B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 228006, RefRangeEnd = 228010, XrefRangeStart = 227999, XrefRangeEnd = 228006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesDroneHoldDifferentCargo(DroneTaskTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_DoesDroneHoldDifferentCargo_Public_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B331 RID: 45873 RVA: 0x00323108 File Offset: 0x00321308
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 228017, RefRangeEnd = 228020, XrefRangeStart = 228010, XrefRangeEnd = 228017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneTaskSource MakeTaskSourceNone()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_MakeTaskSourceNone_Private_Static_DroneTaskSource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr3) : null;
		}

		// Token: 0x0600B332 RID: 45874 RVA: 0x0032313C File Offset: 0x0032133C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 228027, RefRangeEnd = 228030, XrefRangeStart = 228020, XrefRangeEnd = 228027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneTaskSink MakeTaskSinkNone()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_MakeTaskSinkNone_Private_Static_DroneTaskSink_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr3) : null;
		}

		// Token: 0x0600B333 RID: 45875 RVA: 0x00323170 File Offset: 0x00321370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 228044, RefRangeEnd = 228045, XrefRangeStart = 228030, XrefRangeEnd = 228044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSource TryFindSourceProgram(DroneTaskSourceType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_TryFindSourceProgram_Private_DroneTaskSource_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr3) : null;
		}

		// Token: 0x0600B334 RID: 45876 RVA: 0x003231BC File Offset: 0x003213BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 228059, RefRangeEnd = 228060, XrefRangeStart = 228045, XrefRangeEnd = 228059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSink TryFindSinkProgram(DroneTaskSinkType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_TryFindSinkProgram_Private_DroneTaskSink_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr3) : null;
		}

		// Token: 0x0600B335 RID: 45877 RVA: 0x00323208 File Offset: 0x00321408
		[CallerCount(0)]
		public unsafe void NotifyProgramChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_NotifyProgramChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B336 RID: 45878 RVA: 0x0032323C File Offset: 0x0032143C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228060, XrefRangeEnd = 228061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDestinationChanged(ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_HandleDestinationChanged_Private_Void_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B337 RID: 45879 RVA: 0x0032327C File Offset: 0x0032147C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228061, XrefRangeEnd = 228068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSourceChanged(ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_HandleSourceChanged_Private_Void_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B338 RID: 45880 RVA: 0x003232BC File Offset: 0x003214BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228068, XrefRangeEnd = 228081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTargetChanged(ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_HandleTargetChanged_Private_Void_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B339 RID: 45881 RVA: 0x003232FC File Offset: 0x003214FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 228112, RefRangeEnd = 228114, XrefRangeStart = 228081, XrefRangeEnd = 228112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureSourceIsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_EnsureSourceIsValid_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B33A RID: 45882 RVA: 0x00323330 File Offset: 0x00321530
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 228150, RefRangeEnd = 228152, XrefRangeStart = 228114, XrefRangeEnd = 228150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureSinkIsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_EnsureSinkIsValid_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B33B RID: 45883 RVA: 0x00323364 File Offset: 0x00321564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228152, XrefRangeEnd = 228156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneProgramViewModel MakeSample(IDroneTaskAssignable droneTaskAssignable, DroneTaskConfig taskConfig, IDroneUIDefinitionSource sources)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneTaskAssignable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneProgramViewModel_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneProgramViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B33C RID: 45884 RVA: 0x0005FA1D File Offset: 0x0005DC1D
		public DroneProgramViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003839 RID: 14393
		// (get) Token: 0x0600B33D RID: 45885 RVA: 0x003233CC File Offset: 0x003215CC
		// (set) Token: 0x0600B33E RID: 45886 RVA: 0x0005FA26 File Offset: 0x0005DC26
		public unsafe Action<DroneProgramViewModel> ProgramChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr_ProgramChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneProgramViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr_ProgramChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700383A RID: 14394
		// (get) Token: 0x0600B33F RID: 45887 RVA: 0x003233FC File Offset: 0x003215FC
		// (set) Token: 0x0600B340 RID: 45888 RVA: 0x0005FA45 File Offset: 0x0005DC45
		public unsafe Action<DroneProgramViewModel> SelectionsApplied
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr_SelectionsApplied);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneProgramViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr_SelectionsApplied), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700383B RID: 14395
		// (get) Token: 0x0600B341 RID: 45889 RVA: 0x0032342C File Offset: 0x0032162C
		// (set) Token: 0x0600B342 RID: 45890 RVA: 0x0005FA64 File Offset: 0x0005DC64
		public unsafe IDroneTaskAssignable _taskAssignable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__taskAssignable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneTaskAssignable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__taskAssignable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700383C RID: 14396
		// (get) Token: 0x0600B343 RID: 45891 RVA: 0x0032345C File Offset: 0x0032165C
		// (set) Token: 0x0600B344 RID: 45892 RVA: 0x0005FA83 File Offset: 0x0005DC83
		public unsafe DroneTaskConfig _taskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__taskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__taskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700383D RID: 14397
		// (get) Token: 0x0600B345 RID: 45893 RVA: 0x0032348C File Offset: 0x0032168C
		// (set) Token: 0x0600B346 RID: 45894 RVA: 0x0005FAA2 File Offset: 0x0005DCA2
		public unsafe IDroneUIDefinitionSource _definitionSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__definitionSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneUIDefinitionSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__definitionSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700383E RID: 14398
		// (get) Token: 0x0600B347 RID: 45895 RVA: 0x003234BC File Offset: 0x003216BC
		// (set) Token: 0x0600B348 RID: 45896 RVA: 0x0005FAC1 File Offset: 0x0005DCC1
		public unsafe DroneStationGadgetModel _station
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__station);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__station), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700383F RID: 14399
		// (get) Token: 0x0600B349 RID: 45897 RVA: 0x003234EC File Offset: 0x003216EC
		// (set) Token: 0x0600B34A RID: 45898 RVA: 0x0005FAE0 File Offset: 0x0005DCE0
		public unsafe TimeDirector _timeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__timeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__timeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003840 RID: 14400
		// (get) Token: 0x0600B34B RID: 45899 RVA: 0x0032351C File Offset: 0x0032171C
		// (set) Token: 0x0600B34C RID: 45900 RVA: 0x0005FAFF File Offset: 0x0005DCFF
		public unsafe DroneDirector _droneDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__droneDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__droneDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003841 RID: 14401
		// (get) Token: 0x0600B34D RID: 45901 RVA: 0x0032354C File Offset: 0x0032174C
		// (set) Token: 0x0600B34E RID: 45902 RVA: 0x0005FB1E File Offset: 0x0005DD1E
		public unsafe DroneProgramTargetViewModel _targetToAcquire
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__targetToAcquire);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramTargetViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__targetToAcquire), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003842 RID: 14402
		// (get) Token: 0x0600B34F RID: 45903 RVA: 0x0032357C File Offset: 0x0032177C
		// (set) Token: 0x0600B350 RID: 45904 RVA: 0x0005FB3D File Offset: 0x0005DD3D
		public unsafe DroneProgramSourceViewModel _sourceOfTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__sourceOfTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramSourceViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__sourceOfTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003843 RID: 14403
		// (get) Token: 0x0600B351 RID: 45905 RVA: 0x003235AC File Offset: 0x003217AC
		// (set) Token: 0x0600B352 RID: 45906 RVA: 0x0005FB5C File Offset: 0x0005DD5C
		public unsafe DroneProgramDestinationViewModel _destinationForTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__destinationForTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramDestinationViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__destinationForTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003844 RID: 14404
		// (get) Token: 0x0600B353 RID: 45907 RVA: 0x003235DC File Offset: 0x003217DC
		// (set) Token: 0x0600B354 RID: 45908 RVA: 0x0005FB7B File Offset: 0x0005DD7B
		public unsafe Func<Action, bool> _requestApplySelections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__requestApplySelections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Action, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.NativeFieldInfoPtr__requestApplySelections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400753D RID: 30013
		private static readonly IntPtr NativeFieldInfoPtr_ProgramChanged;

		// Token: 0x0400753E RID: 30014
		private static readonly IntPtr NativeFieldInfoPtr_SelectionsApplied;

		// Token: 0x0400753F RID: 30015
		private static readonly IntPtr NativeFieldInfoPtr__taskAssignable;

		// Token: 0x04007540 RID: 30016
		private static readonly IntPtr NativeFieldInfoPtr__taskConfig;

		// Token: 0x04007541 RID: 30017
		private static readonly IntPtr NativeFieldInfoPtr__definitionSource;

		// Token: 0x04007542 RID: 30018
		private static readonly IntPtr NativeFieldInfoPtr__station;

		// Token: 0x04007543 RID: 30019
		private static readonly IntPtr NativeFieldInfoPtr__timeDirector;

		// Token: 0x04007544 RID: 30020
		private static readonly IntPtr NativeFieldInfoPtr__droneDirector;

		// Token: 0x04007545 RID: 30021
		private static readonly IntPtr NativeFieldInfoPtr__targetToAcquire;

		// Token: 0x04007546 RID: 30022
		private static readonly IntPtr NativeFieldInfoPtr__sourceOfTarget;

		// Token: 0x04007547 RID: 30023
		private static readonly IntPtr NativeFieldInfoPtr__destinationForTarget;

		// Token: 0x04007548 RID: 30024
		private static readonly IntPtr NativeFieldInfoPtr__requestApplySelections;

		// Token: 0x04007549 RID: 30025
		private static readonly IntPtr NativeMethodInfoPtr_add_ProgramChanged_Public_add_Void_Action_1_DroneProgramViewModel_0;

		// Token: 0x0400754A RID: 30026
		private static readonly IntPtr NativeMethodInfoPtr_remove_ProgramChanged_Public_rem_Void_Action_1_DroneProgramViewModel_0;

		// Token: 0x0400754B RID: 30027
		private static readonly IntPtr NativeMethodInfoPtr_add_SelectionsApplied_Public_add_Void_Action_1_DroneProgramViewModel_0;

		// Token: 0x0400754C RID: 30028
		private static readonly IntPtr NativeMethodInfoPtr_remove_SelectionsApplied_Public_rem_Void_Action_1_DroneProgramViewModel_0;

		// Token: 0x0400754D RID: 30029
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneTaskAssignable_Public_get_IDroneTaskAssignable_0;

		// Token: 0x0400754E RID: 30030
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneType_Public_get_DroneType_0;

		// Token: 0x0400754F RID: 30031
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetToAcquire_Public_get_DroneProgramTargetViewModel_0;

		// Token: 0x04007550 RID: 30032
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceOfTarget_Public_get_DroneProgramSourceViewModel_0;

		// Token: 0x04007551 RID: 30033
		private static readonly IntPtr NativeMethodInfoPtr_get_DestinationForTarget_Public_get_DroneProgramDestinationViewModel_0;

		// Token: 0x04007552 RID: 30034
		private static readonly IntPtr NativeMethodInfoPtr_get_SceneGroup_Public_get_SceneGroup_0;

		// Token: 0x04007553 RID: 30035
		private static readonly IntPtr NativeMethodInfoPtr_get_StationGadgetModel_Public_get_DroneStationGadgetModel_0;

		// Token: 0x04007554 RID: 30036
		private static readonly IntPtr NativeMethodInfoPtr_get_FirstZone_Public_get_ZoneDefinition_0;

		// Token: 0x04007555 RID: 30037
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_Func_2_Action_Boolean_0;

		// Token: 0x04007556 RID: 30038
		private static readonly IntPtr NativeMethodInfoPtr_HasAnyChanges_Public_Boolean_0;

		// Token: 0x04007557 RID: 30039
		private static readonly IntPtr NativeMethodInfoPtr_HasAnyValuesNotNone_Public_Boolean_0;

		// Token: 0x04007558 RID: 30040
		private static readonly IntPtr NativeMethodInfoPtr_RequestApplySelections_Public_Boolean_Action_0;

		// Token: 0x04007559 RID: 30041
		private static readonly IntPtr NativeMethodInfoPtr_CheckCurrentAppliedProgramIsValid_Public_Boolean_0;

		// Token: 0x0400755A RID: 30042
		private static readonly IntPtr NativeMethodInfoPtr_CheckCurrentSelectedProgramIsValid_Public_Boolean_0;

		// Token: 0x0400755B RID: 30043
		private static readonly IntPtr NativeMethodInfoPtr_ApplySelections_Private_Void_0;

		// Token: 0x0400755C RID: 30044
		private static readonly IntPtr NativeMethodInfoPtr_GetFuelLevel_Public_Single_0;

		// Token: 0x0400755D RID: 30045
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Private_Static_Boolean_Object_0;

		// Token: 0x0400755E RID: 30046
		private static readonly IntPtr NativeMethodInfoPtr_GatherTargetOptions_Private_List_1_DroneTargetOptionEntry_0;

		// Token: 0x0400755F RID: 30047
		private static readonly IntPtr NativeMethodInfoPtr_GatherSourceOptions_Private_List_1_DroneSourceOptionEntry_0;

		// Token: 0x04007560 RID: 30048
		private static readonly IntPtr NativeMethodInfoPtr_GatherDestinationOptions_Private_List_1_DroneDestinationOptionEntry_DroneTaskSourceType_0;

		// Token: 0x04007561 RID: 30049
		private static readonly IntPtr NativeMethodInfoPtr_RevertChangesToLastAppliedProgram_Public_Boolean_0;

		// Token: 0x04007562 RID: 30050
		private static readonly IntPtr NativeMethodInfoPtr_ClearAllOptions_Public_Boolean_0;

		// Token: 0x04007563 RID: 30051
		private static readonly IntPtr NativeMethodInfoPtr_BindToSubViewModelEvents_Private_Void_0;

		// Token: 0x04007564 RID: 30052
		private static readonly IntPtr NativeMethodInfoPtr_UnbindFromSubViewModelEvents_Private_Void_0;

		// Token: 0x04007565 RID: 30053
		private static readonly IntPtr NativeMethodInfoPtr_GetTaskTargetFromStation_Private_DroneTaskTarget_0;

		// Token: 0x04007566 RID: 30054
		private static readonly IntPtr NativeMethodInfoPtr_DoesDroneHoldDifferentCargoFromCurrentSelection_Public_Boolean_0;

		// Token: 0x04007567 RID: 30055
		private static readonly IntPtr NativeMethodInfoPtr_DoesDroneHoldAnyCargo_Public_Boolean_0;

		// Token: 0x04007568 RID: 30056
		private static readonly IntPtr NativeMethodInfoPtr_DoesDroneHoldDifferentCargo_Public_Boolean_DroneTaskTarget_0;

		// Token: 0x04007569 RID: 30057
		private static readonly IntPtr NativeMethodInfoPtr_MakeTaskSourceNone_Private_Static_DroneTaskSource_0;

		// Token: 0x0400756A RID: 30058
		private static readonly IntPtr NativeMethodInfoPtr_MakeTaskSinkNone_Private_Static_DroneTaskSink_0;

		// Token: 0x0400756B RID: 30059
		private static readonly IntPtr NativeMethodInfoPtr_TryFindSourceProgram_Private_DroneTaskSource_DroneTaskSourceType_0;

		// Token: 0x0400756C RID: 30060
		private static readonly IntPtr NativeMethodInfoPtr_TryFindSinkProgram_Private_DroneTaskSink_DroneTaskSinkType_0;

		// Token: 0x0400756D RID: 30061
		private static readonly IntPtr NativeMethodInfoPtr_NotifyProgramChanged_Private_Void_0;

		// Token: 0x0400756E RID: 30062
		private static readonly IntPtr NativeMethodInfoPtr_HandleDestinationChanged_Private_Void_ProgramChangeReason_0;

		// Token: 0x0400756F RID: 30063
		private static readonly IntPtr NativeMethodInfoPtr_HandleSourceChanged_Private_Void_ProgramChangeReason_0;

		// Token: 0x04007570 RID: 30064
		private static readonly IntPtr NativeMethodInfoPtr_HandleTargetChanged_Private_Void_ProgramChangeReason_0;

		// Token: 0x04007571 RID: 30065
		private static readonly IntPtr NativeMethodInfoPtr_EnsureSourceIsValid_Private_Void_0;

		// Token: 0x04007572 RID: 30066
		private static readonly IntPtr NativeMethodInfoPtr_EnsureSinkIsValid_Private_Void_0;

		// Token: 0x04007573 RID: 30067
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneProgramViewModel_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_0;

		// Token: 0x020015A2 RID: 5538
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060176D4 RID: 95956 RVA: 0x0058AEB4 File Offset: 0x005890B4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr);
				DroneProgramViewModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr, "<>9");
				DroneProgramViewModel.__c.NativeFieldInfoPtr___9__51_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr, "<>9__51_0");
				DroneProgramViewModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr, 100685300);
				DroneProgramViewModel.__c.NativeMethodInfoPtr__DoesDroneHoldDifferentCargo_b__51_0_Internal_Boolean_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr, 100685301);
			}

			// Token: 0x060176D5 RID: 95957 RVA: 0x0058AF30 File Offset: 0x00589130
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176D6 RID: 95958 RVA: 0x0058AF6C File Offset: 0x0058916C
			[CallerCount(0)]
			public unsafe bool _DoesDroneHoldDifferentCargo_b__51_0(AmmoSlot slot)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c.NativeMethodInfoPtr__DoesDroneHoldDifferentCargo_b__51_0_Internal_Boolean_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176D7 RID: 95959 RVA: 0x000C6B1F File Offset: 0x000C4D1F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007870 RID: 30832
			// (get) Token: 0x060176D8 RID: 95960 RVA: 0x0058AFBC File Offset: 0x005891BC
			// (set) Token: 0x060176D9 RID: 95961 RVA: 0x000C6B28 File Offset: 0x000C4D28
			public unsafe static DroneProgramViewModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneProgramViewModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramViewModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneProgramViewModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007871 RID: 30833
			// (get) Token: 0x060176DA RID: 95962 RVA: 0x0058AFE4 File Offset: 0x005891E4
			// (set) Token: 0x060176DB RID: 95963 RVA: 0x000C6B3A File Offset: 0x000C4D3A
			public unsafe static Func<AmmoSlot, bool> __9__51_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneProgramViewModel.__c.NativeFieldInfoPtr___9__51_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AmmoSlot, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneProgramViewModel.__c.NativeFieldInfoPtr___9__51_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F28D RID: 62093
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F28E RID: 62094
			private static readonly IntPtr NativeFieldInfoPtr___9__51_0;

			// Token: 0x0400F28F RID: 62095
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F290 RID: 62096
			private static readonly IntPtr NativeMethodInfoPtr__DoesDroneHoldDifferentCargo_b__51_0_Internal_Boolean_AmmoSlot_0;
		}

		// Token: 0x020015A3 RID: 5539
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c__DisplayClass35_0")]
		public sealed class __c__DisplayClass35_0 : Object
		{
			// Token: 0x060176DC RID: 95964 RVA: 0x0058B00C File Offset: 0x0058920C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass35_0()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c__DisplayClass35_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr);
				DroneProgramViewModel.__c__DisplayClass35_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr, "<>4__this");
				DroneProgramViewModel.__c__DisplayClass35_0.NativeFieldInfoPtr_additionalCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr, "additionalCallback");
				DroneProgramViewModel.__c__DisplayClass35_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr, 100685302);
				DroneProgramViewModel.__c__DisplayClass35_0.NativeMethodInfoPtr__RequestApplySelections_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr, 100685303);
			}

			// Token: 0x060176DD RID: 95965 RVA: 0x0058B088 File Offset: 0x00589288
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass35_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass35_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass35_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176DE RID: 95966 RVA: 0x0058B0C4 File Offset: 0x005892C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227450, XrefRangeEnd = 227452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RequestApplySelections_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass35_0.NativeMethodInfoPtr__RequestApplySelections_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176DF RID: 95967 RVA: 0x000C6B4C File Offset: 0x000C4D4C
			public __c__DisplayClass35_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007872 RID: 30834
			// (get) Token: 0x060176E0 RID: 95968 RVA: 0x0058B0F8 File Offset: 0x005892F8
			// (set) Token: 0x060176E1 RID: 95969 RVA: 0x000C6B55 File Offset: 0x000C4D55
			public unsafe DroneProgramViewModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass35_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramViewModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass35_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007873 RID: 30835
			// (get) Token: 0x060176E2 RID: 95970 RVA: 0x0058B128 File Offset: 0x00589328
			// (set) Token: 0x060176E3 RID: 95971 RVA: 0x000C6B74 File Offset: 0x000C4D74
			public unsafe Action additionalCallback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass35_0.NativeFieldInfoPtr_additionalCallback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass35_0.NativeFieldInfoPtr_additionalCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F291 RID: 62097
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400F292 RID: 62098
			private static readonly IntPtr NativeFieldInfoPtr_additionalCallback;

			// Token: 0x0400F293 RID: 62099
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F294 RID: 62100
			private static readonly IntPtr NativeMethodInfoPtr__RequestApplySelections_b__0_Internal_Void_0;
		}

		// Token: 0x020015A4 RID: 5540
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c__DisplayClass44_0")]
		public sealed class __c__DisplayClass44_0 : Object
		{
			// Token: 0x060176E4 RID: 95972 RVA: 0x0058B158 File Offset: 0x00589358
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass44_0()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c__DisplayClass44_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr);
				DroneProgramViewModel.__c__DisplayClass44_0.NativeFieldInfoPtr_lastProgramTargetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr, "lastProgramTargetType");
				DroneProgramViewModel.__c__DisplayClass44_0.NativeFieldInfoPtr_lastProgramIdentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr, "lastProgramIdentType");
				DroneProgramViewModel.__c__DisplayClass44_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr, 100685304);
				DroneProgramViewModel.__c__DisplayClass44_0.NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__0_Internal_Boolean_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr, 100685305);
			}

			// Token: 0x060176E5 RID: 95973 RVA: 0x0058B1D4 File Offset: 0x005893D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass44_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass44_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176E6 RID: 95974 RVA: 0x0058B210 File Offset: 0x00589410
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227452, XrefRangeEnd = 227457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RevertChangesToLastAppliedProgram_b__0(DroneTargetOptionEntry option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass44_0.NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__0_Internal_Boolean_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176E7 RID: 95975 RVA: 0x000C6B93 File Offset: 0x000C4D93
			public __c__DisplayClass44_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007874 RID: 30836
			// (get) Token: 0x060176E8 RID: 95976 RVA: 0x0058B260 File Offset: 0x00589460
			// (set) Token: 0x060176E9 RID: 95977 RVA: 0x000C6B9C File Offset: 0x000C4D9C
			public unsafe DroneTaskTargetType lastProgramTargetType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_0.NativeFieldInfoPtr_lastProgramTargetType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_0.NativeFieldInfoPtr_lastProgramTargetType)) = value;
				}
			}

			// Token: 0x17007875 RID: 30837
			// (get) Token: 0x060176EA RID: 95978 RVA: 0x0058B288 File Offset: 0x00589488
			// (set) Token: 0x060176EB RID: 95979 RVA: 0x000C6BB7 File Offset: 0x000C4DB7
			public unsafe IdentifiableType lastProgramIdentType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_0.NativeFieldInfoPtr_lastProgramIdentType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_0.NativeFieldInfoPtr_lastProgramIdentType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F295 RID: 62101
			private static readonly IntPtr NativeFieldInfoPtr_lastProgramTargetType;

			// Token: 0x0400F296 RID: 62102
			private static readonly IntPtr NativeFieldInfoPtr_lastProgramIdentType;

			// Token: 0x0400F297 RID: 62103
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F298 RID: 62104
			private static readonly IntPtr NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__0_Internal_Boolean_DroneTargetOptionEntry_0;
		}

		// Token: 0x020015A5 RID: 5541
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c__DisplayClass44_1")]
		public sealed class __c__DisplayClass44_1 : Object
		{
			// Token: 0x060176EC RID: 95980 RVA: 0x0058B2B8 File Offset: 0x005894B8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass44_1()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c__DisplayClass44_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_1>.NativeClassPtr);
				DroneProgramViewModel.__c__DisplayClass44_1.NativeFieldInfoPtr_lastProgramSourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_1>.NativeClassPtr, "lastProgramSourceType");
				DroneProgramViewModel.__c__DisplayClass44_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_1>.NativeClassPtr, 100685306);
				DroneProgramViewModel.__c__DisplayClass44_1.NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__1_Internal_Boolean_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_1>.NativeClassPtr, 100685307);
			}

			// Token: 0x060176ED RID: 95981 RVA: 0x0058B320 File Offset: 0x00589520
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass44_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass44_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176EE RID: 95982 RVA: 0x0058B35C File Offset: 0x0058955C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227457, XrefRangeEnd = 227460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RevertChangesToLastAppliedProgram_b__1(DroneSourceOptionEntry option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass44_1.NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__1_Internal_Boolean_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176EF RID: 95983 RVA: 0x000C6BD6 File Offset: 0x000C4DD6
			public __c__DisplayClass44_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007876 RID: 30838
			// (get) Token: 0x060176F0 RID: 95984 RVA: 0x0058B3AC File Offset: 0x005895AC
			// (set) Token: 0x060176F1 RID: 95985 RVA: 0x000C6BDF File Offset: 0x000C4DDF
			public unsafe DroneTaskSourceType lastProgramSourceType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_1.NativeFieldInfoPtr_lastProgramSourceType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_1.NativeFieldInfoPtr_lastProgramSourceType)) = value;
				}
			}

			// Token: 0x0400F299 RID: 62105
			private static readonly IntPtr NativeFieldInfoPtr_lastProgramSourceType;

			// Token: 0x0400F29A RID: 62106
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F29B RID: 62107
			private static readonly IntPtr NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__1_Internal_Boolean_DroneSourceOptionEntry_0;
		}

		// Token: 0x020015A6 RID: 5542
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c__DisplayClass44_2")]
		public sealed class __c__DisplayClass44_2 : Object
		{
			// Token: 0x060176F2 RID: 95986 RVA: 0x0058B3D4 File Offset: 0x005895D4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass44_2()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c__DisplayClass44_2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_2>.NativeClassPtr);
				DroneProgramViewModel.__c__DisplayClass44_2.NativeFieldInfoPtr_lastProgramSinkType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_2>.NativeClassPtr, "lastProgramSinkType");
				DroneProgramViewModel.__c__DisplayClass44_2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_2>.NativeClassPtr, 100685308);
				DroneProgramViewModel.__c__DisplayClass44_2.NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__2_Internal_Boolean_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_2>.NativeClassPtr, 100685309);
			}

			// Token: 0x060176F3 RID: 95987 RVA: 0x0058B43C File Offset: 0x0058963C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass44_2() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass44_2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass44_2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176F4 RID: 95988 RVA: 0x0058B478 File Offset: 0x00589678
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227460, XrefRangeEnd = 227461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RevertChangesToLastAppliedProgram_b__2(DroneDestinationOptionEntry option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass44_2.NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__2_Internal_Boolean_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176F5 RID: 95989 RVA: 0x000C6BFA File Offset: 0x000C4DFA
			public __c__DisplayClass44_2(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007877 RID: 30839
			// (get) Token: 0x060176F6 RID: 95990 RVA: 0x0058B4C8 File Offset: 0x005896C8
			// (set) Token: 0x060176F7 RID: 95991 RVA: 0x000C6C03 File Offset: 0x000C4E03
			public unsafe DroneTaskSinkType lastProgramSinkType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_2.NativeFieldInfoPtr_lastProgramSinkType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass44_2.NativeFieldInfoPtr_lastProgramSinkType)) = value;
				}
			}

			// Token: 0x0400F29C RID: 62108
			private static readonly IntPtr NativeFieldInfoPtr_lastProgramSinkType;

			// Token: 0x0400F29D RID: 62109
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F29E RID: 62110
			private static readonly IntPtr NativeMethodInfoPtr__RevertChangesToLastAppliedProgram_b__2_Internal_Boolean_DroneDestinationOptionEntry_0;
		}

		// Token: 0x020015A7 RID: 5543
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c__DisplayClass60_0")]
		public sealed class __c__DisplayClass60_0 : Object
		{
			// Token: 0x060176F8 RID: 95992 RVA: 0x0058B4F0 File Offset: 0x005896F0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass60_0()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass60_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c__DisplayClass60_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass60_0>.NativeClassPtr);
				DroneProgramViewModel.__c__DisplayClass60_0.NativeFieldInfoPtr_sourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass60_0>.NativeClassPtr, "sourceType");
				DroneProgramViewModel.__c__DisplayClass60_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass60_0>.NativeClassPtr, 100685310);
				DroneProgramViewModel.__c__DisplayClass60_0.NativeMethodInfoPtr__EnsureSourceIsValid_b__0_Internal_Boolean_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass60_0>.NativeClassPtr, 100685311);
			}

			// Token: 0x060176F9 RID: 95993 RVA: 0x0058B558 File Offset: 0x00589758
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass60_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass60_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass60_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176FA RID: 95994 RVA: 0x0058B594 File Offset: 0x00589794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _EnsureSourceIsValid_b__0(DroneSourceOptionEntry option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass60_0.NativeMethodInfoPtr__EnsureSourceIsValid_b__0_Internal_Boolean_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176FB RID: 95995 RVA: 0x000C6C1E File Offset: 0x000C4E1E
			public __c__DisplayClass60_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007878 RID: 30840
			// (get) Token: 0x060176FC RID: 95996 RVA: 0x0058B5E4 File Offset: 0x005897E4
			// (set) Token: 0x060176FD RID: 95997 RVA: 0x000C6C27 File Offset: 0x000C4E27
			public unsafe DroneTaskSourceType sourceType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass60_0.NativeFieldInfoPtr_sourceType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass60_0.NativeFieldInfoPtr_sourceType)) = value;
				}
			}

			// Token: 0x0400F29F RID: 62111
			private static readonly IntPtr NativeFieldInfoPtr_sourceType;

			// Token: 0x0400F2A0 RID: 62112
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F2A1 RID: 62113
			private static readonly IntPtr NativeMethodInfoPtr__EnsureSourceIsValid_b__0_Internal_Boolean_DroneSourceOptionEntry_0;
		}

		// Token: 0x020015A8 RID: 5544
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramViewModel+<>c__DisplayClass61_0")]
		public sealed class __c__DisplayClass61_0 : Object
		{
			// Token: 0x060176FE RID: 95998 RVA: 0x0058B60C File Offset: 0x0058980C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass61_0()
			{
				Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass61_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramViewModel>.NativeClassPtr, "<>c__DisplayClass61_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass61_0>.NativeClassPtr);
				DroneProgramViewModel.__c__DisplayClass61_0.NativeFieldInfoPtr_sinkType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass61_0>.NativeClassPtr, "sinkType");
				DroneProgramViewModel.__c__DisplayClass61_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass61_0>.NativeClassPtr, 100685312);
				DroneProgramViewModel.__c__DisplayClass61_0.NativeMethodInfoPtr__EnsureSinkIsValid_b__0_Internal_Boolean_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass61_0>.NativeClassPtr, 100685313);
			}

			// Token: 0x060176FF RID: 95999 RVA: 0x0058B674 File Offset: 0x00589874
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass61_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramViewModel.__c__DisplayClass61_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass61_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017700 RID: 96000 RVA: 0x0058B6B0 File Offset: 0x005898B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _EnsureSinkIsValid_b__0(DroneDestinationOptionEntry option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramViewModel.__c__DisplayClass61_0.NativeMethodInfoPtr__EnsureSinkIsValid_b__0_Internal_Boolean_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017701 RID: 96001 RVA: 0x000C6C42 File Offset: 0x000C4E42
			public __c__DisplayClass61_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007879 RID: 30841
			// (get) Token: 0x06017702 RID: 96002 RVA: 0x0058B700 File Offset: 0x00589900
			// (set) Token: 0x06017703 RID: 96003 RVA: 0x000C6C4B File Offset: 0x000C4E4B
			public unsafe DroneTaskSinkType sinkType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass61_0.NativeFieldInfoPtr_sinkType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramViewModel.__c__DisplayClass61_0.NativeFieldInfoPtr_sinkType)) = value;
				}
			}

			// Token: 0x0400F2A2 RID: 62114
			private static readonly IntPtr NativeFieldInfoPtr_sinkType;

			// Token: 0x0400F2A3 RID: 62115
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F2A4 RID: 62116
			private static readonly IntPtr NativeMethodInfoPtr__EnsureSinkIsValid_b__0_Internal_Boolean_DroneDestinationOptionEntry_0;
		}
	}
}
