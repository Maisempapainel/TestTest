using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Data;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x0200089D RID: 2205
	public class DroneProgramTargetViewModel : DroneProgramReadOnlyTargetViewModel
	{
		// Token: 0x0600B2FE RID: 45822 RVA: 0x00321F94 File Offset: 0x00320194
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramTargetViewModel()
		{
			Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramTargetViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr);
			DroneProgramTargetViewModel.NativeFieldInfoPtr_AvailableOptionsChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, "AvailableOptionsChanged");
			DroneProgramTargetViewModel.NativeFieldInfoPtr__taskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, "_taskConfig");
			DroneProgramTargetViewModel.NativeFieldInfoPtr__availableOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, "_availableOptions");
			DroneProgramTargetViewModel.NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramTargetViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685243);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramTargetViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685244);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685245);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685246);
			DroneProgramTargetViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskConfig_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685247);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685248);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_MakeDroneTaskTarget_Public_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685249);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685250);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_DroneTargetOptionEntry_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685251);
			DroneProgramTargetViewModel.NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, 100685252);
		}

		// Token: 0x0600B2FF RID: 45823 RVA: 0x003220C8 File Offset: 0x003202C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227362, XrefRangeEnd = 227367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AvailableOptionsChanged(Action<DroneProgramTargetViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramTargetViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B300 RID: 45824 RVA: 0x0032210C File Offset: 0x0032030C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227367, XrefRangeEnd = 227372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AvailableOptionsChanged(Action<DroneProgramTargetViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramTargetViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003838 RID: 14392
		// (get) Token: 0x0600B301 RID: 45825 RVA: 0x00322150 File Offset: 0x00320350
		public unsafe IReadOnlyList<DroneTargetOptionEntry> AvailableOptions
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneTargetOptionEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B302 RID: 45826 RVA: 0x00322190 File Offset: 0x00320390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesOption(DroneTargetOptionEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B303 RID: 45827 RVA: 0x003221E0 File Offset: 0x003203E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227372, XrefRangeEnd = 227381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramTargetViewModel(DroneTaskConfig taskConfig, IDroneUIProgramDefinition<DroneTaskTargetType> targetDefinition, IdentifiableType singleTarget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetDefinition);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(singleTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskConfig_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B304 RID: 45828 RVA: 0x00322250 File Offset: 0x00320450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227404, RefRangeEnd = 227406, XrefRangeStart = 227381, XrefRangeEnd = 227404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RepopulateOptions(IEnumerable<DroneTargetOptionEntry> entries)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B305 RID: 45829 RVA: 0x00322294 File Offset: 0x00320494
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 227415, RefRangeEnd = 227424, XrefRangeStart = 227406, XrefRangeEnd = 227415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskTarget MakeDroneTaskTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_MakeDroneTaskTarget_Public_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr3) : null;
		}

		// Token: 0x0600B306 RID: 45830 RVA: 0x003222D4 File Offset: 0x003204D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227424, XrefRangeEnd = 227431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFromOption(IUIDisplayData data, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B307 RID: 45831 RVA: 0x00322324 File Offset: 0x00320524
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227434, RefRangeEnd = 227436, XrefRangeStart = 227431, XrefRangeEnd = 227434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFromOption(DroneTargetOptionEntry option, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_SetFromOption_Public_Void_DroneTargetOptionEntry_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B308 RID: 45832 RVA: 0x00322374 File Offset: 0x00320574
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 227444, RefRangeEnd = 227450, XrefRangeStart = 227436, XrefRangeEnd = 227444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesCurrentProgram(IDroneTaskAssignable taskAssignable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskAssignable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B309 RID: 45833 RVA: 0x0005F9B7 File Offset: 0x0005DBB7
		public DroneProgramTargetViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003835 RID: 14389
		// (get) Token: 0x0600B30A RID: 45834 RVA: 0x003223C4 File Offset: 0x003205C4
		// (set) Token: 0x0600B30B RID: 45835 RVA: 0x0005F9C0 File Offset: 0x0005DBC0
		public unsafe Action<DroneProgramTargetViewModel> AvailableOptionsChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetViewModel.NativeFieldInfoPtr_AvailableOptionsChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneProgramTargetViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetViewModel.NativeFieldInfoPtr_AvailableOptionsChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003836 RID: 14390
		// (get) Token: 0x0600B30C RID: 45836 RVA: 0x003223F4 File Offset: 0x003205F4
		// (set) Token: 0x0600B30D RID: 45837 RVA: 0x0005F9DF File Offset: 0x0005DBDF
		public unsafe DroneTaskConfig _taskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetViewModel.NativeFieldInfoPtr__taskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetViewModel.NativeFieldInfoPtr__taskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003837 RID: 14391
		// (get) Token: 0x0600B30E RID: 45838 RVA: 0x00322424 File Offset: 0x00320624
		// (set) Token: 0x0600B30F RID: 45839 RVA: 0x0005F9FE File Offset: 0x0005DBFE
		public unsafe List<DroneTargetOptionEntry> _availableOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetViewModel.NativeFieldInfoPtr__availableOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneTargetOptionEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramTargetViewModel.NativeFieldInfoPtr__availableOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007530 RID: 30000
		private static readonly IntPtr NativeFieldInfoPtr_AvailableOptionsChanged;

		// Token: 0x04007531 RID: 30001
		private static readonly IntPtr NativeFieldInfoPtr__taskConfig;

		// Token: 0x04007532 RID: 30002
		private static readonly IntPtr NativeFieldInfoPtr__availableOptions;

		// Token: 0x04007533 RID: 30003
		private static readonly IntPtr NativeMethodInfoPtr_add_AvailableOptionsChanged_Public_add_Void_Action_1_DroneProgramTargetViewModel_0;

		// Token: 0x04007534 RID: 30004
		private static readonly IntPtr NativeMethodInfoPtr_remove_AvailableOptionsChanged_Public_rem_Void_Action_1_DroneProgramTargetViewModel_0;

		// Token: 0x04007535 RID: 30005
		private static readonly IntPtr NativeMethodInfoPtr_get_AvailableOptions_Public_get_IReadOnlyList_1_DroneTargetOptionEntry_0;

		// Token: 0x04007536 RID: 30006
		private static readonly IntPtr NativeMethodInfoPtr_MatchesOption_Public_Boolean_DroneTargetOptionEntry_0;

		// Token: 0x04007537 RID: 30007
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskConfig_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x04007538 RID: 30008
		private static readonly IntPtr NativeMethodInfoPtr_RepopulateOptions_Public_Void_IEnumerable_1_DroneTargetOptionEntry_0;

		// Token: 0x04007539 RID: 30009
		private static readonly IntPtr NativeMethodInfoPtr_MakeDroneTaskTarget_Public_DroneTaskTarget_0;

		// Token: 0x0400753A RID: 30010
		private static readonly IntPtr NativeMethodInfoPtr_SetFromOption_Public_Void_IUIDisplayData_ProgramChangeReason_0;

		// Token: 0x0400753B RID: 30011
		private static readonly IntPtr NativeMethodInfoPtr_SetFromOption_Public_Void_DroneTargetOptionEntry_ProgramChangeReason_0;

		// Token: 0x0400753C RID: 30012
		private static readonly IntPtr NativeMethodInfoPtr_MatchesCurrentProgram_Public_Boolean_IDroneTaskAssignable_0;

		// Token: 0x020015A1 RID: 5537
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneProgramTargetViewModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060176CC RID: 95948 RVA: 0x0058AD5C File Offset: 0x00588F5C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramTargetViewModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr);
				DroneProgramTargetViewModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr, "<>9");
				DroneProgramTargetViewModel.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr, "<>9__9_0");
				DroneProgramTargetViewModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr, 100685254);
				DroneProgramTargetViewModel.__c.NativeMethodInfoPtr__RepopulateOptions_b__9_0_Internal_Boolean_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr, 100685255);
			}

			// Token: 0x060176CD RID: 95949 RVA: 0x0058ADD8 File Offset: 0x00588FD8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramTargetViewModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176CE RID: 95950 RVA: 0x0058AE14 File Offset: 0x00589014
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227360, XrefRangeEnd = 227362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RepopulateOptions_b__9_0(DroneTargetOptionEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramTargetViewModel.__c.NativeMethodInfoPtr__RepopulateOptions_b__9_0_Internal_Boolean_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060176CF RID: 95951 RVA: 0x000C6AF2 File Offset: 0x000C4CF2
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700786E RID: 30830
			// (get) Token: 0x060176D0 RID: 95952 RVA: 0x0058AE64 File Offset: 0x00589064
			// (set) Token: 0x060176D1 RID: 95953 RVA: 0x000C6AFB File Offset: 0x000C4CFB
			public unsafe static DroneProgramTargetViewModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneProgramTargetViewModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramTargetViewModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneProgramTargetViewModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700786F RID: 30831
			// (get) Token: 0x060176D2 RID: 95954 RVA: 0x0058AE8C File Offset: 0x0058908C
			// (set) Token: 0x060176D3 RID: 95955 RVA: 0x000C6B0D File Offset: 0x000C4D0D
			public unsafe static Func<DroneTargetOptionEntry, bool> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneProgramTargetViewModel.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DroneTargetOptionEntry, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneProgramTargetViewModel.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F289 RID: 62089
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F28A RID: 62090
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400F28B RID: 62091
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F28C RID: 62092
			private static readonly IntPtr NativeMethodInfoPtr__RepopulateOptions_b__9_0_Internal_Boolean_DroneTargetOptionEntry_0;
		}
	}
}
