using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Gadget;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2Cpp
{
	// Token: 0x020000BB RID: 187
	public class GadgetDirector : MonoBehaviour
	{
		// Token: 0x06001128 RID: 4392 RVA: 0x001140D0 File Offset: 0x001122D0
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetDirector()
		{
			Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr);
			GadgetDirector.NativeFieldInfoPtr_REFINERY_MAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "REFINERY_MAX");
			GadgetDirector.NativeFieldInfoPtr_TargetedOrSelectedGadgetChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "TargetedOrSelectedGadgetChanged");
			GadgetDirector.NativeFieldInfoPtr_TargetedOrSelectedGadgetInRanchChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "TargetedOrSelectedGadgetInRanchChanged");
			GadgetDirector.NativeFieldInfoPtr__waitForChargeupPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_waitForChargeupPrefab");
			GadgetDirector.NativeFieldInfoPtr__refineryTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_refineryTypeGroup");
			GadgetDirector.NativeFieldInfoPtr__storableTypeGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_storableTypeGroups");
			GadgetDirector.NativeFieldInfoPtr__storeBlockList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_storeBlockList");
			GadgetDirector.NativeFieldInfoPtr__cooldownCompleteCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_cooldownCompleteCue");
			GadgetDirector.NativeFieldInfoPtr_OnRefinedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "OnRefinedEvent");
			GadgetDirector.NativeFieldInfoPtr__uiManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_uiManager");
			GadgetDirector.NativeFieldInfoPtr__blueprintObtainedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_blueprintObtainedEvent");
			GadgetDirector.NativeFieldInfoPtr__gadgetObtainedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_gadgetObtainedEvent");
			GadgetDirector.NativeFieldInfoPtr__gadgetsGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_gadgetsGroup");
			GadgetDirector.NativeFieldInfoPtr__gadgetVariantsGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_gadgetVariantsGroup");
			GadgetDirector.NativeFieldInfoPtr__gadgetDecorGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_gadgetDecorGroup");
			GadgetDirector.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_timeDir");
			GadgetDirector.NativeFieldInfoPtr__popupDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_popupDir");
			GadgetDirector.NativeFieldInfoPtr__tutorialDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_tutorialDir");
			GadgetDirector.NativeFieldInfoPtr__lastWatchedGadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_lastWatchedGadget");
			GadgetDirector.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_model");
			GadgetDirector.NativeFieldInfoPtr__isTargetedOrSelectedGadgetInRanch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_isTargetedOrSelectedGadgetInRanch");
			GadgetDirector.NativeFieldInfoPtr__isTargetingPlaceholder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_isTargetingPlaceholder");
			GadgetDirector.NativeFieldInfoPtr__ActiveGadget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<ActiveGadget>k__BackingField");
			GadgetDirector.NativeFieldInfoPtr__SelectedSlottedGadget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<SelectedSlottedGadget>k__BackingField");
			GadgetDirector.NativeFieldInfoPtr__TargetedGadget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<TargetedGadget>k__BackingField");
			GadgetDirector.NativeFieldInfoPtr__CanPlaceSelectedGadget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<CanPlaceSelectedGadget>k__BackingField");
			GadgetDirector.NativeFieldInfoPtr__CurrentGadgetMusic_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<CurrentGadgetMusic>k__BackingField");
			GadgetDirector.NativeFieldInfoPtr__CurrentGadgetMusicPlayer_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<CurrentGadgetMusicPlayer>k__BackingField");
			GadgetDirector.NativeFieldInfoPtr_BlueprintObtained = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "BlueprintObtained");
			GadgetDirector.NativeFieldInfoPtr__sessionRefinedCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_sessionRefinedCount");
			GadgetDirector.NativeFieldInfoPtr__gadgetVariantMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "_gadgetVariantMap");
			GadgetDirector.NativeMethodInfoPtr_add_TargetedOrSelectedGadgetChanged_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665215);
			GadgetDirector.NativeMethodInfoPtr_remove_TargetedOrSelectedGadgetChanged_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665216);
			GadgetDirector.NativeMethodInfoPtr_add_TargetedOrSelectedGadgetInRanchChanged_Public_add_Void_Action_1_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665217);
			GadgetDirector.NativeMethodInfoPtr_remove_TargetedOrSelectedGadgetInRanchChanged_Public_rem_Void_Action_1_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665218);
			GadgetDirector.NativeMethodInfoPtr_get_ActiveGadget_Public_Static_get_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665219);
			GadgetDirector.NativeMethodInfoPtr_set_ActiveGadget_Private_Static_set_Void_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665220);
			GadgetDirector.NativeMethodInfoPtr_get_SelectedSlottedGadget_Public_get_ObservableValue_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665221);
			GadgetDirector.NativeMethodInfoPtr_set_SelectedSlottedGadget_Private_set_Void_ObservableValue_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665222);
			GadgetDirector.NativeMethodInfoPtr_get_TargetedGadget_Public_get_ObservableValue_1_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665223);
			GadgetDirector.NativeMethodInfoPtr_get_CanPlaceSelectedGadget_Public_get_ObservableValue_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665224);
			GadgetDirector.NativeMethodInfoPtr_get_IsTargetingPlaceholder_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665225);
			GadgetDirector.NativeMethodInfoPtr_get_IsTargetedOrSelectedGadgetInRanch_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665226);
			GadgetDirector.NativeMethodInfoPtr_get_CurrentGadgetMusic_Public_get_IMusicInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665227);
			GadgetDirector.NativeMethodInfoPtr_set_CurrentGadgetMusic_Public_set_Void_IMusicInstance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665228);
			GadgetDirector.NativeMethodInfoPtr_get_CurrentGadgetMusicPlayer_Public_get_GadgetMusicPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665229);
			GadgetDirector.NativeMethodInfoPtr_set_CurrentGadgetMusicPlayer_Public_set_Void_GadgetMusicPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665230);
			GadgetDirector.NativeMethodInfoPtr_get_WaitForChargeupPrefab_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665231);
			GadgetDirector.NativeMethodInfoPtr_get_CooldownCompleteCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665232);
			GadgetDirector.NativeMethodInfoPtr_get_UIManager_Public_get_GadgetUIManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665233);
			GadgetDirector.NativeMethodInfoPtr_get_RefineryTypeGroup_Public_get_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665234);
			GadgetDirector.NativeMethodInfoPtr_GetAllGadgets_Public_IEnumerable_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665235);
			GadgetDirector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665236);
			GadgetDirector.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665237);
			GadgetDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665238);
			GadgetDirector.NativeMethodInfoPtr_TrySetWatchedGadget_Private_Boolean_Gadget_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665239);
			GadgetDirector.NativeMethodInfoPtr_SetTargetGadget_Public_Void_Gadget_Gadget_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665240);
			GadgetDirector.NativeMethodInfoPtr_HandleWatchedGadgetInRanchChanged_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665241);
			GadgetDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665242);
			GadgetDirector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665243);
			GadgetDirector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665244);
			GadgetDirector.NativeMethodInfoPtr_HandleSlotValueChanged_Private_Void_Int32_GadgetDefinition_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665245);
			GadgetDirector.NativeMethodInfoPtr_HandleSelectedGadgetSlotChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665246);
			GadgetDirector.NativeMethodInfoPtr_UpdateSelectedGadget_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665247);
			GadgetDirector.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665248);
			GadgetDirector.NativeMethodInfoPtr_GetVariantsForGadget_Public_IEnumerable_1_GadgetDefinition_GadgetDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665249);
			GadgetDirector.NativeMethodInfoPtr_GetAvailableVariantsForGadget_Public_IEnumerable_1_GadgetDefinition_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665250);
			GadgetDirector.NativeMethodInfoPtr_HasVariantsForGadget_Public_Boolean_GadgetDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665251);
			GadgetDirector.NativeMethodInfoPtr_CheckGordoSnares_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665252);
			GadgetDirector.NativeMethodInfoPtr_AddBlueprint_Public_Boolean_GadgetDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665253);
			GadgetDirector.NativeMethodInfoPtr_IsBlueprintUnlocked_Public_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665254);
			GadgetDirector.NativeMethodInfoPtr_HasBlueprint_Public_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665255);
			GadgetDirector.NativeMethodInfoPtr_CanAddGadget_Public_Boolean_GadgetDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665256);
			GadgetDirector.NativeMethodInfoPtr_CanPlaceGadget_Public_Boolean_Gadget_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665257);
			GadgetDirector.NativeMethodInfoPtr_GetPlacementError_Public_PlacementError_Gadget_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665258);
			GadgetDirector.NativeMethodInfoPtr_InstantiateGadget_Public_Static_GameObject_GameObject_SceneGroup_Vector3_Quaternion_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665259);
			GadgetDirector.NativeMethodInfoPtr_InstantiateGadgetFromModel_Public_Static_GameObject_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665260);
			GadgetDirector.NativeMethodInfoPtr_IsStorable_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665261);
			GadgetDirector.NativeMethodInfoPtr_GetOwnableCountLimit_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665262);
			GadgetDirector.NativeMethodInfoPtr_GetRefinerySpaceAvailable_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665263);
			GadgetDirector.NativeMethodInfoPtr_HasRefinerySpaceAvailable_Public_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665264);
			GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665265);
			GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Int32_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665266);
			GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Int32_IdentifiableType_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665267);
			GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Int32_byref_AddItemOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665268);
			GadgetDirector.NativeMethodInfoPtr_HasItem_Public_Boolean_List_1_IdentCostEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665269);
			GadgetDirector.NativeMethodInfoPtr_GetItemCount_Public_Virtual_Final_New_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665270);
			GadgetDirector.NativeMethodInfoPtr_GetTotalGadgets_Public_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665271);
			GadgetDirector.NativeMethodInfoPtr_TryToSpendItems_Public_Boolean_List_1_IdentCostEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665272);
			GadgetDirector.NativeMethodInfoPtr_TrackSessionRefined_Private_Void_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665273);
			GadgetDirector.NativeMethodInfoPtr_GetPlacedCount_Public_Int32_List_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665274);
			GadgetDirector.NativeMethodInfoPtr_GetPlacedCount_Public_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665275);
			GadgetDirector.NativeMethodInfoPtr_OnGadgetPickedUp_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665276);
			GadgetDirector.NativeMethodInfoPtr_OnGadgetStored_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665277);
			GadgetDirector.NativeMethodInfoPtr_OnGadgetVariantToggled_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665278);
			GadgetDirector.NativeMethodInfoPtr_PutAwayHeldGadget_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665279);
			GadgetDirector.NativeMethodInfoPtr_GetTargetGadgetInfo_Public_TargetGadgetInfo_GadgetDefinition_Boolean_Boolean_Nullable_1_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665280);
			GadgetDirector.NativeMethodInfoPtr_MakeEmptyTargetGadgetInfo_Public_Static_TargetGadgetInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665281);
			GadgetDirector.NativeMethodInfoPtr_IsDecor_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665282);
			GadgetDirector.NativeMethodInfoPtr_ReportScienceResourceRecordsToAnalytics_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665283);
			GadgetDirector.NativeMethodInfoPtr_SendRefineryAddedPlayFabAnalyticsEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665284);
			GadgetDirector.NativeMethodInfoPtr_SendGadgetUnlockedPlayFabAnalyticsEvent_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665285);
			GadgetDirector.NativeMethodInfoPtr_SendGadgetInteractedAnalyticsEvent_Public_Void_String_Vector3_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665286);
			GadgetDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, 100665287);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00114920 File Offset: 0x00112B20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 50926, RefRangeEnd = 50927, XrefRangeStart = 50922, XrefRangeEnd = 50926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_TargetedOrSelectedGadgetChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_add_TargetedOrSelectedGadgetChanged_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00114964 File Offset: 0x00112B64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 50931, RefRangeEnd = 50932, XrefRangeStart = 50927, XrefRangeEnd = 50931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_TargetedOrSelectedGadgetChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_remove_TargetedOrSelectedGadgetChanged_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x001149A8 File Offset: 0x00112BA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 50937, RefRangeEnd = 50939, XrefRangeStart = 50932, XrefRangeEnd = 50937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_TargetedOrSelectedGadgetInRanchChanged(Action<Nullable<bool>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_add_TargetedOrSelectedGadgetInRanchChanged_Public_add_Void_Action_1_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x001149EC File Offset: 0x00112BEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 50944, RefRangeEnd = 50946, XrefRangeStart = 50939, XrefRangeEnd = 50944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_TargetedOrSelectedGadgetInRanchChanged(Action<Nullable<bool>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_remove_TargetedOrSelectedGadgetInRanchChanged_Public_rem_Void_Action_1_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x00114A30 File Offset: 0x00112C30
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x00114A64 File Offset: 0x00112C64
		public unsafe static Gadget ActiveGadget
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50946, XrefRangeEnd = 50948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_ActiveGadget_Public_Static_get_Gadget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50948, XrefRangeEnd = 50952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_set_ActiveGadget_Private_Static_set_Void_Gadget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x00114A9C File Offset: 0x00112C9C
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x00114ADC File Offset: 0x00112CDC
		public unsafe ObservableValue<GadgetDefinition> SelectedSlottedGadget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_SelectedSlottedGadget_Public_get_ObservableValue_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<GadgetDefinition>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50952, XrefRangeEnd = 50953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_set_SelectedSlottedGadget_Private_set_Void_ObservableValue_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x00114B20 File Offset: 0x00112D20
		public unsafe ObservableValue<Gadget> TargetedGadget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_TargetedGadget_Public_get_ObservableValue_1_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<Gadget>>(intPtr3) : null;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x00114B60 File Offset: 0x00112D60
		public unsafe ObservableValue<bool> CanPlaceSelectedGadget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_CanPlaceSelectedGadget_Public_get_ObservableValue_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00114BA0 File Offset: 0x00112DA0
		public unsafe bool IsTargetingPlaceholder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_IsTargetingPlaceholder_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x00114BDC File Offset: 0x00112DDC
		public unsafe Nullable<bool> IsTargetedOrSelectedGadgetInRanch
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_IsTargetedOrSelectedGadgetInRanch_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new Nullable<bool>(pointer);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x00114C14 File Offset: 0x00112E14
		// (set) Token: 0x06001136 RID: 4406 RVA: 0x00114C54 File Offset: 0x00112E54
		public unsafe IMusicInstance CurrentGadgetMusic
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_CurrentGadgetMusic_Public_get_IMusicInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMusicInstance>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50953, XrefRangeEnd = 50954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_set_CurrentGadgetMusic_Public_set_Void_IMusicInstance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x00114C98 File Offset: 0x00112E98
		// (set) Token: 0x06001138 RID: 4408 RVA: 0x00114CD8 File Offset: 0x00112ED8
		public unsafe GadgetMusicPlayer CurrentGadgetMusicPlayer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_CurrentGadgetMusicPlayer_Public_get_GadgetMusicPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetMusicPlayer>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50954, XrefRangeEnd = 50955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_set_CurrentGadgetMusicPlayer_Public_set_Void_GadgetMusicPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x00114D1C File Offset: 0x00112F1C
		public unsafe GameObject WaitForChargeupPrefab
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_WaitForChargeupPrefab_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x00114D5C File Offset: 0x00112F5C
		public unsafe SECTR_AudioCue CooldownCompleteCue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_CooldownCompleteCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x00114D9C File Offset: 0x00112F9C
		public unsafe GadgetUIManager UIManager
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_UIManager_Public_get_GadgetUIManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetUIManager>(intPtr3) : null;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x00114DDC File Offset: 0x00112FDC
		public unsafe IdentifiableTypeGroup RefineryTypeGroup
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_get_RefineryTypeGroup_Public_get_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr3) : null;
			}
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00114E1C File Offset: 0x0011301C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 50957, RefRangeEnd = 50958, XrefRangeStart = 50955, XrefRangeEnd = 50957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IdentifiableType> GetAllGadgets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetAllGadgets_Public_IEnumerable_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00114E5C File Offset: 0x0011305C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50958, XrefRangeEnd = 51040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00114E90 File Offset: 0x00113090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51040, XrefRangeEnd = 51042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00114EC4 File Offset: 0x001130C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51042, XrefRangeEnd = 51087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00114EF8 File Offset: 0x001130F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51116, RefRangeEnd = 51117, XrefRangeStart = 51087, XrefRangeEnd = 51116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetWatchedGadget(Gadget gadget, bool isPlaceholder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPlaceholder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_TrySetWatchedGadget_Private_Boolean_Gadget_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00114F54 File Offset: 0x00113154
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 51133, RefRangeEnd = 51138, XrefRangeStart = 51117, XrefRangeEnd = 51133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTargetGadget(Gadget inWorldGadget, Gadget placeholderGadget, bool preferPlaceholder = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inWorldGadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(placeholderGadget);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preferPlaceholder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_SetTargetGadget_Public_Void_Gadget_Gadget_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00114FB8 File Offset: 0x001131B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51138, XrefRangeEnd = 51143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleWatchedGadgetInRanchChanged(bool wasInRanch, bool isInRanch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref wasInRanch;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInRanch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HandleWatchedGadgetInRanchChanged_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00115004 File Offset: 0x00113204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51155, RefRangeEnd = 51156, XrefRangeStart = 51143, XrefRangeEnd = 51155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitForLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_InitForLevel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x00115038 File Offset: 0x00113238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51156, XrefRangeEnd = 51158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetsModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0011507C File Offset: 0x0011327C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51158, XrefRangeEnd = 51187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetsModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x001150C0 File Offset: 0x001132C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51187, XrefRangeEnd = 51192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSlotValueChanged(int index, GadgetDefinition oldvalue, GadgetDefinition newvalue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldvalue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newvalue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HandleSlotValueChanged_Private_Void_Int32_GadgetDefinition_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x00115124 File Offset: 0x00113324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSelectedGadgetSlotChanged(int oldIndex, int selectedIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldIndex;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selectedIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HandleSelectedGadgetSlotChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x00115170 File Offset: 0x00113370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSelectedGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_UpdateSelectedGadget_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x001151A4 File Offset: 0x001133A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51192, XrefRangeEnd = 51203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x001151D8 File Offset: 0x001133D8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 51221, RefRangeEnd = 51234, XrefRangeStart = 51203, XrefRangeEnd = 51221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<GadgetDefinition> GetVariantsForGadget(GadgetDefinition definition, bool unlockedOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unlockedOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetVariantsForGadget_Public_IEnumerable_1_GadgetDefinition_GadgetDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<GadgetDefinition>>(intPtr3) : null;
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00115238 File Offset: 0x00113438
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 51259, RefRangeEnd = 51265, XrefRangeStart = 51234, XrefRangeEnd = 51259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<GadgetDefinition> GetAvailableVariantsForGadget(GadgetDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetAvailableVariantsForGadget_Public_IEnumerable_1_GadgetDefinition_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<GadgetDefinition>>(intPtr3) : null;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00115288 File Offset: 0x00113488
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51280, RefRangeEnd = 51283, XrefRangeStart = 51265, XrefRangeEnd = 51280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasVariantsForGadget(GadgetDefinition definition, bool unlockedOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unlockedOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HasVariantsForGadget_Public_Boolean_GadgetDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x001152E4 File Offset: 0x001134E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51305, RefRangeEnd = 51306, XrefRangeStart = 51283, XrefRangeEnd = 51305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckGordoSnares()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_CheckGordoSnares_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0011530C File Offset: 0x0011350C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51328, RefRangeEnd = 51329, XrefRangeStart = 51306, XrefRangeEnd = 51328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddBlueprint(GadgetDefinition blueprint, bool showPediaUnlockNotif = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref showPediaUnlockNotif;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_AddBlueprint_Public_Boolean_GadgetDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00115368 File Offset: 0x00113568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51329, XrefRangeEnd = 51333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBlueprintUnlocked(GadgetDefinition blueprint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_IsBlueprintUnlocked_Public_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x001153B8 File Offset: 0x001135B8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 51336, RefRangeEnd = 51346, XrefRangeStart = 51333, XrefRangeEnd = 51336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasBlueprint(GadgetDefinition blueprint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HasBlueprint_Public_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00115408 File Offset: 0x00113608
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51346, RefRangeEnd = 51349, XrefRangeStart = 51346, XrefRangeEnd = 51346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanAddGadget(GadgetDefinition gadgetDefinition, int countToAdd = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countToAdd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_CanAddGadget_Public_Boolean_GadgetDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00115464 File Offset: 0x00113664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51349, XrefRangeEnd = 51357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanPlaceGadget(Gadget gadget, GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_CanPlaceGadget_Public_Boolean_Gadget_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x001154C4 File Offset: 0x001136C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51365, RefRangeEnd = 51368, XrefRangeStart = 51357, XrefRangeEnd = 51365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDirector.PlacementError GetPlacementError(Gadget gadget, GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetPlacementError_Public_PlacementError_Gadget_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDirector.PlacementError>(intPtr3) : null;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00115528 File Offset: 0x00113728
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 51390, RefRangeEnd = 51396, XrefRangeStart = 51368, XrefRangeEnd = 51390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject InstantiateGadget(GameObject original, SceneGroup sceneGroup, Vector3 position, Quaternion rotation, bool spawnImmediate = true, bool isPrePlaced = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(original);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnImmediate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_InstantiateGadget_Public_Static_GameObject_GameObject_SceneGroup_Vector3_Quaternion_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x001155B8 File Offset: 0x001137B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51407, RefRangeEnd = 51408, XrefRangeStart = 51396, XrefRangeEnd = 51407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject InstantiateGadgetFromModel(GadgetModel gadgetModel)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_InstantiateGadgetFromModel_Public_Static_GameObject_GadgetModel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x001155FC File Offset: 0x001137FC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 51423, RefRangeEnd = 51430, XrefRangeStart = 51408, XrefRangeEnd = 51423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsStorable(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_IsStorable_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0011564C File Offset: 0x0011384C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 51433, RefRangeEnd = 51438, XrefRangeStart = 51430, XrefRangeEnd = 51433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetOwnableCountLimit(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetOwnableCountLimit_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0011569C File Offset: 0x0011389C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 51461, RefRangeEnd = 51466, XrefRangeStart = 51438, XrefRangeEnd = 51461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRefinerySpaceAvailable(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetRefinerySpaceAvailable_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x001156EC File Offset: 0x001138EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51467, RefRangeEnd = 51469, XrefRangeStart = 51466, XrefRangeEnd = 51467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasRefinerySpaceAvailable(IdentifiableType id, int count = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HasRefinerySpaceAvailable_Public_Boolean_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x00115748 File Offset: 0x00113948
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51471, RefRangeEnd = 51474, XrefRangeStart = 51469, XrefRangeEnd = 51471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddItem(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00115798 File Offset: 0x00113998
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 51476, RefRangeEnd = 51481, XrefRangeStart = 51474, XrefRangeEnd = 51476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddItem(IdentifiableType id, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Int32_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x001157F4 File Offset: 0x001139F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51483, RefRangeEnd = 51485, XrefRangeStart = 51481, XrefRangeEnd = 51483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddItem(IdentifiableType id, int count, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Int32_IdentifiableType_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00115860 File Offset: 0x00113A60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51512, RefRangeEnd = 51515, XrefRangeStart = 51485, XrefRangeEnd = 51512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddItem([In] ref GadgetDirector.AddItemOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(options));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_AddItem_Public_Int32_byref_AddItemOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x001158B4 File Offset: 0x00113AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51526, RefRangeEnd = 51527, XrefRangeStart = 51515, XrefRangeEnd = 51526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasItem(List<IdentCostEntry> costs, int countMultiplier = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(costs);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countMultiplier;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_HasItem_Public_Boolean_List_1_IdentCostEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00115910 File Offset: 0x00113B10
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 51532, RefRangeEnd = 51553, XrefRangeStart = 51527, XrefRangeEnd = 51532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetItemCount(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetItemCount_Public_Virtual_Final_New_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00115960 File Offset: 0x00113B60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51566, RefRangeEnd = 51567, XrefRangeStart = 51553, XrefRangeEnd = 51566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTotalGadgets(GadgetDefinition id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetTotalGadgets_Public_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x001159B0 File Offset: 0x00113BB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51590, RefRangeEnd = 51593, XrefRangeStart = 51567, XrefRangeEnd = 51590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryToSpendItems(List<IdentCostEntry> costs, int countMultiplier = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(costs);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countMultiplier;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_TryToSpendItems_Public_Boolean_List_1_IdentCostEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00115A0C File Offset: 0x00113C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51593, XrefRangeEnd = 51605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackSessionRefined(IdentifiableType id, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_TrackSessionRefined_Private_Void_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00115A5C File Offset: 0x00113C5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 51614, RefRangeEnd = 51618, XrefRangeStart = 51605, XrefRangeEnd = 51614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPlacedCount(List<GadgetDefinition> gadgetCountDefs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetCountDefs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetPlacedCount_Public_Int32_List_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00115AAC File Offset: 0x00113CAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51622, RefRangeEnd = 51623, XrefRangeStart = 51618, XrefRangeEnd = 51622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPlacedCount(GadgetDefinition gadgetCountDef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetCountDef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetPlacedCount_Public_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x00115AFC File Offset: 0x00113CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51631, RefRangeEnd = 51632, XrefRangeStart = 51623, XrefRangeEnd = 51631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGadgetPickedUp(GadgetDefinition gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_OnGadgetPickedUp_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x00115B40 File Offset: 0x00113D40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51633, RefRangeEnd = 51635, XrefRangeStart = 51632, XrefRangeEnd = 51633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGadgetStored(GadgetDefinition gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_OnGadgetStored_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x00115B84 File Offset: 0x00113D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51635, XrefRangeEnd = 51637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGadgetVariantToggled(GadgetDefinition gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_OnGadgetVariantToggled_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x00115BC8 File Offset: 0x00113DC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51641, RefRangeEnd = 51642, XrefRangeStart = 51637, XrefRangeEnd = 51641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PutAwayHeldGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_PutAwayHeldGadget_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x00115BFC File Offset: 0x00113DFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51658, RefRangeEnd = 51660, XrefRangeStart = 51642, XrefRangeEnd = 51658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDirector.TargetGadgetInfo GetTargetGadgetInfo(GadgetDefinition gadgetDefinition, bool includeCount, bool isInRanch, Nullable<DroneType> droneType = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInRanch;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(droneType));
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_GetTargetGadgetInfo_Public_TargetGadgetInfo_GadgetDefinition_Boolean_Boolean_Nullable_1_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new GadgetDirector.TargetGadgetInfo(pointer);
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x00115C78 File Offset: 0x00113E78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 51660, RefRangeEnd = 51662, XrefRangeStart = 51660, XrefRangeEnd = 51660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GadgetDirector.TargetGadgetInfo MakeEmptyTargetGadgetInfo()
		{
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_MakeEmptyTargetGadgetInfo_Public_Static_TargetGadgetInfo_0, 0, (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new GadgetDirector.TargetGadgetInfo(pointer);
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x00115CA4 File Offset: 0x00113EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51662, XrefRangeEnd = 51664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDecor(IdentifiableType gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_IsDecor_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00115CF4 File Offset: 0x00113EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51664, XrefRangeEnd = 51665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReportScienceResourceRecordsToAnalytics()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_ReportScienceResourceRecordsToAnalytics_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00115D28 File Offset: 0x00113F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 51694, RefRangeEnd = 51695, XrefRangeStart = 51665, XrefRangeEnd = 51694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendRefineryAddedPlayFabAnalyticsEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_SendRefineryAddedPlayFabAnalyticsEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x00115D5C File Offset: 0x00113F5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51695, XrefRangeEnd = 51704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendGadgetUnlockedPlayFabAnalyticsEvent(string gadgetName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gadgetName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_SendGadgetUnlockedPlayFabAnalyticsEvent_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00115DA0 File Offset: 0x00113FA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 51713, RefRangeEnd = 51716, XrefRangeStart = 51704, XrefRangeEnd = 51713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendGadgetInteractedAnalyticsEvent(string gadgetName, Vector3 gadgetPosition, Vector3 gadgetRotation, bool activated)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gadgetName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetRotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activated;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr_SendGadgetInteractedAnalyticsEvent_Public_Void_String_Vector3_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x00115E0C File Offset: 0x0011400C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 51716, XrefRangeEnd = 51759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0000AF38 File Offset: 0x00009138
		public GadgetDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x00115E48 File Offset: 0x00114048
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0000AF41 File Offset: 0x00009141
		public unsafe static int REFINERY_MAX
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetDirector.NativeFieldInfoPtr_REFINERY_MAX, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetDirector.NativeFieldInfoPtr_REFINERY_MAX, (void*)(&value));
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x00115E64 File Offset: 0x00114064
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0000AF4F File Offset: 0x0000914F
		public unsafe Action TargetedOrSelectedGadgetChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_TargetedOrSelectedGadgetChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_TargetedOrSelectedGadgetChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x00115E94 File Offset: 0x00114094
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x0000AF6E File Offset: 0x0000916E
		public unsafe Action<Nullable<bool>> TargetedOrSelectedGadgetInRanchChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_TargetedOrSelectedGadgetInRanchChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Nullable<bool>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_TargetedOrSelectedGadgetInRanchChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x00115EC4 File Offset: 0x001140C4
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0000AF8D File Offset: 0x0000918D
		public unsafe GameObject _waitForChargeupPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__waitForChargeupPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__waitForChargeupPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x00115EF4 File Offset: 0x001140F4
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x0000AFAC File Offset: 0x000091AC
		public unsafe IdentifiableTypeGroup _refineryTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__refineryTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__refineryTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x00115F24 File Offset: 0x00114124
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x0000AFCB File Offset: 0x000091CB
		public unsafe List<IdentifiableTypeGroup> _storableTypeGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__storableTypeGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableTypeGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__storableTypeGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x00115F54 File Offset: 0x00114154
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x0000AFEA File Offset: 0x000091EA
		public unsafe List<IdentifiableType> _storeBlockList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__storeBlockList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__storeBlockList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x00115F84 File Offset: 0x00114184
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0000B009 File Offset: 0x00009209
		public unsafe SECTR_AudioCue _cooldownCompleteCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__cooldownCompleteCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__cooldownCompleteCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x00115FB4 File Offset: 0x001141B4
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0000B028 File Offset: 0x00009228
		public unsafe IdentifiableEventProducer OnRefinedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_OnRefinedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_OnRefinedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x00115FE4 File Offset: 0x001141E4
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0000B047 File Offset: 0x00009247
		public unsafe GadgetUIManager _uiManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__uiManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetUIManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__uiManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x00116014 File Offset: 0x00114214
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0000B066 File Offset: 0x00009266
		public unsafe GadgetEventProducer _blueprintObtainedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__blueprintObtainedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__blueprintObtainedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x00116044 File Offset: 0x00114244
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x0000B085 File Offset: 0x00009285
		public unsafe GadgetEventProducer _gadgetObtainedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetObtainedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetObtainedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x00116074 File Offset: 0x00114274
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x0000B0A4 File Offset: 0x000092A4
		public unsafe IdentifiableTypeGroup _gadgetsGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetsGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetsGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x001160A4 File Offset: 0x001142A4
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0000B0C3 File Offset: 0x000092C3
		public unsafe IdentifiableTypeGroup _gadgetVariantsGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetVariantsGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetVariantsGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x001160D4 File Offset: 0x001142D4
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0000B0E2 File Offset: 0x000092E2
		public unsafe IdentifiableTypeGroup _gadgetDecorGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetDecorGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetDecorGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00116104 File Offset: 0x00114304
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0000B101 File Offset: 0x00009301
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x00116134 File Offset: 0x00114334
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x0000B120 File Offset: 0x00009320
		public unsafe PopupDirector _popupDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__popupDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PopupDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__popupDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x00116164 File Offset: 0x00114364
		// (set) Token: 0x06001196 RID: 4502 RVA: 0x0000B13F File Offset: 0x0000933F
		public unsafe TutorialDirector _tutorialDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__tutorialDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__tutorialDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x00116194 File Offset: 0x00114394
		// (set) Token: 0x06001198 RID: 4504 RVA: 0x0000B15E File Offset: 0x0000935E
		public unsafe Gadget _lastWatchedGadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__lastWatchedGadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__lastWatchedGadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x001161C4 File Offset: 0x001143C4
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x0000B17D File Offset: 0x0000937D
		public unsafe GadgetsModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x001161F4 File Offset: 0x001143F4
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x0000B19C File Offset: 0x0000939C
		public Nullable<bool> _isTargetedOrSelectedGadgetInRanch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__isTargetedOrSelectedGadgetInRanch);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__isTargetedOrSelectedGadgetInRanch), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x00116224 File Offset: 0x00114424
		// (set) Token: 0x0600119E RID: 4510 RVA: 0x0000B1CA File Offset: 0x000093CA
		public unsafe bool _isTargetingPlaceholder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__isTargetingPlaceholder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__isTargetingPlaceholder)) = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x0011624C File Offset: 0x0011444C
		// (set) Token: 0x060011A0 RID: 4512 RVA: 0x0000B1E5 File Offset: 0x000093E5
		public unsafe static Gadget _ActiveGadget_k__BackingField
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GadgetDirector.NativeFieldInfoPtr__ActiveGadget_k__BackingField, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetDirector.NativeFieldInfoPtr__ActiveGadget_k__BackingField, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00116274 File Offset: 0x00114474
		// (set) Token: 0x060011A2 RID: 4514 RVA: 0x0000B1F7 File Offset: 0x000093F7
		public unsafe ObservableValue<GadgetDefinition> _SelectedSlottedGadget_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__SelectedSlottedGadget_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__SelectedSlottedGadget_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x001162A4 File Offset: 0x001144A4
		// (set) Token: 0x060011A4 RID: 4516 RVA: 0x0000B216 File Offset: 0x00009416
		public unsafe ObservableValue<Gadget> _TargetedGadget_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__TargetedGadget_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<Gadget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__TargetedGadget_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x001162D4 File Offset: 0x001144D4
		// (set) Token: 0x060011A6 RID: 4518 RVA: 0x0000B235 File Offset: 0x00009435
		public unsafe ObservableValue<bool> _CanPlaceSelectedGadget_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__CanPlaceSelectedGadget_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__CanPlaceSelectedGadget_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x00116304 File Offset: 0x00114504
		// (set) Token: 0x060011A8 RID: 4520 RVA: 0x0000B254 File Offset: 0x00009454
		public unsafe IMusicInstance _CurrentGadgetMusic_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__CurrentGadgetMusic_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMusicInstance>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__CurrentGadgetMusic_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x00116334 File Offset: 0x00114534
		// (set) Token: 0x060011AA RID: 4522 RVA: 0x0000B273 File Offset: 0x00009473
		public unsafe GadgetMusicPlayer _CurrentGadgetMusicPlayer_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__CurrentGadgetMusicPlayer_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetMusicPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__CurrentGadgetMusicPlayer_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x00116364 File Offset: 0x00114564
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x0000B292 File Offset: 0x00009492
		public unsafe GadgetDirector.BlueprintObtainedDelegate BlueprintObtained
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_BlueprintObtained);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector.BlueprintObtainedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr_BlueprintObtained), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x00116394 File Offset: 0x00114594
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x0000B2B1 File Offset: 0x000094B1
		public unsafe Dictionary<IdentifiableType, int> _sessionRefinedCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__sessionRefinedCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__sessionRefinedCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x001163C4 File Offset: 0x001145C4
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0000B2D0 File Offset: 0x000094D0
		public unsafe Dictionary<GadgetDefinition, List<GadgetDefinition>> _gadgetVariantMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetVariantMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GadgetDefinition, List<GadgetDefinition>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.NativeFieldInfoPtr__gadgetVariantMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeFieldInfoPtr_REFINERY_MAX;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeFieldInfoPtr_TargetedOrSelectedGadgetChanged;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeFieldInfoPtr_TargetedOrSelectedGadgetInRanchChanged;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeFieldInfoPtr__waitForChargeupPrefab;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeFieldInfoPtr__refineryTypeGroup;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeFieldInfoPtr__storableTypeGroups;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeFieldInfoPtr__storeBlockList;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeFieldInfoPtr__cooldownCompleteCue;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeFieldInfoPtr_OnRefinedEvent;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeFieldInfoPtr__uiManager;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeFieldInfoPtr__blueprintObtainedEvent;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeFieldInfoPtr__gadgetObtainedEvent;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeFieldInfoPtr__gadgetsGroup;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeFieldInfoPtr__gadgetVariantsGroup;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDecorGroup;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeFieldInfoPtr__popupDir;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeFieldInfoPtr__tutorialDir;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeFieldInfoPtr__lastWatchedGadget;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeFieldInfoPtr__isTargetedOrSelectedGadgetInRanch;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeFieldInfoPtr__isTargetingPlaceholder;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeFieldInfoPtr__ActiveGadget_k__BackingField;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeFieldInfoPtr__SelectedSlottedGadget_k__BackingField;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeFieldInfoPtr__TargetedGadget_k__BackingField;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeFieldInfoPtr__CanPlaceSelectedGadget_k__BackingField;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeFieldInfoPtr__CurrentGadgetMusic_k__BackingField;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeFieldInfoPtr__CurrentGadgetMusicPlayer_k__BackingField;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeFieldInfoPtr_BlueprintObtained;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeFieldInfoPtr__sessionRefinedCount;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeFieldInfoPtr__gadgetVariantMap;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_add_TargetedOrSelectedGadgetChanged_Public_add_Void_Action_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_remove_TargetedOrSelectedGadgetChanged_Public_rem_Void_Action_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_add_TargetedOrSelectedGadgetInRanchChanged_Public_add_Void_Action_1_Nullable_1_Boolean_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_remove_TargetedOrSelectedGadgetInRanchChanged_Public_rem_Void_Action_1_Nullable_1_Boolean_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_get_ActiveGadget_Public_Static_get_Gadget_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_set_ActiveGadget_Private_Static_set_Void_Gadget_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedSlottedGadget_Public_get_ObservableValue_1_GadgetDefinition_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_set_SelectedSlottedGadget_Private_set_Void_ObservableValue_1_GadgetDefinition_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetedGadget_Public_get_ObservableValue_1_Gadget_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr_get_CanPlaceSelectedGadget_Public_get_ObservableValue_1_Boolean_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTargetingPlaceholder_Public_get_Boolean_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTargetedOrSelectedGadgetInRanch_Public_get_Nullable_1_Boolean_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentGadgetMusic_Public_get_IMusicInstance_0;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentGadgetMusic_Public_set_Void_IMusicInstance_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentGadgetMusicPlayer_Public_get_GadgetMusicPlayer_0;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentGadgetMusicPlayer_Public_set_Void_GadgetMusicPlayer_0;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr_get_WaitForChargeupPrefab_Public_get_GameObject_0;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeMethodInfoPtr_get_CooldownCompleteCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_get_UIManager_Public_get_GadgetUIManager_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_get_RefineryTypeGroup_Public_get_IdentifiableTypeGroup_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr_GetAllGadgets_Public_IEnumerable_1_IdentifiableType_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_TrySetWatchedGadget_Private_Boolean_Gadget_Boolean_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_SetTargetGadget_Public_Void_Gadget_Gadget_Boolean_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_HandleWatchedGadgetInRanchChanged_Private_Void_Boolean_Boolean_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_InitForLevel_Public_Void_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetsModel_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetsModel_0;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeMethodInfoPtr_HandleSlotValueChanged_Private_Void_Int32_GadgetDefinition_GadgetDefinition_0;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeMethodInfoPtr_HandleSelectedGadgetSlotChanged_Private_Void_Int32_Int32_0;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSelectedGadget_Private_Void_0;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeMethodInfoPtr_GetVariantsForGadget_Public_IEnumerable_1_GadgetDefinition_GadgetDefinition_Boolean_0;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableVariantsForGadget_Public_IEnumerable_1_GadgetDefinition_GadgetDefinition_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_HasVariantsForGadget_Public_Boolean_GadgetDefinition_Boolean_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_CheckGordoSnares_Public_Static_Void_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr_AddBlueprint_Public_Boolean_GadgetDefinition_Boolean_0;

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeMethodInfoPtr_IsBlueprintUnlocked_Public_Boolean_GadgetDefinition_0;

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeMethodInfoPtr_HasBlueprint_Public_Boolean_GadgetDefinition_0;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeMethodInfoPtr_CanAddGadget_Public_Boolean_GadgetDefinition_Int32_0;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeMethodInfoPtr_CanPlaceGadget_Public_Boolean_Gadget_GadgetDefinition_0;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeMethodInfoPtr_GetPlacementError_Public_PlacementError_Gadget_GadgetDefinition_0;

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateGadget_Public_Static_GameObject_GameObject_SceneGroup_Vector3_Quaternion_Boolean_Boolean_0;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateGadgetFromModel_Public_Static_GameObject_GadgetModel_0;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeMethodInfoPtr_IsStorable_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeMethodInfoPtr_GetOwnableCountLimit_Public_Int32_IdentifiableType_0;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeMethodInfoPtr_GetRefinerySpaceAvailable_Public_Int32_IdentifiableType_0;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeMethodInfoPtr_HasRefinerySpaceAvailable_Public_Boolean_IdentifiableType_Int32_0;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Public_Int32_IdentifiableType_Int32_0;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Public_Int32_IdentifiableType_Int32_Boolean_0;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Public_Int32_byref_AddItemOptions_0;

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeMethodInfoPtr_HasItem_Public_Boolean_List_1_IdentCostEntry_Int32_0;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr_GetItemCount_Public_Virtual_Final_New_Int32_IdentifiableType_0;

		// Token: 0x04000B20 RID: 2848
		private static readonly IntPtr NativeMethodInfoPtr_GetTotalGadgets_Public_Int32_GadgetDefinition_0;

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeMethodInfoPtr_TryToSpendItems_Public_Boolean_List_1_IdentCostEntry_Int32_0;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_TrackSessionRefined_Private_Void_IdentifiableType_Int32_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_GetPlacedCount_Public_Int32_List_1_GadgetDefinition_0;

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeMethodInfoPtr_GetPlacedCount_Public_Int32_GadgetDefinition_0;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetPickedUp_Public_Void_GadgetDefinition_0;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetStored_Public_Void_GadgetDefinition_0;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetVariantToggled_Public_Void_GadgetDefinition_0;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeMethodInfoPtr_PutAwayHeldGadget_Public_Void_0;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGadgetInfo_Public_TargetGadgetInfo_GadgetDefinition_Boolean_Boolean_Nullable_1_DroneType_0;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeMethodInfoPtr_MakeEmptyTargetGadgetInfo_Public_Static_TargetGadgetInfo_0;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeMethodInfoPtr_IsDecor_Public_Boolean_IdentifiableType_0;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeMethodInfoPtr_ReportScienceResourceRecordsToAnalytics_Private_Void_0;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeMethodInfoPtr_SendRefineryAddedPlayFabAnalyticsEvent_Private_Void_0;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr_SendGadgetUnlockedPlayFabAnalyticsEvent_Private_Void_String_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_SendGadgetInteractedAnalyticsEvent_Public_Void_String_Vector3_Vector3_Boolean_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F65 RID: 3941
		public sealed class BlueprintObtainedDelegate : MulticastDelegate
		{
			// Token: 0x060140CB RID: 82123 RVA: 0x004E6C10 File Offset: 0x004E4E10
			// Note: this type is marked as 'beforefieldinit'.
			static BlueprintObtainedDelegate()
			{
				Il2CppClassPointerStore<GadgetDirector.BlueprintObtainedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "BlueprintObtainedDelegate");
				GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.BlueprintObtainedDelegate>.NativeClassPtr, 100665288);
				GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.BlueprintObtainedDelegate>.NativeClassPtr, 100665289);
				GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GadgetDefinition_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.BlueprintObtainedDelegate>.NativeClassPtr, 100665290);
				GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.BlueprintObtainedDelegate>.NativeClassPtr, 100665291);
			}

			// Token: 0x060140CC RID: 82124 RVA: 0x004E6C84 File Offset: 0x004E4E84
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47076, XrefRangeEnd = 47356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BlueprintObtainedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.BlueprintObtainedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060140CD RID: 82125 RVA: 0x004E6CE0 File Offset: 0x004E4EE0
			[CallerCount(0)]
			public unsafe void Invoke(GadgetDefinition blueprint)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060140CE RID: 82126 RVA: 0x004E6D24 File Offset: 0x004E4F24
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(GadgetDefinition blueprint, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GadgetDefinition_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060140CF RID: 82127 RVA: 0x004E6D98 File Offset: 0x004E4F98
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.BlueprintObtainedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060140D0 RID: 82128 RVA: 0x000AC9C0 File Offset: 0x000AABC0
			public BlueprintObtainedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060140D1 RID: 82129 RVA: 0x000AC9C9 File Offset: 0x000AABC9
			public static implicit operator GadgetDirector.BlueprintObtainedDelegate(Action<GadgetDefinition> A_0)
			{
				return DelegateSupport.ConvertDelegate<GadgetDirector.BlueprintObtainedDelegate>(A_0);
			}

			// Token: 0x060140D2 RID: 82130 RVA: 0x000AC9D1 File Offset: 0x000AABD1
			public static GadgetDirector.BlueprintObtainedDelegate operator +(GadgetDirector.BlueprintObtainedDelegate A_0, GadgetDirector.BlueprintObtainedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GadgetDirector.BlueprintObtainedDelegate>();
			}

			// Token: 0x060140D3 RID: 82131 RVA: 0x000AC9DF File Offset: 0x000AABDF
			public static GadgetDirector.BlueprintObtainedDelegate operator -(GadgetDirector.BlueprintObtainedDelegate A_0, GadgetDirector.BlueprintObtainedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<GadgetDirector.BlueprintObtainedDelegate>();
				}
				return result;
			}

			// Token: 0x0400CF22 RID: 53026
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400CF23 RID: 53027
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GadgetDefinition_0;

			// Token: 0x0400CF24 RID: 53028
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GadgetDefinition_AsyncCallback_Object_0;

			// Token: 0x0400CF25 RID: 53029
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000F66 RID: 3942
		public sealed class AddItemOptions : ValueType
		{
			// Token: 0x060140D4 RID: 82132 RVA: 0x004E6DDC File Offset: 0x004E4FDC
			// Note: this type is marked as 'beforefieldinit'.
			static AddItemOptions()
			{
				Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "AddItemOptions");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr);
				GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr, "Item");
				GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr, "Count");
				GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr, "Overflow");
				GadgetDirector.AddItemOptions.NativeFieldInfoPtr_ShowPediaUnlockNotification = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr, "ShowPediaUnlockNotification");
				GadgetDirector.AddItemOptions.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr, 100665292);
			}

			// Token: 0x060140D5 RID: 82133 RVA: 0x004E6E6C File Offset: 0x004E506C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50899, XrefRangeEnd = 50900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AddItemOptions(IdentifiableType item) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.AddItemOptions.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060140D6 RID: 82134 RVA: 0x000AC9F0 File Offset: 0x000AABF0
			public AddItemOptions(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060140D7 RID: 82135 RVA: 0x000AC9F9 File Offset: 0x000AABF9
			public AddItemOptions() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.AddItemOptions>.NativeClassPtr))
			{
			}

			// Token: 0x170067B7 RID: 26551
			// (get) Token: 0x060140D8 RID: 82136 RVA: 0x004E6EBC File Offset: 0x004E50BC
			// (set) Token: 0x060140D9 RID: 82137 RVA: 0x000ACA0B File Offset: 0x000AAC0B
			public unsafe IdentifiableType Item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067B8 RID: 26552
			// (get) Token: 0x060140DA RID: 82138 RVA: 0x004E6EEC File Offset: 0x004E50EC
			// (set) Token: 0x060140DB RID: 82139 RVA: 0x000ACA2A File Offset: 0x000AAC2A
			public unsafe int Count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Count)) = value;
				}
			}

			// Token: 0x170067B9 RID: 26553
			// (get) Token: 0x060140DC RID: 82140 RVA: 0x004E6F14 File Offset: 0x004E5114
			// (set) Token: 0x060140DD RID: 82141 RVA: 0x000ACA45 File Offset: 0x000AAC45
			public unsafe bool Overflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Overflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_Overflow)) = value;
				}
			}

			// Token: 0x170067BA RID: 26554
			// (get) Token: 0x060140DE RID: 82142 RVA: 0x004E6F3C File Offset: 0x004E513C
			// (set) Token: 0x060140DF RID: 82143 RVA: 0x000ACA60 File Offset: 0x000AAC60
			public unsafe bool ShowPediaUnlockNotification
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_ShowPediaUnlockNotification);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.AddItemOptions.NativeFieldInfoPtr_ShowPediaUnlockNotification)) = value;
				}
			}

			// Token: 0x0400CF26 RID: 53030
			private static readonly IntPtr NativeFieldInfoPtr_Item;

			// Token: 0x0400CF27 RID: 53031
			private static readonly IntPtr NativeFieldInfoPtr_Count;

			// Token: 0x0400CF28 RID: 53032
			private static readonly IntPtr NativeFieldInfoPtr_Overflow;

			// Token: 0x0400CF29 RID: 53033
			private static readonly IntPtr NativeFieldInfoPtr_ShowPediaUnlockNotification;

			// Token: 0x0400CF2A RID: 53034
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_0;
		}

		// Token: 0x02000F67 RID: 3943
		public sealed class TargetGadgetInfo : ValueType
		{
			// Token: 0x060140E0 RID: 82144 RVA: 0x004E6F64 File Offset: 0x004E5164
			// Note: this type is marked as 'beforefieldinit'.
			static TargetGadgetInfo()
			{
				Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "TargetGadgetInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr);
				GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr, "DisplayName");
				GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_SubName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr, "SubName");
				GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_Icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr, "Icon");
				GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_ItemCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr, "ItemCount");
				GadgetDirector.TargetGadgetInfo.NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr, 100665293);
			}

			// Token: 0x170067BF RID: 26559
			// (get) Token: 0x060140E1 RID: 82145 RVA: 0x004E6FF4 File Offset: 0x004E51F4
			public unsafe bool IsValid
			{
				[CallerCount(13)]
				[CachedScanResults(RefRangeStart = 50900, RefRangeEnd = 50913, XrefRangeStart = 50900, XrefRangeEnd = 50900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.TargetGadgetInfo.NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060140E2 RID: 82146 RVA: 0x000ACA7B File Offset: 0x000AAC7B
			public TargetGadgetInfo(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060140E3 RID: 82147 RVA: 0x000ACA84 File Offset: 0x000AAC84
			public TargetGadgetInfo() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.TargetGadgetInfo>.NativeClassPtr))
			{
			}

			// Token: 0x170067BB RID: 26555
			// (get) Token: 0x060140E4 RID: 82148 RVA: 0x004E7038 File Offset: 0x004E5238
			// (set) Token: 0x060140E5 RID: 82149 RVA: 0x000ACA96 File Offset: 0x000AAC96
			public unsafe LocalizedString DisplayName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_DisplayName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_DisplayName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067BC RID: 26556
			// (get) Token: 0x060140E6 RID: 82150 RVA: 0x004E7068 File Offset: 0x004E5268
			// (set) Token: 0x060140E7 RID: 82151 RVA: 0x000ACAB5 File Offset: 0x000AACB5
			public unsafe LocalizedString SubName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_SubName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_SubName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067BD RID: 26557
			// (get) Token: 0x060140E8 RID: 82152 RVA: 0x004E7098 File Offset: 0x004E5298
			// (set) Token: 0x060140E9 RID: 82153 RVA: 0x000ACAD4 File Offset: 0x000AACD4
			public unsafe Sprite Icon
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_Icon);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_Icon), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067BE RID: 26558
			// (get) Token: 0x060140EA RID: 82154 RVA: 0x004E70C8 File Offset: 0x004E52C8
			// (set) Token: 0x060140EB RID: 82155 RVA: 0x000ACAF3 File Offset: 0x000AACF3
			public unsafe int ItemCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_ItemCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.TargetGadgetInfo.NativeFieldInfoPtr_ItemCount)) = value;
				}
			}

			// Token: 0x0400CF2B RID: 53035
			private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

			// Token: 0x0400CF2C RID: 53036
			private static readonly IntPtr NativeFieldInfoPtr_SubName;

			// Token: 0x0400CF2D RID: 53037
			private static readonly IntPtr NativeFieldInfoPtr_Icon;

			// Token: 0x0400CF2E RID: 53038
			private static readonly IntPtr NativeFieldInfoPtr_ItemCount;

			// Token: 0x0400CF2F RID: 53039
			private static readonly IntPtr NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0;
		}

		// Token: 0x02000F68 RID: 3944
		public class PlacementError : Il2CppSystem.Object
		{
			// Token: 0x060140EC RID: 82156 RVA: 0x004E70F0 File Offset: 0x004E52F0
			// Note: this type is marked as 'beforefieldinit'.
			static PlacementError()
			{
				Il2CppClassPointerStore<GadgetDirector.PlacementError>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "PlacementError");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector.PlacementError>.NativeClassPtr);
				GadgetDirector.PlacementError.NativeFieldInfoPtr_Message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.PlacementError>.NativeClassPtr, "Message");
				GadgetDirector.PlacementError.NativeFieldInfoPtr_Button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.PlacementError>.NativeClassPtr, "Button");
				GadgetDirector.PlacementError.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.PlacementError>.NativeClassPtr, 100665294);
			}

			// Token: 0x060140ED RID: 82157 RVA: 0x004E7158 File Offset: 0x004E5358
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacementError() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.PlacementError>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.PlacementError.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060140EE RID: 82158 RVA: 0x000ACB0E File Offset: 0x000AAD0E
			public PlacementError(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067C0 RID: 26560
			// (get) Token: 0x060140EF RID: 82159 RVA: 0x004E7194 File Offset: 0x004E5394
			// (set) Token: 0x060140F0 RID: 82160 RVA: 0x000ACB17 File Offset: 0x000AAD17
			public unsafe LocalizedString Message
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.PlacementError.NativeFieldInfoPtr_Message);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.PlacementError.NativeFieldInfoPtr_Message), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067C1 RID: 26561
			// (get) Token: 0x060140F1 RID: 82161 RVA: 0x004E71C4 File Offset: 0x004E53C4
			// (set) Token: 0x060140F2 RID: 82162 RVA: 0x000ACB36 File Offset: 0x000AAD36
			public unsafe LocalizedString Button
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.PlacementError.NativeFieldInfoPtr_Button);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.PlacementError.NativeFieldInfoPtr_Button), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CF30 RID: 53040
			private static readonly IntPtr NativeFieldInfoPtr_Message;

			// Token: 0x0400CF31 RID: 53041
			private static readonly IntPtr NativeFieldInfoPtr_Button;

			// Token: 0x0400CF32 RID: 53042
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000F69 RID: 3945
		[ObfuscatedName("GadgetDirector+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060140F3 RID: 82163 RVA: 0x004E71F4 File Offset: 0x004E53F4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr);
				GadgetDirector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr, "<>9");
				GadgetDirector.__c.NativeFieldInfoPtr___9__67_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr, "<>9__67_1");
				GadgetDirector.__c.NativeFieldInfoPtr___9__81_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr, "<>9__81_0");
				GadgetDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr, 100665296);
				GadgetDirector.__c.NativeMethodInfoPtr__Awake_b__67_1_Internal_GadgetDefinition_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr, 100665297);
				GadgetDirector.__c.NativeMethodInfoPtr__GetAvailableVariantsForGadget_b__81_0_Internal_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr, 100665298);
			}

			// Token: 0x060140F4 RID: 82164 RVA: 0x004E7298 File Offset: 0x004E5498
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060140F5 RID: 82165 RVA: 0x004E72D4 File Offset: 0x004E54D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50913, XrefRangeEnd = 50914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GadgetDefinition _Awake_b__67_1(IdentifiableType type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c.NativeMethodInfoPtr__Awake_b__67_1_Internal_GadgetDefinition_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
			}

			// Token: 0x060140F6 RID: 82166 RVA: 0x004E7324 File Offset: 0x004E5524
			[CallerCount(0)]
			public unsafe bool _GetAvailableVariantsForGadget_b__81_0(GadgetDefinition variant)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variant);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c.NativeMethodInfoPtr__GetAvailableVariantsForGadget_b__81_0_Internal_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060140F7 RID: 82167 RVA: 0x000ACB55 File Offset: 0x000AAD55
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067C2 RID: 26562
			// (get) Token: 0x060140F8 RID: 82168 RVA: 0x004E7374 File Offset: 0x004E5574
			// (set) Token: 0x060140F9 RID: 82169 RVA: 0x000ACB5E File Offset: 0x000AAD5E
			public unsafe static GadgetDirector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetDirector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetDirector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067C3 RID: 26563
			// (get) Token: 0x060140FA RID: 82170 RVA: 0x004E739C File Offset: 0x004E559C
			// (set) Token: 0x060140FB RID: 82171 RVA: 0x000ACB70 File Offset: 0x000AAD70
			public unsafe static Func<IdentifiableType, GadgetDefinition> __9__67_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetDirector.__c.NativeFieldInfoPtr___9__67_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IdentifiableType, GadgetDefinition>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetDirector.__c.NativeFieldInfoPtr___9__67_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067C4 RID: 26564
			// (get) Token: 0x060140FC RID: 82172 RVA: 0x004E73C4 File Offset: 0x004E55C4
			// (set) Token: 0x060140FD RID: 82173 RVA: 0x000ACB82 File Offset: 0x000AAD82
			public unsafe static Func<GadgetDefinition, bool> __9__81_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetDirector.__c.NativeFieldInfoPtr___9__81_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GadgetDefinition, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetDirector.__c.NativeFieldInfoPtr___9__81_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CF33 RID: 53043
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400CF34 RID: 53044
			private static readonly IntPtr NativeFieldInfoPtr___9__67_1;

			// Token: 0x0400CF35 RID: 53045
			private static readonly IntPtr NativeFieldInfoPtr___9__81_0;

			// Token: 0x0400CF36 RID: 53046
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CF37 RID: 53047
			private static readonly IntPtr NativeMethodInfoPtr__Awake_b__67_1_Internal_GadgetDefinition_IdentifiableType_0;

			// Token: 0x0400CF38 RID: 53048
			private static readonly IntPtr NativeMethodInfoPtr__GetAvailableVariantsForGadget_b__81_0_Internal_Boolean_GadgetDefinition_0;
		}

		// Token: 0x02000F6A RID: 3946
		[ObfuscatedName("GadgetDirector+<>c__DisplayClass67_0")]
		public sealed class __c__DisplayClass67_0 : Il2CppSystem.Object
		{
			// Token: 0x060140FE RID: 82174 RVA: 0x004E73EC File Offset: 0x004E55EC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass67_0()
			{
				Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass67_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<>c__DisplayClass67_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass67_0>.NativeClassPtr);
				GadgetDirector.__c__DisplayClass67_0.NativeFieldInfoPtr_gadgetDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass67_0>.NativeClassPtr, "gadgetDefinition");
				GadgetDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass67_0>.NativeClassPtr, 100665299);
				GadgetDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__Awake_b__0_Internal_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass67_0>.NativeClassPtr, 100665300);
			}

			// Token: 0x060140FF RID: 82175 RVA: 0x004E7454 File Offset: 0x004E5654
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass67_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass67_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014100 RID: 82176 RVA: 0x004E7490 File Offset: 0x004E5690
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50914, XrefRangeEnd = 50920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Awake_b__0(IdentifiableType type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c__DisplayClass67_0.NativeMethodInfoPtr__Awake_b__0_Internal_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014101 RID: 82177 RVA: 0x000ACB94 File Offset: 0x000AAD94
			public __c__DisplayClass67_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067C5 RID: 26565
			// (get) Token: 0x06014102 RID: 82178 RVA: 0x004E74E0 File Offset: 0x004E56E0
			// (set) Token: 0x06014103 RID: 82179 RVA: 0x000ACB9D File Offset: 0x000AAD9D
			public unsafe GadgetDefinition gadgetDefinition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.__c__DisplayClass67_0.NativeFieldInfoPtr_gadgetDefinition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.__c__DisplayClass67_0.NativeFieldInfoPtr_gadgetDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CF39 RID: 53049
			private static readonly IntPtr NativeFieldInfoPtr_gadgetDefinition;

			// Token: 0x0400CF3A RID: 53050
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CF3B RID: 53051
			private static readonly IntPtr NativeMethodInfoPtr__Awake_b__0_Internal_Boolean_IdentifiableType_0;
		}

		// Token: 0x02000F6B RID: 3947
		[ObfuscatedName("GadgetDirector+<>c__DisplayClass93_0")]
		public sealed class __c__DisplayClass93_0 : Il2CppSystem.Object
		{
			// Token: 0x06014104 RID: 82180 RVA: 0x004E7510 File Offset: 0x004E5710
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass93_0()
			{
				Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass93_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDirector>.NativeClassPtr, "<>c__DisplayClass93_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass93_0>.NativeClassPtr);
				GadgetDirector.__c__DisplayClass93_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass93_0>.NativeClassPtr, "id");
				GadgetDirector.__c__DisplayClass93_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass93_0>.NativeClassPtr, 100665301);
				GadgetDirector.__c__DisplayClass93_0.NativeMethodInfoPtr__IsStorable_b__0_Internal_Boolean_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass93_0>.NativeClassPtr, 100665302);
			}

			// Token: 0x06014105 RID: 82181 RVA: 0x004E7578 File Offset: 0x004E5778
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass93_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDirector.__c__DisplayClass93_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c__DisplayClass93_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014106 RID: 82182 RVA: 0x004E75B4 File Offset: 0x004E57B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 50920, XrefRangeEnd = 50922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsStorable_b__0(IdentifiableTypeGroup group)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDirector.__c__DisplayClass93_0.NativeMethodInfoPtr__IsStorable_b__0_Internal_Boolean_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014107 RID: 82183 RVA: 0x000ACBBC File Offset: 0x000AADBC
			public __c__DisplayClass93_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067C6 RID: 26566
			// (get) Token: 0x06014108 RID: 82184 RVA: 0x004E7604 File Offset: 0x004E5804
			// (set) Token: 0x06014109 RID: 82185 RVA: 0x000ACBC5 File Offset: 0x000AADC5
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.__c__DisplayClass93_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDirector.__c__DisplayClass93_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CF3C RID: 53052
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400CF3D RID: 53053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CF3E RID: 53054
			private static readonly IntPtr NativeMethodInfoPtr__IsStorable_b__0_Internal_Boolean_IdentifiableTypeGroup_0;
		}
	}
}
