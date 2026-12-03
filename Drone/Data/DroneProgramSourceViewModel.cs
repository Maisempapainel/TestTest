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
	// Token: 0x0200089B RID: 2203
	public class DroneProgramSourceViewModel : DroneProgramReadOnlySourceViewModel
	{
		// Token: 0x0600B2E1 RID: 45793 RVA: 0x0032184C File Offset: 0x0031FA4C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramSourceViewModel()
		{
			Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramSourceViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr);
			DroneProgramSourceViewModel.NativeFieldInfoPtr_AvailableOptionsChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, "AvailableOptionsChanged");
			DroneProgramSourceViewModel.NativeFieldInfoPtr__availableOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, "_availableOptions");
			DroneProgramSourceViewModel.NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramSourceViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685226);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramSourceViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685227);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685228);
			DroneProgramSourceViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685229);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685230);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_DroneSourceOptionEntry_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685231);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685232);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685233);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_MakeDroneTaskSource_Public_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685234);
			DroneProgramSourceViewModel.NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr, 100685235);
		}

		// Token: 0x0600B2E2 RID: 45794 RVA: 0x0032196C File Offset: 0x0031FB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227162, XrefRangeEnd = 227167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AvailableOptionsChanged(Action<DroneProgramSourceViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramSourceViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2E3 RID: 45795 RVA: 0x003219B0 File Offset: 0x0031FBB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227167, XrefRangeEnd = 227172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AvailableOptionsChanged(Action<DroneProgramSourceViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramSourceViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003830 RID: 14384
		// (get) Token: 0x0600B2E4 RID: 45796 RVA: 0x003219F4 File Offset: 0x0031FBF4
		public unsafe IReadOnlyList<DroneSourceOptionEntry> AvailableOptions
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneSourceOptionEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B2E5 RID: 45797 RVA: 0x00321A34 File Offset: 0x0031FC34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227172, XrefRangeEnd = 227180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramSourceViewModel(IDroneUIProgramDefinition<DroneTaskSourceType> sourceDefinition, DroneTaskSource program) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramSourceViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2E6 RID: 45798 RVA: 0x00321A94 File Offset: 0x0031FC94
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 227185, RefRangeEnd = 227190, XrefRangeStart = 227180, XrefRangeEnd = 227185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RepopulateOptions(IEnumerable<DroneSourceOptionEntry> entries)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2E7 RID: 45799 RVA: 0x00321AD8 File Offset: 0x0031FCD8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 227111, RefRangeEnd = 227115, XrefRangeStart = 227111, XrefRangeEnd = 227115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFromOption(DroneSourceOptionEntry data, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_DroneSourceOptionEntry_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2E8 RID: 45800 RVA: 0x00321B28 File Offset: 0x0031FD28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227190, XrefRangeEnd = 227195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFromOption(IUIDisplayData data, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2E9 RID: 45801 RVA: 0x00321B78 File Offset: 0x0031FD78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesOption(DroneSourceOptionEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B2EA RID: 45802 RVA: 0x00321BC8 File Offset: 0x0031FDC8
		[CallerCount(0)]
		public unsafe DroneTaskSource MakeDroneTaskSource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_MakeDroneTaskSource_Public_DroneTaskSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr3) : null;
		}

		// Token: 0x0600B2EB RID: 45803 RVA: 0x00321C08 File Offset: 0x0031FE08
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 227201, RefRangeEnd = 227207, XrefRangeStart = 227195, XrefRangeEnd = 227201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesCurrentProgram(IDroneTaskAssignable taskAssignable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskAssignable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramSourceViewModel.NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B2EC RID: 45804 RVA: 0x0005F90A File Offset: 0x0005DB0A
		public DroneProgramSourceViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700382E RID: 14382
		// (get) Token: 0x0600B2ED RID: 45805 RVA: 0x00321C58 File Offset: 0x0031FE58
		// (set) Token: 0x0600B2EE RID: 45806 RVA: 0x0005F913 File Offset: 0x0005DB13
		public unsafe Action<DroneProgramSourceViewModel> AvailableOptionsChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramSourceViewModel.NativeFieldInfoPtr_AvailableOptionsChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneProgramSourceViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramSourceViewModel.NativeFieldInfoPtr_AvailableOptionsChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700382F RID: 14383
		// (get) Token: 0x0600B2EF RID: 45807 RVA: 0x00321C88 File Offset: 0x0031FE88
		// (set) Token: 0x0600B2F0 RID: 45808 RVA: 0x0005F932 File Offset: 0x0005DB32
		public unsafe List<DroneSourceOptionEntry> _availableOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramSourceViewModel.NativeFieldInfoPtr__availableOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneSourceOptionEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramSourceViewModel.NativeFieldInfoPtr__availableOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400751C RID: 29980
		private static readonly IntPtr NativeFieldInfoPtr_AvailableOptionsChanged;

		// Token: 0x0400751D RID: 29981
		private static readonly IntPtr NativeFieldInfoPtr__availableOptions;

		// Token: 0x0400751E RID: 29982
		private static readonly IntPtr NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramSourceViewModel_0;

		// Token: 0x0400751F RID: 29983
		private static readonly IntPtr NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramSourceViewModel_0;

		// Token: 0x04007520 RID: 29984
		private static readonly IntPtr NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneSourceOptionEntry_0;

		// Token: 0x04007521 RID: 29985
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0;

		// Token: 0x04007522 RID: 29986
		private static readonly IntPtr NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneSourceOptionEntry_0;

		// Token: 0x04007523 RID: 29987
		private static readonly IntPtr NativeMethodInfoPtr_SetFromOption_Public_Void_DroneSourceOptionEntry_ProgramChangeReason_0;

		// Token: 0x04007524 RID: 29988
		private static readonly IntPtr NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0;

		// Token: 0x04007525 RID: 29989
		private static readonly IntPtr NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneSourceOptionEntry_0;

		// Token: 0x04007526 RID: 29990
		private static readonly IntPtr NativeMethodInfoPtr_MakeDroneTaskSource_Public_DroneTaskSource_0;

		// Token: 0x04007527 RID: 29991
		private static readonly IntPtr NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0;
	}
}
