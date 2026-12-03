using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D2D RID: 3373
	public class PresetOptionsItemModel : OptionsItemModel
	{
		// Token: 0x06011714 RID: 71444 RVA: 0x00467E74 File Offset: 0x00466074
		// Note: this type is marked as 'beforefieldinit'.
		static PresetOptionsItemModel()
		{
			Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PresetOptionsItemModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr);
			PresetOptionsItemModel.NativeFieldInfoPtr_OnSelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "OnSelectionChanged");
			PresetOptionsItemModel.NativeFieldInfoPtr_OnTempSelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "OnTempSelectionChanged");
			PresetOptionsItemModel.NativeFieldInfoPtr__presetOptionsItemDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "_presetOptionsItemDefinition");
			PresetOptionsItemModel.NativeFieldInfoPtr__presets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "_presets");
			PresetOptionsItemModel.NativeFieldInfoPtr__tempPresetIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "_tempPresetIndex");
			PresetOptionsItemModel.NativeMethodInfoPtr_add_OnSelectionChanged_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697591);
			PresetOptionsItemModel.NativeMethodInfoPtr_remove_OnSelectionChanged_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697592);
			PresetOptionsItemModel.NativeMethodInfoPtr_add_OnTempSelectionChanged_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697593);
			PresetOptionsItemModel.NativeMethodInfoPtr_remove_OnTempSelectionChanged_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697594);
			PresetOptionsItemModel.NativeMethodInfoPtr_get_PresetOptionsItemDefinition_Public_get_PresetOptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697595);
			PresetOptionsItemModel.NativeMethodInfoPtr_get_CurrentPresetIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697596);
			PresetOptionsItemModel.NativeMethodInfoPtr_set_CurrentPresetIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697597);
			PresetOptionsItemModel.NativeMethodInfoPtr_get_TempPresetIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697598);
			PresetOptionsItemModel.NativeMethodInfoPtr_set_TempPresetIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697599);
			PresetOptionsItemModel.NativeMethodInfoPtr_get_OptionPresetCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697600);
			PresetOptionsItemModel.NativeMethodInfoPtr_get_WrapAround_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697601);
			PresetOptionsItemModel.NativeMethodInfoPtr__ctor_Public_Void_PresetOptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697602);
			PresetOptionsItemModel.NativeMethodInfoPtr_RebuildOptions_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697603);
			PresetOptionsItemModel.NativeMethodInfoPtr_AreCachedOptionsValid_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697604);
			PresetOptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697605);
			PresetOptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697606);
			PresetOptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697607);
			PresetOptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697608);
			PresetOptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697609);
			PresetOptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697610);
			PresetOptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697611);
			PresetOptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697612);
			PresetOptionsItemModel.NativeMethodInfoPtr_ApplyValue_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697613);
			PresetOptionsItemModel.NativeMethodInfoPtr_SelectValue_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697614);
			PresetOptionsItemModel.NativeMethodInfoPtr_SelectAndSaveValue_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697615);
			PresetOptionsItemModel.NativeMethodInfoPtr_GetLabelForPreset_Public_LocalizedString_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697616);
			PresetOptionsItemModel.NativeMethodInfoPtr_GetLocaleOverrideForPreset_Public_Locale_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697617);
			PresetOptionsItemModel.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697618);
			PresetOptionsItemModel.NativeMethodInfoPtr__get_CurrentPresetIndex_b__11_0_Private_Boolean_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, 100697619);
		}

		// Token: 0x06011715 RID: 71445 RVA: 0x0046814C File Offset: 0x0046634C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349572, XrefRangeEnd = 349577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnSelectionChanged(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_add_OnSelectionChanged_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011716 RID: 71446 RVA: 0x00468190 File Offset: 0x00466390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349577, XrefRangeEnd = 349582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnSelectionChanged(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_remove_OnSelectionChanged_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011717 RID: 71447 RVA: 0x004681D4 File Offset: 0x004663D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349587, RefRangeEnd = 349589, XrefRangeStart = 349582, XrefRangeEnd = 349587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnTempSelectionChanged(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_add_OnTempSelectionChanged_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011718 RID: 71448 RVA: 0x00468218 File Offset: 0x00466418
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349594, RefRangeEnd = 349595, XrefRangeStart = 349589, XrefRangeEnd = 349594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnTempSelectionChanged(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_remove_OnTempSelectionChanged_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005A2C RID: 23084
		// (get) Token: 0x06011719 RID: 71449 RVA: 0x0046825C File Offset: 0x0046645C
		public unsafe PresetOptionsItemDefinition PresetOptionsItemDefinition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_get_PresetOptionsItemDefinition_Public_get_PresetOptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x17005A2D RID: 23085
		// (get) Token: 0x0601171A RID: 71450 RVA: 0x0046829C File Offset: 0x0046649C
		// (set) Token: 0x0601171B RID: 71451 RVA: 0x004682D8 File Offset: 0x004664D8
		public unsafe int CurrentPresetIndex
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 349604, RefRangeEnd = 349618, XrefRangeStart = 349595, XrefRangeEnd = 349604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_get_CurrentPresetIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 349623, RefRangeEnd = 349626, XrefRangeStart = 349618, XrefRangeEnd = 349623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_set_CurrentPresetIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005A2E RID: 23086
		// (get) Token: 0x0601171C RID: 71452 RVA: 0x00468318 File Offset: 0x00466518
		// (set) Token: 0x0601171D RID: 71453 RVA: 0x00468354 File Offset: 0x00466554
		public unsafe int TempPresetIndex
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 99475, RefRangeEnd = 99478, XrefRangeStart = 99475, XrefRangeEnd = 99478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_get_TempPresetIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 349626, RefRangeEnd = 349632, XrefRangeStart = 349626, XrefRangeEnd = 349626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_set_TempPresetIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005A2F RID: 23087
		// (get) Token: 0x0601171E RID: 71454 RVA: 0x00468394 File Offset: 0x00466594
		public unsafe int OptionPresetCount
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 349633, RefRangeEnd = 349644, XrefRangeStart = 349632, XrefRangeEnd = 349633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_get_OptionPresetCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005A30 RID: 23088
		// (get) Token: 0x0601171F RID: 71455 RVA: 0x004683D0 File Offset: 0x004665D0
		public unsafe bool WrapAround
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 349644, RefRangeEnd = 349645, XrefRangeStart = 349644, XrefRangeEnd = 349644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_get_WrapAround_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011720 RID: 71456 RVA: 0x0046840C File Offset: 0x0046660C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349680, RefRangeEnd = 349681, XrefRangeStart = 349645, XrefRangeEnd = 349680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PresetOptionsItemModel(PresetOptionsItemDefinition optionsItemDefinition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr__ctor_Public_Void_PresetOptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011721 RID: 71457 RVA: 0x00468458 File Offset: 0x00466658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349681, XrefRangeEnd = 349716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RebuildOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_RebuildOptions_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011722 RID: 71458 RVA: 0x00468494 File Offset: 0x00466694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349716, XrefRangeEnd = 349726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool AreCachedOptionsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_AreCachedOptionsValid_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011723 RID: 71459 RVA: 0x004684DC File Offset: 0x004666DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349726, XrefRangeEnd = 349738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject CreateOptionsControl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06011724 RID: 71460 RVA: 0x00468528 File Offset: 0x00466728
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06011725 RID: 71461 RVA: 0x00468574 File Offset: 0x00466774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349738, XrefRangeEnd = 349739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasUnsavedSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011726 RID: 71462 RVA: 0x004685BC File Offset: 0x004667BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349739, XrefRangeEnd = 349743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DiscardSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011727 RID: 71463 RVA: 0x004685F8 File Offset: 0x004667F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349743, XrefRangeEnd = 349744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleApplyError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011728 RID: 71464 RVA: 0x00468634 File Offset: 0x00466834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349744, XrefRangeEnd = 349745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyTemporaryValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011729 RID: 71465 RVA: 0x00468670 File Offset: 0x00466870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349745, XrefRangeEnd = 349758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SaveSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601172A RID: 71466 RVA: 0x004686AC File Offset: 0x004668AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349758, XrefRangeEnd = 349760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplySelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601172B RID: 71467 RVA: 0x004686E8 File Offset: 0x004668E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 349760, RefRangeEnd = 349763, XrefRangeStart = 349760, XrefRangeEnd = 349760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_ApplyValue_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601172C RID: 71468 RVA: 0x00468728 File Offset: 0x00466928
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 349626, RefRangeEnd = 349632, XrefRangeStart = 349626, XrefRangeEnd = 349632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_SelectValue_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601172D RID: 71469 RVA: 0x00468768 File Offset: 0x00466968
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349764, RefRangeEnd = 349766, XrefRangeStart = 349763, XrefRangeEnd = 349764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectAndSaveValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_SelectAndSaveValue_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601172E RID: 71470 RVA: 0x004687A8 File Offset: 0x004669A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349769, RefRangeEnd = 349770, XrefRangeStart = 349766, XrefRangeEnd = 349769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetLabelForPreset(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_GetLabelForPreset_Public_LocalizedString_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0601172F RID: 71471 RVA: 0x004687F4 File Offset: 0x004669F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349773, RefRangeEnd = 349774, XrefRangeStart = 349770, XrefRangeEnd = 349773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Locale GetLocaleOverrideForPreset(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr_GetLocaleOverrideForPreset_Public_Locale_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Locale>(intPtr3) : null;
		}

		// Token: 0x06011730 RID: 71472 RVA: 0x00468840 File Offset: 0x00466A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349774, XrefRangeEnd = 349775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemModel.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011731 RID: 71473 RVA: 0x0046887C File Offset: 0x00466A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349775, XrefRangeEnd = 349777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _get_CurrentPresetIndex_b__11_0(OptionPresetSet.OptionPreset preset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(preset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.NativeMethodInfoPtr__get_CurrentPresetIndex_b__11_0_Private_Boolean_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011732 RID: 71474 RVA: 0x0009570A File Offset: 0x0009390A
		public PresetOptionsItemModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A27 RID: 23079
		// (get) Token: 0x06011733 RID: 71475 RVA: 0x004688CC File Offset: 0x00466ACC
		// (set) Token: 0x06011734 RID: 71476 RVA: 0x00095713 File Offset: 0x00093913
		public unsafe Action<int> OnSelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr_OnSelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr_OnSelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A28 RID: 23080
		// (get) Token: 0x06011735 RID: 71477 RVA: 0x004688FC File Offset: 0x00466AFC
		// (set) Token: 0x06011736 RID: 71478 RVA: 0x00095732 File Offset: 0x00093932
		public unsafe Action<int> OnTempSelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr_OnTempSelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr_OnTempSelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A29 RID: 23081
		// (get) Token: 0x06011737 RID: 71479 RVA: 0x0046892C File Offset: 0x00466B2C
		// (set) Token: 0x06011738 RID: 71480 RVA: 0x00095751 File Offset: 0x00093951
		public unsafe PresetOptionsItemDefinition _presetOptionsItemDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr__presetOptionsItemDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr__presetOptionsItemDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A2A RID: 23082
		// (get) Token: 0x06011739 RID: 71481 RVA: 0x0046895C File Offset: 0x00466B5C
		// (set) Token: 0x0601173A RID: 71482 RVA: 0x00095770 File Offset: 0x00093970
		public unsafe OptionPresetSet _presets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr__presets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr__presets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A2B RID: 23083
		// (get) Token: 0x0601173B RID: 71483 RVA: 0x0046898C File Offset: 0x00466B8C
		// (set) Token: 0x0601173C RID: 71484 RVA: 0x0009578F File Offset: 0x0009398F
		public unsafe int _tempPresetIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr__tempPresetIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.NativeFieldInfoPtr__tempPresetIndex)) = value;
			}
		}

		// Token: 0x0400B542 RID: 46402
		private static readonly IntPtr NativeFieldInfoPtr_OnSelectionChanged;

		// Token: 0x0400B543 RID: 46403
		private static readonly IntPtr NativeFieldInfoPtr_OnTempSelectionChanged;

		// Token: 0x0400B544 RID: 46404
		private static readonly IntPtr NativeFieldInfoPtr__presetOptionsItemDefinition;

		// Token: 0x0400B545 RID: 46405
		private static readonly IntPtr NativeFieldInfoPtr__presets;

		// Token: 0x0400B546 RID: 46406
		private static readonly IntPtr NativeFieldInfoPtr__tempPresetIndex;

		// Token: 0x0400B547 RID: 46407
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSelectionChanged_Public_add_Void_Action_1_Int32_0;

		// Token: 0x0400B548 RID: 46408
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSelectionChanged_Public_rem_Void_Action_1_Int32_0;

		// Token: 0x0400B549 RID: 46409
		private static readonly IntPtr NativeMethodInfoPtr_add_OnTempSelectionChanged_Public_add_Void_Action_1_Int32_0;

		// Token: 0x0400B54A RID: 46410
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempSelectionChanged_Public_rem_Void_Action_1_Int32_0;

		// Token: 0x0400B54B RID: 46411
		private static readonly IntPtr NativeMethodInfoPtr_get_PresetOptionsItemDefinition_Public_get_PresetOptionsItemDefinition_0;

		// Token: 0x0400B54C RID: 46412
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentPresetIndex_Public_get_Int32_0;

		// Token: 0x0400B54D RID: 46413
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentPresetIndex_Public_set_Void_Int32_0;

		// Token: 0x0400B54E RID: 46414
		private static readonly IntPtr NativeMethodInfoPtr_get_TempPresetIndex_Public_get_Int32_0;

		// Token: 0x0400B54F RID: 46415
		private static readonly IntPtr NativeMethodInfoPtr_set_TempPresetIndex_Public_set_Void_Int32_0;

		// Token: 0x0400B550 RID: 46416
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionPresetCount_Public_get_Int32_0;

		// Token: 0x0400B551 RID: 46417
		private static readonly IntPtr NativeMethodInfoPtr_get_WrapAround_Public_get_Boolean_0;

		// Token: 0x0400B552 RID: 46418
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PresetOptionsItemDefinition_0;

		// Token: 0x0400B553 RID: 46419
		private static readonly IntPtr NativeMethodInfoPtr_RebuildOptions_Public_Virtual_Void_0;

		// Token: 0x0400B554 RID: 46420
		private static readonly IntPtr NativeMethodInfoPtr_AreCachedOptionsValid_Public_Virtual_Boolean_0;

		// Token: 0x0400B555 RID: 46421
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0;

		// Token: 0x0400B556 RID: 46422
		private static readonly IntPtr NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0;

		// Token: 0x0400B557 RID: 46423
		private static readonly IntPtr NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0;

		// Token: 0x0400B558 RID: 46424
		private static readonly IntPtr NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0;

		// Token: 0x0400B559 RID: 46425
		private static readonly IntPtr NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0;

		// Token: 0x0400B55A RID: 46426
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0;

		// Token: 0x0400B55B RID: 46427
		private static readonly IntPtr NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0;

		// Token: 0x0400B55C RID: 46428
		private static readonly IntPtr NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0;

		// Token: 0x0400B55D RID: 46429
		private static readonly IntPtr NativeMethodInfoPtr_ApplyValue_Private_Void_Int32_0;

		// Token: 0x0400B55E RID: 46430
		private static readonly IntPtr NativeMethodInfoPtr_SelectValue_Public_Void_Int32_0;

		// Token: 0x0400B55F RID: 46431
		private static readonly IntPtr NativeMethodInfoPtr_SelectAndSaveValue_Public_Void_Int32_0;

		// Token: 0x0400B560 RID: 46432
		private static readonly IntPtr NativeMethodInfoPtr_GetLabelForPreset_Public_LocalizedString_Int32_0;

		// Token: 0x0400B561 RID: 46433
		private static readonly IntPtr NativeMethodInfoPtr_GetLocaleOverrideForPreset_Public_Locale_Int32_0;

		// Token: 0x0400B562 RID: 46434
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x0400B563 RID: 46435
		private static readonly IntPtr NativeMethodInfoPtr__get_CurrentPresetIndex_b__11_0_Private_Boolean_OptionPreset_0;

		// Token: 0x0200188D RID: 6285
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PresetOptionsItemModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019C19 RID: 105497 RVA: 0x005FD474 File Offset: 0x005FB674
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr);
				PresetOptionsItemModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr, "<>9");
				PresetOptionsItemModel.__c.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr, "<>9__21_0");
				PresetOptionsItemModel.__c.NativeFieldInfoPtr___9__21_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr, "<>9__21_1");
				PresetOptionsItemModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr, 100697621);
				PresetOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__21_0_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr, 100697622);
				PresetOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__21_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr, 100697623);
			}

			// Token: 0x06019C1A RID: 105498 RVA: 0x005FD518 File Offset: 0x005FB718
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetOptionsItemModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C1B RID: 105499 RVA: 0x005FD554 File Offset: 0x005FB754
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__21_0(int <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__21_0_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C1C RID: 105500 RVA: 0x005FD594 File Offset: 0x005FB794
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__21_1(int <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.__c.NativeMethodInfoPtr___ctor_b__21_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C1D RID: 105501 RVA: 0x000D7112 File Offset: 0x000D5312
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700831F RID: 33567
			// (get) Token: 0x06019C1E RID: 105502 RVA: 0x005FD5D4 File Offset: 0x005FB7D4
			// (set) Token: 0x06019C1F RID: 105503 RVA: 0x000D711B File Offset: 0x000D531B
			public unsafe static PresetOptionsItemModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PresetOptionsItemModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PresetOptionsItemModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008320 RID: 33568
			// (get) Token: 0x06019C20 RID: 105504 RVA: 0x005FD5FC File Offset: 0x005FB7FC
			// (set) Token: 0x06019C21 RID: 105505 RVA: 0x000D712D File Offset: 0x000D532D
			public unsafe static Action<int> __9__21_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PresetOptionsItemModel.__c.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PresetOptionsItemModel.__c.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008321 RID: 33569
			// (get) Token: 0x06019C22 RID: 105506 RVA: 0x005FD624 File Offset: 0x005FB824
			// (set) Token: 0x06019C23 RID: 105507 RVA: 0x000D713F File Offset: 0x000D533F
			public unsafe static Action<int> __9__21_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PresetOptionsItemModel.__c.NativeFieldInfoPtr___9__21_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PresetOptionsItemModel.__c.NativeFieldInfoPtr___9__21_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A02 RID: 68098
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A03 RID: 68099
			private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

			// Token: 0x04010A04 RID: 68100
			private static readonly IntPtr NativeFieldInfoPtr___9__21_1;

			// Token: 0x04010A05 RID: 68101
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A06 RID: 68102
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__21_0_Internal_Void_Int32_0;

			// Token: 0x04010A07 RID: 68103
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__21_1_Internal_Void_Int32_0;
		}

		// Token: 0x0200188E RID: 6286
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PresetOptionsItemModel+<>c__DisplayClass22_0")]
		public sealed class __c__DisplayClass22_0 : Il2CppSystem.Object
		{
			// Token: 0x06019C24 RID: 105508 RVA: 0x005FD64C File Offset: 0x005FB84C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass22_0()
			{
				Il2CppClassPointerStore<PresetOptionsItemModel.__c__DisplayClass22_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetOptionsItemModel>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetOptionsItemModel.__c__DisplayClass22_0>.NativeClassPtr);
				PresetOptionsItemModel.__c__DisplayClass22_0.NativeFieldInfoPtr_oldOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemModel.__c__DisplayClass22_0>.NativeClassPtr, "oldOption");
				PresetOptionsItemModel.__c__DisplayClass22_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel.__c__DisplayClass22_0>.NativeClassPtr, 100697624);
				PresetOptionsItemModel.__c__DisplayClass22_0.NativeMethodInfoPtr__RebuildOptions_b__0_Internal_Boolean_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemModel.__c__DisplayClass22_0>.NativeClassPtr, 100697625);
			}

			// Token: 0x06019C25 RID: 105509 RVA: 0x005FD6B4 File Offset: 0x005FB8B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass22_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetOptionsItemModel.__c__DisplayClass22_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.__c__DisplayClass22_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C26 RID: 105510 RVA: 0x005FD6F0 File Offset: 0x005FB8F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349570, XrefRangeEnd = 349572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RebuildOptions_b__0(OptionPresetSet.OptionPreset option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemModel.__c__DisplayClass22_0.NativeMethodInfoPtr__RebuildOptions_b__0_Internal_Boolean_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C27 RID: 105511 RVA: 0x000D7151 File Offset: 0x000D5351
			public __c__DisplayClass22_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008322 RID: 33570
			// (get) Token: 0x06019C28 RID: 105512 RVA: 0x005FD740 File Offset: 0x005FB940
			// (set) Token: 0x06019C29 RID: 105513 RVA: 0x000D715A File Offset: 0x000D535A
			public unsafe OptionPresetSet.OptionPreset oldOption
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.__c__DisplayClass22_0.NativeFieldInfoPtr_oldOption);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.OptionPreset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemModel.__c__DisplayClass22_0.NativeFieldInfoPtr_oldOption), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A08 RID: 68104
			private static readonly IntPtr NativeFieldInfoPtr_oldOption;

			// Token: 0x04010A09 RID: 68105
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A0A RID: 68106
			private static readonly IntPtr NativeMethodInfoPtr__RebuildOptions_b__0_Internal_Boolean_OptionPreset_0;
		}
	}
}
