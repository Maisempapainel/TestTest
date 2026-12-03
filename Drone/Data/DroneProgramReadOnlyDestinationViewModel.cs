using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000898 RID: 2200
	public class DroneProgramReadOnlyDestinationViewModel : Il2CppSystem.Object
	{
		// Token: 0x0600B2B2 RID: 45746 RVA: 0x00320BEC File Offset: 0x0031EDEC
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramReadOnlyDestinationViewModel()
		{
			Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramReadOnlyDestinationViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr);
			DroneProgramReadOnlyDestinationViewModel.NativeFieldInfoPtr_SelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, "SelectionChanged");
			DroneProgramReadOnlyDestinationViewModel.NativeFieldInfoPtr__currentSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, "_currentSelection");
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685197);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685198);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685199);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_SinkDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685200);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_SinkType_Public_get_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685201);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685202);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685203);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685204);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr__ctor_Protected_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685205);
			DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneDestinationOptionEntry_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr, 100685206);
		}

		// Token: 0x0600B2B3 RID: 45747 RVA: 0x00320D0C File Offset: 0x0031EF0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227045, RefRangeEnd = 227047, XrefRangeStart = 227040, XrefRangeEnd = 227045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2B4 RID: 45748 RVA: 0x00320D50 File Offset: 0x0031EF50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227052, RefRangeEnd = 227054, XrefRangeStart = 227047, XrefRangeEnd = 227052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700381B RID: 14363
		// (get) Token: 0x0600B2B5 RID: 45749 RVA: 0x00320D94 File Offset: 0x0031EF94
		public unsafe DroneDestinationOptionEntry CurrentSelection
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneDestinationOptionEntry>(intPtr3) : null;
			}
		}

		// Token: 0x1700381C RID: 14364
		// (get) Token: 0x0600B2B6 RID: 45750 RVA: 0x00320DD4 File Offset: 0x0031EFD4
		public unsafe IDroneUIProgramDefinition<DroneTaskSinkType> SinkDefinition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_SinkDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSinkType>>(intPtr3) : null;
			}
		}

		// Token: 0x1700381D RID: 14365
		// (get) Token: 0x0600B2B7 RID: 45751 RVA: 0x00320E14 File Offset: 0x0031F014
		public unsafe DroneTaskSinkType SinkType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227054, XrefRangeEnd = 227057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_SinkType_Public_get_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700381E RID: 14366
		// (get) Token: 0x0600B2B8 RID: 45752 RVA: 0x00320E50 File Offset: 0x0031F050
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227057, XrefRangeEnd = 227060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x1700381F RID: 14367
		// (get) Token: 0x0600B2B9 RID: 45753 RVA: 0x00320E90 File Offset: 0x0031F090
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227060, XrefRangeEnd = 227063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x0600B2BA RID: 45754 RVA: 0x00320ED0 File Offset: 0x0031F0D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227063, XrefRangeEnd = 227064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramReadOnlyDestinationViewModel(IDroneUIProgramDefinition<DroneTaskSinkType> sinkDefinition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinkDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2BB RID: 45755 RVA: 0x00320F1C File Offset: 0x0031F11C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227072, RefRangeEnd = 227075, XrefRangeStart = 227064, XrefRangeEnd = 227072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramReadOnlyDestinationViewModel(IDroneUIProgramDefinition<DroneTaskSinkType> sinkDefinition, DroneTaskSink program) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramReadOnlyDestinationViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinkDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr__ctor_Protected_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2BC RID: 45756 RVA: 0x00320F7C File Offset: 0x0031F17C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227024, RefRangeEnd = 227027, XrefRangeStart = 227024, XrefRangeEnd = 227027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrentSelection(DroneDestinationOptionEntry option, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyDestinationViewModel.NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneDestinationOptionEntry_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2BD RID: 45757 RVA: 0x0005F835 File Offset: 0x0005DA35
		public DroneProgramReadOnlyDestinationViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003819 RID: 14361
		// (get) Token: 0x0600B2BE RID: 45758 RVA: 0x00320FCC File Offset: 0x0031F1CC
		// (set) Token: 0x0600B2BF RID: 45759 RVA: 0x0005F83E File Offset: 0x0005DA3E
		public unsafe Action<ProgramChangeReason> SelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyDestinationViewModel.NativeFieldInfoPtr_SelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ProgramChangeReason>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyDestinationViewModel.NativeFieldInfoPtr_SelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700381A RID: 14362
		// (get) Token: 0x0600B2C0 RID: 45760 RVA: 0x00320FFC File Offset: 0x0031F1FC
		// (set) Token: 0x0600B2C1 RID: 45761 RVA: 0x0005F85D File Offset: 0x0005DA5D
		public unsafe DroneDestinationOptionEntry _currentSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyDestinationViewModel.NativeFieldInfoPtr__currentSelection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDestinationOptionEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyDestinationViewModel.NativeFieldInfoPtr__currentSelection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040074F9 RID: 29945
		private static readonly IntPtr NativeFieldInfoPtr_SelectionChanged;

		// Token: 0x040074FA RID: 29946
		private static readonly IntPtr NativeFieldInfoPtr__currentSelection;

		// Token: 0x040074FB RID: 29947
		private static readonly IntPtr NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x040074FC RID: 29948
		private static readonly IntPtr NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x040074FD RID: 29949
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneDestinationOptionEntry_0;

		// Token: 0x040074FE RID: 29950
		private static readonly IntPtr NativeMethodInfoPtr_get_SinkDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskSinkType_0;

		// Token: 0x040074FF RID: 29951
		private static readonly IntPtr NativeMethodInfoPtr_get_SinkType_Public_get_DroneTaskSinkType_0;

		// Token: 0x04007500 RID: 29952
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x04007501 RID: 29953
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x04007502 RID: 29954
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_0;

		// Token: 0x04007503 RID: 29955
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0;

		// Token: 0x04007504 RID: 29956
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneDestinationOptionEntry_ProgramChangeReason_0;
	}
}
