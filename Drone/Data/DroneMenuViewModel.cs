using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000896 RID: 2198
	public class DroneMenuViewModel : Object
	{
		// Token: 0x0600B28B RID: 45707 RVA: 0x0032014C File Offset: 0x0031E34C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneMenuViewModel()
		{
			Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneMenuViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr);
			DroneMenuViewModel.NativeFieldInfoPtr__droneList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, "_droneList");
			DroneMenuViewModel.NativeFieldInfoPtr__cloudInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, "_cloudInventory");
			DroneMenuViewModel.NativeFieldInfoPtr__droneProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, "_droneProgram");
			DroneMenuViewModel.NativeFieldInfoPtr__requestApplySelections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, "_requestApplySelections");
			DroneMenuViewModel.NativeMethodInfoPtr_get_DroneList_Public_get_DroneListViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685174);
			DroneMenuViewModel.NativeMethodInfoPtr_get_CloudInventory_Public_get_DroneCloudInventoryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685175);
			DroneMenuViewModel.NativeMethodInfoPtr_get_DroneProgram_Public_get_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685176);
			DroneMenuViewModel.NativeMethodInfoPtr__ctor_Private_Void_DroneCloudInventoryViewModel_DroneProgramViewModel_DroneListViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685177);
			DroneMenuViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685178);
			DroneMenuViewModel.NativeMethodInfoPtr_BindApplySelectionsHandler_Public_Void_Func_2_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685179);
			DroneMenuViewModel.NativeMethodInfoPtr_HandleProgramApplyRequested_Private_Boolean_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685180);
			DroneMenuViewModel.NativeMethodInfoPtr_HasAnyChanges_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685181);
			DroneMenuViewModel.NativeMethodInfoPtr_DoesDroneHoldDifferentCargoFromCurrentSelection_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685182);
			DroneMenuViewModel.NativeMethodInfoPtr_RequestApplySelections_Public_Boolean_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685183);
			DroneMenuViewModel.NativeMethodInfoPtr_MockTaskAssignable_Public_Static_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685184);
			DroneMenuViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneMenuViewModel_Boolean_DroneTaskConfig_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685185);
			DroneMenuViewModel.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr, 100685186);
		}

		// Token: 0x17003813 RID: 14355
		// (get) Token: 0x0600B28C RID: 45708 RVA: 0x003202D0 File Offset: 0x0031E4D0
		public unsafe DroneListViewModel DroneList
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_get_DroneList_Public_get_DroneListViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneListViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x17003814 RID: 14356
		// (get) Token: 0x0600B28D RID: 45709 RVA: 0x00320310 File Offset: 0x0031E510
		public unsafe DroneCloudInventoryViewModel CloudInventory
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_get_CloudInventory_Public_get_DroneCloudInventoryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x17003815 RID: 14357
		// (get) Token: 0x0600B28E RID: 45710 RVA: 0x00320350 File Offset: 0x0031E550
		public unsafe DroneProgramViewModel DroneProgram
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_get_DroneProgram_Public_get_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneProgramViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x0600B28F RID: 45711 RVA: 0x00320390 File Offset: 0x0031E590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226898, XrefRangeEnd = 226902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMenuViewModel(DroneCloudInventoryViewModel cloudInventory, DroneProgramViewModel droneProgram, DroneListViewModel droneList) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudInventory);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneProgram);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr__ctor_Private_Void_DroneCloudInventoryViewModel_DroneProgramViewModel_DroneListViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B290 RID: 45712 RVA: 0x00320400 File Offset: 0x0031E600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226902, XrefRangeEnd = 226935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMenuViewModel(DroneDirector droneDirector, TimeDirector timeDirector, IDroneTaskAssignable droneTaskAssignable, DroneTaskConfig taskConfig, IDroneUIDefinitionSource definitionSource) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMenuViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDirector);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneTaskAssignable);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(definitionSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B291 RID: 45713 RVA: 0x00320498 File Offset: 0x0031E698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindApplySelectionsHandler(Func<Action, bool> applySelections)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(applySelections);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_BindApplySelectionsHandler_Public_Void_Func_2_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B292 RID: 45714 RVA: 0x003204DC File Offset: 0x0031E6DC
		[CallerCount(0)]
		public unsafe bool HandleProgramApplyRequested(Action callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_HandleProgramApplyRequested_Private_Boolean_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B293 RID: 45715 RVA: 0x0032052C File Offset: 0x0031E72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226935, XrefRangeEnd = 226938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAnyChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_HasAnyChanges_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B294 RID: 45716 RVA: 0x00320568 File Offset: 0x0031E768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226938, XrefRangeEnd = 226940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesDroneHoldDifferentCargoFromCurrentSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_DoesDroneHoldDifferentCargoFromCurrentSelection_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B295 RID: 45717 RVA: 0x003205A4 File Offset: 0x0031E7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226940, XrefRangeEnd = 226942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequestApplySelections(Action callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_RequestApplySelections_Public_Boolean_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B296 RID: 45718 RVA: 0x003205F4 File Offset: 0x0031E7F4
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDroneTaskAssignable MockTaskAssignable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_MockTaskAssignable_Public_Static_IDroneTaskAssignable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneTaskAssignable>(intPtr3) : null;
		}

		// Token: 0x0600B297 RID: 45719 RVA: 0x00320628 File Offset: 0x0031E828
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 226982, RefRangeEnd = 226985, XrefRangeStart = 226942, XrefRangeEnd = 226982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneMenuViewModel MakeSample(bool withTargetStation, DroneTaskConfig taskConfig, IDroneUIDefinitionSource sources)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref withTargetStation;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneMenuViewModel_Boolean_DroneTaskConfig_IDroneUIDefinitionSource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneMenuViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B298 RID: 45720 RVA: 0x0032068C File Offset: 0x0031E88C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuViewModel.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B299 RID: 45721 RVA: 0x0005F769 File Offset: 0x0005D969
		public DroneMenuViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700380F RID: 14351
		// (get) Token: 0x0600B29A RID: 45722 RVA: 0x003206C0 File Offset: 0x0031E8C0
		// (set) Token: 0x0600B29B RID: 45723 RVA: 0x0005F772 File Offset: 0x0005D972
		public unsafe DroneListViewModel _droneList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__droneList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneListViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__droneList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003810 RID: 14352
		// (get) Token: 0x0600B29C RID: 45724 RVA: 0x003206F0 File Offset: 0x0031E8F0
		// (set) Token: 0x0600B29D RID: 45725 RVA: 0x0005F791 File Offset: 0x0005D991
		public unsafe DroneCloudInventoryViewModel _cloudInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__cloudInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__cloudInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003811 RID: 14353
		// (get) Token: 0x0600B29E RID: 45726 RVA: 0x00320720 File Offset: 0x0031E920
		// (set) Token: 0x0600B29F RID: 45727 RVA: 0x0005F7B0 File Offset: 0x0005D9B0
		public unsafe DroneProgramViewModel _droneProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__droneProgram);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__droneProgram), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003812 RID: 14354
		// (get) Token: 0x0600B2A0 RID: 45728 RVA: 0x00320750 File Offset: 0x0031E950
		// (set) Token: 0x0600B2A1 RID: 45729 RVA: 0x0005F7CF File Offset: 0x0005D9CF
		public unsafe Func<Action, bool> _requestApplySelections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__requestApplySelections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Action, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuViewModel.NativeFieldInfoPtr__requestApplySelections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040074DC RID: 29916
		private static readonly IntPtr NativeFieldInfoPtr__droneList;

		// Token: 0x040074DD RID: 29917
		private static readonly IntPtr NativeFieldInfoPtr__cloudInventory;

		// Token: 0x040074DE RID: 29918
		private static readonly IntPtr NativeFieldInfoPtr__droneProgram;

		// Token: 0x040074DF RID: 29919
		private static readonly IntPtr NativeFieldInfoPtr__requestApplySelections;

		// Token: 0x040074E0 RID: 29920
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneList_Public_get_DroneListViewModel_0;

		// Token: 0x040074E1 RID: 29921
		private static readonly IntPtr NativeMethodInfoPtr_get_CloudInventory_Public_get_DroneCloudInventoryViewModel_0;

		// Token: 0x040074E2 RID: 29922
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneProgram_Public_get_DroneProgramViewModel_0;

		// Token: 0x040074E3 RID: 29923
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_DroneCloudInventoryViewModel_DroneProgramViewModel_DroneListViewModel_0;

		// Token: 0x040074E4 RID: 29924
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_IDroneTaskAssignable_DroneTaskConfig_IDroneUIDefinitionSource_0;

		// Token: 0x040074E5 RID: 29925
		private static readonly IntPtr NativeMethodInfoPtr_BindApplySelectionsHandler_Public_Void_Func_2_Action_Boolean_0;

		// Token: 0x040074E6 RID: 29926
		private static readonly IntPtr NativeMethodInfoPtr_HandleProgramApplyRequested_Private_Boolean_Action_0;

		// Token: 0x040074E7 RID: 29927
		private static readonly IntPtr NativeMethodInfoPtr_HasAnyChanges_Public_Boolean_0;

		// Token: 0x040074E8 RID: 29928
		private static readonly IntPtr NativeMethodInfoPtr_DoesDroneHoldDifferentCargoFromCurrentSelection_Public_Boolean_0;

		// Token: 0x040074E9 RID: 29929
		private static readonly IntPtr NativeMethodInfoPtr_RequestApplySelections_Public_Boolean_Action_0;

		// Token: 0x040074EA RID: 29930
		private static readonly IntPtr NativeMethodInfoPtr_MockTaskAssignable_Public_Static_IDroneTaskAssignable_0;

		// Token: 0x040074EB RID: 29931
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneMenuViewModel_Boolean_DroneTaskConfig_IDroneUIDefinitionSource_0;

		// Token: 0x040074EC RID: 29932
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
