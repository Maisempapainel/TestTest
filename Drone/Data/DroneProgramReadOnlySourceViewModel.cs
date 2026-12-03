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
	// Token: 0x02000899 RID: 2201
	public class DroneProgramReadOnlySourceViewModel : Il2CppSystem.Object
	{
		// Token: 0x0600B2C2 RID: 45762 RVA: 0x0032102C File Offset: 0x0031F22C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramReadOnlySourceViewModel()
		{
			Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramReadOnlySourceViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr);
			DroneProgramReadOnlySourceViewModel.NativeFieldInfoPtr_SelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, "SelectionChanged");
			DroneProgramReadOnlySourceViewModel.NativeFieldInfoPtr__currentSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, "_currentSelection");
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685207);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685208);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685209);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_SourceDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685210);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_SourceType_Public_get_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685211);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685212);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685213);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685214);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr__ctor_Protected_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685215);
			DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneSourceOptionEntry_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr, 100685216);
		}

		// Token: 0x0600B2C3 RID: 45763 RVA: 0x0032114C File Offset: 0x0031F34C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227080, RefRangeEnd = 227082, XrefRangeStart = 227075, XrefRangeEnd = 227080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2C4 RID: 45764 RVA: 0x00321190 File Offset: 0x0031F390
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227087, RefRangeEnd = 227089, XrefRangeStart = 227082, XrefRangeEnd = 227087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003822 RID: 14370
		// (get) Token: 0x0600B2C5 RID: 45765 RVA: 0x003211D4 File Offset: 0x0031F3D4
		public unsafe DroneSourceOptionEntry CurrentSelection
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneSourceOptionEntry>(intPtr3) : null;
			}
		}

		// Token: 0x17003823 RID: 14371
		// (get) Token: 0x0600B2C6 RID: 45766 RVA: 0x00321214 File Offset: 0x0031F414
		public unsafe IDroneUIProgramDefinition<DroneTaskSourceType> SourceDefinition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_SourceDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSourceType>>(intPtr3) : null;
			}
		}

		// Token: 0x17003824 RID: 14372
		// (get) Token: 0x0600B2C7 RID: 45767 RVA: 0x00321254 File Offset: 0x0031F454
		public unsafe DroneTaskSourceType SourceType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227089, XrefRangeEnd = 227092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_SourceType_Public_get_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17003825 RID: 14373
		// (get) Token: 0x0600B2C8 RID: 45768 RVA: 0x00321290 File Offset: 0x0031F490
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227092, XrefRangeEnd = 227095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17003826 RID: 14374
		// (get) Token: 0x0600B2C9 RID: 45769 RVA: 0x003212D0 File Offset: 0x0031F4D0
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227095, XrefRangeEnd = 227098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x0600B2CA RID: 45770 RVA: 0x00321310 File Offset: 0x0031F510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227098, XrefRangeEnd = 227099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramReadOnlySourceViewModel(IDroneUIProgramDefinition<DroneTaskSourceType> sourceDefinition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2CB RID: 45771 RVA: 0x0032135C File Offset: 0x0031F55C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227105, RefRangeEnd = 227108, XrefRangeStart = 227099, XrefRangeEnd = 227105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramReadOnlySourceViewModel(IDroneUIProgramDefinition<DroneTaskSourceType> sourceDefinition, DroneTaskSource program) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramReadOnlySourceViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr__ctor_Protected_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2CC RID: 45772 RVA: 0x003213BC File Offset: 0x0031F5BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 227111, RefRangeEnd = 227115, XrefRangeStart = 227108, XrefRangeEnd = 227111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrentSelection(DroneSourceOptionEntry data, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlySourceViewModel.NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneSourceOptionEntry_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2CD RID: 45773 RVA: 0x0005F87C File Offset: 0x0005DA7C
		public DroneProgramReadOnlySourceViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003820 RID: 14368
		// (get) Token: 0x0600B2CE RID: 45774 RVA: 0x0032140C File Offset: 0x0031F60C
		// (set) Token: 0x0600B2CF RID: 45775 RVA: 0x0005F885 File Offset: 0x0005DA85
		public unsafe Action<ProgramChangeReason> SelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlySourceViewModel.NativeFieldInfoPtr_SelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ProgramChangeReason>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlySourceViewModel.NativeFieldInfoPtr_SelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003821 RID: 14369
		// (get) Token: 0x0600B2D0 RID: 45776 RVA: 0x0032143C File Offset: 0x0031F63C
		// (set) Token: 0x0600B2D1 RID: 45777 RVA: 0x0005F8A4 File Offset: 0x0005DAA4
		public unsafe DroneSourceOptionEntry _currentSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlySourceViewModel.NativeFieldInfoPtr__currentSelection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneSourceOptionEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlySourceViewModel.NativeFieldInfoPtr__currentSelection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007505 RID: 29957
		private static readonly IntPtr NativeFieldInfoPtr_SelectionChanged;

		// Token: 0x04007506 RID: 29958
		private static readonly IntPtr NativeFieldInfoPtr__currentSelection;

		// Token: 0x04007507 RID: 29959
		private static readonly IntPtr NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x04007508 RID: 29960
		private static readonly IntPtr NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x04007509 RID: 29961
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneSourceOptionEntry_0;

		// Token: 0x0400750A RID: 29962
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskSourceType_0;

		// Token: 0x0400750B RID: 29963
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceType_Public_get_DroneTaskSourceType_0;

		// Token: 0x0400750C RID: 29964
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x0400750D RID: 29965
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400750E RID: 29966
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_0;

		// Token: 0x0400750F RID: 29967
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0;

		// Token: 0x04007510 RID: 29968
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneSourceOptionEntry_ProgramChangeReason_0;
	}
}
