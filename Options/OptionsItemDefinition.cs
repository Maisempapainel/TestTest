using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Options.Conditions;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppMonomiPark.SlimeRancher.Validation;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B39 RID: 2873
	public class OptionsItemDefinition : ScriptableObject
	{
		// Token: 0x0600EBCE RID: 60366 RVA: 0x003D7580 File Offset: 0x003D5780
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsItemDefinition()
		{
			Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsItemDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr);
			OptionsItemDefinition.NativeFieldInfoPtr_IS_PROFILE_PROP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "IS_PROFILE_PROP");
			OptionsItemDefinition.NativeFieldInfoPtr_MAX_INDENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "MAX_INDENT");
			OptionsItemDefinition.NativeFieldInfoPtr__referenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_referenceId");
			OptionsItemDefinition.NativeFieldInfoPtr__label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_label");
			OptionsItemDefinition.NativeFieldInfoPtr__detailsText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_detailsText");
			OptionsItemDefinition.NativeFieldInfoPtr__controlPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_controlPrefab");
			OptionsItemDefinition.NativeFieldInfoPtr__applyImmediately = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_applyImmediately");
			OptionsItemDefinition.NativeFieldInfoPtr__isProfileSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_isProfileSetting");
			OptionsItemDefinition.NativeFieldInfoPtr__requireConfirmation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_requireConfirmation");
			OptionsItemDefinition.NativeFieldInfoPtr__confirmationPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_confirmationPopupConfig");
			OptionsItemDefinition.NativeFieldInfoPtr__showTutorialDisclaimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_showTutorialDisclaimer");
			OptionsItemDefinition.NativeFieldInfoPtr__indent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_indent");
			OptionsItemDefinition.NativeFieldInfoPtr__showCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, "_showCondition");
			OptionsItemDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692350);
			OptionsItemDefinition.NativeMethodInfoPtr_get_IsProfileSetting_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692351);
			OptionsItemDefinition.NativeMethodInfoPtr_get_Label_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692352);
			OptionsItemDefinition.NativeMethodInfoPtr_get_DetailsText_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692353);
			OptionsItemDefinition.NativeMethodInfoPtr_get_ControlPrefab_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692354);
			OptionsItemDefinition.NativeMethodInfoPtr_get_ApplyImmediately_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692355);
			OptionsItemDefinition.NativeMethodInfoPtr_get_RequireConfirmation_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692356);
			OptionsItemDefinition.NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_get_PositiveNegativePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692357);
			OptionsItemDefinition.NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692358);
			OptionsItemDefinition.NativeMethodInfoPtr_get_Cacheable_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692359);
			OptionsItemDefinition.NativeMethodInfoPtr_get_Indent_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692360);
			OptionsItemDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Abstract_Virtual_New_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692361);
			OptionsItemDefinition.NativeMethodInfoPtr_Reset_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692362);
			OptionsItemDefinition.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692363);
			OptionsItemDefinition.NativeMethodInfoPtr_ResetReferenceId_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692364);
			OptionsItemDefinition.NativeMethodInfoPtr_OnValidate_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692365);
			OptionsItemDefinition.NativeMethodInfoPtr_ShouldEnable_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692366);
			OptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692367);
			OptionsItemDefinition.NativeMethodInfoPtr_CreateInstance_Public_Static_TItemDefinition_String_TItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692368);
			OptionsItemDefinition.NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692369);
			OptionsItemDefinition.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr, 100692370);
		}

		// Token: 0x17004BEE RID: 19438
		// (get) Token: 0x0600EBCF RID: 60367 RVA: 0x003D7858 File Offset: 0x003D5A58
		public unsafe virtual string ReferenceId
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004BEF RID: 19439
		// (get) Token: 0x0600EBD0 RID: 60368 RVA: 0x003D7890 File Offset: 0x003D5A90
		public unsafe bool IsProfileSetting
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_IsProfileSetting_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004BF0 RID: 19440
		// (get) Token: 0x0600EBD1 RID: 60369 RVA: 0x003D78CC File Offset: 0x003D5ACC
		public unsafe LocalizedString Label
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_Label_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BF1 RID: 19441
		// (get) Token: 0x0600EBD2 RID: 60370 RVA: 0x003D790C File Offset: 0x003D5B0C
		public unsafe LocalizedString DetailsText
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_DetailsText_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BF2 RID: 19442
		// (get) Token: 0x0600EBD3 RID: 60371 RVA: 0x003D794C File Offset: 0x003D5B4C
		public unsafe GameObject ControlPrefab
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_ControlPrefab_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x17004BF3 RID: 19443
		// (get) Token: 0x0600EBD4 RID: 60372 RVA: 0x003D798C File Offset: 0x003D5B8C
		public unsafe bool ApplyImmediately
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_ApplyImmediately_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004BF4 RID: 19444
		// (get) Token: 0x0600EBD5 RID: 60373 RVA: 0x003D79C8 File Offset: 0x003D5BC8
		public unsafe bool RequireConfirmation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_RequireConfirmation_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004BF5 RID: 19445
		// (get) Token: 0x0600EBD6 RID: 60374 RVA: 0x003D7A04 File Offset: 0x003D5C04
		public unsafe PositiveNegativePopupPromptConfig ConfirmationPopupConfig
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_get_PositiveNegativePopupPromptConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr3) : null;
			}
		}

		// Token: 0x17004BF6 RID: 19446
		// (get) Token: 0x0600EBD7 RID: 60375 RVA: 0x003D7A44 File Offset: 0x003D5C44
		public unsafe bool ShowTutorialDisclaimer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004BF7 RID: 19447
		// (get) Token: 0x0600EBD8 RID: 60376 RVA: 0x003D7A80 File Offset: 0x003D5C80
		public unsafe virtual bool Cacheable
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_get_Cacheable_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004BF8 RID: 19448
		// (get) Token: 0x0600EBD9 RID: 60377 RVA: 0x003D7AC8 File Offset: 0x003D5CC8
		public unsafe uint Indent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_get_Indent_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EBDA RID: 60378 RVA: 0x003D7B04 File Offset: 0x003D5D04
		[CallerCount(0)]
		public unsafe virtual OptionsItemModel CreateOptionItemModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Abstract_Virtual_New_OptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
		}

		// Token: 0x0600EBDB RID: 60379 RVA: 0x003D7B50 File Offset: 0x003D5D50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305013, RefRangeEnd = 305014, XrefRangeStart = 305008, XrefRangeEnd = 305013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_Reset_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBDC RID: 60380 RVA: 0x003D7B8C File Offset: 0x003D5D8C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBDD RID: 60381 RVA: 0x003D7BC8 File Offset: 0x003D5DC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305013, RefRangeEnd = 305014, XrefRangeStart = 305013, XrefRangeEnd = 305014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetReferenceId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr_ResetReferenceId_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBDE RID: 60382 RVA: 0x003D7BFC File Offset: 0x003D5DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305014, XrefRangeEnd = 305030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_OnValidate_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBDF RID: 60383 RVA: 0x003D7C38 File Offset: 0x003D5E38
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_ShouldEnable_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EBE0 RID: 60384 RVA: 0x003D7C80 File Offset: 0x003D5E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305030, XrefRangeEnd = 305034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShouldDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EBE1 RID: 60385 RVA: 0x003D7CC8 File Offset: 0x003D5EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305034, XrefRangeEnd = 305041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TItemDefinition CreateInstance<TItemDefinition>(string name, TItemDefinition other) where TItemDefinition : OptionsItemDefinition
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr* ptr2 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
			TItemDefinition ptr4;
			if (!typeof(TItemDefinition).IsValueType)
			{
				TItemDefinition titemDefinition = other;
				if (!(titemDefinition is string))
				{
					ref TItemDefinition ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(titemDefinition as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(titemDefinition as string);
				}
			}
			else
			{
				ptr4 = ref other;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.MethodInfoStoreGeneric_CreateInstance_Public_Static_TItemDefinition_String_TItemDefinition_0<TItemDefinition>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TItemDefinition>(intPtr, false, true);
		}

		// Token: 0x0600EBE2 RID: 60386 RVA: 0x003D7D64 File Offset: 0x003D5F64
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemDefinition.NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBE3 RID: 60387 RVA: 0x003D7DB4 File Offset: 0x003D5FB4
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinition.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBE4 RID: 60388 RVA: 0x0007EDD8 File Offset: 0x0007CFD8
		public OptionsItemDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BE1 RID: 19425
		// (get) Token: 0x0600EBE5 RID: 60389 RVA: 0x003D7DF0 File Offset: 0x003D5FF0
		// (set) Token: 0x0600EBE6 RID: 60390 RVA: 0x0007EDE1 File Offset: 0x0007CFE1
		public unsafe static string IS_PROFILE_PROP
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(OptionsItemDefinition.NativeFieldInfoPtr_IS_PROFILE_PROP, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OptionsItemDefinition.NativeFieldInfoPtr_IS_PROFILE_PROP, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004BE2 RID: 19426
		// (get) Token: 0x0600EBE7 RID: 60391 RVA: 0x003D7E10 File Offset: 0x003D6010
		// (set) Token: 0x0600EBE8 RID: 60392 RVA: 0x0007EDF3 File Offset: 0x0007CFF3
		public unsafe static uint MAX_INDENT
		{
			get
			{
				uint result;
				IL2CPP.il2cpp_field_static_get_value(OptionsItemDefinition.NativeFieldInfoPtr_MAX_INDENT, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OptionsItemDefinition.NativeFieldInfoPtr_MAX_INDENT, (void*)(&value));
			}
		}

		// Token: 0x17004BE3 RID: 19427
		// (get) Token: 0x0600EBE9 RID: 60393 RVA: 0x003D7E2C File Offset: 0x003D602C
		// (set) Token: 0x0600EBEA RID: 60394 RVA: 0x0007EE01 File Offset: 0x0007D001
		public unsafe string _referenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__referenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__referenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004BE4 RID: 19428
		// (get) Token: 0x0600EBEB RID: 60395 RVA: 0x003D7E54 File Offset: 0x003D6054
		// (set) Token: 0x0600EBEC RID: 60396 RVA: 0x0007EE20 File Offset: 0x0007D020
		public unsafe LocalizedString _label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__label);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__label), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BE5 RID: 19429
		// (get) Token: 0x0600EBED RID: 60397 RVA: 0x003D7E84 File Offset: 0x003D6084
		// (set) Token: 0x0600EBEE RID: 60398 RVA: 0x0007EE3F File Offset: 0x0007D03F
		public unsafe LocalizedString _detailsText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__detailsText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__detailsText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BE6 RID: 19430
		// (get) Token: 0x0600EBEF RID: 60399 RVA: 0x003D7EB4 File Offset: 0x003D60B4
		// (set) Token: 0x0600EBF0 RID: 60400 RVA: 0x0007EE5E File Offset: 0x0007D05E
		public unsafe GameObject _controlPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__controlPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__controlPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BE7 RID: 19431
		// (get) Token: 0x0600EBF1 RID: 60401 RVA: 0x003D7EE4 File Offset: 0x003D60E4
		// (set) Token: 0x0600EBF2 RID: 60402 RVA: 0x0007EE7D File Offset: 0x0007D07D
		public unsafe bool _applyImmediately
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__applyImmediately);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__applyImmediately)) = value;
			}
		}

		// Token: 0x17004BE8 RID: 19432
		// (get) Token: 0x0600EBF3 RID: 60403 RVA: 0x003D7F0C File Offset: 0x003D610C
		// (set) Token: 0x0600EBF4 RID: 60404 RVA: 0x0007EE98 File Offset: 0x0007D098
		public unsafe bool _isProfileSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__isProfileSetting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__isProfileSetting)) = value;
			}
		}

		// Token: 0x17004BE9 RID: 19433
		// (get) Token: 0x0600EBF5 RID: 60405 RVA: 0x003D7F34 File Offset: 0x003D6134
		// (set) Token: 0x0600EBF6 RID: 60406 RVA: 0x0007EEB3 File Offset: 0x0007D0B3
		public unsafe bool _requireConfirmation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__requireConfirmation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__requireConfirmation)) = value;
			}
		}

		// Token: 0x17004BEA RID: 19434
		// (get) Token: 0x0600EBF7 RID: 60407 RVA: 0x003D7F5C File Offset: 0x003D615C
		// (set) Token: 0x0600EBF8 RID: 60408 RVA: 0x0007EECE File Offset: 0x0007D0CE
		public unsafe PositiveNegativePopupPromptConfig _confirmationPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__confirmationPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositiveNegativePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__confirmationPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BEB RID: 19435
		// (get) Token: 0x0600EBF9 RID: 60409 RVA: 0x003D7F8C File Offset: 0x003D618C
		// (set) Token: 0x0600EBFA RID: 60410 RVA: 0x0007EEED File Offset: 0x0007D0ED
		public unsafe bool _showTutorialDisclaimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__showTutorialDisclaimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__showTutorialDisclaimer)) = value;
			}
		}

		// Token: 0x17004BEC RID: 19436
		// (get) Token: 0x0600EBFB RID: 60411 RVA: 0x003D7FB4 File Offset: 0x003D61B4
		// (set) Token: 0x0600EBFC RID: 60412 RVA: 0x0007EF08 File Offset: 0x0007D108
		public unsafe uint _indent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__indent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__indent)) = value;
			}
		}

		// Token: 0x17004BED RID: 19437
		// (get) Token: 0x0600EBFD RID: 60413 RVA: 0x003D7FDC File Offset: 0x003D61DC
		// (set) Token: 0x0600EBFE RID: 60414 RVA: 0x0007EF23 File Offset: 0x0007D123
		public unsafe OptionConditionAsset _showCondition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__showCondition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionConditionAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinition.NativeFieldInfoPtr__showCondition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009912 RID: 39186
		private static readonly IntPtr NativeFieldInfoPtr_IS_PROFILE_PROP;

		// Token: 0x04009913 RID: 39187
		private static readonly IntPtr NativeFieldInfoPtr_MAX_INDENT;

		// Token: 0x04009914 RID: 39188
		private static readonly IntPtr NativeFieldInfoPtr__referenceId;

		// Token: 0x04009915 RID: 39189
		private static readonly IntPtr NativeFieldInfoPtr__label;

		// Token: 0x04009916 RID: 39190
		private static readonly IntPtr NativeFieldInfoPtr__detailsText;

		// Token: 0x04009917 RID: 39191
		private static readonly IntPtr NativeFieldInfoPtr__controlPrefab;

		// Token: 0x04009918 RID: 39192
		private static readonly IntPtr NativeFieldInfoPtr__applyImmediately;

		// Token: 0x04009919 RID: 39193
		private static readonly IntPtr NativeFieldInfoPtr__isProfileSetting;

		// Token: 0x0400991A RID: 39194
		private static readonly IntPtr NativeFieldInfoPtr__requireConfirmation;

		// Token: 0x0400991B RID: 39195
		private static readonly IntPtr NativeFieldInfoPtr__confirmationPopupConfig;

		// Token: 0x0400991C RID: 39196
		private static readonly IntPtr NativeFieldInfoPtr__showTutorialDisclaimer;

		// Token: 0x0400991D RID: 39197
		private static readonly IntPtr NativeFieldInfoPtr__indent;

		// Token: 0x0400991E RID: 39198
		private static readonly IntPtr NativeFieldInfoPtr__showCondition;

		// Token: 0x0400991F RID: 39199
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04009920 RID: 39200
		private static readonly IntPtr NativeMethodInfoPtr_get_IsProfileSetting_Public_get_Boolean_0;

		// Token: 0x04009921 RID: 39201
		private static readonly IntPtr NativeMethodInfoPtr_get_Label_Public_get_LocalizedString_0;

		// Token: 0x04009922 RID: 39202
		private static readonly IntPtr NativeMethodInfoPtr_get_DetailsText_Public_get_LocalizedString_0;

		// Token: 0x04009923 RID: 39203
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlPrefab_Public_get_GameObject_0;

		// Token: 0x04009924 RID: 39204
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplyImmediately_Public_get_Boolean_0;

		// Token: 0x04009925 RID: 39205
		private static readonly IntPtr NativeMethodInfoPtr_get_RequireConfirmation_Public_get_Boolean_0;

		// Token: 0x04009926 RID: 39206
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfirmationPopupConfig_Public_get_PositiveNegativePopupPromptConfig_0;

		// Token: 0x04009927 RID: 39207
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowTutorialDisclaimer_Public_get_Boolean_0;

		// Token: 0x04009928 RID: 39208
		private static readonly IntPtr NativeMethodInfoPtr_get_Cacheable_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04009929 RID: 39209
		private static readonly IntPtr NativeMethodInfoPtr_get_Indent_Public_get_UInt32_0;

		// Token: 0x0400992A RID: 39210
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionItemModel_Public_Abstract_Virtual_New_OptionsItemModel_0;

		// Token: 0x0400992B RID: 39211
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Protected_Virtual_New_Void_0;

		// Token: 0x0400992C RID: 39212
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x0400992D RID: 39213
		private static readonly IntPtr NativeMethodInfoPtr_ResetReferenceId_Private_Void_0;

		// Token: 0x0400992E RID: 39214
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Protected_Virtual_New_Void_0;

		// Token: 0x0400992F RID: 39215
		private static readonly IntPtr NativeMethodInfoPtr_ShouldEnable_Public_Virtual_New_Boolean_0;

		// Token: 0x04009930 RID: 39216
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_New_Boolean_0;

		// Token: 0x04009931 RID: 39217
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Static_TItemDefinition_String_TItemDefinition_0;

		// Token: 0x04009932 RID: 39218
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0;

		// Token: 0x04009933 RID: 39219
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200171F RID: 5919
		private sealed class MethodInfoStoreGeneric_CreateInstance_Public_Static_TItemDefinition_String_TItemDefinition_0<TItemDefinition>
		{
			// Token: 0x04010266 RID: 66150
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(OptionsItemDefinition.NativeMethodInfoPtr_CreateInstance_Public_Static_TItemDefinition_String_TItemDefinition_0, Il2CppClassPointerStore<OptionsItemDefinition>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TItemDefinition>.NativeClassPtr))
			}))));
		}
	}
}
