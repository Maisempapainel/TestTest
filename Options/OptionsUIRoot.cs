using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.Platform;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Components;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppMonomiPark.SlimeRancher.UI.TextUtil;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000672 RID: 1650
	public class OptionsUIRoot : DisplayBaseUI
	{
		// Token: 0x0600852E RID: 34094 RVA: 0x00285B68 File Offset: 0x00283D68
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsUIRoot()
		{
			Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsUIRoot");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr);
			OptionsUIRoot.NativeFieldInfoPtr_optionsConfigurationProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "optionsConfigurationProvider");
			OptionsUIRoot.NativeFieldInfoPtr_aboutCategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "aboutCategory");
			OptionsUIRoot.NativeFieldInfoPtr_categoryAdapter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "categoryAdapter");
			OptionsUIRoot.NativeFieldInfoPtr__inputRegistrar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "_inputRegistrar");
			OptionsUIRoot.NativeFieldInfoPtr_altSubmit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "altSubmit");
			OptionsUIRoot.NativeFieldInfoPtr_altAltSubmit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "altAltSubmit");
			OptionsUIRoot.NativeFieldInfoPtr_activateSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "activateSetting");
			OptionsUIRoot.NativeFieldInfoPtr_nextSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "nextSetting");
			OptionsUIRoot.NativeFieldInfoPtr_previousSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "previousSetting");
			OptionsUIRoot.NativeFieldInfoPtr_revertCategoryPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "revertCategoryPopupConfig");
			OptionsUIRoot.NativeFieldInfoPtr_saveOrRevertPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "saveOrRevertPopupConfig");
			OptionsUIRoot.NativeFieldInfoPtr_applicationFailedPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "applicationFailedPopupConfig");
			OptionsUIRoot.NativeFieldInfoPtr_detailsPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "detailsPrefab");
			OptionsUIRoot.NativeFieldInfoPtr_itemsPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "itemsPanel");
			OptionsUIRoot.NativeFieldInfoPtr_optionsAdapterView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "optionsAdapterView");
			OptionsUIRoot.NativeFieldInfoPtr_altSubmitText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "altSubmitText");
			OptionsUIRoot.NativeFieldInfoPtr_altAltSubmitText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "altAltSubmitText");
			OptionsUIRoot.NativeFieldInfoPtr_applyButtonString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "applyButtonString");
			OptionsUIRoot.NativeFieldInfoPtr_revertButtonString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "revertButtonString");
			OptionsUIRoot.NativeFieldInfoPtr_buttonsPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "buttonsPanel");
			OptionsUIRoot.NativeFieldInfoPtr_rebindButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "rebindButton");
			OptionsUIRoot.NativeFieldInfoPtr_altSubmitButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "altSubmitButton");
			OptionsUIRoot.NativeFieldInfoPtr_altAltSubmitButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "altAltSubmitButton");
			OptionsUIRoot.NativeFieldInfoPtr_appliedMessageFadeText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "appliedMessageFadeText");
			OptionsUIRoot.NativeFieldInfoPtr_onCategorySelectedCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "onCategorySelectedCue");
			OptionsUIRoot.NativeFieldInfoPtr_onApplyCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "onApplyCue");
			OptionsUIRoot.NativeFieldInfoPtr_onNothingToApplyCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "onNothingToApplyCue");
			OptionsUIRoot.NativeFieldInfoPtr_onCategorySelectedFeedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "onCategorySelectedFeedback");
			OptionsUIRoot.NativeFieldInfoPtr_onApplyFeedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "onApplyFeedback");
			OptionsUIRoot.NativeFieldInfoPtr_onNothingToApplyFeedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "onNothingToApplyFeedback");
			OptionsUIRoot.NativeFieldInfoPtr_enableVsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "enableVsync");
			OptionsUIRoot.NativeFieldInfoPtr_dataCollectionButtonString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "dataCollectionButtonString");
			OptionsUIRoot.NativeFieldInfoPtr_creditsButtonString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "creditsButtonString");
			OptionsUIRoot.NativeFieldInfoPtr_privacyButtonString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "privacyButtonString");
			OptionsUIRoot.NativeFieldInfoPtr_aboutPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "aboutPanel");
			OptionsUIRoot.NativeFieldInfoPtr_aboutView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "aboutView");
			OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionEnabledPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "analyticsCollectionEnabledPopupConfig");
			OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionDisabledPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "analyticsCollectionDisabledPopupConfig");
			OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionOptionDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "analyticsCollectionOptionDefinition");
			OptionsUIRoot.NativeFieldInfoPtr_optionsItemModels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "optionsItemModels");
			OptionsUIRoot.NativeFieldInfoPtr_currentCategoryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "currentCategoryIndex");
			OptionsUIRoot.NativeFieldInfoPtr__currentCategoryGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "_currentCategoryGameObject");
			OptionsUIRoot.NativeFieldInfoPtr_detailsViewGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "detailsViewGameObject");
			OptionsUIRoot.NativeFieldInfoPtr_optionsDetailsView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "optionsDetailsView");
			OptionsUIRoot.NativeFieldInfoPtr_optionsViewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "optionsViewModel");
			OptionsUIRoot.NativeFieldInfoPtr_optionsConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "optionsConfiguration");
			OptionsUIRoot.NativeFieldInfoPtr_categories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "categories");
			OptionsUIRoot.NativeFieldInfoPtr_OnAltSubmitDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "OnAltSubmitDelegate");
			OptionsUIRoot.NativeFieldInfoPtr_OnAltAltSubmitDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "OnAltAltSubmitDelegate");
			OptionsUIRoot.NativeFieldInfoPtr__lastMonitorInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "_lastMonitorInfo");
			OptionsUIRoot.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679606);
			OptionsUIRoot.NativeMethodInfoPtr_BindCategories_Private_Void_OptionsConfiguration_OptionsAboutCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679607);
			OptionsUIRoot.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679608);
			OptionsUIRoot.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679609);
			OptionsUIRoot.NativeMethodInfoPtr_FocusUI_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679610);
			OptionsUIRoot.NativeMethodInfoPtr_UnfocusUI_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679611);
			OptionsUIRoot.NativeMethodInfoPtr_CheckThenSwapCategory_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679612);
			OptionsUIRoot.NativeMethodInfoPtr_SwapCategory_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679613);
			OptionsUIRoot.NativeMethodInfoPtr_BindItemCategory_Private_Void_OptionsItemCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679614);
			OptionsUIRoot.NativeMethodInfoPtr_BindAboutCategory_Private_Void_OptionsAboutCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679615);
			OptionsUIRoot.NativeMethodInfoPtr_OnItemSelect_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679616);
			OptionsUIRoot.NativeMethodInfoPtr_BindOptionsDetailsView_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679617);
			OptionsUIRoot.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679618);
			OptionsUIRoot.NativeMethodInfoPtr_SaveOrRevert_Private_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679619);
			OptionsUIRoot.NativeMethodInfoPtr_RevertChanges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679620);
			OptionsUIRoot.NativeMethodInfoPtr_MaybeApplyChanges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679621);
			OptionsUIRoot.NativeMethodInfoPtr_ApplyChanges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679622);
			OptionsUIRoot.NativeMethodInfoPtr_TempApplyChanges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679623);
			OptionsUIRoot.NativeMethodInfoPtr_HandleOptionApplicationException_Private_Void_IOptionsItemModel_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679624);
			OptionsUIRoot.NativeMethodInfoPtr_RevertCategoryToDefault_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679625);
			OptionsUIRoot.NativeMethodInfoPtr_NextSetting_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679626);
			OptionsUIRoot.NativeMethodInfoPtr_PreviousSetting_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679627);
			OptionsUIRoot.NativeMethodInfoPtr_ActivateOnSetting_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679628);
			OptionsUIRoot.NativeMethodInfoPtr_OnVsyncChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679629);
			OptionsUIRoot.NativeMethodInfoPtr_SaveSettings_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679630);
			OptionsUIRoot.NativeMethodInfoPtr_DataCollectionPopup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679631);
			OptionsUIRoot.NativeMethodInfoPtr_SetAnalyticsCollectionSetting_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679632);
			OptionsUIRoot.NativeMethodInfoPtr_OnAltSubmit_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679633);
			OptionsUIRoot.NativeMethodInfoPtr_OnAltAltSubmit_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679634);
			OptionsUIRoot.NativeMethodInfoPtr_CreateOptionsDetailsView_Private_OptionsDetailsView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679635);
			OptionsUIRoot.NativeMethodInfoPtr_CreateOptionsViewModel_Private_OptionsViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679636);
			OptionsUIRoot.NativeMethodInfoPtr_ForceButtonsPanelLayout_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679637);
			OptionsUIRoot.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679638);
			OptionsUIRoot.NativeMethodInfoPtr_LateStart_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679639);
			OptionsUIRoot.NativeMethodInfoPtr_get_FocusDisabledChildren_Protected_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679640);
			OptionsUIRoot.NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679641);
			OptionsUIRoot.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679642);
			OptionsUIRoot.NativeMethodInfoPtr__Close_b__62_0_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679643);
			OptionsUIRoot.NativeMethodInfoPtr__RevertCategoryToDefault_b__69_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679644);
			OptionsUIRoot.NativeMethodInfoPtr__DataCollectionPopup_b__75_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679645);
			OptionsUIRoot.NativeMethodInfoPtr__DataCollectionPopup_b__75_1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, 100679646);
		}

		// Token: 0x0600852F RID: 34095 RVA: 0x002862B4 File Offset: 0x002844B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177646, XrefRangeEnd = 177689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsUIRoot.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008530 RID: 34096 RVA: 0x002862F0 File Offset: 0x002844F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 177744, RefRangeEnd = 177745, XrefRangeStart = 177689, XrefRangeEnd = 177744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindCategories(OptionsConfiguration _optionsConfiguration, OptionsAboutCategory _aboutCategory)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(_optionsConfiguration);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(_aboutCategory);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_BindCategories_Private_Void_OptionsConfiguration_OptionsAboutCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008531 RID: 34097 RVA: 0x00286344 File Offset: 0x00284544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177745, XrefRangeEnd = 177799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008532 RID: 34098 RVA: 0x00286378 File Offset: 0x00284578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177799, XrefRangeEnd = 177853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008533 RID: 34099 RVA: 0x002863AC File Offset: 0x002845AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177853, XrefRangeEnd = 177903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FocusUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsUIRoot.NativeMethodInfoPtr_FocusUI_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008534 RID: 34100 RVA: 0x002863E8 File Offset: 0x002845E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177903, XrefRangeEnd = 177953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UnfocusUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsUIRoot.NativeMethodInfoPtr_UnfocusUI_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008535 RID: 34101 RVA: 0x00286424 File Offset: 0x00284624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177953, XrefRangeEnd = 177972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckThenSwapCategory(int categoryIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref categoryIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_CheckThenSwapCategory_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008536 RID: 34102 RVA: 0x00286464 File Offset: 0x00284664
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 177991, RefRangeEnd = 177993, XrefRangeStart = 177972, XrefRangeEnd = 177991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwapCategory(int categoryIndex, bool changesAppliedWhenChangingCategories)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref categoryIndex;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changesAppliedWhenChangingCategories;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_SwapCategory_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008537 RID: 34103 RVA: 0x002864B0 File Offset: 0x002846B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 178049, RefRangeEnd = 178050, XrefRangeStart = 177993, XrefRangeEnd = 178049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindItemCategory(OptionsItemCategory category)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(category);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_BindItemCategory_Private_Void_OptionsItemCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008538 RID: 34104 RVA: 0x002864F4 File Offset: 0x002846F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 178070, RefRangeEnd = 178071, XrefRangeStart = 178050, XrefRangeEnd = 178070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindAboutCategory(OptionsAboutCategory _aboutCategory)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(_aboutCategory);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_BindAboutCategory_Private_Void_OptionsAboutCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008539 RID: 34105 RVA: 0x00286538 File Offset: 0x00284738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178071, XrefRangeEnd = 178072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemSelect(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnItemSelect_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600853A RID: 34106 RVA: 0x00286578 File Offset: 0x00284778
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 178079, RefRangeEnd = 178081, XrefRangeStart = 178072, XrefRangeEnd = 178079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindOptionsDetailsView(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_BindOptionsDetailsView_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600853B RID: 34107 RVA: 0x002865B8 File Offset: 0x002847B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178081, XrefRangeEnd = 178094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsUIRoot.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600853C RID: 34108 RVA: 0x002865F4 File Offset: 0x002847F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 178167, RefRangeEnd = 178170, XrefRangeStart = 178094, XrefRangeEnd = 178167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveOrRevert(Action<bool> onComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(onComplete);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_SaveOrRevert_Private_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600853D RID: 34109 RVA: 0x00286638 File Offset: 0x00284838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 178192, RefRangeEnd = 178193, XrefRangeStart = 178170, XrefRangeEnd = 178192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RevertChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_RevertChanges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600853E RID: 34110 RVA: 0x0028666C File Offset: 0x0028486C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178193, XrefRangeEnd = 178254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaybeApplyChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_MaybeApplyChanges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600853F RID: 34111 RVA: 0x002866A0 File Offset: 0x002848A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 178314, RefRangeEnd = 178317, XrefRangeStart = 178254, XrefRangeEnd = 178314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_ApplyChanges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008540 RID: 34112 RVA: 0x002866D4 File Offset: 0x002848D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 178369, RefRangeEnd = 178370, XrefRangeStart = 178317, XrefRangeEnd = 178369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TempApplyChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_TempApplyChanges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008541 RID: 34113 RVA: 0x00286708 File Offset: 0x00284908
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 178395, RefRangeEnd = 178398, XrefRangeStart = 178370, XrefRangeEnd = 178395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleOptionApplicationException(IOptionsItemModel model, Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_HandleOptionApplicationException_Private_Void_IOptionsItemModel_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008542 RID: 34114 RVA: 0x0028675C File Offset: 0x0028495C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178398, XrefRangeEnd = 178420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RevertCategoryToDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_RevertCategoryToDefault_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008543 RID: 34115 RVA: 0x00286790 File Offset: 0x00284990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178420, XrefRangeEnd = 178428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NextSetting(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_NextSetting_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008544 RID: 34116 RVA: 0x002867D0 File Offset: 0x002849D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178428, XrefRangeEnd = 178436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreviousSetting(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_PreviousSetting_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008545 RID: 34117 RVA: 0x00286810 File Offset: 0x00284A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178436, XrefRangeEnd = 178444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ActivateOnSetting(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_ActivateOnSetting_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008546 RID: 34118 RVA: 0x00286850 File Offset: 0x00284A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178444, XrefRangeEnd = 178446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnVsyncChanged(bool enableVsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref enableVsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnVsyncChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008547 RID: 34119 RVA: 0x00286890 File Offset: 0x00284A90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 178454, RefRangeEnd = 178456, XrefRangeStart = 178446, XrefRangeEnd = 178454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_SaveSettings_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008548 RID: 34120 RVA: 0x002868C4 File Offset: 0x00284AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178456, XrefRangeEnd = 178507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DataCollectionPopup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_DataCollectionPopup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008549 RID: 34121 RVA: 0x002868F8 File Offset: 0x00284AF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 178542, RefRangeEnd = 178544, XrefRangeStart = 178507, XrefRangeEnd = 178542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAnalyticsCollectionSetting(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref enabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_SetAnalyticsCollectionSetting_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600854A RID: 34122 RVA: 0x00286938 File Offset: 0x00284B38
		[CallerCount(0)]
		public unsafe void OnAltSubmit(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnAltSubmit_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600854B RID: 34123 RVA: 0x00286978 File Offset: 0x00284B78
		[CallerCount(0)]
		public unsafe void OnAltAltSubmit(InputEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnAltAltSubmit_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600854C RID: 34124 RVA: 0x002869B8 File Offset: 0x00284BB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 178575, RefRangeEnd = 178576, XrefRangeStart = 178544, XrefRangeEnd = 178575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsDetailsView CreateOptionsDetailsView()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_CreateOptionsDetailsView_Private_OptionsDetailsView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsDetailsView>(intPtr3) : null;
		}

		// Token: 0x0600854D RID: 34125 RVA: 0x002869F8 File Offset: 0x00284BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178576, XrefRangeEnd = 178600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsViewModel CreateOptionsViewModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_CreateOptionsViewModel_Private_OptionsViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsViewModel>(intPtr3) : null;
		}

		// Token: 0x0600854E RID: 34126 RVA: 0x00286A38 File Offset: 0x00284C38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 178617, RefRangeEnd = 178618, XrefRangeStart = 178600, XrefRangeEnd = 178617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceButtonsPanelLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_ForceButtonsPanelLayout_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600854F RID: 34127 RVA: 0x00286A6C File Offset: 0x00284C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178618, XrefRangeEnd = 178641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008550 RID: 34128 RVA: 0x00286AA0 File Offset: 0x00284CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178641, XrefRangeEnd = 178646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator LateStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_LateStart_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17002A78 RID: 10872
		// (get) Token: 0x06008551 RID: 34129 RVA: 0x00286AE0 File Offset: 0x00284CE0
		public unsafe override bool FocusDisabledChildren
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsUIRoot.NativeMethodInfoPtr_get_FocusDisabledChildren_Protected_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008552 RID: 34130 RVA: 0x00286B28 File Offset: 0x00284D28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 174557, RefRangeEnd = 174559, XrefRangeStart = 174557, XrefRangeEnd = 174559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCancel(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008553 RID: 34131 RVA: 0x00286B6C File Offset: 0x00284D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178646, XrefRangeEnd = 178654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsUIRoot() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008554 RID: 34132 RVA: 0x00286BA8 File Offset: 0x00284DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178654, XrefRangeEnd = 178655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Close_b__62_0(bool changesApplied)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref changesApplied;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr__Close_b__62_0_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008555 RID: 34133 RVA: 0x00286BE8 File Offset: 0x00284DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178655, XrefRangeEnd = 178683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RevertCategoryToDefault_b__69_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr__RevertCategoryToDefault_b__69_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008556 RID: 34134 RVA: 0x00286C1C File Offset: 0x00284E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178683, XrefRangeEnd = 178684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DataCollectionPopup_b__75_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr__DataCollectionPopup_b__75_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008557 RID: 34135 RVA: 0x00286C50 File Offset: 0x00284E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178684, XrefRangeEnd = 178685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DataCollectionPopup_b__75_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.NativeMethodInfoPtr__DataCollectionPopup_b__75_1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008558 RID: 34136 RVA: 0x0004869F File Offset: 0x0004689F
		public OptionsUIRoot(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A46 RID: 10822
		// (get) Token: 0x06008559 RID: 34137 RVA: 0x00286C84 File Offset: 0x00284E84
		// (set) Token: 0x0600855A RID: 34138 RVA: 0x000486A8 File Offset: 0x000468A8
		public unsafe PlatformOptionsConfigurationProvider optionsConfigurationProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsConfigurationProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlatformOptionsConfigurationProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsConfigurationProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A47 RID: 10823
		// (get) Token: 0x0600855B RID: 34139 RVA: 0x00286CB4 File Offset: 0x00284EB4
		// (set) Token: 0x0600855C RID: 34140 RVA: 0x000486C7 File Offset: 0x000468C7
		public unsafe OptionsAboutCategory aboutCategory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_aboutCategory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsAboutCategory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_aboutCategory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A48 RID: 10824
		// (get) Token: 0x0600855D RID: 34141 RVA: 0x00286CE4 File Offset: 0x00284EE4
		// (set) Token: 0x0600855E RID: 34142 RVA: 0x000486E6 File Offset: 0x000468E6
		public unsafe CategoryAdapterView categoryAdapter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_categoryAdapter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CategoryAdapterView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_categoryAdapter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A49 RID: 10825
		// (get) Token: 0x0600855F RID: 34143 RVA: 0x00286D14 File Offset: 0x00284F14
		// (set) Token: 0x06008560 RID: 34144 RVA: 0x00048705 File Offset: 0x00046905
		public unsafe UIInputFocusRegistrar _inputRegistrar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr__inputRegistrar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIInputFocusRegistrar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr__inputRegistrar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A4A RID: 10826
		// (get) Token: 0x06008561 RID: 34145 RVA: 0x00286D44 File Offset: 0x00284F44
		// (set) Token: 0x06008562 RID: 34146 RVA: 0x00048724 File Offset: 0x00046924
		public unsafe InputEvent altSubmit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altSubmit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altSubmit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A4B RID: 10827
		// (get) Token: 0x06008563 RID: 34147 RVA: 0x00286D74 File Offset: 0x00284F74
		// (set) Token: 0x06008564 RID: 34148 RVA: 0x00048743 File Offset: 0x00046943
		public unsafe InputEvent altAltSubmit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altAltSubmit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altAltSubmit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A4C RID: 10828
		// (get) Token: 0x06008565 RID: 34149 RVA: 0x00286DA4 File Offset: 0x00284FA4
		// (set) Token: 0x06008566 RID: 34150 RVA: 0x00048762 File Offset: 0x00046962
		public unsafe InputEvent activateSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_activateSetting);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_activateSetting), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A4D RID: 10829
		// (get) Token: 0x06008567 RID: 34151 RVA: 0x00286DD4 File Offset: 0x00284FD4
		// (set) Token: 0x06008568 RID: 34152 RVA: 0x00048781 File Offset: 0x00046981
		public unsafe InputEvent nextSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_nextSetting);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_nextSetting), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A4E RID: 10830
		// (get) Token: 0x06008569 RID: 34153 RVA: 0x00286E04 File Offset: 0x00285004
		// (set) Token: 0x0600856A RID: 34154 RVA: 0x000487A0 File Offset: 0x000469A0
		public unsafe InputEvent previousSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_previousSetting);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_previousSetting), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A4F RID: 10831
		// (get) Token: 0x0600856B RID: 34155 RVA: 0x00286E34 File Offset: 0x00285034
		// (set) Token: 0x0600856C RID: 34156 RVA: 0x000487BF File Offset: 0x000469BF
		public unsafe PositiveNegativePopupPromptConfig revertCategoryPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_revertCategoryPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_revertCategoryPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A50 RID: 10832
		// (get) Token: 0x0600856D RID: 34157 RVA: 0x00286E64 File Offset: 0x00285064
		// (set) Token: 0x0600856E RID: 34158 RVA: 0x000487DE File Offset: 0x000469DE
		public unsafe PositiveNegativePopupPromptConfig saveOrRevertPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_saveOrRevertPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_saveOrRevertPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A51 RID: 10833
		// (get) Token: 0x0600856F RID: 34159 RVA: 0x00286E94 File Offset: 0x00285094
		// (set) Token: 0x06008570 RID: 34160 RVA: 0x000487FD File Offset: 0x000469FD
		public unsafe PositivePopupPromptConfig applicationFailedPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_applicationFailedPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositivePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_applicationFailedPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A52 RID: 10834
		// (get) Token: 0x06008571 RID: 34161 RVA: 0x00286EC4 File Offset: 0x002850C4
		// (set) Token: 0x06008572 RID: 34162 RVA: 0x0004881C File Offset: 0x00046A1C
		public unsafe GameObject detailsPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_detailsPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_detailsPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A53 RID: 10835
		// (get) Token: 0x06008573 RID: 34163 RVA: 0x00286EF4 File Offset: 0x002850F4
		// (set) Token: 0x06008574 RID: 34164 RVA: 0x0004883B File Offset: 0x00046A3B
		public unsafe GameObject itemsPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_itemsPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_itemsPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A54 RID: 10836
		// (get) Token: 0x06008575 RID: 34165 RVA: 0x00286F24 File Offset: 0x00285124
		// (set) Token: 0x06008576 RID: 34166 RVA: 0x0004885A File Offset: 0x00046A5A
		public unsafe OptionsAdapterView optionsAdapterView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsAdapterView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsAdapterView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsAdapterView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A55 RID: 10837
		// (get) Token: 0x06008577 RID: 34167 RVA: 0x00286F54 File Offset: 0x00285154
		// (set) Token: 0x06008578 RID: 34168 RVA: 0x00048879 File Offset: 0x00046A79
		public unsafe LocalizeStringEvent altSubmitText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altSubmitText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altSubmitText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A56 RID: 10838
		// (get) Token: 0x06008579 RID: 34169 RVA: 0x00286F84 File Offset: 0x00285184
		// (set) Token: 0x0600857A RID: 34170 RVA: 0x00048898 File Offset: 0x00046A98
		public unsafe LocalizeStringEvent altAltSubmitText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altAltSubmitText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altAltSubmitText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A57 RID: 10839
		// (get) Token: 0x0600857B RID: 34171 RVA: 0x00286FB4 File Offset: 0x002851B4
		// (set) Token: 0x0600857C RID: 34172 RVA: 0x000488B7 File Offset: 0x00046AB7
		public unsafe LocalizedString applyButtonString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_applyButtonString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_applyButtonString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A58 RID: 10840
		// (get) Token: 0x0600857D RID: 34173 RVA: 0x00286FE4 File Offset: 0x002851E4
		// (set) Token: 0x0600857E RID: 34174 RVA: 0x000488D6 File Offset: 0x00046AD6
		public unsafe LocalizedString revertButtonString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_revertButtonString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_revertButtonString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A59 RID: 10841
		// (get) Token: 0x0600857F RID: 34175 RVA: 0x00287014 File Offset: 0x00285214
		// (set) Token: 0x06008580 RID: 34176 RVA: 0x000488F5 File Offset: 0x00046AF5
		public unsafe RectTransform buttonsPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_buttonsPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_buttonsPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A5A RID: 10842
		// (get) Token: 0x06008581 RID: 34177 RVA: 0x00287044 File Offset: 0x00285244
		// (set) Token: 0x06008582 RID: 34178 RVA: 0x00048914 File Offset: 0x00046B14
		public unsafe GameObject rebindButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_rebindButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_rebindButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A5B RID: 10843
		// (get) Token: 0x06008583 RID: 34179 RVA: 0x00287074 File Offset: 0x00285274
		// (set) Token: 0x06008584 RID: 34180 RVA: 0x00048933 File Offset: 0x00046B33
		public unsafe GameObject altSubmitButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altSubmitButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altSubmitButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A5C RID: 10844
		// (get) Token: 0x06008585 RID: 34181 RVA: 0x002870A4 File Offset: 0x002852A4
		// (set) Token: 0x06008586 RID: 34182 RVA: 0x00048952 File Offset: 0x00046B52
		public unsafe GameObject altAltSubmitButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altAltSubmitButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_altAltSubmitButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A5D RID: 10845
		// (get) Token: 0x06008587 RID: 34183 RVA: 0x002870D4 File Offset: 0x002852D4
		// (set) Token: 0x06008588 RID: 34184 RVA: 0x00048971 File Offset: 0x00046B71
		public unsafe FadeText appliedMessageFadeText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_appliedMessageFadeText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FadeText>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_appliedMessageFadeText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A5E RID: 10846
		// (get) Token: 0x06008589 RID: 34185 RVA: 0x00287104 File Offset: 0x00285304
		// (set) Token: 0x0600858A RID: 34186 RVA: 0x00048990 File Offset: 0x00046B90
		public unsafe SECTR_AudioCue onCategorySelectedCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onCategorySelectedCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onCategorySelectedCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A5F RID: 10847
		// (get) Token: 0x0600858B RID: 34187 RVA: 0x00287134 File Offset: 0x00285334
		// (set) Token: 0x0600858C RID: 34188 RVA: 0x000489AF File Offset: 0x00046BAF
		public unsafe SECTR_AudioCue onApplyCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onApplyCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onApplyCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A60 RID: 10848
		// (get) Token: 0x0600858D RID: 34189 RVA: 0x00287164 File Offset: 0x00285364
		// (set) Token: 0x0600858E RID: 34190 RVA: 0x000489CE File Offset: 0x00046BCE
		public unsafe SECTR_AudioCue onNothingToApplyCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onNothingToApplyCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onNothingToApplyCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A61 RID: 10849
		// (get) Token: 0x0600858F RID: 34191 RVA: 0x00287194 File Offset: 0x00285394
		// (set) Token: 0x06008590 RID: 34192 RVA: 0x000489ED File Offset: 0x00046BED
		public unsafe GamepadFeedback onCategorySelectedFeedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onCategorySelectedFeedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadFeedback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onCategorySelectedFeedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A62 RID: 10850
		// (get) Token: 0x06008591 RID: 34193 RVA: 0x002871C4 File Offset: 0x002853C4
		// (set) Token: 0x06008592 RID: 34194 RVA: 0x00048A0C File Offset: 0x00046C0C
		public unsafe GamepadFeedback onApplyFeedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onApplyFeedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadFeedback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onApplyFeedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A63 RID: 10851
		// (get) Token: 0x06008593 RID: 34195 RVA: 0x002871F4 File Offset: 0x002853F4
		// (set) Token: 0x06008594 RID: 34196 RVA: 0x00048A2B File Offset: 0x00046C2B
		public unsafe GamepadFeedback onNothingToApplyFeedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onNothingToApplyFeedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadFeedback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_onNothingToApplyFeedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A64 RID: 10852
		// (get) Token: 0x06008595 RID: 34197 RVA: 0x00287224 File Offset: 0x00285424
		// (set) Token: 0x06008596 RID: 34198 RVA: 0x00048A4A File Offset: 0x00046C4A
		public unsafe ScriptedBool enableVsync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_enableVsync);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_enableVsync), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A65 RID: 10853
		// (get) Token: 0x06008597 RID: 34199 RVA: 0x00287254 File Offset: 0x00285454
		// (set) Token: 0x06008598 RID: 34200 RVA: 0x00048A69 File Offset: 0x00046C69
		public unsafe LocalizedString dataCollectionButtonString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_dataCollectionButtonString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_dataCollectionButtonString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A66 RID: 10854
		// (get) Token: 0x06008599 RID: 34201 RVA: 0x00287284 File Offset: 0x00285484
		// (set) Token: 0x0600859A RID: 34202 RVA: 0x00048A88 File Offset: 0x00046C88
		public unsafe LocalizedString creditsButtonString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_creditsButtonString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_creditsButtonString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A67 RID: 10855
		// (get) Token: 0x0600859B RID: 34203 RVA: 0x002872B4 File Offset: 0x002854B4
		// (set) Token: 0x0600859C RID: 34204 RVA: 0x00048AA7 File Offset: 0x00046CA7
		public unsafe LocalizedString privacyButtonString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_privacyButtonString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_privacyButtonString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A68 RID: 10856
		// (get) Token: 0x0600859D RID: 34205 RVA: 0x002872E4 File Offset: 0x002854E4
		// (set) Token: 0x0600859E RID: 34206 RVA: 0x00048AC6 File Offset: 0x00046CC6
		public unsafe GameObject aboutPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_aboutPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_aboutPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A69 RID: 10857
		// (get) Token: 0x0600859F RID: 34207 RVA: 0x00287314 File Offset: 0x00285514
		// (set) Token: 0x060085A0 RID: 34208 RVA: 0x00048AE5 File Offset: 0x00046CE5
		public unsafe OptionsAboutView aboutView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_aboutView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsAboutView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_aboutView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A6A RID: 10858
		// (get) Token: 0x060085A1 RID: 34209 RVA: 0x00287344 File Offset: 0x00285544
		// (set) Token: 0x060085A2 RID: 34210 RVA: 0x00048B04 File Offset: 0x00046D04
		public unsafe PositiveNegativePopupPromptConfig analyticsCollectionEnabledPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionEnabledPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionEnabledPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A6B RID: 10859
		// (get) Token: 0x060085A3 RID: 34211 RVA: 0x00287374 File Offset: 0x00285574
		// (set) Token: 0x060085A4 RID: 34212 RVA: 0x00048B23 File Offset: 0x00046D23
		public unsafe PositiveNegativePopupPromptConfig analyticsCollectionDisabledPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionDisabledPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionDisabledPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A6C RID: 10860
		// (get) Token: 0x060085A5 RID: 34213 RVA: 0x002873A4 File Offset: 0x002855A4
		// (set) Token: 0x060085A6 RID: 34214 RVA: 0x00048B42 File Offset: 0x00046D42
		public unsafe ToggleOptionDefinition analyticsCollectionOptionDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionOptionDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ToggleOptionDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_analyticsCollectionOptionDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A6D RID: 10861
		// (get) Token: 0x060085A7 RID: 34215 RVA: 0x002873D4 File Offset: 0x002855D4
		// (set) Token: 0x060085A8 RID: 34216 RVA: 0x00048B61 File Offset: 0x00046D61
		public unsafe List<IOptionsItemModel> optionsItemModels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsItemModels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IOptionsItemModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsItemModels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A6E RID: 10862
		// (get) Token: 0x060085A9 RID: 34217 RVA: 0x00287404 File Offset: 0x00285604
		// (set) Token: 0x060085AA RID: 34218 RVA: 0x00048B80 File Offset: 0x00046D80
		public unsafe int currentCategoryIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_currentCategoryIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_currentCategoryIndex)) = value;
			}
		}

		// Token: 0x17002A6F RID: 10863
		// (get) Token: 0x060085AB RID: 34219 RVA: 0x0028742C File Offset: 0x0028562C
		// (set) Token: 0x060085AC RID: 34220 RVA: 0x00048B9B File Offset: 0x00046D9B
		public unsafe GameObject _currentCategoryGameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr__currentCategoryGameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr__currentCategoryGameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A70 RID: 10864
		// (get) Token: 0x060085AD RID: 34221 RVA: 0x0028745C File Offset: 0x0028565C
		// (set) Token: 0x060085AE RID: 34222 RVA: 0x00048BBA File Offset: 0x00046DBA
		public unsafe GameObject detailsViewGameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_detailsViewGameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_detailsViewGameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A71 RID: 10865
		// (get) Token: 0x060085AF RID: 34223 RVA: 0x0028748C File Offset: 0x0028568C
		// (set) Token: 0x060085B0 RID: 34224 RVA: 0x00048BD9 File Offset: 0x00046DD9
		public unsafe OptionsDetailsView optionsDetailsView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsDetailsView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsDetailsView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsDetailsView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A72 RID: 10866
		// (get) Token: 0x060085B1 RID: 34225 RVA: 0x002874BC File Offset: 0x002856BC
		// (set) Token: 0x060085B2 RID: 34226 RVA: 0x00048BF8 File Offset: 0x00046DF8
		public unsafe OptionsViewModel optionsViewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsViewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsViewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A73 RID: 10867
		// (get) Token: 0x060085B3 RID: 34227 RVA: 0x002874EC File Offset: 0x002856EC
		// (set) Token: 0x060085B4 RID: 34228 RVA: 0x00048C17 File Offset: 0x00046E17
		public unsafe OptionsConfiguration optionsConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_optionsConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A74 RID: 10868
		// (get) Token: 0x060085B5 RID: 34229 RVA: 0x0028751C File Offset: 0x0028571C
		// (set) Token: 0x060085B6 RID: 34230 RVA: 0x00048C36 File Offset: 0x00046E36
		public unsafe List<IOptionsCategory> categories
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_categories);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IOptionsCategory>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_categories), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A75 RID: 10869
		// (get) Token: 0x060085B7 RID: 34231 RVA: 0x0028754C File Offset: 0x0028574C
		// (set) Token: 0x060085B8 RID: 34232 RVA: 0x00048C55 File Offset: 0x00046E55
		public unsafe Action OnAltSubmitDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_OnAltSubmitDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_OnAltSubmitDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A76 RID: 10870
		// (get) Token: 0x060085B9 RID: 34233 RVA: 0x0028757C File Offset: 0x0028577C
		// (set) Token: 0x060085BA RID: 34234 RVA: 0x00048C74 File Offset: 0x00046E74
		public unsafe Action OnAltAltSubmitDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_OnAltAltSubmitDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr_OnAltAltSubmitDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A77 RID: 10871
		// (get) Token: 0x060085BB RID: 34235 RVA: 0x002875AC File Offset: 0x002857AC
		// (set) Token: 0x060085BC RID: 34236 RVA: 0x00048C93 File Offset: 0x00046E93
		public DisplayInfo _lastMonitorInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr__lastMonitorInfo);
				return new DisplayInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DisplayInfo>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.NativeFieldInfoPtr__lastMonitorInfo), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DisplayInfo>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04005618 RID: 22040
		private static readonly IntPtr NativeFieldInfoPtr_optionsConfigurationProvider;

		// Token: 0x04005619 RID: 22041
		private static readonly IntPtr NativeFieldInfoPtr_aboutCategory;

		// Token: 0x0400561A RID: 22042
		private static readonly IntPtr NativeFieldInfoPtr_categoryAdapter;

		// Token: 0x0400561B RID: 22043
		private static readonly IntPtr NativeFieldInfoPtr__inputRegistrar;

		// Token: 0x0400561C RID: 22044
		private static readonly IntPtr NativeFieldInfoPtr_altSubmit;

		// Token: 0x0400561D RID: 22045
		private static readonly IntPtr NativeFieldInfoPtr_altAltSubmit;

		// Token: 0x0400561E RID: 22046
		private static readonly IntPtr NativeFieldInfoPtr_activateSetting;

		// Token: 0x0400561F RID: 22047
		private static readonly IntPtr NativeFieldInfoPtr_nextSetting;

		// Token: 0x04005620 RID: 22048
		private static readonly IntPtr NativeFieldInfoPtr_previousSetting;

		// Token: 0x04005621 RID: 22049
		private static readonly IntPtr NativeFieldInfoPtr_revertCategoryPopupConfig;

		// Token: 0x04005622 RID: 22050
		private static readonly IntPtr NativeFieldInfoPtr_saveOrRevertPopupConfig;

		// Token: 0x04005623 RID: 22051
		private static readonly IntPtr NativeFieldInfoPtr_applicationFailedPopupConfig;

		// Token: 0x04005624 RID: 22052
		private static readonly IntPtr NativeFieldInfoPtr_detailsPrefab;

		// Token: 0x04005625 RID: 22053
		private static readonly IntPtr NativeFieldInfoPtr_itemsPanel;

		// Token: 0x04005626 RID: 22054
		private static readonly IntPtr NativeFieldInfoPtr_optionsAdapterView;

		// Token: 0x04005627 RID: 22055
		private static readonly IntPtr NativeFieldInfoPtr_altSubmitText;

		// Token: 0x04005628 RID: 22056
		private static readonly IntPtr NativeFieldInfoPtr_altAltSubmitText;

		// Token: 0x04005629 RID: 22057
		private static readonly IntPtr NativeFieldInfoPtr_applyButtonString;

		// Token: 0x0400562A RID: 22058
		private static readonly IntPtr NativeFieldInfoPtr_revertButtonString;

		// Token: 0x0400562B RID: 22059
		private static readonly IntPtr NativeFieldInfoPtr_buttonsPanel;

		// Token: 0x0400562C RID: 22060
		private static readonly IntPtr NativeFieldInfoPtr_rebindButton;

		// Token: 0x0400562D RID: 22061
		private static readonly IntPtr NativeFieldInfoPtr_altSubmitButton;

		// Token: 0x0400562E RID: 22062
		private static readonly IntPtr NativeFieldInfoPtr_altAltSubmitButton;

		// Token: 0x0400562F RID: 22063
		private static readonly IntPtr NativeFieldInfoPtr_appliedMessageFadeText;

		// Token: 0x04005630 RID: 22064
		private static readonly IntPtr NativeFieldInfoPtr_onCategorySelectedCue;

		// Token: 0x04005631 RID: 22065
		private static readonly IntPtr NativeFieldInfoPtr_onApplyCue;

		// Token: 0x04005632 RID: 22066
		private static readonly IntPtr NativeFieldInfoPtr_onNothingToApplyCue;

		// Token: 0x04005633 RID: 22067
		private static readonly IntPtr NativeFieldInfoPtr_onCategorySelectedFeedback;

		// Token: 0x04005634 RID: 22068
		private static readonly IntPtr NativeFieldInfoPtr_onApplyFeedback;

		// Token: 0x04005635 RID: 22069
		private static readonly IntPtr NativeFieldInfoPtr_onNothingToApplyFeedback;

		// Token: 0x04005636 RID: 22070
		private static readonly IntPtr NativeFieldInfoPtr_enableVsync;

		// Token: 0x04005637 RID: 22071
		private static readonly IntPtr NativeFieldInfoPtr_dataCollectionButtonString;

		// Token: 0x04005638 RID: 22072
		private static readonly IntPtr NativeFieldInfoPtr_creditsButtonString;

		// Token: 0x04005639 RID: 22073
		private static readonly IntPtr NativeFieldInfoPtr_privacyButtonString;

		// Token: 0x0400563A RID: 22074
		private static readonly IntPtr NativeFieldInfoPtr_aboutPanel;

		// Token: 0x0400563B RID: 22075
		private static readonly IntPtr NativeFieldInfoPtr_aboutView;

		// Token: 0x0400563C RID: 22076
		private static readonly IntPtr NativeFieldInfoPtr_analyticsCollectionEnabledPopupConfig;

		// Token: 0x0400563D RID: 22077
		private static readonly IntPtr NativeFieldInfoPtr_analyticsCollectionDisabledPopupConfig;

		// Token: 0x0400563E RID: 22078
		private static readonly IntPtr NativeFieldInfoPtr_analyticsCollectionOptionDefinition;

		// Token: 0x0400563F RID: 22079
		private static readonly IntPtr NativeFieldInfoPtr_optionsItemModels;

		// Token: 0x04005640 RID: 22080
		private static readonly IntPtr NativeFieldInfoPtr_currentCategoryIndex;

		// Token: 0x04005641 RID: 22081
		private static readonly IntPtr NativeFieldInfoPtr__currentCategoryGameObject;

		// Token: 0x04005642 RID: 22082
		private static readonly IntPtr NativeFieldInfoPtr_detailsViewGameObject;

		// Token: 0x04005643 RID: 22083
		private static readonly IntPtr NativeFieldInfoPtr_optionsDetailsView;

		// Token: 0x04005644 RID: 22084
		private static readonly IntPtr NativeFieldInfoPtr_optionsViewModel;

		// Token: 0x04005645 RID: 22085
		private static readonly IntPtr NativeFieldInfoPtr_optionsConfiguration;

		// Token: 0x04005646 RID: 22086
		private static readonly IntPtr NativeFieldInfoPtr_categories;

		// Token: 0x04005647 RID: 22087
		private static readonly IntPtr NativeFieldInfoPtr_OnAltSubmitDelegate;

		// Token: 0x04005648 RID: 22088
		private static readonly IntPtr NativeFieldInfoPtr_OnAltAltSubmitDelegate;

		// Token: 0x04005649 RID: 22089
		private static readonly IntPtr NativeFieldInfoPtr__lastMonitorInfo;

		// Token: 0x0400564A RID: 22090
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Virtual_Void_0;

		// Token: 0x0400564B RID: 22091
		private static readonly IntPtr NativeMethodInfoPtr_BindCategories_Private_Void_OptionsConfiguration_OptionsAboutCategory_0;

		// Token: 0x0400564C RID: 22092
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400564D RID: 22093
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400564E RID: 22094
		private static readonly IntPtr NativeMethodInfoPtr_FocusUI_Public_Virtual_Void_0;

		// Token: 0x0400564F RID: 22095
		private static readonly IntPtr NativeMethodInfoPtr_UnfocusUI_Public_Virtual_Void_0;

		// Token: 0x04005650 RID: 22096
		private static readonly IntPtr NativeMethodInfoPtr_CheckThenSwapCategory_Private_Void_Int32_0;

		// Token: 0x04005651 RID: 22097
		private static readonly IntPtr NativeMethodInfoPtr_SwapCategory_Private_Void_Int32_Boolean_0;

		// Token: 0x04005652 RID: 22098
		private static readonly IntPtr NativeMethodInfoPtr_BindItemCategory_Private_Void_OptionsItemCategory_0;

		// Token: 0x04005653 RID: 22099
		private static readonly IntPtr NativeMethodInfoPtr_BindAboutCategory_Private_Void_OptionsAboutCategory_0;

		// Token: 0x04005654 RID: 22100
		private static readonly IntPtr NativeMethodInfoPtr_OnItemSelect_Private_Void_Int32_0;

		// Token: 0x04005655 RID: 22101
		private static readonly IntPtr NativeMethodInfoPtr_BindOptionsDetailsView_Private_Void_Int32_0;

		// Token: 0x04005656 RID: 22102
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x04005657 RID: 22103
		private static readonly IntPtr NativeMethodInfoPtr_SaveOrRevert_Private_Void_Action_1_Boolean_0;

		// Token: 0x04005658 RID: 22104
		private static readonly IntPtr NativeMethodInfoPtr_RevertChanges_Private_Void_0;

		// Token: 0x04005659 RID: 22105
		private static readonly IntPtr NativeMethodInfoPtr_MaybeApplyChanges_Private_Void_0;

		// Token: 0x0400565A RID: 22106
		private static readonly IntPtr NativeMethodInfoPtr_ApplyChanges_Private_Void_0;

		// Token: 0x0400565B RID: 22107
		private static readonly IntPtr NativeMethodInfoPtr_TempApplyChanges_Private_Void_0;

		// Token: 0x0400565C RID: 22108
		private static readonly IntPtr NativeMethodInfoPtr_HandleOptionApplicationException_Private_Void_IOptionsItemModel_Exception_0;

		// Token: 0x0400565D RID: 22109
		private static readonly IntPtr NativeMethodInfoPtr_RevertCategoryToDefault_Private_Void_0;

		// Token: 0x0400565E RID: 22110
		private static readonly IntPtr NativeMethodInfoPtr_NextSetting_Private_Void_InputEventData_0;

		// Token: 0x0400565F RID: 22111
		private static readonly IntPtr NativeMethodInfoPtr_PreviousSetting_Private_Void_InputEventData_0;

		// Token: 0x04005660 RID: 22112
		private static readonly IntPtr NativeMethodInfoPtr_ActivateOnSetting_Private_Void_InputEventData_0;

		// Token: 0x04005661 RID: 22113
		private static readonly IntPtr NativeMethodInfoPtr_OnVsyncChanged_Private_Void_Boolean_0;

		// Token: 0x04005662 RID: 22114
		private static readonly IntPtr NativeMethodInfoPtr_SaveSettings_Private_Void_0;

		// Token: 0x04005663 RID: 22115
		private static readonly IntPtr NativeMethodInfoPtr_DataCollectionPopup_Private_Void_0;

		// Token: 0x04005664 RID: 22116
		private static readonly IntPtr NativeMethodInfoPtr_SetAnalyticsCollectionSetting_Private_Void_Boolean_0;

		// Token: 0x04005665 RID: 22117
		private static readonly IntPtr NativeMethodInfoPtr_OnAltSubmit_Private_Void_InputEventData_0;

		// Token: 0x04005666 RID: 22118
		private static readonly IntPtr NativeMethodInfoPtr_OnAltAltSubmit_Private_Void_InputEventData_0;

		// Token: 0x04005667 RID: 22119
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsDetailsView_Private_OptionsDetailsView_0;

		// Token: 0x04005668 RID: 22120
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsViewModel_Private_OptionsViewModel_0;

		// Token: 0x04005669 RID: 22121
		private static readonly IntPtr NativeMethodInfoPtr_ForceButtonsPanelLayout_Private_Void_0;

		// Token: 0x0400566A RID: 22122
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400566B RID: 22123
		private static readonly IntPtr NativeMethodInfoPtr_LateStart_Private_IEnumerator_0;

		// Token: 0x0400566C RID: 22124
		private static readonly IntPtr NativeMethodInfoPtr_get_FocusDisabledChildren_Protected_Virtual_get_Boolean_0;

		// Token: 0x0400566D RID: 22125
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x0400566E RID: 22126
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400566F RID: 22127
		private static readonly IntPtr NativeMethodInfoPtr__Close_b__62_0_Private_Void_Boolean_0;

		// Token: 0x04005670 RID: 22128
		private static readonly IntPtr NativeMethodInfoPtr__RevertCategoryToDefault_b__69_0_Private_Void_0;

		// Token: 0x04005671 RID: 22129
		private static readonly IntPtr NativeMethodInfoPtr__DataCollectionPopup_b__75_0_Private_Void_0;

		// Token: 0x04005672 RID: 22130
		private static readonly IntPtr NativeMethodInfoPtr__DataCollectionPopup_b__75_1_Private_Void_0;

		// Token: 0x0200147A RID: 5242
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Options.OptionsUIRoot+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06016C7A RID: 93306 RVA: 0x0056CB40 File Offset: 0x0056AD40
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr);
				OptionsUIRoot.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__51_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__51_0");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__51_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__51_1");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__63_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__63_0");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__63_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__63_1");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__65_0");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__65_1");
				OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, "<>9__65_2");
				OptionsUIRoot.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679648);
				OptionsUIRoot.__c.NativeMethodInfoPtr__BindCategories_b__51_0_Internal_Boolean_IOptionsCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679649);
				OptionsUIRoot.__c.NativeMethodInfoPtr__BindCategories_b__51_1_Internal_CategoryViewModel_IOptionsCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679650);
				OptionsUIRoot.__c.NativeMethodInfoPtr__SaveOrRevert_b__63_0_Internal_Boolean_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679651);
				OptionsUIRoot.__c.NativeMethodInfoPtr__SaveOrRevert_b__63_1_Internal_Boolean_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679652);
				OptionsUIRoot.__c.NativeMethodInfoPtr__MaybeApplyChanges_b__65_0_Internal_Boolean_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679653);
				OptionsUIRoot.__c.NativeMethodInfoPtr__MaybeApplyChanges_b__65_1_Internal_Boolean_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679654);
				OptionsUIRoot.__c.NativeMethodInfoPtr__MaybeApplyChanges_b__65_2_Internal_Boolean_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr, 100679655);
			}

			// Token: 0x06016C7B RID: 93307 RVA: 0x0056CCAC File Offset: 0x0056AEAC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsUIRoot.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C7C RID: 93308 RVA: 0x0056CCE8 File Offset: 0x0056AEE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177600, XrefRangeEnd = 177604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _BindCategories_b__51_0(IOptionsCategory category)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(category);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__BindCategories_b__51_0_Internal_Boolean_IOptionsCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016C7D RID: 93309 RVA: 0x0056CD38 File Offset: 0x0056AF38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177604, XrefRangeEnd = 177613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CategoryViewModel _BindCategories_b__51_1(IOptionsCategory itemCategory)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(itemCategory);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__BindCategories_b__51_1_Internal_CategoryViewModel_IOptionsCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CategoryViewModel>(intPtr3) : null;
			}

			// Token: 0x06016C7E RID: 93310 RVA: 0x0056CD88 File Offset: 0x0056AF88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177613, XrefRangeEnd = 177617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SaveOrRevert_b__63_0(IOptionsItemModel optionItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__SaveOrRevert_b__63_0_Internal_Boolean_IOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016C7F RID: 93311 RVA: 0x0056CDD8 File Offset: 0x0056AFD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177617, XrefRangeEnd = 177620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SaveOrRevert_b__63_1(IOptionsItemModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__SaveOrRevert_b__63_1_Internal_Boolean_IOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016C80 RID: 93312 RVA: 0x0056CE28 File Offset: 0x0056B028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177620, XrefRangeEnd = 177624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MaybeApplyChanges_b__65_0(IOptionsItemModel optionItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__MaybeApplyChanges_b__65_0_Internal_Boolean_IOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016C81 RID: 93313 RVA: 0x0056CE78 File Offset: 0x0056B078
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177624, XrefRangeEnd = 177628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MaybeApplyChanges_b__65_1(IOptionsItemModel optionItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__MaybeApplyChanges_b__65_1_Internal_Boolean_IOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016C82 RID: 93314 RVA: 0x0056CEC8 File Offset: 0x0056B0C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177628, XrefRangeEnd = 177632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MaybeApplyChanges_b__65_2(IOptionsItemModel optionItemModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionItemModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c.NativeMethodInfoPtr__MaybeApplyChanges_b__65_2_Internal_Boolean_IOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016C83 RID: 93315 RVA: 0x000C14EE File Offset: 0x000BF6EE
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170075BB RID: 30139
			// (get) Token: 0x06016C84 RID: 93316 RVA: 0x0056CF18 File Offset: 0x0056B118
			// (set) Token: 0x06016C85 RID: 93317 RVA: 0x000C14F7 File Offset: 0x000BF6F7
			public unsafe static OptionsUIRoot.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsUIRoot.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075BC RID: 30140
			// (get) Token: 0x06016C86 RID: 93318 RVA: 0x0056CF40 File Offset: 0x0056B140
			// (set) Token: 0x06016C87 RID: 93319 RVA: 0x000C1509 File Offset: 0x000BF709
			public unsafe static Func<IOptionsCategory, bool> __9__51_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__51_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IOptionsCategory, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__51_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075BD RID: 30141
			// (get) Token: 0x06016C88 RID: 93320 RVA: 0x0056CF68 File Offset: 0x0056B168
			// (set) Token: 0x06016C89 RID: 93321 RVA: 0x000C151B File Offset: 0x000BF71B
			public unsafe static Func<IOptionsCategory, CategoryViewModel> __9__51_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__51_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IOptionsCategory, CategoryViewModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__51_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075BE RID: 30142
			// (get) Token: 0x06016C8A RID: 93322 RVA: 0x0056CF90 File Offset: 0x0056B190
			// (set) Token: 0x06016C8B RID: 93323 RVA: 0x000C152D File Offset: 0x000BF72D
			public unsafe static Predicate<IOptionsItemModel> __9__63_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__63_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IOptionsItemModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__63_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075BF RID: 30143
			// (get) Token: 0x06016C8C RID: 93324 RVA: 0x0056CFB8 File Offset: 0x0056B1B8
			// (set) Token: 0x06016C8D RID: 93325 RVA: 0x000C153F File Offset: 0x000BF73F
			public unsafe static Func<IOptionsItemModel, bool> __9__63_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__63_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IOptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__63_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075C0 RID: 30144
			// (get) Token: 0x06016C8E RID: 93326 RVA: 0x0056CFE0 File Offset: 0x0056B1E0
			// (set) Token: 0x06016C8F RID: 93327 RVA: 0x000C1551 File Offset: 0x000BF751
			public unsafe static Func<IOptionsItemModel, bool> __9__65_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IOptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075C1 RID: 30145
			// (get) Token: 0x06016C90 RID: 93328 RVA: 0x0056D008 File Offset: 0x0056B208
			// (set) Token: 0x06016C91 RID: 93329 RVA: 0x000C1563 File Offset: 0x000BF763
			public unsafe static Func<IOptionsItemModel, bool> __9__65_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IOptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075C2 RID: 30146
			// (get) Token: 0x06016C92 RID: 93330 RVA: 0x0056D030 File Offset: 0x0056B230
			// (set) Token: 0x06016C93 RID: 93331 RVA: 0x000C1575 File Offset: 0x000BF775
			public unsafe static Predicate<IOptionsItemModel> __9__65_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IOptionsItemModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsUIRoot.__c.NativeFieldInfoPtr___9__65_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400ECCF RID: 60623
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400ECD0 RID: 60624
			private static readonly IntPtr NativeFieldInfoPtr___9__51_0;

			// Token: 0x0400ECD1 RID: 60625
			private static readonly IntPtr NativeFieldInfoPtr___9__51_1;

			// Token: 0x0400ECD2 RID: 60626
			private static readonly IntPtr NativeFieldInfoPtr___9__63_0;

			// Token: 0x0400ECD3 RID: 60627
			private static readonly IntPtr NativeFieldInfoPtr___9__63_1;

			// Token: 0x0400ECD4 RID: 60628
			private static readonly IntPtr NativeFieldInfoPtr___9__65_0;

			// Token: 0x0400ECD5 RID: 60629
			private static readonly IntPtr NativeFieldInfoPtr___9__65_1;

			// Token: 0x0400ECD6 RID: 60630
			private static readonly IntPtr NativeFieldInfoPtr___9__65_2;

			// Token: 0x0400ECD7 RID: 60631
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400ECD8 RID: 60632
			private static readonly IntPtr NativeMethodInfoPtr__BindCategories_b__51_0_Internal_Boolean_IOptionsCategory_0;

			// Token: 0x0400ECD9 RID: 60633
			private static readonly IntPtr NativeMethodInfoPtr__BindCategories_b__51_1_Internal_CategoryViewModel_IOptionsCategory_0;

			// Token: 0x0400ECDA RID: 60634
			private static readonly IntPtr NativeMethodInfoPtr__SaveOrRevert_b__63_0_Internal_Boolean_IOptionsItemModel_0;

			// Token: 0x0400ECDB RID: 60635
			private static readonly IntPtr NativeMethodInfoPtr__SaveOrRevert_b__63_1_Internal_Boolean_IOptionsItemModel_0;

			// Token: 0x0400ECDC RID: 60636
			private static readonly IntPtr NativeMethodInfoPtr__MaybeApplyChanges_b__65_0_Internal_Boolean_IOptionsItemModel_0;

			// Token: 0x0400ECDD RID: 60637
			private static readonly IntPtr NativeMethodInfoPtr__MaybeApplyChanges_b__65_1_Internal_Boolean_IOptionsItemModel_0;

			// Token: 0x0400ECDE RID: 60638
			private static readonly IntPtr NativeMethodInfoPtr__MaybeApplyChanges_b__65_2_Internal_Boolean_IOptionsItemModel_0;
		}

		// Token: 0x0200147B RID: 5243
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Options.OptionsUIRoot+<>c__DisplayClass56_0")]
		public sealed class __c__DisplayClass56_0 : Il2CppSystem.Object
		{
			// Token: 0x06016C94 RID: 93332 RVA: 0x0056D058 File Offset: 0x0056B258
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass56_0()
			{
				Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "<>c__DisplayClass56_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr);
				OptionsUIRoot.__c__DisplayClass56_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr, "<>4__this");
				OptionsUIRoot.__c__DisplayClass56_0.NativeFieldInfoPtr_categoryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr, "categoryIndex");
				OptionsUIRoot.__c__DisplayClass56_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr, 100679656);
				OptionsUIRoot.__c__DisplayClass56_0.NativeMethodInfoPtr__CheckThenSwapCategory_b__0_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr, 100679657);
			}

			// Token: 0x06016C95 RID: 93333 RVA: 0x0056D0D4 File Offset: 0x0056B2D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass56_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass56_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c__DisplayClass56_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C96 RID: 93334 RVA: 0x0056D110 File Offset: 0x0056B310
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177632, XrefRangeEnd = 177634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CheckThenSwapCategory_b__0(bool changesApplied)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref changesApplied;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c__DisplayClass56_0.NativeMethodInfoPtr__CheckThenSwapCategory_b__0_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C97 RID: 93335 RVA: 0x000C1587 File Offset: 0x000BF787
			public __c__DisplayClass56_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170075C3 RID: 30147
			// (get) Token: 0x06016C98 RID: 93336 RVA: 0x0056D150 File Offset: 0x0056B350
			// (set) Token: 0x06016C99 RID: 93337 RVA: 0x000C1590 File Offset: 0x000BF790
			public unsafe OptionsUIRoot __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass56_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsUIRoot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass56_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075C4 RID: 30148
			// (get) Token: 0x06016C9A RID: 93338 RVA: 0x0056D180 File Offset: 0x0056B380
			// (set) Token: 0x06016C9B RID: 93339 RVA: 0x000C15AF File Offset: 0x000BF7AF
			public unsafe int categoryIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass56_0.NativeFieldInfoPtr_categoryIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass56_0.NativeFieldInfoPtr_categoryIndex)) = value;
				}
			}

			// Token: 0x0400ECDF RID: 60639
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400ECE0 RID: 60640
			private static readonly IntPtr NativeFieldInfoPtr_categoryIndex;

			// Token: 0x0400ECE1 RID: 60641
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400ECE2 RID: 60642
			private static readonly IntPtr NativeMethodInfoPtr__CheckThenSwapCategory_b__0_Internal_Void_Boolean_0;
		}

		// Token: 0x0200147C RID: 5244
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Options.OptionsUIRoot+<>c__DisplayClass63_0")]
		public sealed class __c__DisplayClass63_0 : Il2CppSystem.Object
		{
			// Token: 0x06016C9C RID: 93340 RVA: 0x0056D1A8 File Offset: 0x0056B3A8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass63_0()
			{
				Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "<>c__DisplayClass63_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr);
				OptionsUIRoot.__c__DisplayClass63_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr, "<>4__this");
				OptionsUIRoot.__c__DisplayClass63_0.NativeFieldInfoPtr_onComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr, "onComplete");
				OptionsUIRoot.__c__DisplayClass63_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr, 100679658);
				OptionsUIRoot.__c__DisplayClass63_0.NativeMethodInfoPtr__SaveOrRevert_b__2_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr, 100679659);
				OptionsUIRoot.__c__DisplayClass63_0.NativeMethodInfoPtr__SaveOrRevert_b__3_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr, 100679660);
			}

			// Token: 0x06016C9D RID: 93341 RVA: 0x0056D238 File Offset: 0x0056B438
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass63_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsUIRoot.__c__DisplayClass63_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c__DisplayClass63_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C9E RID: 93342 RVA: 0x0056D274 File Offset: 0x0056B474
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177634, XrefRangeEnd = 177635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SaveOrRevert_b__2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c__DisplayClass63_0.NativeMethodInfoPtr__SaveOrRevert_b__2_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016C9F RID: 93343 RVA: 0x0056D2A8 File Offset: 0x0056B4A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177635, XrefRangeEnd = 177636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SaveOrRevert_b__3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot.__c__DisplayClass63_0.NativeMethodInfoPtr__SaveOrRevert_b__3_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016CA0 RID: 93344 RVA: 0x000C15CA File Offset: 0x000BF7CA
			public __c__DisplayClass63_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170075C5 RID: 30149
			// (get) Token: 0x06016CA1 RID: 93345 RVA: 0x0056D2DC File Offset: 0x0056B4DC
			// (set) Token: 0x06016CA2 RID: 93346 RVA: 0x000C15D3 File Offset: 0x000BF7D3
			public unsafe OptionsUIRoot __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass63_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsUIRoot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass63_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075C6 RID: 30150
			// (get) Token: 0x06016CA3 RID: 93347 RVA: 0x0056D30C File Offset: 0x0056B50C
			// (set) Token: 0x06016CA4 RID: 93348 RVA: 0x000C15F2 File Offset: 0x000BF7F2
			public unsafe Action<bool> onComplete
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass63_0.NativeFieldInfoPtr_onComplete);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot.__c__DisplayClass63_0.NativeFieldInfoPtr_onComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400ECE3 RID: 60643
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400ECE4 RID: 60644
			private static readonly IntPtr NativeFieldInfoPtr_onComplete;

			// Token: 0x0400ECE5 RID: 60645
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400ECE6 RID: 60646
			private static readonly IntPtr NativeMethodInfoPtr__SaveOrRevert_b__2_Internal_Void_0;

			// Token: 0x0400ECE7 RID: 60647
			private static readonly IntPtr NativeMethodInfoPtr__SaveOrRevert_b__3_Internal_Void_0;
		}

		// Token: 0x0200147D RID: 5245
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Options.OptionsUIRoot+<LateStart>d__83")]
		public sealed class _LateStart_d__83 : Il2CppSystem.Object
		{
			// Token: 0x06016CA5 RID: 93349 RVA: 0x0056D33C File Offset: 0x0056B53C
			// Note: this type is marked as 'beforefieldinit'.
			static _LateStart_d__83()
			{
				Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsUIRoot>.NativeClassPtr, "<LateStart>d__83");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr);
				OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, "<>1__state");
				OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, "<>2__current");
				OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, "<>4__this");
				OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, 100679661);
				OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, 100679662);
				OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, 100679663);
				OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, 100679664);
				OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, 100679665);
				OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr, 100679666);
			}

			// Token: 0x06016CA6 RID: 93350 RVA: 0x0056D41C File Offset: 0x0056B61C
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _LateStart_d__83(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsUIRoot._LateStart_d__83>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016CA7 RID: 93351 RVA: 0x0056D464 File Offset: 0x0056B664
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016CA8 RID: 93352 RVA: 0x0056D498 File Offset: 0x0056B698
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177636, XrefRangeEnd = 177641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170075CA RID: 30154
			// (get) Token: 0x06016CA9 RID: 93353 RVA: 0x0056D4D4 File Offset: 0x0056B6D4
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06016CAA RID: 93354 RVA: 0x0056D514 File Offset: 0x0056B714
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177641, XrefRangeEnd = 177646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170075CB RID: 30155
			// (get) Token: 0x06016CAB RID: 93355 RVA: 0x0056D548 File Offset: 0x0056B748
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsUIRoot._LateStart_d__83.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06016CAC RID: 93356 RVA: 0x000C1611 File Offset: 0x000BF811
			public _LateStart_d__83(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170075C7 RID: 30151
			// (get) Token: 0x06016CAD RID: 93357 RVA: 0x0056D588 File Offset: 0x0056B788
			// (set) Token: 0x06016CAE RID: 93358 RVA: 0x000C161A File Offset: 0x000BF81A
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170075C8 RID: 30152
			// (get) Token: 0x06016CAF RID: 93359 RVA: 0x0056D5B0 File Offset: 0x0056B7B0
			// (set) Token: 0x06016CB0 RID: 93360 RVA: 0x000C1635 File Offset: 0x000BF835
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075C9 RID: 30153
			// (get) Token: 0x06016CB1 RID: 93361 RVA: 0x0056D5E0 File Offset: 0x0056B7E0
			// (set) Token: 0x06016CB2 RID: 93362 RVA: 0x000C1654 File Offset: 0x000BF854
			public unsafe OptionsUIRoot __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsUIRoot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsUIRoot._LateStart_d__83.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400ECE8 RID: 60648
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400ECE9 RID: 60649
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400ECEA RID: 60650
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400ECEB RID: 60651
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400ECEC RID: 60652
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400ECED RID: 60653
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400ECEE RID: 60654
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400ECEF RID: 60655
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400ECF0 RID: 60656
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
