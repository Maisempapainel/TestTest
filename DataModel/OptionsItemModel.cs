using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D23 RID: 3363
	public class OptionsItemModel : PersistedDataModel<OptionsItemModel, OptionItemDataV01>
	{
		// Token: 0x06011614 RID: 71188 RVA: 0x004640D8 File Offset: 0x004622D8
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsItemModel()
		{
			Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "OptionsItemModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr);
			OptionsItemModel.NativeFieldInfoPtr_optionsItemDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, "optionsItemDefinition");
			OptionsItemModel.NativeFieldInfoPtr_optionValueKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, "optionValueKey");
			OptionsItemModel.NativeFieldInfoPtr__ValuePushed_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, "<ValuePushed>k__BackingField");
			OptionsItemModel.NativeMethodInfoPtr_get_Label_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697444);
			OptionsItemModel.NativeMethodInfoPtr_get_DetailsText_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697445);
			OptionsItemModel.NativeMethodInfoPtr_get_Indent_Public_Virtual_Final_New_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697446);
			OptionsItemModel.NativeMethodInfoPtr_get_OptionValueKey_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697447);
			OptionsItemModel.NativeMethodInfoPtr_get_ValuePushed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697448);
			OptionsItemModel.NativeMethodInfoPtr_set_ValuePushed_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697449);
			OptionsItemModel.NativeMethodInfoPtr__ctor_Public_Void_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697450);
			OptionsItemModel.NativeMethodInfoPtr_RebuildOptions_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697451);
			OptionsItemModel.NativeMethodInfoPtr_AreCachedOptionsValid_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697452);
			OptionsItemModel.NativeMethodInfoPtr_OnPushedFromPersistence_Protected_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697453);
			OptionsItemModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionItemDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697454);
			OptionsItemModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_OptionItemDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697455);
			OptionsItemModel.NativeMethodInfoPtr_Initialize_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697456);
			OptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Abstract_Virtual_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697457);
			OptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Abstract_Virtual_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697458);
			OptionsItemModel.NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697459);
			OptionsItemModel.NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697460);
			OptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697461);
			OptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697462);
			OptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697463);
			OptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697464);
			OptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697465);
			OptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697466);
			OptionsItemModel.NativeMethodInfoPtr_HasValueToSerialize_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697467);
			OptionsItemModel.NativeMethodInfoPtr_ShouldEnable_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697468);
			OptionsItemModel.NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697469);
			OptionsItemModel.NativeMethodInfoPtr_get_RequireConfirmation_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697470);
			OptionsItemModel.NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_Virtual_Final_New_get_PositiveNegativePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr, 100697471);
		}

		// Token: 0x170059E1 RID: 23009
		// (get) Token: 0x06011615 RID: 71189 RVA: 0x00464374 File Offset: 0x00462574
		public unsafe virtual LocalizedString Label
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_Label_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170059E2 RID: 23010
		// (get) Token: 0x06011616 RID: 71190 RVA: 0x004643B4 File Offset: 0x004625B4
		public unsafe virtual LocalizedString DetailsText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_DetailsText_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170059E3 RID: 23011
		// (get) Token: 0x06011617 RID: 71191 RVA: 0x004643F4 File Offset: 0x004625F4
		public unsafe virtual uint Indent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_Indent_Public_Virtual_Final_New_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170059E4 RID: 23012
		// (get) Token: 0x06011618 RID: 71192 RVA: 0x00464430 File Offset: 0x00462630
		public unsafe string OptionValueKey
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_OptionValueKey_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170059E5 RID: 23013
		// (get) Token: 0x06011619 RID: 71193 RVA: 0x00464468 File Offset: 0x00462668
		// (set) Token: 0x0601161A RID: 71194 RVA: 0x004644A4 File Offset: 0x004626A4
		public unsafe bool ValuePushed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_ValuePushed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_set_ValuePushed_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0601161B RID: 71195 RVA: 0x004644E4 File Offset: 0x004626E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348359, RefRangeEnd = 348362, XrefRangeStart = 348355, XrefRangeEnd = 348359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemModel(OptionsItemDefinition optionsItemDefinition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsItemModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr__ctor_Public_Void_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601161C RID: 71196 RVA: 0x00464530 File Offset: 0x00462730
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RebuildOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_RebuildOptions_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601161D RID: 71197 RVA: 0x0046456C File Offset: 0x0046276C
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool AreCachedOptionsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_AreCachedOptionsValid_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601161E RID: 71198 RVA: 0x004645B4 File Offset: 0x004627B4
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPushedFromPersistence(string valueKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(valueKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_OnPushedFromPersistence_Protected_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601161F RID: 71199 RVA: 0x00464604 File Offset: 0x00462804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348362, XrefRangeEnd = 348364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Push(OptionItemDataV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionItemDataV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011620 RID: 71200 RVA: 0x00464654 File Offset: 0x00462854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348364, XrefRangeEnd = 348367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pull(OptionItemDataV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_OptionItemDataV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011621 RID: 71201 RVA: 0x004646A4 File Offset: 0x004628A4
		[CallerCount(0)]
		public unsafe virtual void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_Initialize_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011622 RID: 71202 RVA: 0x004646E0 File Offset: 0x004628E0
		[CallerCount(0)]
		public unsafe virtual GameObject CreateOptionsControl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_CreateOptionsControl_Public_Abstract_Virtual_New_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06011623 RID: 71203 RVA: 0x0046472C File Offset: 0x0046292C
		[CallerCount(0)]
		public unsafe virtual GameObject GetDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_GetDetails_Public_Abstract_Virtual_New_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x170059E6 RID: 23014
		// (get) Token: 0x06011624 RID: 71204 RVA: 0x00464778 File Offset: 0x00462978
		public unsafe virtual bool ShowTutorialDisclaimer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011625 RID: 71205 RVA: 0x004647B4 File Offset: 0x004629B4
		[CallerCount(0)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011626 RID: 71206 RVA: 0x004647F0 File Offset: 0x004629F0
		[CallerCount(0)]
		public unsafe virtual bool HasUnsavedSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_HasUnsavedSelection_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011627 RID: 71207 RVA: 0x00464838 File Offset: 0x00462A38
		[CallerCount(0)]
		public unsafe virtual void DiscardSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_DiscardSelectedValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011628 RID: 71208 RVA: 0x00464874 File Offset: 0x00462A74
		[CallerCount(0)]
		public unsafe virtual void HandleApplyError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_HandleApplyError_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011629 RID: 71209 RVA: 0x004648B0 File Offset: 0x00462AB0
		[CallerCount(0)]
		public unsafe virtual void SaveSelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_SaveSelectedValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601162A RID: 71210 RVA: 0x004648EC File Offset: 0x00462AEC
		[CallerCount(0)]
		public unsafe virtual void ApplySelectedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_ApplySelectedValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601162B RID: 71211 RVA: 0x00464928 File Offset: 0x00462B28
		[CallerCount(0)]
		public unsafe virtual void ApplyTemporaryValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601162C RID: 71212 RVA: 0x00464964 File Offset: 0x00462B64
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasValueToSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemModel.NativeMethodInfoPtr_HasValueToSerialize_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601162D RID: 71213 RVA: 0x004649AC File Offset: 0x00462BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348367, XrefRangeEnd = 348368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_ShouldEnable_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601162E RID: 71214 RVA: 0x004649E8 File Offset: 0x00462BE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348369, RefRangeEnd = 348371, XrefRangeStart = 348368, XrefRangeEnd = 348369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170059E7 RID: 23015
		// (get) Token: 0x0601162F RID: 71215 RVA: 0x00464A24 File Offset: 0x00462C24
		public unsafe virtual bool RequireConfirmation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_RequireConfirmation_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170059E8 RID: 23016
		// (get) Token: 0x06011630 RID: 71216 RVA: 0x00464A60 File Offset: 0x00462C60
		public unsafe virtual PositiveNegativePopupPromptConfig ConfirmationPopupConfig
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemModel.NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_Virtual_Final_New_get_PositiveNegativePopupPromptConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr3) : null;
			}
		}

		// Token: 0x06011631 RID: 71217 RVA: 0x0009504A File Offset: 0x0009324A
		public OptionsItemModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059DE RID: 23006
		// (get) Token: 0x06011632 RID: 71218 RVA: 0x00464AA0 File Offset: 0x00462CA0
		// (set) Token: 0x06011633 RID: 71219 RVA: 0x00095053 File Offset: 0x00093253
		public unsafe OptionsItemDefinition optionsItemDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemModel.NativeFieldInfoPtr_optionsItemDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemModel.NativeFieldInfoPtr_optionsItemDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059DF RID: 23007
		// (get) Token: 0x06011634 RID: 71220 RVA: 0x00464AD0 File Offset: 0x00462CD0
		// (set) Token: 0x06011635 RID: 71221 RVA: 0x00095072 File Offset: 0x00093272
		public unsafe string optionValueKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemModel.NativeFieldInfoPtr_optionValueKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemModel.NativeFieldInfoPtr_optionValueKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170059E0 RID: 23008
		// (get) Token: 0x06011636 RID: 71222 RVA: 0x00464AF8 File Offset: 0x00462CF8
		// (set) Token: 0x06011637 RID: 71223 RVA: 0x00095091 File Offset: 0x00093291
		public unsafe bool _ValuePushed_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemModel.NativeFieldInfoPtr__ValuePushed_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemModel.NativeFieldInfoPtr__ValuePushed_k__BackingField)) = value;
			}
		}

		// Token: 0x0400B493 RID: 46227
		private static readonly IntPtr NativeFieldInfoPtr_optionsItemDefinition;

		// Token: 0x0400B494 RID: 46228
		private static readonly IntPtr NativeFieldInfoPtr_optionValueKey;

		// Token: 0x0400B495 RID: 46229
		private static readonly IntPtr NativeFieldInfoPtr__ValuePushed_k__BackingField;

		// Token: 0x0400B496 RID: 46230
		private static readonly IntPtr NativeMethodInfoPtr_get_Label_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400B497 RID: 46231
		private static readonly IntPtr NativeMethodInfoPtr_get_DetailsText_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400B498 RID: 46232
		private static readonly IntPtr NativeMethodInfoPtr_get_Indent_Public_Virtual_Final_New_get_UInt32_0;

		// Token: 0x0400B499 RID: 46233
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionValueKey_Public_get_String_0;

		// Token: 0x0400B49A RID: 46234
		private static readonly IntPtr NativeMethodInfoPtr_get_ValuePushed_Public_get_Boolean_0;

		// Token: 0x0400B49B RID: 46235
		private static readonly IntPtr NativeMethodInfoPtr_set_ValuePushed_Protected_set_Void_Boolean_0;

		// Token: 0x0400B49C RID: 46236
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsItemDefinition_0;

		// Token: 0x0400B49D RID: 46237
		private static readonly IntPtr NativeMethodInfoPtr_RebuildOptions_Public_Virtual_New_Void_0;

		// Token: 0x0400B49E RID: 46238
		private static readonly IntPtr NativeMethodInfoPtr_AreCachedOptionsValid_Public_Virtual_New_Boolean_0;

		// Token: 0x0400B49F RID: 46239
		private static readonly IntPtr NativeMethodInfoPtr_OnPushedFromPersistence_Protected_Virtual_New_Void_String_0;

		// Token: 0x0400B4A0 RID: 46240
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Virtual_Void_OptionItemDataV01_0;

		// Token: 0x0400B4A1 RID: 46241
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Virtual_Void_OptionItemDataV01_0;

		// Token: 0x0400B4A2 RID: 46242
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_New_Void_0;

		// Token: 0x0400B4A3 RID: 46243
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsControl_Public_Abstract_Virtual_New_GameObject_0;

		// Token: 0x0400B4A4 RID: 46244
		private static readonly IntPtr NativeMethodInfoPtr_GetDetails_Public_Abstract_Virtual_New_GameObject_0;

		// Token: 0x0400B4A5 RID: 46245
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400B4A6 RID: 46246
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400B4A7 RID: 46247
		private static readonly IntPtr NativeMethodInfoPtr_HasUnsavedSelection_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400B4A8 RID: 46248
		private static readonly IntPtr NativeMethodInfoPtr_DiscardSelectedValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400B4A9 RID: 46249
		private static readonly IntPtr NativeMethodInfoPtr_HandleApplyError_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400B4AA RID: 46250
		private static readonly IntPtr NativeMethodInfoPtr_SaveSelectedValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400B4AB RID: 46251
		private static readonly IntPtr NativeMethodInfoPtr_ApplySelectedValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400B4AC RID: 46252
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTemporaryValue_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400B4AD RID: 46253
		private static readonly IntPtr NativeMethodInfoPtr_HasValueToSerialize_Public_Virtual_New_Boolean_0;

		// Token: 0x0400B4AE RID: 46254
		private static readonly IntPtr NativeMethodInfoPtr_ShouldEnable_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400B4AF RID: 46255
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400B4B0 RID: 46256
		private static readonly IntPtr NativeMethodInfoPtr_get_RequireConfirmation_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400B4B1 RID: 46257
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_Virtual_Final_New_get_PositiveNegativePopupPromptConfig_0;
	}
}
