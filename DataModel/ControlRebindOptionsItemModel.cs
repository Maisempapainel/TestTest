using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D0C RID: 3340
	public class ControlRebindOptionsItemModel : OptionsItemModel
	{
		// Token: 0x060112E4 RID: 70372 RVA: 0x00456FD8 File Offset: 0x004551D8
		// Note: this type is marked as 'beforefieldinit'.
		static ControlRebindOptionsItemModel()
		{
			Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ControlRebindOptionsItemModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr);
			ControlRebindOptionsItemModel.NativeFieldInfoPtr_OnBindingSelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "OnBindingSelectionChanged");
			ControlRebindOptionsItemModel.NativeFieldInfoPtr_controlDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "controlDefinition");
			ControlRebindOptionsItemModel.NativeFieldInfoPtr_hasLocalBindingOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "hasLocalBindingOverride");
			ControlRebindOptionsItemModel.NativeFieldInfoPtr_inputBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "inputBinding");
			ControlRebindOptionsItemModel.NativeFieldInfoPtr_actionInstances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "actionInstances");
			ControlRebindOptionsItemModel.NativeFieldInfoPtr_effectiveBindingIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "effectiveBindingIndex");
			ControlRebindOptionsItemModel.NativeFieldInfoPtr__overlapTagBindingSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "_overlapTagBindingSet");
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_add_OnBindingSelectionChanged_Public_add_Void_Action_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696892);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_remove_OnBindingSelectionChanged_Public_rem_Void_Action_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696893);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_get_Binding_Public_get_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696894);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_set_Binding_Public_set_Void_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696895);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr__ctor_Public_Void_ControlBindingOptionsDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696896);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696897);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696898);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_HasValueToSerialize_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696899);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionItemDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696900);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696901);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_IsAllowedByOverlapListRules_Private_Boolean_ControlRebindOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696902);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_ConflictsWith_Public_Boolean_ControlRebindOptionsItemModel_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696903);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696904);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696905);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696906);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696907);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696908);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_DoRebindingOperation_Public_Void_Il2CppReferenceArray_1_InputDeviceAsset_Action_1_RebindingOperation_Action_1_RebindingOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696909);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_ClearBinding_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696910);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696911);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr__IsAllowedByOverlapListRules_b__18_0_Private_Boolean_ControlBindingTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696912);
			ControlRebindOptionsItemModel.NativeMethodInfoPtr__IsAllowedByOverlapListRules_b__18_1_Private_Boolean_ControlBindingTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, 100696913);
		}

		// Token: 0x060112E5 RID: 70373 RVA: 0x0045724C File Offset: 0x0045544C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343224, RefRangeEnd = 343225, XrefRangeStart = 343219, XrefRangeEnd = 343224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnBindingSelectionChanged(Action<InputBinding> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_add_OnBindingSelectionChanged_Public_add_Void_Action_1_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112E6 RID: 70374 RVA: 0x00457290 File Offset: 0x00455490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343230, RefRangeEnd = 343231, XrefRangeStart = 343225, XrefRangeEnd = 343230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnBindingSelectionChanged(Action<InputBinding> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_remove_OnBindingSelectionChanged_Public_rem_Void_Action_1_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005918 RID: 22808
		// (get) Token: 0x060112E7 RID: 70375 RVA: 0x004572D4 File Offset: 0x004554D4
		// (set) Token: 0x060112E8 RID: 70376 RVA: 0x0045730C File Offset: 0x0045550C
		public unsafe InputBinding Binding
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 343232, RefRangeEnd = 343237, XrefRangeStart = 343231, XrefRangeEnd = 343232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_get_Binding_Public_get_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new InputBinding(pointer);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 343238, RefRangeEnd = 343243, XrefRangeStart = 343237, XrefRangeEnd = 343238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_set_Binding_Public_set_Void_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060112E9 RID: 70377 RVA: 0x00457354 File Offset: 0x00455554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343324, RefRangeEnd = 343325, XrefRangeStart = 343243, XrefRangeEnd = 343324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ControlRebindOptionsItemModel(ControlBindingOptionsDefinition optionsItemDefinition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr__ctor_Public_Void_ControlBindingOptionsDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112EA RID: 70378 RVA: 0x004573A0 File Offset: 0x004555A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343325, XrefRangeEnd = 343337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject CreateOptionsControl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060112EB RID: 70379 RVA: 0x004573EC File Offset: 0x004555EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343337, XrefRangeEnd = 343342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060112EC RID: 70380 RVA: 0x00457438 File Offset: 0x00455638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343342, XrefRangeEnd = 343356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasValueToSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_HasValueToSerialize_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112ED RID: 70381 RVA: 0x00457480 File Offset: 0x00455680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343356, XrefRangeEnd = 343362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Push(OptionItemDataV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionItemDataV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112EE RID: 70382 RVA: 0x004574D0 File Offset: 0x004556D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343362, XrefRangeEnd = 343364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasUnsavedSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112EF RID: 70383 RVA: 0x00457518 File Offset: 0x00455718
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343369, RefRangeEnd = 343371, XrefRangeStart = 343364, XrefRangeEnd = 343369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAllowedByOverlapListRules(ControlRebindOptionsItemModel otherBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherBinding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_IsAllowedByOverlapListRules_Private_Boolean_ControlRebindOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112F0 RID: 70384 RVA: 0x00457568 File Offset: 0x00455768
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343379, RefRangeEnd = 343380, XrefRangeStart = 343371, XrefRangeEnd = 343379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ConflictsWith(ControlRebindOptionsItemModel otherBinding, InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherBinding);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_ConflictsWith_Public_Boolean_ControlRebindOptionsItemModel_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112F1 RID: 70385 RVA: 0x004575CC File Offset: 0x004557CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343380, XrefRangeEnd = 343393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DiscardSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F2 RID: 70386 RVA: 0x00457608 File Offset: 0x00455808
		[CallerCount(0)]
		public unsafe override void HandleApplyError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F3 RID: 70387 RVA: 0x00457644 File Offset: 0x00455844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343393, XrefRangeEnd = 343395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SaveSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F4 RID: 70388 RVA: 0x00457680 File Offset: 0x00455880
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyTemporaryValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F5 RID: 70389 RVA: 0x004576BC File Offset: 0x004558BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343395, XrefRangeEnd = 343398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplySelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F6 RID: 70390 RVA: 0x004576F8 File Offset: 0x004558F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343513, RefRangeEnd = 343514, XrefRangeStart = 343398, XrefRangeEnd = 343513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoRebindingOperation(Il2CppReferenceArray<InputDeviceAsset> allowedDeviceAssets, Action<InputActionRebindingExtensions.RebindingOperation> onComplete, Action<InputActionRebindingExtensions.RebindingOperation> onCancel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(allowedDeviceAssets);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onComplete);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onCancel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_DoRebindingOperation_Public_Void_Il2CppReferenceArray_1_InputDeviceAsset_Action_1_RebindingOperation_Action_1_RebindingOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F7 RID: 70391 RVA: 0x00457760 File Offset: 0x00455960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343514, XrefRangeEnd = 343520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearBinding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr_ClearBinding_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F8 RID: 70392 RVA: 0x00457794 File Offset: 0x00455994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343520, XrefRangeEnd = 343529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ControlRebindOptionsItemModel.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112F9 RID: 70393 RVA: 0x004577D0 File Offset: 0x004559D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343529, XrefRangeEnd = 343533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _IsAllowedByOverlapListRules_b__18_0(ControlBindingTag tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tag);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr__IsAllowedByOverlapListRules_b__18_0_Private_Boolean_ControlBindingTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112FA RID: 70394 RVA: 0x00457820 File Offset: 0x00455A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343533, XrefRangeEnd = 343537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _IsAllowedByOverlapListRules_b__18_1(ControlBindingTag tag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tag);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.NativeMethodInfoPtr__IsAllowedByOverlapListRules_b__18_1_Private_Boolean_ControlBindingTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060112FB RID: 70395 RVA: 0x00093A8C File Offset: 0x00091C8C
		public ControlRebindOptionsItemModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005911 RID: 22801
		// (get) Token: 0x060112FC RID: 70396 RVA: 0x00457870 File Offset: 0x00455A70
		// (set) Token: 0x060112FD RID: 70397 RVA: 0x00093A95 File Offset: 0x00091C95
		public unsafe Action<InputBinding> OnBindingSelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_OnBindingSelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputBinding>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_OnBindingSelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005912 RID: 22802
		// (get) Token: 0x060112FE RID: 70398 RVA: 0x004578A0 File Offset: 0x00455AA0
		// (set) Token: 0x060112FF RID: 70399 RVA: 0x00093AB4 File Offset: 0x00091CB4
		public unsafe ControlBindingOptionsDefinition controlDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_controlDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlBindingOptionsDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_controlDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005913 RID: 22803
		// (get) Token: 0x06011300 RID: 70400 RVA: 0x004578D0 File Offset: 0x00455AD0
		// (set) Token: 0x06011301 RID: 70401 RVA: 0x00093AD3 File Offset: 0x00091CD3
		public unsafe bool hasLocalBindingOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_hasLocalBindingOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_hasLocalBindingOverride)) = value;
			}
		}

		// Token: 0x17005914 RID: 22804
		// (get) Token: 0x06011302 RID: 70402 RVA: 0x004578F8 File Offset: 0x00455AF8
		// (set) Token: 0x06011303 RID: 70403 RVA: 0x00093AEE File Offset: 0x00091CEE
		public InputBinding inputBinding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_inputBinding);
				return new InputBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_inputBinding), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005915 RID: 22805
		// (get) Token: 0x06011304 RID: 70404 RVA: 0x00457928 File Offset: 0x00455B28
		// (set) Token: 0x06011305 RID: 70405 RVA: 0x00093B1C File Offset: 0x00091D1C
		public unsafe Il2CppReferenceArray<InputAction> actionInstances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_actionInstances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputAction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_actionInstances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005916 RID: 22806
		// (get) Token: 0x06011306 RID: 70406 RVA: 0x00457958 File Offset: 0x00455B58
		// (set) Token: 0x06011307 RID: 70407 RVA: 0x00093B3B File Offset: 0x00091D3B
		public unsafe int effectiveBindingIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_effectiveBindingIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr_effectiveBindingIndex)) = value;
			}
		}

		// Token: 0x17005917 RID: 22807
		// (get) Token: 0x06011308 RID: 70408 RVA: 0x00457980 File Offset: 0x00455B80
		// (set) Token: 0x06011309 RID: 70409 RVA: 0x00093B56 File Offset: 0x00091D56
		public unsafe HashSet<string> _overlapTagBindingSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr__overlapTagBindingSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.NativeFieldInfoPtr__overlapTagBindingSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B246 RID: 45638
		private static readonly IntPtr NativeFieldInfoPtr_OnBindingSelectionChanged;

		// Token: 0x0400B247 RID: 45639
		private static readonly IntPtr NativeFieldInfoPtr_controlDefinition;

		// Token: 0x0400B248 RID: 45640
		private static readonly IntPtr NativeFieldInfoPtr_hasLocalBindingOverride;

		// Token: 0x0400B249 RID: 45641
		private static readonly IntPtr NativeFieldInfoPtr_inputBinding;

		// Token: 0x0400B24A RID: 45642
		private static readonly IntPtr NativeFieldInfoPtr_actionInstances;

		// Token: 0x0400B24B RID: 45643
		private static readonly IntPtr NativeFieldInfoPtr_effectiveBindingIndex;

		// Token: 0x0400B24C RID: 45644
		private static readonly IntPtr NativeFieldInfoPtr__overlapTagBindingSet;

		// Token: 0x0400B24D RID: 45645
		private static readonly IntPtr NativeMethodInfoPtr_add_OnBindingSelectionChanged_Public_add_Void_Action_1_InputBinding_0;

		// Token: 0x0400B24E RID: 45646
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnBindingSelectionChanged_Public_rem_Void_Action_1_InputBinding_0;

		// Token: 0x0400B24F RID: 45647
		private static readonly IntPtr NativeMethodInfoPtr_get_Binding_Public_get_InputBinding_0;

		// Token: 0x0400B250 RID: 45648
		private static readonly IntPtr NativeMethodInfoPtr_set_Binding_Public_set_Void_InputBinding_0;

		// Token: 0x0400B251 RID: 45649
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ControlBindingOptionsDefinition_0;

		// Token: 0x0400B252 RID: 45650
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0;

		// Token: 0x0400B253 RID: 45651
		private static readonly IntPtr NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0;

		// Token: 0x0400B254 RID: 45652
		private static readonly IntPtr NativeMethodInfoPtr_HasValueToSerialize_Public_Virtual_Boolean_0;

		// Token: 0x0400B255 RID: 45653
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionItemDataV01_0;

		// Token: 0x0400B256 RID: 45654
		private static readonly IntPtr NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0;

		// Token: 0x0400B257 RID: 45655
		private static readonly IntPtr NativeMethodInfoPtr_IsAllowedByOverlapListRules_Private_Boolean_ControlRebindOptionsItemModel_0;

		// Token: 0x0400B258 RID: 45656
		private static readonly IntPtr NativeMethodInfoPtr_ConflictsWith_Public_Boolean_ControlRebindOptionsItemModel_InputBinding_0;

		// Token: 0x0400B259 RID: 45657
		private static readonly IntPtr NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0;

		// Token: 0x0400B25A RID: 45658
		private static readonly IntPtr NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0;

		// Token: 0x0400B25B RID: 45659
		private static readonly IntPtr NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0;

		// Token: 0x0400B25C RID: 45660
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0;

		// Token: 0x0400B25D RID: 45661
		private static readonly IntPtr NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0;

		// Token: 0x0400B25E RID: 45662
		private static readonly IntPtr NativeMethodInfoPtr_DoRebindingOperation_Public_Void_Il2CppReferenceArray_1_InputDeviceAsset_Action_1_RebindingOperation_Action_1_RebindingOperation_0;

		// Token: 0x0400B25F RID: 45663
		private static readonly IntPtr NativeMethodInfoPtr_ClearBinding_Private_Void_0;

		// Token: 0x0400B260 RID: 45664
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x0400B261 RID: 45665
		private static readonly IntPtr NativeMethodInfoPtr__IsAllowedByOverlapListRules_b__18_0_Private_Boolean_ControlBindingTag_0;

		// Token: 0x0400B262 RID: 45666
		private static readonly IntPtr NativeMethodInfoPtr__IsAllowedByOverlapListRules_b__18_1_Private_Boolean_ControlBindingTag_0;

		// Token: 0x02001853 RID: 6227
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ControlRebindOptionsItemModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019A59 RID: 105049 RVA: 0x005F7DB4 File Offset: 0x005F5FB4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr);
				ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, "<>9");
				ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, "<>9__12_0");
				ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, "<>9__12_1");
				ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, "<>9__12_2");
				ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__25_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, "<>9__25_4");
				ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__25_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, "<>9__25_7");
				ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, 100696915);
				ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__12_0_Internal_String_ControlBindingTag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, 100696916);
				ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__12_1_Internal_InputAction_InputActionReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, 100696917);
				ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__12_2_Internal_Void_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, 100696918);
				ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr__DoRebindingOperation_b__25_4_Internal_LocalizedString_ControlRebindOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, 100696919);
				ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr__DoRebindingOperation_b__25_7_Internal_Void_ControlRebindOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr, 100696920);
			}

			// Token: 0x06019A5A RID: 105050 RVA: 0x005F7ED0 File Offset: 0x005F60D0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A5B RID: 105051 RVA: 0x005F7F0C File Offset: 0x005F610C
			[CallerCount(0)]
			public unsafe string __ctor_b__12_0(ControlBindingTag binding)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binding);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__12_0_Internal_String_ControlBindingTag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019A5C RID: 105052 RVA: 0x005F7F54 File Offset: 0x005F6154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343125, XrefRangeEnd = 343127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe InputAction __ctor_b__12_1(InputActionReference actionReference)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(actionReference);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__12_1_Internal_InputAction_InputActionReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputAction>(intPtr3) : null;
			}

			// Token: 0x06019A5D RID: 105053 RVA: 0x005F7FA4 File Offset: 0x005F61A4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__12_2(InputBinding <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(<p0>));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__12_2_Internal_Void_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A5E RID: 105054 RVA: 0x005F7FEC File Offset: 0x005F61EC
			[CallerCount(0)]
			public unsafe LocalizedString _DoRebindingOperation_b__25_4(ControlRebindOptionsItemModel item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr__DoRebindingOperation_b__25_4_Internal_LocalizedString_ControlRebindOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}

			// Token: 0x06019A5F RID: 105055 RVA: 0x005F803C File Offset: 0x005F623C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343127, XrefRangeEnd = 343133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__25_7(ControlRebindOptionsItemModel bind)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bind);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c.NativeMethodInfoPtr__DoRebindingOperation_b__25_7_Internal_Void_ControlRebindOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A60 RID: 105056 RVA: 0x000D640E File Offset: 0x000D460E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082CD RID: 33485
			// (get) Token: 0x06019A61 RID: 105057 RVA: 0x005F8080 File Offset: 0x005F6280
			// (set) Token: 0x06019A62 RID: 105058 RVA: 0x000D6417 File Offset: 0x000D4617
			public unsafe static ControlRebindOptionsItemModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlRebindOptionsItemModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082CE RID: 33486
			// (get) Token: 0x06019A63 RID: 105059 RVA: 0x005F80A8 File Offset: 0x005F62A8
			// (set) Token: 0x06019A64 RID: 105060 RVA: 0x000D6429 File Offset: 0x000D4629
			public unsafe static Func<ControlBindingTag, string> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ControlBindingTag, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082CF RID: 33487
			// (get) Token: 0x06019A65 RID: 105061 RVA: 0x005F80D0 File Offset: 0x005F62D0
			// (set) Token: 0x06019A66 RID: 105062 RVA: 0x000D643B File Offset: 0x000D463B
			public unsafe static Func<InputActionReference, InputAction> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<InputActionReference, InputAction>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D0 RID: 33488
			// (get) Token: 0x06019A67 RID: 105063 RVA: 0x005F80F8 File Offset: 0x005F62F8
			// (set) Token: 0x06019A68 RID: 105064 RVA: 0x000D644D File Offset: 0x000D464D
			public unsafe static Action<InputBinding> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputBinding>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D1 RID: 33489
			// (get) Token: 0x06019A69 RID: 105065 RVA: 0x005F8120 File Offset: 0x005F6320
			// (set) Token: 0x06019A6A RID: 105066 RVA: 0x000D645F File Offset: 0x000D465F
			public unsafe static Func<ControlRebindOptionsItemModel, LocalizedString> __9__25_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__25_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ControlRebindOptionsItemModel, LocalizedString>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__25_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D2 RID: 33490
			// (get) Token: 0x06019A6B RID: 105067 RVA: 0x005F8148 File Offset: 0x005F6348
			// (set) Token: 0x06019A6C RID: 105068 RVA: 0x000D6471 File Offset: 0x000D4671
			public unsafe static Action<ControlRebindOptionsItemModel> __9__25_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__25_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ControlRebindOptionsItemModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ControlRebindOptionsItemModel.__c.NativeFieldInfoPtr___9__25_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401090D RID: 67853
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401090E RID: 67854
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0401090F RID: 67855
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x04010910 RID: 67856
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x04010911 RID: 67857
			private static readonly IntPtr NativeFieldInfoPtr___9__25_4;

			// Token: 0x04010912 RID: 67858
			private static readonly IntPtr NativeFieldInfoPtr___9__25_7;

			// Token: 0x04010913 RID: 67859
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010914 RID: 67860
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__12_0_Internal_String_ControlBindingTag_0;

			// Token: 0x04010915 RID: 67861
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__12_1_Internal_InputAction_InputActionReference_0;

			// Token: 0x04010916 RID: 67862
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__12_2_Internal_Void_InputBinding_0;

			// Token: 0x04010917 RID: 67863
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__25_4_Internal_LocalizedString_ControlRebindOptionsItemModel_0;

			// Token: 0x04010918 RID: 67864
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__25_7_Internal_Void_ControlRebindOptionsItemModel_0;
		}

		// Token: 0x02001854 RID: 6228
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ControlRebindOptionsItemModel+<>c__DisplayClass25_0")]
		public sealed class __c__DisplayClass25_0 : Il2CppSystem.Object
		{
			// Token: 0x06019A6D RID: 105069 RVA: 0x005F8170 File Offset: 0x005F6370
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass25_0()
			{
				Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "<>c__DisplayClass25_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr);
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "<>4__this");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_keybindingUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "keybindingUI");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_onComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "onComplete");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_originalBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "originalBinding");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_allowedDeviceAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "allowedDeviceAssets");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_onCancel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "onCancel");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_rebindingOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, "rebindingOperation");
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, 100696921);
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__0_Internal_Void_RebindingOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, 100696922);
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__1_Internal_Void_RebindingOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, 100696923);
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__2_Internal_Void_RebindingOperation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, 100696924);
				ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__3_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr, 100696925);
			}

			// Token: 0x06019A6E RID: 105070 RVA: 0x005F828C File Offset: 0x005F648C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass25_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A6F RID: 105071 RVA: 0x005F82C8 File Offset: 0x005F64C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343133, XrefRangeEnd = 343172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__0(InputActionRebindingExtensions.RebindingOperation rebind)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rebind);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__0_Internal_Void_RebindingOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A70 RID: 105072 RVA: 0x005F830C File Offset: 0x005F650C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343172, XrefRangeEnd = 343179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__1(InputActionRebindingExtensions.RebindingOperation rebind)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rebind);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__1_Internal_Void_RebindingOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A71 RID: 105073 RVA: 0x005F8350 File Offset: 0x005F6550
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343179, XrefRangeEnd = 343194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__2(InputActionRebindingExtensions.RebindingOperation operation, string path)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__2_Internal_Void_RebindingOperation_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A72 RID: 105074 RVA: 0x005F83A4 File Offset: 0x005F65A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343194, XrefRangeEnd = 343196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeMethodInfoPtr__DoRebindingOperation_b__3_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A73 RID: 105075 RVA: 0x000D6483 File Offset: 0x000D4683
			public __c__DisplayClass25_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082D3 RID: 33491
			// (get) Token: 0x06019A74 RID: 105076 RVA: 0x005F83D8 File Offset: 0x005F65D8
			// (set) Token: 0x06019A75 RID: 105077 RVA: 0x000D648C File Offset: 0x000D468C
			public unsafe ControlRebindOptionsItemModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlRebindOptionsItemModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D4 RID: 33492
			// (get) Token: 0x06019A76 RID: 105078 RVA: 0x005F8408 File Offset: 0x005F6608
			// (set) Token: 0x06019A77 RID: 105079 RVA: 0x000D64AB File Offset: 0x000D46AB
			public unsafe PopupPrompt keybindingUI
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_keybindingUI);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PopupPrompt>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_keybindingUI), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D5 RID: 33493
			// (get) Token: 0x06019A78 RID: 105080 RVA: 0x005F8438 File Offset: 0x005F6638
			// (set) Token: 0x06019A79 RID: 105081 RVA: 0x000D64CA File Offset: 0x000D46CA
			public unsafe Action<InputActionRebindingExtensions.RebindingOperation> onComplete
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_onComplete);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputActionRebindingExtensions.RebindingOperation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_onComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D6 RID: 33494
			// (get) Token: 0x06019A7A RID: 105082 RVA: 0x005F8468 File Offset: 0x005F6668
			// (set) Token: 0x06019A7B RID: 105083 RVA: 0x000D64E9 File Offset: 0x000D46E9
			public InputBinding originalBinding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_originalBinding);
					return new InputBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_originalBinding), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170082D7 RID: 33495
			// (get) Token: 0x06019A7C RID: 105084 RVA: 0x005F8498 File Offset: 0x005F6698
			// (set) Token: 0x06019A7D RID: 105085 RVA: 0x000D6517 File Offset: 0x000D4717
			public unsafe Il2CppReferenceArray<InputDeviceAsset> allowedDeviceAssets
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_allowedDeviceAssets);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputDeviceAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_allowedDeviceAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D8 RID: 33496
			// (get) Token: 0x06019A7E RID: 105086 RVA: 0x005F84C8 File Offset: 0x005F66C8
			// (set) Token: 0x06019A7F RID: 105087 RVA: 0x000D6536 File Offset: 0x000D4736
			public unsafe Action<InputActionRebindingExtensions.RebindingOperation> onCancel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_onCancel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InputActionRebindingExtensions.RebindingOperation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_onCancel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082D9 RID: 33497
			// (get) Token: 0x06019A80 RID: 105088 RVA: 0x005F84F8 File Offset: 0x005F66F8
			// (set) Token: 0x06019A81 RID: 105089 RVA: 0x000D6555 File Offset: 0x000D4755
			public unsafe InputActionRebindingExtensions.RebindingOperation rebindingOperation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_rebindingOperation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionRebindingExtensions.RebindingOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_0.NativeFieldInfoPtr_rebindingOperation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010919 RID: 67865
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401091A RID: 67866
			private static readonly IntPtr NativeFieldInfoPtr_keybindingUI;

			// Token: 0x0401091B RID: 67867
			private static readonly IntPtr NativeFieldInfoPtr_onComplete;

			// Token: 0x0401091C RID: 67868
			private static readonly IntPtr NativeFieldInfoPtr_originalBinding;

			// Token: 0x0401091D RID: 67869
			private static readonly IntPtr NativeFieldInfoPtr_allowedDeviceAssets;

			// Token: 0x0401091E RID: 67870
			private static readonly IntPtr NativeFieldInfoPtr_onCancel;

			// Token: 0x0401091F RID: 67871
			private static readonly IntPtr NativeFieldInfoPtr_rebindingOperation;

			// Token: 0x04010920 RID: 67872
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010921 RID: 67873
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__0_Internal_Void_RebindingOperation_0;

			// Token: 0x04010922 RID: 67874
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__1_Internal_Void_RebindingOperation_0;

			// Token: 0x04010923 RID: 67875
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__2_Internal_Void_RebindingOperation_String_0;

			// Token: 0x04010924 RID: 67876
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__3_Internal_Void_0;
		}

		// Token: 0x02001855 RID: 6229
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ControlRebindOptionsItemModel+<>c__DisplayClass25_1")]
		public sealed class __c__DisplayClass25_1 : Il2CppSystem.Object
		{
			// Token: 0x06019A82 RID: 105090 RVA: 0x005F8528 File Offset: 0x005F6728
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass25_1()
			{
				Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ControlRebindOptionsItemModel>.NativeClassPtr, "<>c__DisplayClass25_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr);
				ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_conflicts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr, "conflicts");
				ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_rebind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr, "rebind");
				ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_field_Public___c__DisplayClass25_0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr, "CS$<>8__locals1");
				ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr, 100696926);
				ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeMethodInfoPtr__DoRebindingOperation_b__5_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr, 100696927);
				ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeMethodInfoPtr__DoRebindingOperation_b__6_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr, 100696928);
			}

			// Token: 0x06019A83 RID: 105091 RVA: 0x005F85CC File Offset: 0x005F67CC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass25_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ControlRebindOptionsItemModel.__c__DisplayClass25_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A84 RID: 105092 RVA: 0x005F8608 File Offset: 0x005F6808
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343196, XrefRangeEnd = 343216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__5()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeMethodInfoPtr__DoRebindingOperation_b__5_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A85 RID: 105093 RVA: 0x005F863C File Offset: 0x005F683C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343216, XrefRangeEnd = 343219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DoRebindingOperation_b__6()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeMethodInfoPtr__DoRebindingOperation_b__6_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A86 RID: 105094 RVA: 0x000D6574 File Offset: 0x000D4774
			public __c__DisplayClass25_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082DA RID: 33498
			// (get) Token: 0x06019A87 RID: 105095 RVA: 0x005F8670 File Offset: 0x005F6870
			// (set) Token: 0x06019A88 RID: 105096 RVA: 0x000D657D File Offset: 0x000D477D
			public unsafe List<ControlRebindOptionsItemModel> conflicts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_conflicts);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ControlRebindOptionsItemModel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_conflicts), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082DB RID: 33499
			// (get) Token: 0x06019A89 RID: 105097 RVA: 0x005F86A0 File Offset: 0x005F68A0
			// (set) Token: 0x06019A8A RID: 105098 RVA: 0x000D659C File Offset: 0x000D479C
			public unsafe InputActionRebindingExtensions.RebindingOperation rebind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_rebind);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionRebindingExtensions.RebindingOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_rebind), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082DC RID: 33500
			// (get) Token: 0x06019A8B RID: 105099 RVA: 0x005F86D0 File Offset: 0x005F68D0
			// (set) Token: 0x06019A8C RID: 105100 RVA: 0x000D65BB File Offset: 0x000D47BB
			public unsafe ControlRebindOptionsItemModel.__c__DisplayClass25_0 field_Public___c__DisplayClass25_0_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_field_Public___c__DisplayClass25_0_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ControlRebindOptionsItemModel.__c__DisplayClass25_0>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ControlRebindOptionsItemModel.__c__DisplayClass25_1.NativeFieldInfoPtr_field_Public___c__DisplayClass25_0_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010925 RID: 67877
			private static readonly IntPtr NativeFieldInfoPtr_conflicts;

			// Token: 0x04010926 RID: 67878
			private static readonly IntPtr NativeFieldInfoPtr_rebind;

			// Token: 0x04010927 RID: 67879
			private static readonly IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass25_0_0;

			// Token: 0x04010928 RID: 67880
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010929 RID: 67881
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__5_Internal_Void_0;

			// Token: 0x0401092A RID: 67882
			private static readonly IntPtr NativeMethodInfoPtr__DoRebindingOperation_b__6_Internal_Void_0;
		}
	}
}
