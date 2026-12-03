using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Data;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000897 RID: 2199
	public class DroneProgramDestinationViewModel : DroneProgramReadOnlyDestinationViewModel
	{
		// Token: 0x0600B2A2 RID: 45730 RVA: 0x00320780 File Offset: 0x0031E980
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramDestinationViewModel()
		{
			Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramDestinationViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr);
			DroneProgramDestinationViewModel.NativeFieldInfoPtr_AvailableOptionsChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, "AvailableOptionsChanged");
			DroneProgramDestinationViewModel.NativeFieldInfoPtr__availableOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, "_availableOptions");
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramDestinationViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685187);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramDestinationViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685188);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685189);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685190);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685191);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685192);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_DroneDestinationOptionEntry_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685193);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685194);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_MakeDroneTaskSink_Public_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685195);
			DroneProgramDestinationViewModel.NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr, 100685196);
		}

		// Token: 0x0600B2A3 RID: 45731 RVA: 0x003208A0 File Offset: 0x0031EAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226985, XrefRangeEnd = 226990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AvailableOptionsChanged(Action<DroneProgramDestinationViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramDestinationViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2A4 RID: 45732 RVA: 0x003208E4 File Offset: 0x0031EAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226990, XrefRangeEnd = 226995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AvailableOptionsChanged(Action<DroneProgramDestinationViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramDestinationViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003818 RID: 14360
		// (get) Token: 0x0600B2A5 RID: 45733 RVA: 0x00320928 File Offset: 0x0031EB28
		public unsafe IReadOnlyList<DroneDestinationOptionEntry> AvailableOptions
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneDestinationOptionEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B2A6 RID: 45734 RVA: 0x00320968 File Offset: 0x0031EB68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226995, XrefRangeEnd = 227003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramDestinationViewModel(IDroneUIProgramDefinition<DroneTaskSinkType> sinkDefinition, DroneTaskSink program) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramDestinationViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinkDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2A7 RID: 45735 RVA: 0x003209C8 File Offset: 0x0031EBC8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 227008, RefRangeEnd = 227014, XrefRangeStart = 227003, XrefRangeEnd = 227008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RepopulateOptions(IEnumerable<DroneDestinationOptionEntry> entries)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2A8 RID: 45736 RVA: 0x00320A0C File Offset: 0x0031EC0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227014, XrefRangeEnd = 227021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFromOption(IUIDisplayData data, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2A9 RID: 45737 RVA: 0x00320A5C File Offset: 0x0031EC5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227024, RefRangeEnd = 227027, XrefRangeStart = 227021, XrefRangeEnd = 227024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFromOption(DroneDestinationOptionEntry option, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_DroneDestinationOptionEntry_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2AA RID: 45738 RVA: 0x00320AAC File Offset: 0x0031ECAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227027, XrefRangeEnd = 227028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesOption(DroneDestinationOptionEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B2AB RID: 45739 RVA: 0x00320AFC File Offset: 0x0031ECFC
		[CallerCount(0)]
		public unsafe DroneTaskSink MakeDroneTaskSink()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_MakeDroneTaskSink_Public_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr3) : null;
		}

		// Token: 0x0600B2AC RID: 45740 RVA: 0x00320B3C File Offset: 0x0031ED3C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 227034, RefRangeEnd = 227040, XrefRangeStart = 227028, XrefRangeEnd = 227034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesCurrentProgram(IDroneTaskAssignable taskAssignable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskAssignable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramDestinationViewModel.NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B2AD RID: 45741 RVA: 0x0005F7EE File Offset: 0x0005D9EE
		public DroneProgramDestinationViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003816 RID: 14358
		// (get) Token: 0x0600B2AE RID: 45742 RVA: 0x00320B8C File Offset: 0x0031ED8C
		// (set) Token: 0x0600B2AF RID: 45743 RVA: 0x0005F7F7 File Offset: 0x0005D9F7
		public unsafe Action<DroneProgramDestinationViewModel> AvailableOptionsChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramDestinationViewModel.NativeFieldInfoPtr_AvailableOptionsChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneProgramDestinationViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramDestinationViewModel.NativeFieldInfoPtr_AvailableOptionsChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003817 RID: 14359
		// (get) Token: 0x0600B2B0 RID: 45744 RVA: 0x00320BBC File Offset: 0x0031EDBC
		// (set) Token: 0x0600B2B1 RID: 45745 RVA: 0x0005F816 File Offset: 0x0005DA16
		public unsafe List<DroneDestinationOptionEntry> _availableOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramDestinationViewModel.NativeFieldInfoPtr__availableOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneDestinationOptionEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramDestinationViewModel.NativeFieldInfoPtr__availableOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040074ED RID: 29933
		private static readonly IntPtr NativeFieldInfoPtr_AvailableOptionsChanged;

		// Token: 0x040074EE RID: 29934
		private static readonly IntPtr NativeFieldInfoPtr__availableOptions;

		// Token: 0x040074EF RID: 29935
		private static readonly IntPtr NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramDestinationViewModel_0;

		// Token: 0x040074F0 RID: 29936
		private static readonly IntPtr NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramDestinationViewModel_0;

		// Token: 0x040074F1 RID: 29937
		private static readonly IntPtr NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneDestinationOptionEntry_0;

		// Token: 0x040074F2 RID: 29938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0;

		// Token: 0x040074F3 RID: 29939
		private static readonly IntPtr NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneDestinationOptionEntry_0;

		// Token: 0x040074F4 RID: 29940
		private static readonly IntPtr NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0;

		// Token: 0x040074F5 RID: 29941
		private static readonly IntPtr NativeMethodInfoPtr_SetFromOption_Public_Void_DroneDestinationOptionEntry_ProgramChangeReason_0;

		// Token: 0x040074F6 RID: 29942
		private static readonly IntPtr NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneDestinationOptionEntry_0;

		// Token: 0x040074F7 RID: 29943
		private static readonly IntPtr NativeMethodInfoPtr_MakeDroneTaskSink_Public_DroneTaskSink_0;

		// Token: 0x040074F8 RID: 29944
		private static readonly IntPtr NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0;
	}
}
