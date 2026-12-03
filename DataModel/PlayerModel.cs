using System;
using System.Runtime.InteropServices;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.Modifiables;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Player.Component;
using Il2CppMonomiPark.SlimeRancher.RecipePinning;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Map;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D29 RID: 3369
	public class PlayerModel : ActorModel
	{
		// Token: 0x0601166B RID: 71275 RVA: 0x00465958 File Offset: 0x00463B58
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerModel()
		{
			Il2CppClassPointerStore<PlayerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PlayerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr);
			PlayerModel.NativeFieldInfoPtr_ammoModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "ammoModel");
			PlayerModel.NativeFieldInfoPtr_currHealth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "currHealth");
			PlayerModel.NativeFieldInfoPtr_currRads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "currRads");
			PlayerModel.NativeFieldInfoPtr__currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "_currencies");
			PlayerModel.NativeFieldInfoPtr_keys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "keys");
			PlayerModel.NativeFieldInfoPtr_radRecoverAfter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "radRecoverAfter");
			PlayerModel.NativeFieldInfoPtr_healthBurstAfter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "healthBurstAfter");
			PlayerModel.NativeFieldInfoPtr_currHealthBurstRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "currHealthBurstRemaining");
			PlayerModel.NativeFieldInfoPtr_maxHealth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "maxHealth");
			PlayerModel.NativeFieldInfoPtr_maxRads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "maxRads");
			PlayerModel.NativeFieldInfoPtr_maxCurrency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "maxCurrency");
			PlayerModel.NativeFieldInfoPtr_endGameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "endGameTime");
			PlayerModel.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "position");
			PlayerModel.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "rotation");
			PlayerModel.NativeFieldInfoPtr_runEnergyDepletionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "runEnergyDepletionTime");
			PlayerModel.NativeFieldInfoPtr_DrainModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "DrainModel");
			PlayerModel.NativeFieldInfoPtr_DEFAULT_MAX_RADS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "DEFAULT_MAX_RADS");
			PlayerModel.NativeFieldInfoPtr_DEFAULT_MAX_CURRENCY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "DEFAULT_MAX_CURRENCY");
			PlayerModel.NativeFieldInfoPtr_RAD_UNIT_DAMAGE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "RAD_UNIT_DAMAGE");
			PlayerModel.NativeFieldInfoPtr_ENERGY_RECOVERED_PER_SECOND = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "ENERGY_RECOVERED_PER_SECOND");
			PlayerModel.NativeFieldInfoPtr_HEALTH_RECOVERED_PER_SECOND = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "HEALTH_RECOVERED_PER_SECOND");
			PlayerModel.NativeFieldInfoPtr_RADS_RECOVERED_PER_SECOND = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "RADS_RECOVERED_PER_SECOND");
			PlayerModel.NativeFieldInfoPtr_ENERGY_RECOVERY_DELAY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "ENERGY_RECOVERY_DELAY");
			PlayerModel.NativeFieldInfoPtr_FULL_RAD_RECOVERY_DELAY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "FULL_RAD_RECOVERY_DELAY");
			PlayerModel.NativeFieldInfoPtr_NONFULL_RAD_RECOVERY_DELAY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "NONFULL_RAD_RECOVERY_DELAY");
			PlayerModel.NativeFieldInfoPtr_HEALTH_BURST_AMOUNT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "HEALTH_BURST_AMOUNT");
			PlayerModel.NativeFieldInfoPtr_HEALTH_BURST_RATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "HEALTH_BURST_RATE");
			PlayerModel.NativeFieldInfoPtr_worldModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "worldModel");
			PlayerModel.NativeFieldInfoPtr_participants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "participants");
			PlayerModel.NativeFieldInfoPtr_upgradeModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "upgradeModel");
			PlayerModel.NativeFieldInfoPtr_upgradeComponentsModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "upgradeComponentsModel");
			PlayerModel.NativeFieldInfoPtr_playerHealthProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "playerHealthProperty");
			PlayerModel.NativeFieldInfoPtr_playerEnergyProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "playerEnergyProperty");
			PlayerModel.NativeFieldInfoPtr_unitResourceTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "unitResourceTracker");
			PlayerModel.NativeFieldInfoPtr_energyResource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "energyResource");
			PlayerModel.NativeFieldInfoPtr_maxEnergy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "maxEnergy");
			PlayerModel.NativeFieldInfoPtr_minEnergy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "minEnergy");
			PlayerModel.NativeFieldInfoPtr_ViewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "ViewedItems");
			PlayerModel.NativeFieldInfoPtr_ShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "ShopData");
			PlayerModel.NativeFieldInfoPtr_EndGameRewards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "EndGameRewards");
			PlayerModel.NativeFieldInfoPtr_PinnedRecipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "PinnedRecipe");
			PlayerModel.NativeFieldInfoPtr_SanctuaryThemeInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "SanctuaryThemeInventory");
			PlayerModel.NativeFieldInfoPtr_PaletteInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "PaletteInventory");
			PlayerModel.NativeFieldInfoPtr_CaretakerShopData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "CaretakerShopData");
			PlayerModel.NativeFieldInfoPtr_SelectedMusicModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "SelectedMusicModel");
			PlayerModel.NativeFieldInfoPtr_CurrencyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "CurrencyChanged");
			PlayerModel.NativeMethodInfoPtr_get_CurrentEnergy_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697517);
			PlayerModel.NativeMethodInfoPtr_get_MaxEnergy_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697518);
			PlayerModel.NativeMethodInfoPtr_add_CurrencyChanged_Public_add_Void_CurrencyChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697519);
			PlayerModel.NativeMethodInfoPtr_remove_CurrencyChanged_Public_rem_Void_CurrencyChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697520);
			PlayerModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_WorldModel_PropertyDefinition_PropertyDefinition_UpgradeDefinitionList_UpgradeComponentList_Boolean_SceneGroup_ResourceDefinitionSet_ResourceDefinition_MusicController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697521);
			PlayerModel.NativeMethodInfoPtr_InitUpgradeCallbacks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697522);
			PlayerModel.NativeMethodInfoPtr_GetPos_Public_Virtual_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697523);
			PlayerModel.NativeMethodInfoPtr_GetRot_Public_Virtual_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697524);
			PlayerModel.NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697525);
			PlayerModel.NativeMethodInfoPtr_RemoveParticipant_Public_Boolean_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697526);
			PlayerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697527);
			PlayerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697528);
			PlayerModel.NativeMethodInfoPtr_SetTransform_Public_Void_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697529);
			PlayerModel.NativeMethodInfoPtr_SetCurrentSceneGroup_Public_Void_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697530);
			PlayerModel.NativeMethodInfoPtr_SetEnergy_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697531);
			PlayerModel.NativeMethodInfoPtr_SpendEnergy_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697532);
			PlayerModel.NativeMethodInfoPtr_LoseHealth_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697533);
			PlayerModel.NativeMethodInfoPtr_SetRad_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697534);
			PlayerModel.NativeMethodInfoPtr_AddRads_Public_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697535);
			PlayerModel.NativeMethodInfoPtr_GetCurrencyAmount_Public_Int32_ICurrency_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697536);
			PlayerModel.NativeMethodInfoPtr_SetCurrency_Public_Void_ICurrency_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697537);
			PlayerModel.NativeMethodInfoPtr_GetCurrencyAmountEverCollected_Public_Int32_ICurrency_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697538);
			PlayerModel.NativeMethodInfoPtr_AddCurrency_Public_Int32_ICurrency_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697539);
			PlayerModel.NativeMethodInfoPtr_SetCurrencyAndAmountEverCollected_Private_Void_ICurrency_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697540);
			PlayerModel.NativeMethodInfoPtr_SetKeys_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697541);
			PlayerModel.NativeMethodInfoPtr_SetHealth_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697542);
			PlayerModel.NativeMethodInfoPtr_GetUpgradeModel_Public_UpgradeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697543);
			PlayerModel.NativeMethodInfoPtr_get_UpgradeComponentsModel_Public_get_UpgradeComponentsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697544);
			PlayerModel.NativeMethodInfoPtr_Recover_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697545);
			PlayerModel.NativeMethodInfoPtr_UpdateResources_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697546);
			PlayerModel.NativeMethodInfoPtr_MaybeRecoverHealth_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697547);
			PlayerModel.NativeMethodInfoPtr_RecoverRads_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697548);
			PlayerModel.NativeMethodInfoPtr_Reset_Public_Void_GameModeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697549);
			PlayerModel.NativeMethodInfoPtr_ResetForGameMode_Public_Void_GameModeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697550);
			PlayerModel.NativeMethodInfoPtr_AddKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697551);
			PlayerModel.NativeMethodInfoPtr_OnMaximumHealthChanged_Private_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697552);
			PlayerModel.NativeMethodInfoPtr_OnMaximumEnergyChanged_Private_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697553);
			PlayerModel.NativeMethodInfoPtr_Push_Public_Void_Int32_Int32_Int32_List_1_CurrencyDataV01_Int32_Il2CppReferenceArray_1_AmmoSlot_Dictionary_2_Int32_Int32_UpgradeComponentsV02_SceneGroup_Vector3_Vector3_Nullable_1_Double_ViewedItemsV02_byref_ShopDataV02_UnstableDrainDataV01_EndGameRewardsDataV01_String_SanctuaryThemeInventoryV01_CaretakerShopV01_PlayerSelectedMusicV01_PaletteInventoryV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697554);
			PlayerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_Int32_byref_Int32_List_1_CurrencyDataV01_byref_Int32_byref_Il2CppReferenceArray_1_AmmoSlot_byref_Dictionary_2_Int32_Int32_UpgradeComponentsV02_byref_List_1_ZoneDefinition_byref_SceneGroup_byref_Vector3_byref_Vector3_byref_Nullable_1_Double_byref_ViewedItemsV02_ShopDataV02_byref_UnstableDrainDataV01_EndGameRewardsDataV01_byref_String_SanctuaryThemeInventoryV01_CaretakerShopV01_PlayerSelectedMusicV01_PaletteInventoryV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697555);
			PlayerModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697556);
			PlayerModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_IsMapMarkerActive_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697557);
			PlayerModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_MapPosition_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697558);
			PlayerModel.NativeMethodInfoPtr__InitUpgradeCallbacks_b__56_0_Private_Void_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697559);
			PlayerModel.NativeMethodInfoPtr__InitUpgradeCallbacks_b__56_1_Private_Void_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, 100697560);
		}

		// Token: 0x17005A1C RID: 23068
		// (get) Token: 0x0601166C RID: 71276 RVA: 0x00466090 File Offset: 0x00464290
		public unsafe float CurrentEnergy
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 348842, RefRangeEnd = 348844, XrefRangeStart = 348842, XrefRangeEnd = 348842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_get_CurrentEnergy_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005A1D RID: 23069
		// (get) Token: 0x0601166D RID: 71277 RVA: 0x004660CC File Offset: 0x004642CC
		public unsafe float MaxEnergy
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 348847, RefRangeEnd = 348849, XrefRangeStart = 348844, XrefRangeEnd = 348847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_get_MaxEnergy_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0601166E RID: 71278 RVA: 0x00466108 File Offset: 0x00464308
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348853, RefRangeEnd = 348856, XrefRangeStart = 348849, XrefRangeEnd = 348853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CurrencyChanged(PlayerModel.CurrencyChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_add_CurrencyChanged_Public_add_Void_CurrencyChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601166F RID: 71279 RVA: 0x0046614C File Offset: 0x0046434C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 348860, RefRangeEnd = 348864, XrefRangeStart = 348856, XrefRangeEnd = 348860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CurrencyChanged(PlayerModel.CurrencyChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_remove_CurrencyChanged_Public_rem_Void_CurrencyChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011670 RID: 71280 RVA: 0x00466190 File Offset: 0x00464390
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349010, RefRangeEnd = 349011, XrefRangeStart = 348864, XrefRangeEnd = 349010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerModel(IdentifiableType playerIdentType, WorldModel worldModel, PropertyDefinition playerHealthProperty, PropertyDefinition playerEnergyProperty, UpgradeDefinitionList upgradeDefinitions, UpgradeComponentList upgradeComponents, bool expectingPush, SceneGroup sceneGroup, ResourceDefinitionSet resourceDefinitionSet, ResourceDefinition energyResourceDef, MusicController musicController) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(playerIdentType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(worldModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerHealthProperty);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerEnergyProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(upgradeDefinitions);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(upgradeComponents);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectingPush;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resourceDefinitionSet);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(energyResourceDef);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(musicController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_WorldModel_PropertyDefinition_PropertyDefinition_UpgradeDefinitionList_UpgradeComponentList_Boolean_SceneGroup_ResourceDefinitionSet_ResourceDefinition_MusicController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011671 RID: 71281 RVA: 0x00466298 File Offset: 0x00464498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349011, XrefRangeEnd = 349025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitUpgradeCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_InitUpgradeCallbacks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011672 RID: 71282 RVA: 0x004662CC File Offset: 0x004644CC
		[CallerCount(0)]
		public unsafe override Vector3 GetPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.NativeMethodInfoPtr_GetPos_Public_Virtual_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011673 RID: 71283 RVA: 0x00466314 File Offset: 0x00464514
		[CallerCount(0)]
		public unsafe override Quaternion GetRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.NativeMethodInfoPtr_GetRot_Public_Virtual_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011674 RID: 71284 RVA: 0x0046635C File Offset: 0x0046455C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349025, XrefRangeEnd = 349031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddParticipant(PlayerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011675 RID: 71285 RVA: 0x004663A0 File Offset: 0x004645A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349031, XrefRangeEnd = 349035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveParticipant(PlayerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_RemoveParticipant_Public_Boolean_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011676 RID: 71286 RVA: 0x004663F0 File Offset: 0x004645F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349053, RefRangeEnd = 349054, XrefRangeStart = 349035, XrefRangeEnd = 349053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011677 RID: 71287 RVA: 0x00466424 File Offset: 0x00464624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349072, RefRangeEnd = 349073, XrefRangeStart = 349054, XrefRangeEnd = 349072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011678 RID: 71288 RVA: 0x00466458 File Offset: 0x00464658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349092, RefRangeEnd = 349093, XrefRangeStart = 349073, XrefRangeEnd = 349092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTransform(Vector3 position, Vector3 rotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetTransform_Public_Void_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011679 RID: 71289 RVA: 0x004664A4 File Offset: 0x004646A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349115, RefRangeEnd = 349116, XrefRangeStart = 349093, XrefRangeEnd = 349115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrentSceneGroup(SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetCurrentSceneGroup_Public_Void_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601167A RID: 71290 RVA: 0x004664E8 File Offset: 0x004646E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 349124, RefRangeEnd = 349128, XrefRangeStart = 349116, XrefRangeEnd = 349124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEnergy(float energy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetEnergy_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601167B RID: 71291 RVA: 0x00466528 File Offset: 0x00464728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349133, RefRangeEnd = 349134, XrefRangeStart = 349128, XrefRangeEnd = 349133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpendEnergy(float energy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SpendEnergy_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601167C RID: 71292 RVA: 0x00466568 File Offset: 0x00464768
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349134, RefRangeEnd = 349136, XrefRangeStart = 349134, XrefRangeEnd = 349134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoseHealth(float health)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref health;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_LoseHealth_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601167D RID: 71293 RVA: 0x004665A8 File Offset: 0x004647A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349141, RefRangeEnd = 349143, XrefRangeStart = 349136, XrefRangeEnd = 349141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRad(float rad)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref rad;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetRad_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601167E RID: 71294 RVA: 0x004665E8 File Offset: 0x004647E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349148, RefRangeEnd = 349150, XrefRangeStart = 349143, XrefRangeEnd = 349148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddRads(float rads)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref rads;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_AddRads_Public_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601167F RID: 71295 RVA: 0x00466634 File Offset: 0x00464834
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 349157, RefRangeEnd = 349166, XrefRangeStart = 349150, XrefRangeEnd = 349157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCurrencyAmount(ICurrency currencyDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currencyDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_GetCurrencyAmount_Public_Int32_ICurrency_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011680 RID: 71296 RVA: 0x00466684 File Offset: 0x00464884
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349193, RefRangeEnd = 349194, XrefRangeStart = 349166, XrefRangeEnd = 349193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrency(ICurrency currencyDefinition, int currencyValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currencyDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currencyValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetCurrency_Public_Void_ICurrency_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011681 RID: 71297 RVA: 0x004666D4 File Offset: 0x004648D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349194, XrefRangeEnd = 349201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCurrencyAmountEverCollected(ICurrency currencyDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currencyDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_GetCurrencyAmountEverCollected_Public_Int32_ICurrency_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011682 RID: 71298 RVA: 0x00466724 File Offset: 0x00464924
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349218, RefRangeEnd = 349219, XrefRangeStart = 349201, XrefRangeEnd = 349218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddCurrency(ICurrency currencyDefinition, int adjust)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currencyDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref adjust;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_AddCurrency_Public_Int32_ICurrency_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011683 RID: 71299 RVA: 0x00466780 File Offset: 0x00464980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349219, XrefRangeEnd = 349236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrencyAndAmountEverCollected(ICurrency currencyDefinition, int amount, int amountEverCollected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currencyDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amountEverCollected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetCurrencyAndAmountEverCollected_Private_Void_ICurrency_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011684 RID: 71300 RVA: 0x004667E0 File Offset: 0x004649E0
		[CallerCount(0)]
		public unsafe void SetKeys(int keys)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref keys;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetKeys_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011685 RID: 71301 RVA: 0x00466820 File Offset: 0x00464A20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349240, RefRangeEnd = 349242, XrefRangeStart = 349236, XrefRangeEnd = 349240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHealth(float health)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref health;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_SetHealth_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011686 RID: 71302 RVA: 0x00466860 File Offset: 0x00464A60
		[CallerCount(0)]
		public unsafe UpgradeModel GetUpgradeModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_GetUpgradeModel_Public_UpgradeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UpgradeModel>(intPtr3) : null;
		}

		// Token: 0x17005A1E RID: 23070
		// (get) Token: 0x06011687 RID: 71303 RVA: 0x004668A0 File Offset: 0x00464AA0
		public unsafe UpgradeComponentsModel UpgradeComponentsModel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_get_UpgradeComponentsModel_Public_get_UpgradeComponentsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsModel>(intPtr3) : null;
			}
		}

		// Token: 0x06011688 RID: 71304 RVA: 0x004668E0 File Offset: 0x00464AE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349260, RefRangeEnd = 349261, XrefRangeStart = 349242, XrefRangeEnd = 349260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Recover()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_Recover_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011689 RID: 71305 RVA: 0x00466914 File Offset: 0x00464B14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349263, RefRangeEnd = 349264, XrefRangeStart = 349261, XrefRangeEnd = 349263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_UpdateResources_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601168A RID: 71306 RVA: 0x00466948 File Offset: 0x00464B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349264, XrefRangeEnd = 349265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaybeRecoverHealth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_MaybeRecoverHealth_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601168B RID: 71307 RVA: 0x0046697C File Offset: 0x00464B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349265, XrefRangeEnd = 349270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecoverRads()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_RecoverRads_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601168C RID: 71308 RVA: 0x004669B0 File Offset: 0x00464BB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349278, RefRangeEnd = 349280, XrefRangeStart = 349270, XrefRangeEnd = 349278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(GameModeSettings modeSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(modeSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_Reset_Public_Void_GameModeSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601168D RID: 71309 RVA: 0x004669F4 File Offset: 0x00464BF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 349291, RefRangeEnd = 349293, XrefRangeStart = 349280, XrefRangeEnd = 349291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetForGameMode(GameModeSettings modeSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(modeSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_ResetForGameMode_Public_Void_GameModeSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601168E RID: 71310 RVA: 0x00466A38 File Offset: 0x00464C38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349311, RefRangeEnd = 349312, XrefRangeStart = 349293, XrefRangeEnd = 349311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_AddKey_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601168F RID: 71311 RVA: 0x00466A6C File Offset: 0x00464C6C
		[CallerCount(0)]
		public unsafe void OnMaximumHealthChanged(float oldValue, float newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_OnMaximumHealthChanged_Private_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011690 RID: 71312 RVA: 0x00466AB8 File Offset: 0x00464CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349312, XrefRangeEnd = 349314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMaximumEnergyChanged(float oldValue, float newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_OnMaximumEnergyChanged_Private_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011691 RID: 71313 RVA: 0x00466B04 File Offset: 0x00464D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349398, RefRangeEnd = 349399, XrefRangeStart = 349314, XrefRangeEnd = 349398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(int health, int energy, int radiation, List<CurrencyDataV01> currencies, int keys, Il2CppReferenceArray<AmmoSlot> ammoSlots, Dictionary<int, int> upgrades, UpgradeComponentsV02 upgradeComponents, SceneGroup sceneGroup, Vector3 position, Vector3 rotation, Nullable<double> endGameTime, ViewedItemsV02 viewedItems, [In] ref ShopDataV02 shopData, UnstableDrainDataV01 drainData, EndGameRewardsDataV01 endGameRewards, string pinnedRecipe, SanctuaryThemeInventoryV01 sanctuaryThemeInventory, CaretakerShopV01 caretakerShop, PlayerSelectedMusicV01 selectedMusic, PaletteInventoryV01 paletteInventory, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)22) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref health;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energy;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radiation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currencies);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keys;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ammoSlots);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(upgrades);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(upgradeComponents);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(endGameTime));
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(viewedItems);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(shopData);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drainData);
			ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endGameRewards);
			ptr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pinnedRecipe);
			ptr[checked(unchecked((UIntPtr)17) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sanctuaryThemeInventory);
			ptr[checked(unchecked((UIntPtr)18) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caretakerShop);
			ptr[checked(unchecked((UIntPtr)19) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selectedMusic);
			ptr[checked(unchecked((UIntPtr)20) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paletteInventory);
			ptr[checked(unchecked((UIntPtr)21) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_Push_Public_Void_Int32_Int32_Int32_List_1_CurrencyDataV01_Int32_Il2CppReferenceArray_1_AmmoSlot_Dictionary_2_Int32_Int32_UpgradeComponentsV02_SceneGroup_Vector3_Vector3_Nullable_1_Double_ViewedItemsV02_byref_ShopDataV02_UnstableDrainDataV01_EndGameRewardsDataV01_String_SanctuaryThemeInventoryV01_CaretakerShopV01_PlayerSelectedMusicV01_PaletteInventoryV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			shopData = ((intPtr4 == 0) ? null : new ShopDataV02(intPtr4));
		}

		// Token: 0x06011692 RID: 71314 RVA: 0x00466CE4 File Offset: 0x00464EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 349492, RefRangeEnd = 349493, XrefRangeStart = 349399, XrefRangeEnd = 349492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out int health, out int energy, out int radiation, List<CurrencyDataV01> currencies, out int keys, out Il2CppReferenceArray<AmmoSlot> ammoSlots, out Dictionary<int, int> upgrades, UpgradeComponentsV02 upgradeComponents, out List<ZoneDefinition> unlockedZoneMaps, out SceneGroup sceneGroup, out Vector3 position, out Vector3 rotation, out Nullable<double> endGameTime, out ViewedItemsV02 viewedItems, ShopDataV02 shopData, out UnstableDrainDataV01 unstableDrainData, EndGameRewardsDataV01 endGameRewardsData, out string pinnedRecipe, SanctuaryThemeInventoryV01 sanctuaryThemeInventory, CaretakerShopV01 caretakerShopData, PlayerSelectedMusicV01 selectedMusic, PaletteInventoryV01 paletteInventory, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)23) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &health;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &energy;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &radiation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currencies);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &keys;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(upgradeComponents);
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr5 = 0;
			ptr6 = &intPtr5;
			ref IntPtr ptr7 = ref ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr6 = 0;
			ptr7 = &intPtr6;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shopData);
			ref IntPtr ptr8 = ref ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr7 = 0;
			ptr8 = &intPtr7;
			ptr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endGameRewardsData);
			ref IntPtr ptr9 = ref ptr[checked(unchecked((UIntPtr)17) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr8 = 0;
			ptr9 = &intPtr8;
			ptr[checked(unchecked((UIntPtr)18) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sanctuaryThemeInventory);
			ptr[checked(unchecked((UIntPtr)19) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caretakerShopData);
			ptr[checked(unchecked((UIntPtr)20) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selectedMusic);
			ptr[checked(unchecked((UIntPtr)21) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paletteInventory);
			ptr[checked(unchecked((UIntPtr)22) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr10;
			IntPtr intPtr9 = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_Int32_byref_Int32_List_1_CurrencyDataV01_byref_Int32_byref_Il2CppReferenceArray_1_AmmoSlot_byref_Dictionary_2_Int32_Int32_UpgradeComponentsV02_byref_List_1_ZoneDefinition_byref_SceneGroup_byref_Vector3_byref_Vector3_byref_Nullable_1_Double_byref_ViewedItemsV02_ShopDataV02_byref_UnstableDrainDataV01_EndGameRewardsDataV01_byref_String_SanctuaryThemeInventoryV01_CaretakerShopV01_PlayerSelectedMusicV01_PaletteInventoryV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr10);
			Il2CppException.RaiseExceptionIfNecessary(intPtr10);
			IntPtr intPtr11 = intPtr;
			ammoSlots = ((intPtr11 == 0) ? null : new Il2CppReferenceArray<AmmoSlot>(intPtr11));
			IntPtr intPtr12 = intPtr2;
			upgrades = ((intPtr12 == 0) ? null : new Dictionary<int, int>(intPtr12));
			IntPtr intPtr13 = intPtr3;
			unlockedZoneMaps = ((intPtr13 == 0) ? null : new List<ZoneDefinition>(intPtr13));
			IntPtr intPtr14 = intPtr4;
			sceneGroup = ((intPtr14 == 0) ? null : new SceneGroup(intPtr14));
			IntPtr intPtr15 = intPtr5;
			endGameTime = ((intPtr15 == 0) ? null : new Nullable<double>(intPtr15));
			IntPtr intPtr16 = intPtr6;
			viewedItems = ((intPtr16 == 0) ? null : new ViewedItemsV02(intPtr16));
			IntPtr intPtr17 = intPtr7;
			unstableDrainData = ((intPtr17 == 0) ? null : new UnstableDrainDataV01(intPtr17));
			pinnedRecipe = IL2CPP.Il2CppStringToManaged(intPtr8);
		}

		// Token: 0x06011693 RID: 71315 RVA: 0x00466F3C File Offset: 0x0046513C
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMapMarkerDescriptor MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMapMarkerDescriptor>(intPtr3) : null;
		}

		// Token: 0x17005A1F RID: 23071
		// (get) Token: 0x06011694 RID: 71316 RVA: 0x00466F7C File Offset: 0x0046517C
		public unsafe virtual bool IsMapMarkerActive
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_IsMapMarkerActive_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005A20 RID: 23072
		// (get) Token: 0x06011695 RID: 71317 RVA: 0x00466FB8 File Offset: 0x004651B8
		public unsafe virtual Vector3 MapPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_MapPosition_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011696 RID: 71318 RVA: 0x00466FF4 File Offset: 0x004651F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349493, XrefRangeEnd = 349503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _InitUpgradeCallbacks_b__56_0(ModifiableFloat property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr__InitUpgradeCallbacks_b__56_0_Private_Void_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011697 RID: 71319 RVA: 0x00467038 File Offset: 0x00465238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349503, XrefRangeEnd = 349513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _InitUpgradeCallbacks_b__56_1(ModifiableFloat property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.NativeMethodInfoPtr__InitUpgradeCallbacks_b__56_1_Private_Void_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011698 RID: 71320 RVA: 0x0009517E File Offset: 0x0009337E
		public PlayerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059EE RID: 23022
		// (get) Token: 0x06011699 RID: 71321 RVA: 0x0046707C File Offset: 0x0046527C
		// (set) Token: 0x0601169A RID: 71322 RVA: 0x00095187 File Offset: 0x00093387
		public unsafe AmmoModel ammoModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_ammoModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_ammoModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059EF RID: 23023
		// (get) Token: 0x0601169B RID: 71323 RVA: 0x004670AC File Offset: 0x004652AC
		// (set) Token: 0x0601169C RID: 71324 RVA: 0x000951A6 File Offset: 0x000933A6
		public unsafe float currHealth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_currHealth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_currHealth)) = value;
			}
		}

		// Token: 0x170059F0 RID: 23024
		// (get) Token: 0x0601169D RID: 71325 RVA: 0x004670D4 File Offset: 0x004652D4
		// (set) Token: 0x0601169E RID: 71326 RVA: 0x000951C1 File Offset: 0x000933C1
		public unsafe float currRads
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_currRads);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_currRads)) = value;
			}
		}

		// Token: 0x170059F1 RID: 23025
		// (get) Token: 0x0601169F RID: 71327 RVA: 0x004670FC File Offset: 0x004652FC
		// (set) Token: 0x060116A0 RID: 71328 RVA: 0x000951DC File Offset: 0x000933DC
		public unsafe Dictionary<int, PlayerModel.CurrencyInfo> _currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr__currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, PlayerModel.CurrencyInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr__currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059F2 RID: 23026
		// (get) Token: 0x060116A1 RID: 71329 RVA: 0x0046712C File Offset: 0x0046532C
		// (set) Token: 0x060116A2 RID: 71330 RVA: 0x000951FB File Offset: 0x000933FB
		public unsafe int keys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_keys);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_keys)) = value;
			}
		}

		// Token: 0x170059F3 RID: 23027
		// (get) Token: 0x060116A3 RID: 71331 RVA: 0x00467154 File Offset: 0x00465354
		// (set) Token: 0x060116A4 RID: 71332 RVA: 0x00095216 File Offset: 0x00093416
		public unsafe double radRecoverAfter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_radRecoverAfter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_radRecoverAfter)) = value;
			}
		}

		// Token: 0x170059F4 RID: 23028
		// (get) Token: 0x060116A5 RID: 71333 RVA: 0x0046717C File Offset: 0x0046537C
		// (set) Token: 0x060116A6 RID: 71334 RVA: 0x00095231 File Offset: 0x00093431
		public unsafe double healthBurstAfter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_healthBurstAfter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_healthBurstAfter)) = value;
			}
		}

		// Token: 0x170059F5 RID: 23029
		// (get) Token: 0x060116A7 RID: 71335 RVA: 0x004671A4 File Offset: 0x004653A4
		// (set) Token: 0x060116A8 RID: 71336 RVA: 0x0009524C File Offset: 0x0009344C
		public unsafe float currHealthBurstRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_currHealthBurstRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_currHealthBurstRemaining)) = value;
			}
		}

		// Token: 0x170059F6 RID: 23030
		// (get) Token: 0x060116A9 RID: 71337 RVA: 0x004671CC File Offset: 0x004653CC
		// (set) Token: 0x060116AA RID: 71338 RVA: 0x00095267 File Offset: 0x00093467
		public unsafe int maxHealth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxHealth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxHealth)) = value;
			}
		}

		// Token: 0x170059F7 RID: 23031
		// (get) Token: 0x060116AB RID: 71339 RVA: 0x004671F4 File Offset: 0x004653F4
		// (set) Token: 0x060116AC RID: 71340 RVA: 0x00095282 File Offset: 0x00093482
		public unsafe int maxRads
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxRads);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxRads)) = value;
			}
		}

		// Token: 0x170059F8 RID: 23032
		// (get) Token: 0x060116AD RID: 71341 RVA: 0x0046721C File Offset: 0x0046541C
		// (set) Token: 0x060116AE RID: 71342 RVA: 0x0009529D File Offset: 0x0009349D
		public unsafe int maxCurrency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxCurrency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxCurrency)) = value;
			}
		}

		// Token: 0x170059F9 RID: 23033
		// (get) Token: 0x060116AF RID: 71343 RVA: 0x00467244 File Offset: 0x00465444
		// (set) Token: 0x060116B0 RID: 71344 RVA: 0x000952B8 File Offset: 0x000934B8
		public Nullable<double> endGameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_endGameTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_endGameTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170059FA RID: 23034
		// (get) Token: 0x060116B1 RID: 71345 RVA: 0x00467274 File Offset: 0x00465474
		// (set) Token: 0x060116B2 RID: 71346 RVA: 0x000952E6 File Offset: 0x000934E6
		public unsafe Vector3 position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x170059FB RID: 23035
		// (get) Token: 0x060116B3 RID: 71347 RVA: 0x0046729C File Offset: 0x0046549C
		// (set) Token: 0x060116B4 RID: 71348 RVA: 0x00095301 File Offset: 0x00093501
		public unsafe Quaternion rotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_rotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_rotation)) = value;
			}
		}

		// Token: 0x170059FC RID: 23036
		// (get) Token: 0x060116B5 RID: 71349 RVA: 0x004672C4 File Offset: 0x004654C4
		// (set) Token: 0x060116B6 RID: 71350 RVA: 0x0009531C File Offset: 0x0009351C
		public unsafe double runEnergyDepletionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_runEnergyDepletionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_runEnergyDepletionTime)) = value;
			}
		}

		// Token: 0x170059FD RID: 23037
		// (get) Token: 0x060116B7 RID: 71351 RVA: 0x004672EC File Offset: 0x004654EC
		// (set) Token: 0x060116B8 RID: 71352 RVA: 0x00095337 File Offset: 0x00093537
		public unsafe UnstableDrainModel DrainModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_DrainModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_DrainModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059FE RID: 23038
		// (get) Token: 0x060116B9 RID: 71353 RVA: 0x0046731C File Offset: 0x0046551C
		// (set) Token: 0x060116BA RID: 71354 RVA: 0x00095356 File Offset: 0x00093556
		public unsafe static int DEFAULT_MAX_RADS
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_DEFAULT_MAX_RADS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_DEFAULT_MAX_RADS, (void*)(&value));
			}
		}

		// Token: 0x170059FF RID: 23039
		// (get) Token: 0x060116BB RID: 71355 RVA: 0x00467338 File Offset: 0x00465538
		// (set) Token: 0x060116BC RID: 71356 RVA: 0x00095364 File Offset: 0x00093564
		public unsafe static int DEFAULT_MAX_CURRENCY
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_DEFAULT_MAX_CURRENCY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_DEFAULT_MAX_CURRENCY, (void*)(&value));
			}
		}

		// Token: 0x17005A00 RID: 23040
		// (get) Token: 0x060116BD RID: 71357 RVA: 0x00467354 File Offset: 0x00465554
		// (set) Token: 0x060116BE RID: 71358 RVA: 0x00095372 File Offset: 0x00093572
		public unsafe static int RAD_UNIT_DAMAGE
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_RAD_UNIT_DAMAGE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_RAD_UNIT_DAMAGE, (void*)(&value));
			}
		}

		// Token: 0x17005A01 RID: 23041
		// (get) Token: 0x060116BF RID: 71359 RVA: 0x00467370 File Offset: 0x00465570
		// (set) Token: 0x060116C0 RID: 71360 RVA: 0x00095380 File Offset: 0x00093580
		public unsafe static float ENERGY_RECOVERED_PER_SECOND
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_ENERGY_RECOVERED_PER_SECOND, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_ENERGY_RECOVERED_PER_SECOND, (void*)(&value));
			}
		}

		// Token: 0x17005A02 RID: 23042
		// (get) Token: 0x060116C1 RID: 71361 RVA: 0x0046738C File Offset: 0x0046558C
		// (set) Token: 0x060116C2 RID: 71362 RVA: 0x0009538E File Offset: 0x0009358E
		public unsafe static float HEALTH_RECOVERED_PER_SECOND
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_HEALTH_RECOVERED_PER_SECOND, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_HEALTH_RECOVERED_PER_SECOND, (void*)(&value));
			}
		}

		// Token: 0x17005A03 RID: 23043
		// (get) Token: 0x060116C3 RID: 71363 RVA: 0x004673A8 File Offset: 0x004655A8
		// (set) Token: 0x060116C4 RID: 71364 RVA: 0x0009539C File Offset: 0x0009359C
		public unsafe static float RADS_RECOVERED_PER_SECOND
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_RADS_RECOVERED_PER_SECOND, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_RADS_RECOVERED_PER_SECOND, (void*)(&value));
			}
		}

		// Token: 0x17005A04 RID: 23044
		// (get) Token: 0x060116C5 RID: 71365 RVA: 0x004673C4 File Offset: 0x004655C4
		// (set) Token: 0x060116C6 RID: 71366 RVA: 0x000953AA File Offset: 0x000935AA
		public unsafe static float ENERGY_RECOVERY_DELAY
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_ENERGY_RECOVERY_DELAY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_ENERGY_RECOVERY_DELAY, (void*)(&value));
			}
		}

		// Token: 0x17005A05 RID: 23045
		// (get) Token: 0x060116C7 RID: 71367 RVA: 0x004673E0 File Offset: 0x004655E0
		// (set) Token: 0x060116C8 RID: 71368 RVA: 0x000953B8 File Offset: 0x000935B8
		public unsafe static float FULL_RAD_RECOVERY_DELAY
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_FULL_RAD_RECOVERY_DELAY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_FULL_RAD_RECOVERY_DELAY, (void*)(&value));
			}
		}

		// Token: 0x17005A06 RID: 23046
		// (get) Token: 0x060116C9 RID: 71369 RVA: 0x004673FC File Offset: 0x004655FC
		// (set) Token: 0x060116CA RID: 71370 RVA: 0x000953C6 File Offset: 0x000935C6
		public unsafe static float NONFULL_RAD_RECOVERY_DELAY
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_NONFULL_RAD_RECOVERY_DELAY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_NONFULL_RAD_RECOVERY_DELAY, (void*)(&value));
			}
		}

		// Token: 0x17005A07 RID: 23047
		// (get) Token: 0x060116CB RID: 71371 RVA: 0x00467418 File Offset: 0x00465618
		// (set) Token: 0x060116CC RID: 71372 RVA: 0x000953D4 File Offset: 0x000935D4
		public unsafe static float HEALTH_BURST_AMOUNT
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_HEALTH_BURST_AMOUNT, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_HEALTH_BURST_AMOUNT, (void*)(&value));
			}
		}

		// Token: 0x17005A08 RID: 23048
		// (get) Token: 0x060116CD RID: 71373 RVA: 0x00467434 File Offset: 0x00465634
		// (set) Token: 0x060116CE RID: 71374 RVA: 0x000953E2 File Offset: 0x000935E2
		public unsafe static float HEALTH_BURST_RATE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlayerModel.NativeFieldInfoPtr_HEALTH_BURST_RATE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlayerModel.NativeFieldInfoPtr_HEALTH_BURST_RATE, (void*)(&value));
			}
		}

		// Token: 0x17005A09 RID: 23049
		// (get) Token: 0x060116CF RID: 71375 RVA: 0x00467450 File Offset: 0x00465650
		// (set) Token: 0x060116D0 RID: 71376 RVA: 0x000953F0 File Offset: 0x000935F0
		public unsafe WorldModel worldModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_worldModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_worldModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A0A RID: 23050
		// (get) Token: 0x060116D1 RID: 71377 RVA: 0x00467480 File Offset: 0x00465680
		// (set) Token: 0x060116D2 RID: 71378 RVA: 0x0009540F File Offset: 0x0009360F
		public unsafe List<PlayerModel.Participant> participants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_participants);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlayerModel.Participant>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_participants), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A0B RID: 23051
		// (get) Token: 0x060116D3 RID: 71379 RVA: 0x004674B0 File Offset: 0x004656B0
		// (set) Token: 0x060116D4 RID: 71380 RVA: 0x0009542E File Offset: 0x0009362E
		public unsafe UpgradeModel upgradeModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_upgradeModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_upgradeModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A0C RID: 23052
		// (get) Token: 0x060116D5 RID: 71381 RVA: 0x004674E0 File Offset: 0x004656E0
		// (set) Token: 0x060116D6 RID: 71382 RVA: 0x0009544D File Offset: 0x0009364D
		public unsafe UpgradeComponentsModel upgradeComponentsModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_upgradeComponentsModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_upgradeComponentsModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A0D RID: 23053
		// (get) Token: 0x060116D7 RID: 71383 RVA: 0x00467510 File Offset: 0x00465710
		// (set) Token: 0x060116D8 RID: 71384 RVA: 0x0009546C File Offset: 0x0009366C
		public unsafe PropertyDefinition playerHealthProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_playerHealthProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_playerHealthProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A0E RID: 23054
		// (get) Token: 0x060116D9 RID: 71385 RVA: 0x00467540 File Offset: 0x00465740
		// (set) Token: 0x060116DA RID: 71386 RVA: 0x0009548B File Offset: 0x0009368B
		public unsafe PropertyDefinition playerEnergyProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_playerEnergyProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_playerEnergyProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A0F RID: 23055
		// (get) Token: 0x060116DB RID: 71387 RVA: 0x00467570 File Offset: 0x00465770
		// (set) Token: 0x060116DC RID: 71388 RVA: 0x000954AA File Offset: 0x000936AA
		public unsafe UnitResourceTracker unitResourceTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_unitResourceTracker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitResourceTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_unitResourceTracker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A10 RID: 23056
		// (get) Token: 0x060116DD RID: 71389 RVA: 0x004675A0 File Offset: 0x004657A0
		// (set) Token: 0x060116DE RID: 71390 RVA: 0x000954C9 File Offset: 0x000936C9
		public unsafe UnitResource energyResource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_energyResource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitResource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_energyResource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A11 RID: 23057
		// (get) Token: 0x060116DF RID: 71391 RVA: 0x004675D0 File Offset: 0x004657D0
		// (set) Token: 0x060116E0 RID: 71392 RVA: 0x000954E8 File Offset: 0x000936E8
		public unsafe ModifiableFloat maxEnergy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxEnergy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModifiableFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_maxEnergy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A12 RID: 23058
		// (get) Token: 0x060116E1 RID: 71393 RVA: 0x00467600 File Offset: 0x00465800
		// (set) Token: 0x060116E2 RID: 71394 RVA: 0x00095507 File Offset: 0x00093707
		public unsafe ModifiableFloat minEnergy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_minEnergy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ModifiableFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_minEnergy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A13 RID: 23059
		// (get) Token: 0x060116E3 RID: 71395 RVA: 0x00467630 File Offset: 0x00465830
		// (set) Token: 0x060116E4 RID: 71396 RVA: 0x00095526 File Offset: 0x00093726
		public unsafe ViewedItems ViewedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_ViewedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_ViewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A14 RID: 23060
		// (get) Token: 0x060116E5 RID: 71397 RVA: 0x00467660 File Offset: 0x00465860
		// (set) Token: 0x060116E6 RID: 71398 RVA: 0x00095545 File Offset: 0x00093745
		public unsafe ShopDataModel ShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_ShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_ShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A15 RID: 23061
		// (get) Token: 0x060116E7 RID: 71399 RVA: 0x00467690 File Offset: 0x00465890
		// (set) Token: 0x060116E8 RID: 71400 RVA: 0x00095564 File Offset: 0x00093764
		public unsafe EndGameRewardsDataModel EndGameRewards
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_EndGameRewards);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_EndGameRewards), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A16 RID: 23062
		// (get) Token: 0x060116E9 RID: 71401 RVA: 0x004676C0 File Offset: 0x004658C0
		// (set) Token: 0x060116EA RID: 71402 RVA: 0x00095583 File Offset: 0x00093783
		public unsafe IRecipe PinnedRecipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_PinnedRecipe);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRecipe>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_PinnedRecipe), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A17 RID: 23063
		// (get) Token: 0x060116EB RID: 71403 RVA: 0x004676F0 File Offset: 0x004658F0
		// (set) Token: 0x060116EC RID: 71404 RVA: 0x000955A2 File Offset: 0x000937A2
		public unsafe SanctuaryThemeInventoryModel SanctuaryThemeInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_SanctuaryThemeInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryThemeInventoryModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_SanctuaryThemeInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A18 RID: 23064
		// (get) Token: 0x060116ED RID: 71405 RVA: 0x00467720 File Offset: 0x00465920
		// (set) Token: 0x060116EE RID: 71406 RVA: 0x000955C1 File Offset: 0x000937C1
		public unsafe PaletteInventoryModel PaletteInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_PaletteInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteInventoryModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_PaletteInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A19 RID: 23065
		// (get) Token: 0x060116EF RID: 71407 RVA: 0x00467750 File Offset: 0x00465950
		// (set) Token: 0x060116F0 RID: 71408 RVA: 0x000955E0 File Offset: 0x000937E0
		public unsafe CaretakerShopModel CaretakerShopData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_CaretakerShopData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerShopModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_CaretakerShopData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A1A RID: 23066
		// (get) Token: 0x060116F1 RID: 71409 RVA: 0x00467780 File Offset: 0x00465980
		// (set) Token: 0x060116F2 RID: 71410 RVA: 0x000955FF File Offset: 0x000937FF
		public unsafe PlayerSelectedMusicModel SelectedMusicModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_SelectedMusicModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerSelectedMusicModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_SelectedMusicModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A1B RID: 23067
		// (get) Token: 0x060116F3 RID: 71411 RVA: 0x004677B0 File Offset: 0x004659B0
		// (set) Token: 0x060116F4 RID: 71412 RVA: 0x0009561E File Offset: 0x0009381E
		public unsafe PlayerModel.CurrencyChangedDelegate CurrencyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_CurrencyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerModel.CurrencyChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.NativeFieldInfoPtr_CurrencyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B4D5 RID: 46293
		private static readonly IntPtr NativeFieldInfoPtr_ammoModel;

		// Token: 0x0400B4D6 RID: 46294
		private static readonly IntPtr NativeFieldInfoPtr_currHealth;

		// Token: 0x0400B4D7 RID: 46295
		private static readonly IntPtr NativeFieldInfoPtr_currRads;

		// Token: 0x0400B4D8 RID: 46296
		private static readonly IntPtr NativeFieldInfoPtr__currencies;

		// Token: 0x0400B4D9 RID: 46297
		private static readonly IntPtr NativeFieldInfoPtr_keys;

		// Token: 0x0400B4DA RID: 46298
		private static readonly IntPtr NativeFieldInfoPtr_radRecoverAfter;

		// Token: 0x0400B4DB RID: 46299
		private static readonly IntPtr NativeFieldInfoPtr_healthBurstAfter;

		// Token: 0x0400B4DC RID: 46300
		private static readonly IntPtr NativeFieldInfoPtr_currHealthBurstRemaining;

		// Token: 0x0400B4DD RID: 46301
		private static readonly IntPtr NativeFieldInfoPtr_maxHealth;

		// Token: 0x0400B4DE RID: 46302
		private static readonly IntPtr NativeFieldInfoPtr_maxRads;

		// Token: 0x0400B4DF RID: 46303
		private static readonly IntPtr NativeFieldInfoPtr_maxCurrency;

		// Token: 0x0400B4E0 RID: 46304
		private static readonly IntPtr NativeFieldInfoPtr_endGameTime;

		// Token: 0x0400B4E1 RID: 46305
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400B4E2 RID: 46306
		private static readonly IntPtr NativeFieldInfoPtr_rotation;

		// Token: 0x0400B4E3 RID: 46307
		private static readonly IntPtr NativeFieldInfoPtr_runEnergyDepletionTime;

		// Token: 0x0400B4E4 RID: 46308
		private static readonly IntPtr NativeFieldInfoPtr_DrainModel;

		// Token: 0x0400B4E5 RID: 46309
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_MAX_RADS;

		// Token: 0x0400B4E6 RID: 46310
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_MAX_CURRENCY;

		// Token: 0x0400B4E7 RID: 46311
		private static readonly IntPtr NativeFieldInfoPtr_RAD_UNIT_DAMAGE;

		// Token: 0x0400B4E8 RID: 46312
		private static readonly IntPtr NativeFieldInfoPtr_ENERGY_RECOVERED_PER_SECOND;

		// Token: 0x0400B4E9 RID: 46313
		private static readonly IntPtr NativeFieldInfoPtr_HEALTH_RECOVERED_PER_SECOND;

		// Token: 0x0400B4EA RID: 46314
		private static readonly IntPtr NativeFieldInfoPtr_RADS_RECOVERED_PER_SECOND;

		// Token: 0x0400B4EB RID: 46315
		private static readonly IntPtr NativeFieldInfoPtr_ENERGY_RECOVERY_DELAY;

		// Token: 0x0400B4EC RID: 46316
		private static readonly IntPtr NativeFieldInfoPtr_FULL_RAD_RECOVERY_DELAY;

		// Token: 0x0400B4ED RID: 46317
		private static readonly IntPtr NativeFieldInfoPtr_NONFULL_RAD_RECOVERY_DELAY;

		// Token: 0x0400B4EE RID: 46318
		private static readonly IntPtr NativeFieldInfoPtr_HEALTH_BURST_AMOUNT;

		// Token: 0x0400B4EF RID: 46319
		private static readonly IntPtr NativeFieldInfoPtr_HEALTH_BURST_RATE;

		// Token: 0x0400B4F0 RID: 46320
		private static readonly IntPtr NativeFieldInfoPtr_worldModel;

		// Token: 0x0400B4F1 RID: 46321
		private static readonly IntPtr NativeFieldInfoPtr_participants;

		// Token: 0x0400B4F2 RID: 46322
		private static readonly IntPtr NativeFieldInfoPtr_upgradeModel;

		// Token: 0x0400B4F3 RID: 46323
		private static readonly IntPtr NativeFieldInfoPtr_upgradeComponentsModel;

		// Token: 0x0400B4F4 RID: 46324
		private static readonly IntPtr NativeFieldInfoPtr_playerHealthProperty;

		// Token: 0x0400B4F5 RID: 46325
		private static readonly IntPtr NativeFieldInfoPtr_playerEnergyProperty;

		// Token: 0x0400B4F6 RID: 46326
		private static readonly IntPtr NativeFieldInfoPtr_unitResourceTracker;

		// Token: 0x0400B4F7 RID: 46327
		private static readonly IntPtr NativeFieldInfoPtr_energyResource;

		// Token: 0x0400B4F8 RID: 46328
		private static readonly IntPtr NativeFieldInfoPtr_maxEnergy;

		// Token: 0x0400B4F9 RID: 46329
		private static readonly IntPtr NativeFieldInfoPtr_minEnergy;

		// Token: 0x0400B4FA RID: 46330
		private static readonly IntPtr NativeFieldInfoPtr_ViewedItems;

		// Token: 0x0400B4FB RID: 46331
		private static readonly IntPtr NativeFieldInfoPtr_ShopData;

		// Token: 0x0400B4FC RID: 46332
		private static readonly IntPtr NativeFieldInfoPtr_EndGameRewards;

		// Token: 0x0400B4FD RID: 46333
		private static readonly IntPtr NativeFieldInfoPtr_PinnedRecipe;

		// Token: 0x0400B4FE RID: 46334
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryThemeInventory;

		// Token: 0x0400B4FF RID: 46335
		private static readonly IntPtr NativeFieldInfoPtr_PaletteInventory;

		// Token: 0x0400B500 RID: 46336
		private static readonly IntPtr NativeFieldInfoPtr_CaretakerShopData;

		// Token: 0x0400B501 RID: 46337
		private static readonly IntPtr NativeFieldInfoPtr_SelectedMusicModel;

		// Token: 0x0400B502 RID: 46338
		private static readonly IntPtr NativeFieldInfoPtr_CurrencyChanged;

		// Token: 0x0400B503 RID: 46339
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentEnergy_Public_get_Single_0;

		// Token: 0x0400B504 RID: 46340
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxEnergy_Public_get_Single_0;

		// Token: 0x0400B505 RID: 46341
		private static readonly IntPtr NativeMethodInfoPtr_add_CurrencyChanged_Public_add_Void_CurrencyChangedDelegate_0;

		// Token: 0x0400B506 RID: 46342
		private static readonly IntPtr NativeMethodInfoPtr_remove_CurrencyChanged_Public_rem_Void_CurrencyChangedDelegate_0;

		// Token: 0x0400B507 RID: 46343
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_WorldModel_PropertyDefinition_PropertyDefinition_UpgradeDefinitionList_UpgradeComponentList_Boolean_SceneGroup_ResourceDefinitionSet_ResourceDefinition_MusicController_0;

		// Token: 0x0400B508 RID: 46344
		private static readonly IntPtr NativeMethodInfoPtr_InitUpgradeCallbacks_Private_Void_0;

		// Token: 0x0400B509 RID: 46345
		private static readonly IntPtr NativeMethodInfoPtr_GetPos_Public_Virtual_Vector3_0;

		// Token: 0x0400B50A RID: 46346
		private static readonly IntPtr NativeMethodInfoPtr_GetRot_Public_Virtual_Quaternion_0;

		// Token: 0x0400B50B RID: 46347
		private static readonly IntPtr NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0;

		// Token: 0x0400B50C RID: 46348
		private static readonly IntPtr NativeMethodInfoPtr_RemoveParticipant_Public_Boolean_Participant_0;

		// Token: 0x0400B50D RID: 46349
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B50E RID: 46350
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B50F RID: 46351
		private static readonly IntPtr NativeMethodInfoPtr_SetTransform_Public_Void_Vector3_Vector3_0;

		// Token: 0x0400B510 RID: 46352
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentSceneGroup_Public_Void_SceneGroup_0;

		// Token: 0x0400B511 RID: 46353
		private static readonly IntPtr NativeMethodInfoPtr_SetEnergy_Public_Void_Single_0;

		// Token: 0x0400B512 RID: 46354
		private static readonly IntPtr NativeMethodInfoPtr_SpendEnergy_Public_Void_Single_0;

		// Token: 0x0400B513 RID: 46355
		private static readonly IntPtr NativeMethodInfoPtr_LoseHealth_Public_Void_Single_0;

		// Token: 0x0400B514 RID: 46356
		private static readonly IntPtr NativeMethodInfoPtr_SetRad_Public_Void_Single_0;

		// Token: 0x0400B515 RID: 46357
		private static readonly IntPtr NativeMethodInfoPtr_AddRads_Public_Int32_Single_0;

		// Token: 0x0400B516 RID: 46358
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrencyAmount_Public_Int32_ICurrency_0;

		// Token: 0x0400B517 RID: 46359
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrency_Public_Void_ICurrency_Int32_0;

		// Token: 0x0400B518 RID: 46360
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrencyAmountEverCollected_Public_Int32_ICurrency_0;

		// Token: 0x0400B519 RID: 46361
		private static readonly IntPtr NativeMethodInfoPtr_AddCurrency_Public_Int32_ICurrency_Int32_0;

		// Token: 0x0400B51A RID: 46362
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrencyAndAmountEverCollected_Private_Void_ICurrency_Int32_Int32_0;

		// Token: 0x0400B51B RID: 46363
		private static readonly IntPtr NativeMethodInfoPtr_SetKeys_Public_Void_Int32_0;

		// Token: 0x0400B51C RID: 46364
		private static readonly IntPtr NativeMethodInfoPtr_SetHealth_Public_Void_Single_0;

		// Token: 0x0400B51D RID: 46365
		private static readonly IntPtr NativeMethodInfoPtr_GetUpgradeModel_Public_UpgradeModel_0;

		// Token: 0x0400B51E RID: 46366
		private static readonly IntPtr NativeMethodInfoPtr_get_UpgradeComponentsModel_Public_get_UpgradeComponentsModel_0;

		// Token: 0x0400B51F RID: 46367
		private static readonly IntPtr NativeMethodInfoPtr_Recover_Public_Void_0;

		// Token: 0x0400B520 RID: 46368
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResources_Public_Void_0;

		// Token: 0x0400B521 RID: 46369
		private static readonly IntPtr NativeMethodInfoPtr_MaybeRecoverHealth_Private_Void_0;

		// Token: 0x0400B522 RID: 46370
		private static readonly IntPtr NativeMethodInfoPtr_RecoverRads_Private_Void_0;

		// Token: 0x0400B523 RID: 46371
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_GameModeSettings_0;

		// Token: 0x0400B524 RID: 46372
		private static readonly IntPtr NativeMethodInfoPtr_ResetForGameMode_Public_Void_GameModeSettings_0;

		// Token: 0x0400B525 RID: 46373
		private static readonly IntPtr NativeMethodInfoPtr_AddKey_Public_Void_0;

		// Token: 0x0400B526 RID: 46374
		private static readonly IntPtr NativeMethodInfoPtr_OnMaximumHealthChanged_Private_Void_Single_Single_0;

		// Token: 0x0400B527 RID: 46375
		private static readonly IntPtr NativeMethodInfoPtr_OnMaximumEnergyChanged_Private_Void_Single_Single_0;

		// Token: 0x0400B528 RID: 46376
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int32_Int32_Int32_List_1_CurrencyDataV01_Int32_Il2CppReferenceArray_1_AmmoSlot_Dictionary_2_Int32_Int32_UpgradeComponentsV02_SceneGroup_Vector3_Vector3_Nullable_1_Double_ViewedItemsV02_byref_ShopDataV02_UnstableDrainDataV01_EndGameRewardsDataV01_String_SanctuaryThemeInventoryV01_CaretakerShopV01_PlayerSelectedMusicV01_PaletteInventoryV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B529 RID: 46377
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_Int32_byref_Int32_List_1_CurrencyDataV01_byref_Int32_byref_Il2CppReferenceArray_1_AmmoSlot_byref_Dictionary_2_Int32_Int32_UpgradeComponentsV02_byref_List_1_ZoneDefinition_byref_SceneGroup_byref_Vector3_byref_Vector3_byref_Nullable_1_Double_byref_ViewedItemsV02_ShopDataV02_byref_UnstableDrainDataV01_EndGameRewardsDataV01_byref_String_SanctuaryThemeInventoryV01_CaretakerShopV01_PlayerSelectedMusicV01_PaletteInventoryV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B52A RID: 46378
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0;

		// Token: 0x0400B52B RID: 46379
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_IsMapMarkerActive_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400B52C RID: 46380
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_MapPosition_Private_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400B52D RID: 46381
		private static readonly IntPtr NativeMethodInfoPtr__InitUpgradeCallbacks_b__56_0_Private_Void_ModifiableFloat_0;

		// Token: 0x0400B52E RID: 46382
		private static readonly IntPtr NativeMethodInfoPtr__InitUpgradeCallbacks_b__56_1_Private_Void_ModifiableFloat_0;

		// Token: 0x02001888 RID: 6280
		public new class Participant : Il2CppObjectBase
		{
			// Token: 0x06019BF4 RID: 105460 RVA: 0x005FCC60 File Offset: 0x005FAE60
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<PlayerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "Participant");
				PlayerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PlayerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.Participant>.NativeClassPtr, 100697561);
				PlayerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PlayerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.Participant>.NativeClassPtr, 100697562);
				PlayerModel.Participant.NativeMethodInfoPtr_SceneGroupChanged_Public_Abstract_Virtual_New_Void_SceneGroup_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.Participant>.NativeClassPtr, 100697563);
				PlayerModel.Participant.NativeMethodInfoPtr_TransformChanged_Public_Abstract_Virtual_New_Void_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.Participant>.NativeClassPtr, 100697564);
				PlayerModel.Participant.NativeMethodInfoPtr_KeyAdded_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.Participant>.NativeClassPtr, 100697565);
			}

			// Token: 0x06019BF5 RID: 105461 RVA: 0x005FCCE8 File Offset: 0x005FAEE8
			[CallerCount(0)]
			public unsafe virtual void InitModel(PlayerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PlayerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF6 RID: 105462 RVA: 0x005FCD38 File Offset: 0x005FAF38
			[CallerCount(0)]
			public unsafe virtual void SetModel(PlayerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PlayerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF7 RID: 105463 RVA: 0x005FCD88 File Offset: 0x005FAF88
			[CallerCount(0)]
			public unsafe virtual void SceneGroupChanged(SceneGroup previous, SceneGroup current)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(current);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.Participant.NativeMethodInfoPtr_SceneGroupChanged_Public_Abstract_Virtual_New_Void_SceneGroup_SceneGroup_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF8 RID: 105464 RVA: 0x005FCDE8 File Offset: 0x005FAFE8
			[CallerCount(0)]
			public unsafe virtual void TransformChanged(Vector3 pos, Quaternion rot)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref pos;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.Participant.NativeMethodInfoPtr_TransformChanged_Public_Abstract_Virtual_New_Void_Vector3_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF9 RID: 105465 RVA: 0x005FCE40 File Offset: 0x005FB040
			[CallerCount(0)]
			public unsafe virtual void KeyAdded()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlayerModel.Participant.NativeMethodInfoPtr_KeyAdded_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BFA RID: 105466 RVA: 0x000D7064 File Offset: 0x000D5264
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109EE RID: 68078
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PlayerModel_0;

			// Token: 0x040109EF RID: 68079
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PlayerModel_0;

			// Token: 0x040109F0 RID: 68080
			private static readonly IntPtr NativeMethodInfoPtr_SceneGroupChanged_Public_Abstract_Virtual_New_Void_SceneGroup_SceneGroup_0;

			// Token: 0x040109F1 RID: 68081
			private static readonly IntPtr NativeMethodInfoPtr_TransformChanged_Public_Abstract_Virtual_New_Void_Vector3_Quaternion_0;

			// Token: 0x040109F2 RID: 68082
			private static readonly IntPtr NativeMethodInfoPtr_KeyAdded_Public_Abstract_Virtual_New_Void_0;
		}

		// Token: 0x02001889 RID: 6281
		public class CurrencyInfo : Il2CppSystem.Object
		{
			// Token: 0x06019BFB RID: 105467 RVA: 0x005FCE7C File Offset: 0x005FB07C
			// Note: this type is marked as 'beforefieldinit'.
			static CurrencyInfo()
			{
				Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "CurrencyInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr);
				PlayerModel.CurrencyInfo.NativeFieldInfoPtr_Amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr, "Amount");
				PlayerModel.CurrencyInfo.NativeFieldInfoPtr_AmountEverCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr, "AmountEverCollected");
				PlayerModel.CurrencyInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr, 100697566);
				PlayerModel.CurrencyInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr, 100697567);
			}

			// Token: 0x06019BFC RID: 105468 RVA: 0x005FCEF8 File Offset: 0x005FB0F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 348818, RefRangeEnd = 348820, XrefRangeStart = 348817, XrefRangeEnd = 348818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CurrencyInfo(int amount) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref amount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.CurrencyInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BFD RID: 105469 RVA: 0x005FCF40 File Offset: 0x005FB140
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 320004, RefRangeEnd = 320011, XrefRangeStart = 320004, XrefRangeEnd = 320011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CurrencyInfo(int amount, int amountEverCollected) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerModel.CurrencyInfo>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref amount;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amountEverCollected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.CurrencyInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BFE RID: 105470 RVA: 0x000D706D File Offset: 0x000D526D
			public CurrencyInfo(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700831B RID: 33563
			// (get) Token: 0x06019BFF RID: 105471 RVA: 0x005FCF98 File Offset: 0x005FB198
			// (set) Token: 0x06019C00 RID: 105472 RVA: 0x000D7076 File Offset: 0x000D5276
			public unsafe int Amount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.CurrencyInfo.NativeFieldInfoPtr_Amount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.CurrencyInfo.NativeFieldInfoPtr_Amount)) = value;
				}
			}

			// Token: 0x1700831C RID: 33564
			// (get) Token: 0x06019C01 RID: 105473 RVA: 0x005FCFC0 File Offset: 0x005FB1C0
			// (set) Token: 0x06019C02 RID: 105474 RVA: 0x000D7091 File Offset: 0x000D5291
			public unsafe int AmountEverCollected
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.CurrencyInfo.NativeFieldInfoPtr_AmountEverCollected);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerModel.CurrencyInfo.NativeFieldInfoPtr_AmountEverCollected)) = value;
				}
			}

			// Token: 0x040109F3 RID: 68083
			private static readonly IntPtr NativeFieldInfoPtr_Amount;

			// Token: 0x040109F4 RID: 68084
			private static readonly IntPtr NativeFieldInfoPtr_AmountEverCollected;

			// Token: 0x040109F5 RID: 68085
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040109F6 RID: 68086
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;
		}

		// Token: 0x0200188A RID: 6282
		public sealed class CurrencyChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019C03 RID: 105475 RVA: 0x005FCFE8 File Offset: 0x005FB1E8
			// Note: this type is marked as 'beforefieldinit'.
			static CurrencyChangedDelegate()
			{
				Il2CppClassPointerStore<PlayerModel.CurrencyChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "CurrencyChangedDelegate");
				PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.CurrencyChangedDelegate>.NativeClassPtr, 100697568);
				PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ICurrency_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.CurrencyChangedDelegate>.NativeClassPtr, 100697569);
				PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ICurrency_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.CurrencyChangedDelegate>.NativeClassPtr, 100697570);
				PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.CurrencyChangedDelegate>.NativeClassPtr, 100697571);
			}

			// Token: 0x06019C04 RID: 105476 RVA: 0x005FD05C File Offset: 0x005FB25C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 348829, RefRangeEnd = 348838, XrefRangeStart = 348820, XrefRangeEnd = 348829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CurrencyChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerModel.CurrencyChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C05 RID: 105477 RVA: 0x005FD0B8 File Offset: 0x005FB2B8
			[CallerCount(0)]
			public unsafe void Invoke(ICurrency currency, int oldAmount, int newAmount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currency);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldAmount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newAmount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ICurrency_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C06 RID: 105478 RVA: 0x005FD118 File Offset: 0x005FB318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ICurrency currency, int oldAmount, int newAmount, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currency);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldAmount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newAmount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ICurrency_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019C07 RID: 105479 RVA: 0x005FD1AC File Offset: 0x005FB3AC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.CurrencyChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C08 RID: 105480 RVA: 0x000D70AC File Offset: 0x000D52AC
			public CurrencyChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019C09 RID: 105481 RVA: 0x000D70B5 File Offset: 0x000D52B5
			public static implicit operator PlayerModel.CurrencyChangedDelegate(Action<ICurrency, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<PlayerModel.CurrencyChangedDelegate>(A_0);
			}

			// Token: 0x06019C0A RID: 105482 RVA: 0x000D70BD File Offset: 0x000D52BD
			public static PlayerModel.CurrencyChangedDelegate operator +(PlayerModel.CurrencyChangedDelegate A_0, PlayerModel.CurrencyChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PlayerModel.CurrencyChangedDelegate>();
			}

			// Token: 0x06019C0B RID: 105483 RVA: 0x000D70CB File Offset: 0x000D52CB
			public static PlayerModel.CurrencyChangedDelegate operator -(PlayerModel.CurrencyChangedDelegate A_0, PlayerModel.CurrencyChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<PlayerModel.CurrencyChangedDelegate>();
				}
				return result;
			}

			// Token: 0x040109F7 RID: 68087
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040109F8 RID: 68088
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ICurrency_Int32_Int32_0;

			// Token: 0x040109F9 RID: 68089
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ICurrency_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x040109FA RID: 68090
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200188B RID: 6283
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PlayerModel+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019C0C RID: 105484 RVA: 0x005FD1F0 File Offset: 0x005FB3F0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr);
				PlayerModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr, "<>9");
				PlayerModel.__c.NativeFieldInfoPtr___9__90_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr, "<>9__90_0");
				PlayerModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr, 100697573);
				PlayerModel.__c.NativeMethodInfoPtr__Pull_b__90_0_Internal_CurrencyDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr, 100697574);
			}

			// Token: 0x06019C0D RID: 105485 RVA: 0x005FD26C File Offset: 0x005FB46C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C0E RID: 105486 RVA: 0x005FD2A8 File Offset: 0x005FB4A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348838, XrefRangeEnd = 348842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CurrencyDataV01 _Pull_b__90_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerModel.__c.NativeMethodInfoPtr__Pull_b__90_0_Internal_CurrencyDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CurrencyDataV01>(intPtr3) : null;
			}

			// Token: 0x06019C0F RID: 105487 RVA: 0x000D70DC File Offset: 0x000D52DC
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700831D RID: 33565
			// (get) Token: 0x06019C10 RID: 105488 RVA: 0x005FD2E8 File Offset: 0x005FB4E8
			// (set) Token: 0x06019C11 RID: 105489 RVA: 0x000D70E5 File Offset: 0x000D52E5
			public unsafe static PlayerModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700831E RID: 33566
			// (get) Token: 0x06019C12 RID: 105490 RVA: 0x005FD310 File Offset: 0x005FB510
			// (set) Token: 0x06019C13 RID: 105491 RVA: 0x000D70F7 File Offset: 0x000D52F7
			public unsafe static Func<CurrencyDataV01> __9__90_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlayerModel.__c.NativeFieldInfoPtr___9__90_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CurrencyDataV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlayerModel.__c.NativeFieldInfoPtr___9__90_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109FB RID: 68091
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040109FC RID: 68092
			private static readonly IntPtr NativeFieldInfoPtr___9__90_0;

			// Token: 0x040109FD RID: 68093
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109FE RID: 68094
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__90_0_Internal_CurrencyDataV01_0;
		}
	}
}
