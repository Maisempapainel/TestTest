using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x0200089A RID: 2202
	public class DroneProgramReadOnlyTargetViewModel : Il2CppSystem.Object
	{
		// Token: 0x0600B2D2 RID: 45778 RVA: 0x0032146C File Offset: 0x0031F66C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramReadOnlyTargetViewModel()
		{
			Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneProgramReadOnlyTargetViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr);
			DroneProgramReadOnlyTargetViewModel.NativeFieldInfoPtr_SelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, "SelectionChanged");
			DroneProgramReadOnlyTargetViewModel.NativeFieldInfoPtr__currentSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, "_currentSelection");
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685217);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685218);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685219);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_CurrentDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskTargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685220);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_TargetType_Public_get_DroneTaskTargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685221);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685222);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685223);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685224);
			DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneTargetOptionEntry_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr, 100685225);
		}

		// Token: 0x0600B2D3 RID: 45779 RVA: 0x00321578 File Offset: 0x0031F778
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227120, RefRangeEnd = 227122, XrefRangeStart = 227115, XrefRangeEnd = 227120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2D4 RID: 45780 RVA: 0x003215BC File Offset: 0x0031F7BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 227127, RefRangeEnd = 227129, XrefRangeStart = 227122, XrefRangeEnd = 227127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003829 RID: 14377
		// (get) Token: 0x0600B2D5 RID: 45781 RVA: 0x00321600 File Offset: 0x0031F800
		public unsafe DroneTargetOptionEntry CurrentSelection
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTargetOptionEntry>(intPtr3) : null;
			}
		}

		// Token: 0x1700382A RID: 14378
		// (get) Token: 0x0600B2D6 RID: 45782 RVA: 0x00321640 File Offset: 0x0031F840
		public unsafe IDroneUIProgramDefinition<DroneTaskTargetType> CurrentDefinition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_CurrentDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskTargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskTargetType>>(intPtr3) : null;
			}
		}

		// Token: 0x1700382B RID: 14379
		// (get) Token: 0x0600B2D7 RID: 45783 RVA: 0x00321680 File Offset: 0x0031F880
		public unsafe DroneTaskTargetType TargetType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227129, XrefRangeEnd = 227132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_TargetType_Public_get_DroneTaskTargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700382C RID: 14380
		// (get) Token: 0x0600B2D8 RID: 45784 RVA: 0x003216BC File Offset: 0x0031F8BC
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227132, XrefRangeEnd = 227143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x1700382D RID: 14381
		// (get) Token: 0x0600B2D9 RID: 45785 RVA: 0x003216FC File Offset: 0x0031F8FC
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227143, XrefRangeEnd = 227151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x0600B2DA RID: 45786 RVA: 0x0032173C File Offset: 0x0031F93C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 227157, RefRangeEnd = 227160, XrefRangeStart = 227151, XrefRangeEnd = 227157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramReadOnlyTargetViewModel(IDroneUIProgramDefinition<DroneTaskTargetType> targetDefinition, IdentifiableType singleTarget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramReadOnlyTargetViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(singleTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2DB RID: 45787 RVA: 0x0032179C File Offset: 0x0031F99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 227160, XrefRangeEnd = 227162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrentSelection(DroneTargetOptionEntry targetEntry, ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetEntry);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramReadOnlyTargetViewModel.NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneTargetOptionEntry_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B2DC RID: 45788 RVA: 0x0005F8C3 File Offset: 0x0005DAC3
		public DroneProgramReadOnlyTargetViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003827 RID: 14375
		// (get) Token: 0x0600B2DD RID: 45789 RVA: 0x003217EC File Offset: 0x0031F9EC
		// (set) Token: 0x0600B2DE RID: 45790 RVA: 0x0005F8CC File Offset: 0x0005DACC
		public unsafe Action<ProgramChangeReason> SelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyTargetViewModel.NativeFieldInfoPtr_SelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ProgramChangeReason>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyTargetViewModel.NativeFieldInfoPtr_SelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003828 RID: 14376
		// (get) Token: 0x0600B2DF RID: 45791 RVA: 0x0032181C File Offset: 0x0031FA1C
		// (set) Token: 0x0600B2E0 RID: 45792 RVA: 0x0005F8EB File Offset: 0x0005DAEB
		public unsafe DroneTargetOptionEntry _currentSelection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyTargetViewModel.NativeFieldInfoPtr__currentSelection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTargetOptionEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramReadOnlyTargetViewModel.NativeFieldInfoPtr__currentSelection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007511 RID: 29969
		private static readonly IntPtr NativeFieldInfoPtr_SelectionChanged;

		// Token: 0x04007512 RID: 29970
		private static readonly IntPtr NativeFieldInfoPtr__currentSelection;

		// Token: 0x04007513 RID: 29971
		private static readonly IntPtr NativeMethodInfoPtr_add_SelectionChanged_Public_Virtual_Final_New_add_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x04007514 RID: 29972
		private static readonly IntPtr NativeMethodInfoPtr_remove_SelectionChanged_Public_Virtual_Final_New_rem_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x04007515 RID: 29973
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSelection_Public_get_DroneTargetOptionEntry_0;

		// Token: 0x04007516 RID: 29974
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDefinition_Public_get_IDroneUIProgramDefinition_1_DroneTaskTargetType_0;

		// Token: 0x04007517 RID: 29975
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetType_Public_get_DroneTaskTargetType_0;

		// Token: 0x04007518 RID: 29976
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x04007519 RID: 29977
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400751A RID: 29978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x0400751B RID: 29979
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentSelection_Protected_Void_DroneTargetOptionEntry_ProgramChangeReason_0;
	}
}
