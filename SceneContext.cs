using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Analytics;
using Il2CppMonomiPark.SlimeRancher.CullingGroups;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.Labyrinth;
using Il2CppMonomiPark.SlimeRancher.Map;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using Il2CppMonomiPark.SlimeRancher.RecipePinning;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.Sanctuary;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.Script.UI.Pause;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppMonomiPark.SlimeRancher.Slime;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppMonomiPark.SlimeRancher.Weather;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppMonomiPark.SlimeRancher.World.Teleportation;
using Il2CppSystem;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000110 RID: 272
	public class SceneContext : SRSingleton<SceneContext>
	{
		// Token: 0x0600179B RID: 6043 RVA: 0x001286EC File Offset: 0x001268EC
		// Note: this type is marked as 'beforefieldinit'.
		static SceneContext()
		{
			Il2CppClassPointerStore<SceneContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SceneContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneContext>.NativeClassPtr);
			SceneContext.NativeFieldInfoPtr_beforeSceneContextLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "beforeSceneContextLoaded");
			SceneContext.NativeFieldInfoPtr_onSceneContextLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "onSceneContextLoaded");
			SceneContext.NativeFieldInfoPtr_onNextSceneContextAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "onNextSceneContextAwake");
			SceneContext.NativeFieldInfoPtr__PlayerState_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PlayerState>k__BackingField");
			SceneContext.NativeFieldInfoPtr__PlortEconomyDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PlortEconomyDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__PediaDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PediaDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__TutorialDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<TutorialDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__TimeDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<TimeDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__TimedEventDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<TimedEventDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__AmbianceDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<AmbianceDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__GadgetDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<GadgetDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__ShopDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<ShopDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__PopupDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PopupDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__TeleportNetwork_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<TeleportNetwork>k__BackingField");
			SceneContext.NativeFieldInfoPtr__SceneParticleDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<SceneParticleDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__ActorRegistry_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<ActorRegistry>k__BackingField");
			SceneContext.NativeFieldInfoPtr__RegionRegistry_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<RegionRegistry>k__BackingField");
			SceneContext.NativeFieldInfoPtr__GameModel_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<GameModel>k__BackingField");
			SceneContext.NativeFieldInfoPtr__PaletteDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PaletteDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__SpendableDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<SpendableDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__PauseMenuDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PauseMenuDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__SceneAnalyticsSender_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<SceneAnalyticsSender>k__BackingField");
			SceneContext.NativeFieldInfoPtr__SlimePlexerRaycastScheduler_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<SlimePlexerRaycastScheduler>k__BackingField");
			SceneContext.NativeFieldInfoPtr__ActiveActorTracker_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<ActiveActorTracker>k__BackingField");
			SceneContext.NativeFieldInfoPtr__FXDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<FXDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__PrismaDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PrismaDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__EnergyBeamDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<EnergyBeamDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__CullingGroupManager_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<CullingGroupManager>k__BackingField");
			SceneContext.NativeFieldInfoPtr__DroneDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<DroneDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__ExplorerDronePointDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<ExplorerDronePointDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__RadiantSlimeDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<RadiantSlimeDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__SanctuaryRoomDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<SanctuaryRoomDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__SanctuaryDirector_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<SanctuaryDirector>k__BackingField");
			SceneContext.NativeFieldInfoPtr__pinnedRecipeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "_pinnedRecipeDirector");
			SceneContext.NativeFieldInfoPtr_mapDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "mapDirector");
			SceneContext.NativeFieldInfoPtr_areaDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "areaDirector");
			SceneContext.NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "player");
			SceneContext.NativeFieldInfoPtr_OnPlayerUpdated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "OnPlayerUpdated");
			SceneContext.NativeFieldInfoPtr_sceneCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "sceneCamera");
			SceneContext.NativeFieldInfoPtr__PlayerZoneTracker_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<PlayerZoneTracker>k__BackingField");
			SceneContext.NativeFieldInfoPtr_fxPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "fxPool");
			SceneContext.NativeFieldInfoPtr_appearanceObjectPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "appearanceObjectPool");
			SceneContext.NativeFieldInfoPtr_SlimeAppearanceDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "SlimeAppearanceDirector");
			SceneContext.NativeFieldInfoPtr_eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "eventDirector");
			SceneContext.NativeFieldInfoPtr_zoneUnlockEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "zoneUnlockEvent");
			SceneContext.NativeFieldInfoPtr__vacVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "_vacVisible");
			SceneContext.NativeFieldInfoPtr__toggleVacVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "_toggleVacVisible");
			SceneContext.NativeFieldInfoPtr__hudVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "_hudVisible");
			SceneContext.NativeFieldInfoPtr__toggleHudVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "_toggleHudVisible");
			SceneContext.NativeFieldInfoPtr_onEarlySessionEnded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "onEarlySessionEnded");
			SceneContext.NativeFieldInfoPtr_onSessionEnded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "onSessionEnded");
			SceneContext.NativeFieldInfoPtr_onSessionStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "onSessionStarted");
			SceneContext.NativeFieldInfoPtr__WeatherRegistry_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<WeatherRegistry>k__BackingField");
			SceneContext.NativeFieldInfoPtr__LiquidRegistry_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "<LiquidRegistry>k__BackingField");
			SceneContext.NativeMethodInfoPtr_get_PlayerState_Public_get_PlayerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665961);
			SceneContext.NativeMethodInfoPtr_set_PlayerState_Private_set_Void_PlayerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665962);
			SceneContext.NativeMethodInfoPtr_get_PlortEconomyDirector_Public_get_PlortEconomyDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665963);
			SceneContext.NativeMethodInfoPtr_set_PlortEconomyDirector_Private_set_Void_PlortEconomyDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665964);
			SceneContext.NativeMethodInfoPtr_get_PediaDirector_Public_get_PediaDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665965);
			SceneContext.NativeMethodInfoPtr_set_PediaDirector_Private_set_Void_PediaDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665966);
			SceneContext.NativeMethodInfoPtr_get_TutorialDirector_Public_get_TutorialDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665967);
			SceneContext.NativeMethodInfoPtr_set_TutorialDirector_Private_set_Void_TutorialDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665968);
			SceneContext.NativeMethodInfoPtr_get_TimeDirector_Public_get_TimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665969);
			SceneContext.NativeMethodInfoPtr_set_TimeDirector_Private_set_Void_TimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665970);
			SceneContext.NativeMethodInfoPtr_get_TimedEventDirector_Public_get_TimedEventDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665971);
			SceneContext.NativeMethodInfoPtr_set_TimedEventDirector_Private_set_Void_TimedEventDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665972);
			SceneContext.NativeMethodInfoPtr_get_AmbianceDirector_Public_get_AmbianceDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665973);
			SceneContext.NativeMethodInfoPtr_set_AmbianceDirector_Private_set_Void_AmbianceDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665974);
			SceneContext.NativeMethodInfoPtr_get_GadgetDirector_Public_get_GadgetDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665975);
			SceneContext.NativeMethodInfoPtr_set_GadgetDirector_Private_set_Void_GadgetDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665976);
			SceneContext.NativeMethodInfoPtr_get_ShopDirector_Public_get_ShopDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665977);
			SceneContext.NativeMethodInfoPtr_set_ShopDirector_Private_set_Void_ShopDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665978);
			SceneContext.NativeMethodInfoPtr_get_PopupDirector_Public_get_PopupDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665979);
			SceneContext.NativeMethodInfoPtr_set_PopupDirector_Private_set_Void_PopupDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665980);
			SceneContext.NativeMethodInfoPtr_get_TeleportNetwork_Public_get_TeleportNetwork_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665981);
			SceneContext.NativeMethodInfoPtr_set_TeleportNetwork_Public_set_Void_TeleportNetwork_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665982);
			SceneContext.NativeMethodInfoPtr_get_SceneParticleDirector_Public_get_SceneParticleDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665983);
			SceneContext.NativeMethodInfoPtr_set_SceneParticleDirector_Public_set_Void_SceneParticleDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665984);
			SceneContext.NativeMethodInfoPtr_get_ActorRegistry_Public_get_ActorRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665985);
			SceneContext.NativeMethodInfoPtr_set_ActorRegistry_Private_set_Void_ActorRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665986);
			SceneContext.NativeMethodInfoPtr_get_RegionRegistry_Public_get_RegionRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665987);
			SceneContext.NativeMethodInfoPtr_set_RegionRegistry_Private_set_Void_RegionRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665988);
			SceneContext.NativeMethodInfoPtr_get_GameModel_Public_get_GameModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665989);
			SceneContext.NativeMethodInfoPtr_set_GameModel_Private_set_Void_GameModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665990);
			SceneContext.NativeMethodInfoPtr_get_SECTRDirector_Public_get_SECTRDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665991);
			SceneContext.NativeMethodInfoPtr_get_PaletteDirector_Public_get_PaletteDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665992);
			SceneContext.NativeMethodInfoPtr_set_PaletteDirector_Private_set_Void_PaletteDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665993);
			SceneContext.NativeMethodInfoPtr_get_SpendableDirector_Public_get_SpendableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665994);
			SceneContext.NativeMethodInfoPtr_set_SpendableDirector_Private_set_Void_SpendableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665995);
			SceneContext.NativeMethodInfoPtr_get_PauseMenuDirector_Public_get_PauseMenuDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665996);
			SceneContext.NativeMethodInfoPtr_set_PauseMenuDirector_Private_set_Void_PauseMenuDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665997);
			SceneContext.NativeMethodInfoPtr_get_SceneAnalyticsSender_Public_get_SceneAnalyticsSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665998);
			SceneContext.NativeMethodInfoPtr_set_SceneAnalyticsSender_Private_set_Void_SceneAnalyticsSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100665999);
			SceneContext.NativeMethodInfoPtr_get_SlimePlexerRaycastScheduler_Public_get_SlimePlexerRaycastScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666000);
			SceneContext.NativeMethodInfoPtr_set_SlimePlexerRaycastScheduler_Private_set_Void_SlimePlexerRaycastScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666001);
			SceneContext.NativeMethodInfoPtr_get_ActiveActorTracker_Public_get_ActiveActorTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666002);
			SceneContext.NativeMethodInfoPtr_set_ActiveActorTracker_Private_set_Void_ActiveActorTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666003);
			SceneContext.NativeMethodInfoPtr_get_FXDirector_Public_get_FXDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666004);
			SceneContext.NativeMethodInfoPtr_set_FXDirector_Private_set_Void_FXDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666005);
			SceneContext.NativeMethodInfoPtr_get_PrismaDirector_Public_get_PrismaDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666006);
			SceneContext.NativeMethodInfoPtr_set_PrismaDirector_Private_set_Void_PrismaDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666007);
			SceneContext.NativeMethodInfoPtr_get_EnergyBeamDirector_Public_get_EnergyBeamDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666008);
			SceneContext.NativeMethodInfoPtr_set_EnergyBeamDirector_Private_set_Void_EnergyBeamDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666009);
			SceneContext.NativeMethodInfoPtr_get_CullingGroupManager_Public_get_CullingGroupManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666010);
			SceneContext.NativeMethodInfoPtr_set_CullingGroupManager_Private_set_Void_CullingGroupManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666011);
			SceneContext.NativeMethodInfoPtr_get_DroneDirector_Public_get_DroneDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666012);
			SceneContext.NativeMethodInfoPtr_set_DroneDirector_Private_set_Void_DroneDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666013);
			SceneContext.NativeMethodInfoPtr_get_ExplorerDronePointDirector_Public_get_ExplorerDronePointDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666014);
			SceneContext.NativeMethodInfoPtr_set_ExplorerDronePointDirector_Private_set_Void_ExplorerDronePointDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666015);
			SceneContext.NativeMethodInfoPtr_get_RadiantSlimeDirector_Public_get_RadiantSlimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666016);
			SceneContext.NativeMethodInfoPtr_set_RadiantSlimeDirector_Private_set_Void_RadiantSlimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666017);
			SceneContext.NativeMethodInfoPtr_get_SanctuaryRoomDirector_Public_get_SanctuaryRoomDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666018);
			SceneContext.NativeMethodInfoPtr_set_SanctuaryRoomDirector_Private_set_Void_SanctuaryRoomDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666019);
			SceneContext.NativeMethodInfoPtr_get_SanctuaryDirector_Public_get_SanctuaryDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666020);
			SceneContext.NativeMethodInfoPtr_set_SanctuaryDirector_Private_set_Void_SanctuaryDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666021);
			SceneContext.NativeMethodInfoPtr_get_PinnedRecipeDirector_Public_get_PinnedRecipeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666022);
			SceneContext.NativeMethodInfoPtr_get_MapDirector_Public_get_MapDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666023);
			SceneContext.NativeMethodInfoPtr_get_Player_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666024);
			SceneContext.NativeMethodInfoPtr_set_Player_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666025);
			SceneContext.NativeMethodInfoPtr_get_Camera_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666026);
			SceneContext.NativeMethodInfoPtr_set_Camera_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666027);
			SceneContext.NativeMethodInfoPtr_get_PlayerZoneTracker_Public_get_PlayerZoneTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666028);
			SceneContext.NativeMethodInfoPtr_set_PlayerZoneTracker_Private_set_Void_PlayerZoneTracker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666029);
			SceneContext.NativeMethodInfoPtr_get_VacVisible_Public_get_ScriptedBool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666030);
			SceneContext.NativeMethodInfoPtr_get_HudVisible_Public_get_ScriptedBool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666031);
			SceneContext.NativeMethodInfoPtr_add_onEarlySessionEnded_Public_add_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666032);
			SceneContext.NativeMethodInfoPtr_remove_onEarlySessionEnded_Public_rem_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666033);
			SceneContext.NativeMethodInfoPtr_add_onSessionEnded_Public_add_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666034);
			SceneContext.NativeMethodInfoPtr_remove_onSessionEnded_Public_rem_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666035);
			SceneContext.NativeMethodInfoPtr_add_onSessionStarted_Public_add_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666036);
			SceneContext.NativeMethodInfoPtr_remove_onSessionStarted_Public_rem_Void_OnSessionChanged_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666037);
			SceneContext.NativeMethodInfoPtr_get_WeatherRegistry_Public_get_WeatherRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666038);
			SceneContext.NativeMethodInfoPtr_set_WeatherRegistry_Private_set_Void_WeatherRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666039);
			SceneContext.NativeMethodInfoPtr_get_LiquidRegistry_Public_get_LiquidSourceRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666040);
			SceneContext.NativeMethodInfoPtr_InitializeForPlayInEditor_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666041);
			SceneContext.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666042);
			SceneContext.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666043);
			SceneContext.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666044);
			SceneContext.NativeMethodInfoPtr_ToggleVacVisible_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666045);
			SceneContext.NativeMethodInfoPtr_ToggleHudVisible_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666046);
			SceneContext.NativeMethodInfoPtr_PreloadObjectPoolOnState_Private_Void_ObjectPool_String_StartupPoolMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666047);
			SceneContext.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666048);
			SceneContext.NativeMethodInfoPtr_LateUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666049);
			SceneContext.NativeMethodInfoPtr_NoteGameFullyLoaded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666050);
			SceneContext.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666051);
			SceneContext.NativeMethodInfoPtr_OnSessionStarted_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666052);
			SceneContext.NativeMethodInfoPtr_OnSessionEnded_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666053);
			SceneContext.NativeMethodInfoPtr_IsZoneUnlocked_Public_Boolean_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666054);
			SceneContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, 100666055);
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x0600179C RID: 6044 RVA: 0x001292C0 File Offset: 0x001274C0
		// (set) Token: 0x0600179D RID: 6045 RVA: 0x00129300 File Offset: 0x00127500
		public unsafe PlayerState PlayerState
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PlayerState_Public_get_PlayerState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerState>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PlayerState_Private_set_Void_PlayerState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x0600179E RID: 6046 RVA: 0x00129344 File Offset: 0x00127544
		// (set) Token: 0x0600179F RID: 6047 RVA: 0x00129384 File Offset: 0x00127584
		public unsafe PlortEconomyDirector PlortEconomyDirector
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PlortEconomyDirector_Public_get_PlortEconomyDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlortEconomyDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PlortEconomyDirector_Private_set_Void_PlortEconomyDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060017A0 RID: 6048 RVA: 0x001293C8 File Offset: 0x001275C8
		// (set) Token: 0x060017A1 RID: 6049 RVA: 0x00129408 File Offset: 0x00127608
		public unsafe PediaDirector PediaDirector
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PediaDirector_Public_get_PediaDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PediaDirector_Private_set_Void_PediaDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060017A2 RID: 6050 RVA: 0x0012944C File Offset: 0x0012764C
		// (set) Token: 0x060017A3 RID: 6051 RVA: 0x0012948C File Offset: 0x0012768C
		public unsafe TutorialDirector TutorialDirector
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_TutorialDirector_Public_get_TutorialDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TutorialDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_TutorialDirector_Private_set_Void_TutorialDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x001294D0 File Offset: 0x001276D0
		// (set) Token: 0x060017A5 RID: 6053 RVA: 0x00129510 File Offset: 0x00127710
		public unsafe TimeDirector TimeDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_TimeDirector_Public_get_TimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_TimeDirector_Private_set_Void_TimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x00129554 File Offset: 0x00127754
		// (set) Token: 0x060017A7 RID: 6055 RVA: 0x00129594 File Offset: 0x00127794
		public unsafe TimedEventDirector TimedEventDirector
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_TimedEventDirector_Public_get_TimedEventDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimedEventDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_TimedEventDirector_Private_set_Void_TimedEventDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060017A8 RID: 6056 RVA: 0x001295D8 File Offset: 0x001277D8
		// (set) Token: 0x060017A9 RID: 6057 RVA: 0x00129618 File Offset: 0x00127818
		public unsafe AmbianceDirector AmbianceDirector
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_AmbianceDirector_Public_get_AmbianceDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmbianceDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_AmbianceDirector_Private_set_Void_AmbianceDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060017AA RID: 6058 RVA: 0x0012965C File Offset: 0x0012785C
		// (set) Token: 0x060017AB RID: 6059 RVA: 0x0012969C File Offset: 0x0012789C
		public unsafe GadgetDirector GadgetDirector
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_GadgetDirector_Public_get_GadgetDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_GadgetDirector_Private_set_Void_GadgetDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060017AC RID: 6060 RVA: 0x001296E0 File Offset: 0x001278E0
		// (set) Token: 0x060017AD RID: 6061 RVA: 0x00129720 File Offset: 0x00127920
		public unsafe ShopDirector ShopDirector
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_ShopDirector_Public_get_ShopDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_ShopDirector_Private_set_Void_ShopDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060017AE RID: 6062 RVA: 0x00129764 File Offset: 0x00127964
		// (set) Token: 0x060017AF RID: 6063 RVA: 0x001297A4 File Offset: 0x001279A4
		public unsafe PopupDirector PopupDirector
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 46230, RefRangeEnd = 46231, XrefRangeStart = 46230, XrefRangeEnd = 46231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PopupDirector_Public_get_PopupDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PopupDirector_Private_set_Void_PopupDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x001297E8 File Offset: 0x001279E8
		// (set) Token: 0x060017B1 RID: 6065 RVA: 0x00129828 File Offset: 0x00127A28
		public unsafe TeleportNetwork TeleportNetwork
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_TeleportNetwork_Public_get_TeleportNetwork_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleportNetwork>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_TeleportNetwork_Public_set_Void_TeleportNetwork_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x0012986C File Offset: 0x00127A6C
		// (set) Token: 0x060017B3 RID: 6067 RVA: 0x001298AC File Offset: 0x00127AAC
		public unsafe SceneParticleDirector SceneParticleDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SceneParticleDirector_Public_get_SceneParticleDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneParticleDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_SceneParticleDirector_Public_set_Void_SceneParticleDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060017B4 RID: 6068 RVA: 0x001298F0 File Offset: 0x00127AF0
		// (set) Token: 0x060017B5 RID: 6069 RVA: 0x00129930 File Offset: 0x00127B30
		public unsafe ActorRegistry ActorRegistry
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_ActorRegistry_Public_get_ActorRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorRegistry>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59706, XrefRangeEnd = 59707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_ActorRegistry_Private_set_Void_ActorRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060017B6 RID: 6070 RVA: 0x00129974 File Offset: 0x00127B74
		// (set) Token: 0x060017B7 RID: 6071 RVA: 0x001299B4 File Offset: 0x00127BB4
		public unsafe RegionRegistry RegionRegistry
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 49279, RefRangeEnd = 49286, XrefRangeStart = 49279, XrefRangeEnd = 49286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_RegionRegistry_Public_get_RegionRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegionRegistry>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_RegionRegistry_Private_set_Void_RegionRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x001299F8 File Offset: 0x00127BF8
		// (set) Token: 0x060017B9 RID: 6073 RVA: 0x00129A38 File Offset: 0x00127C38
		public unsafe GameModel GameModel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_GameModel_Public_get_GameModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameModel>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59707, XrefRangeEnd = 59708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_GameModel_Private_set_Void_GameModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060017BA RID: 6074 RVA: 0x00129A7C File Offset: 0x00127C7C
		public unsafe SECTRDirector SECTRDirector
		{
			[CallerCount(354)]
			[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SECTRDirector_Public_get_SECTRDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTRDirector>(intPtr3) : null;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x00129ABC File Offset: 0x00127CBC
		// (set) Token: 0x060017BC RID: 6076 RVA: 0x00129AFC File Offset: 0x00127CFC
		public unsafe PaletteDirector PaletteDirector
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59708, RefRangeEnd = 59709, XrefRangeStart = 59708, XrefRangeEnd = 59708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PaletteDirector_Public_get_PaletteDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PaletteDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PaletteDirector_Private_set_Void_PaletteDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x00129B40 File Offset: 0x00127D40
		// (set) Token: 0x060017BE RID: 6078 RVA: 0x00129B80 File Offset: 0x00127D80
		public unsafe SpendableDirector SpendableDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SpendableDirector_Public_get_SpendableDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpendableDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59709, XrefRangeEnd = 59710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_SpendableDirector_Private_set_Void_SpendableDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x00129BC4 File Offset: 0x00127DC4
		// (set) Token: 0x060017C0 RID: 6080 RVA: 0x00129C04 File Offset: 0x00127E04
		public unsafe PauseMenuDirector PauseMenuDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PauseMenuDirector_Public_get_PauseMenuDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PauseMenuDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59710, XrefRangeEnd = 59711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PauseMenuDirector_Private_set_Void_PauseMenuDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x00129C48 File Offset: 0x00127E48
		// (set) Token: 0x060017C2 RID: 6082 RVA: 0x00129C88 File Offset: 0x00127E88
		public unsafe SceneAnalyticsSender SceneAnalyticsSender
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 59711, RefRangeEnd = 59714, XrefRangeStart = 59711, XrefRangeEnd = 59711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SceneAnalyticsSender_Public_get_SceneAnalyticsSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsSender>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59714, XrefRangeEnd = 59715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_SceneAnalyticsSender_Private_set_Void_SceneAnalyticsSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x00129CCC File Offset: 0x00127ECC
		// (set) Token: 0x060017C4 RID: 6084 RVA: 0x00129D0C File Offset: 0x00127F0C
		public unsafe SlimePlexerRaycastScheduler SlimePlexerRaycastScheduler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SlimePlexerRaycastScheduler_Public_get_SlimePlexerRaycastScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SlimePlexerRaycastScheduler>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_SlimePlexerRaycastScheduler_Private_set_Void_SlimePlexerRaycastScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x00129D50 File Offset: 0x00127F50
		// (set) Token: 0x060017C6 RID: 6086 RVA: 0x00129D90 File Offset: 0x00127F90
		public unsafe ActiveActorTracker ActiveActorTracker
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_ActiveActorTracker_Public_get_ActiveActorTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActiveActorTracker>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59715, XrefRangeEnd = 59716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_ActiveActorTracker_Private_set_Void_ActiveActorTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060017C7 RID: 6087 RVA: 0x00129DD4 File Offset: 0x00127FD4
		// (set) Token: 0x060017C8 RID: 6088 RVA: 0x00129E14 File Offset: 0x00128014
		public unsafe FXDirector FXDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_FXDirector_Public_get_FXDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FXDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_FXDirector_Private_set_Void_FXDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x00129E58 File Offset: 0x00128058
		// (set) Token: 0x060017CA RID: 6090 RVA: 0x00129E98 File Offset: 0x00128098
		public unsafe PrismaDirector PrismaDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PrismaDirector_Public_get_PrismaDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PrismaDirector_Private_set_Void_PrismaDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x00129EDC File Offset: 0x001280DC
		// (set) Token: 0x060017CC RID: 6092 RVA: 0x00129F1C File Offset: 0x0012811C
		public unsafe EnergyBeamDirector EnergyBeamDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_EnergyBeamDirector_Public_get_EnergyBeamDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnergyBeamDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_EnergyBeamDirector_Private_set_Void_EnergyBeamDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x00129F60 File Offset: 0x00128160
		// (set) Token: 0x060017CE RID: 6094 RVA: 0x00129FA0 File Offset: 0x001281A0
		public unsafe CullingGroupManager CullingGroupManager
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_CullingGroupManager_Public_get_CullingGroupManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CullingGroupManager>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59716, XrefRangeEnd = 59717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_CullingGroupManager_Private_set_Void_CullingGroupManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x00129FE4 File Offset: 0x001281E4
		// (set) Token: 0x060017D0 RID: 6096 RVA: 0x0012A024 File Offset: 0x00128224
		public unsafe DroneDirector DroneDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_DroneDirector_Public_get_DroneDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59717, XrefRangeEnd = 59718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_DroneDirector_Private_set_Void_DroneDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060017D1 RID: 6097 RVA: 0x0012A068 File Offset: 0x00128268
		// (set) Token: 0x060017D2 RID: 6098 RVA: 0x0012A0A8 File Offset: 0x001282A8
		public unsafe ExplorerDronePointDirector ExplorerDronePointDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_ExplorerDronePointDirector_Public_get_ExplorerDronePointDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDronePointDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59718, XrefRangeEnd = 59719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_ExplorerDronePointDirector_Private_set_Void_ExplorerDronePointDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x0012A0EC File Offset: 0x001282EC
		// (set) Token: 0x060017D4 RID: 6100 RVA: 0x0012A12C File Offset: 0x0012832C
		public unsafe RadiantSlimeDirector RadiantSlimeDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_RadiantSlimeDirector_Public_get_RadiantSlimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantSlimeDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59719, XrefRangeEnd = 59720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_RadiantSlimeDirector_Private_set_Void_RadiantSlimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x0012A170 File Offset: 0x00128370
		// (set) Token: 0x060017D6 RID: 6102 RVA: 0x0012A1B0 File Offset: 0x001283B0
		public unsafe SanctuaryRoomDirector SanctuaryRoomDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SanctuaryRoomDirector_Public_get_SanctuaryRoomDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59720, XrefRangeEnd = 59721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_SanctuaryRoomDirector_Private_set_Void_SanctuaryRoomDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x0012A1F4 File Offset: 0x001283F4
		// (set) Token: 0x060017D8 RID: 6104 RVA: 0x0012A234 File Offset: 0x00128434
		public unsafe SanctuaryDirector SanctuaryDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_SanctuaryDirector_Public_get_SanctuaryDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryDirector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59721, XrefRangeEnd = 59722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_SanctuaryDirector_Private_set_Void_SanctuaryDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x0012A278 File Offset: 0x00128478
		public unsafe PinnedRecipeDirector PinnedRecipeDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PinnedRecipeDirector_Public_get_PinnedRecipeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PinnedRecipeDirector>(intPtr3) : null;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x0012A2B8 File Offset: 0x001284B8
		public unsafe MapDirector MapDirector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_MapDirector_Public_get_MapDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MapDirector>(intPtr3) : null;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x0012A2F8 File Offset: 0x001284F8
		// (set) Token: 0x060017DC RID: 6108 RVA: 0x0012A338 File Offset: 0x00128538
		public unsafe GameObject Player
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_Player_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 59735, RefRangeEnd = 59737, XrefRangeStart = 59722, XrefRangeEnd = 59735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_Player_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060017DD RID: 6109 RVA: 0x0012A37C File Offset: 0x0012857C
		// (set) Token: 0x060017DE RID: 6110 RVA: 0x0012A3BC File Offset: 0x001285BC
		public unsafe GameObject Camera
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_Camera_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59737, XrefRangeEnd = 59738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_Camera_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060017DF RID: 6111 RVA: 0x0012A400 File Offset: 0x00128600
		// (set) Token: 0x060017E0 RID: 6112 RVA: 0x0012A440 File Offset: 0x00128640
		public unsafe PlayerZoneTracker PlayerZoneTracker
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59738, RefRangeEnd = 59739, XrefRangeStart = 59738, XrefRangeEnd = 59738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_PlayerZoneTracker_Public_get_PlayerZoneTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerZoneTracker>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59739, XrefRangeEnd = 59740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_PlayerZoneTracker_Private_set_Void_PlayerZoneTracker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x0012A484 File Offset: 0x00128684
		public unsafe ScriptedBool VacVisible
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_VacVisible_Public_get_ScriptedBool_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr3) : null;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x0012A4C4 File Offset: 0x001286C4
		public unsafe ScriptedBool HudVisible
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_HudVisible_Public_get_ScriptedBool_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr3) : null;
			}
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0012A504 File Offset: 0x00128704
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 59744, RefRangeEnd = 59750, XrefRangeStart = 59740, XrefRangeEnd = 59744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onEarlySessionEnded(SceneContext.OnSessionChanged_Delegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_add_onEarlySessionEnded_Public_add_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0012A548 File Offset: 0x00128748
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 59754, RefRangeEnd = 59760, XrefRangeStart = 59750, XrefRangeEnd = 59754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onEarlySessionEnded(SceneContext.OnSessionChanged_Delegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_remove_onEarlySessionEnded_Public_rem_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0012A58C File Offset: 0x0012878C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 59764, RefRangeEnd = 59770, XrefRangeStart = 59760, XrefRangeEnd = 59764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onSessionEnded(SceneContext.OnSessionChanged_Delegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_add_onSessionEnded_Public_add_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0012A5D0 File Offset: 0x001287D0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 59774, RefRangeEnd = 59779, XrefRangeStart = 59770, XrefRangeEnd = 59774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onSessionEnded(SceneContext.OnSessionChanged_Delegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_remove_onSessionEnded_Public_rem_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0012A614 File Offset: 0x00128814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 59783, RefRangeEnd = 59784, XrefRangeStart = 59779, XrefRangeEnd = 59783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onSessionStarted(SceneContext.OnSessionChanged_Delegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_add_onSessionStarted_Public_add_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x0012A658 File Offset: 0x00128858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 59788, RefRangeEnd = 59789, XrefRangeStart = 59784, XrefRangeEnd = 59788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onSessionStarted(SceneContext.OnSessionChanged_Delegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_remove_onSessionStarted_Public_rem_Void_OnSessionChanged_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x0012A69C File Offset: 0x0012889C
		// (set) Token: 0x060017EA RID: 6122 RVA: 0x0012A6DC File Offset: 0x001288DC
		public unsafe WeatherRegistry WeatherRegistry
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_WeatherRegistry_Public_get_WeatherRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherRegistry>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59789, XrefRangeEnd = 59790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_set_WeatherRegistry_Private_set_Void_WeatherRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x0012A720 File Offset: 0x00128920
		public unsafe LiquidSourceRegistry LiquidRegistry
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_get_LiquidRegistry_Public_get_LiquidSourceRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LiquidSourceRegistry>(intPtr3) : null;
			}
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0012A760 File Offset: 0x00128960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59790, XrefRangeEnd = 59793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeForPlayInEditor()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_InitializeForPlayInEditor_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0012A788 File Offset: 0x00128988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59793, XrefRangeEnd = 59944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneContext.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0012A7C4 File Offset: 0x001289C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59944, XrefRangeEnd = 59958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0012A7F8 File Offset: 0x001289F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59958, XrefRangeEnd = 59972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0012A82C File Offset: 0x00128A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59972, XrefRangeEnd = 59979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleVacVisible(InputEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref obj;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_ToggleVacVisible_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0012A86C File Offset: 0x00128A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59979, XrefRangeEnd = 59986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleHudVisible(InputEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref obj;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_ToggleHudVisible_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0012A8AC File Offset: 0x00128AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59986, XrefRangeEnd = 59987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreloadObjectPoolOnState(ObjectPool pool, string poolName, ObjectPoolConfig.StartupPoolMode startupPoolMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(poolName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startupPoolMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_PreloadObjectPoolOnState_Private_Void_ObjectPool_String_StartupPoolMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0012A910 File Offset: 0x00128B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 59987, XrefRangeEnd = 60058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0012A944 File Offset: 0x00128B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60058, XrefRangeEnd = 60062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_LateUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0012A978 File Offset: 0x00128B78
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteGameFullyLoaded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_NoteGameFullyLoaded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0012A9AC File Offset: 0x00128BAC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 60068, RefRangeEnd = 60072, XrefRangeStart = 60062, XrefRangeEnd = 60068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0012A9E0 File Offset: 0x00128BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60072, XrefRangeEnd = 60077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSessionStarted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_OnSessionStarted_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0012AA14 File Offset: 0x00128C14
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 60068, RefRangeEnd = 60072, XrefRangeStart = 60068, XrefRangeEnd = 60072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSessionEnded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_OnSessionEnded_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0012AA48 File Offset: 0x00128C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60077, XrefRangeEnd = 60081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsZoneUnlocked(ZoneDefinition zone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(zone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr_IsZoneUnlocked_Public_Boolean_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0012AA98 File Offset: 0x00128C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 60081, XrefRangeEnd = 60089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneContext() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0000E4CD File Offset: 0x0000C6CD
		public SceneContext(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0012AAD4 File Offset: 0x00128CD4
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x0000E4D6 File Offset: 0x0000C6D6
		public unsafe static SceneContext.SceneLoadDelegate beforeSceneContextLoaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneContext.NativeFieldInfoPtr_beforeSceneContextLoaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.SceneLoadDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneContext.NativeFieldInfoPtr_beforeSceneContextLoaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0012AAFC File Offset: 0x00128CFC
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x0000E4E8 File Offset: 0x0000C6E8
		public unsafe static SceneContext.SceneLoadDelegate onSceneContextLoaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneContext.NativeFieldInfoPtr_onSceneContextLoaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.SceneLoadDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneContext.NativeFieldInfoPtr_onSceneContextLoaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0012AB24 File Offset: 0x00128D24
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0000E4FA File Offset: 0x0000C6FA
		public unsafe static SceneContext.SceneLoadDelegate onNextSceneContextAwake
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SceneContext.NativeFieldInfoPtr_onNextSceneContextAwake, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.SceneLoadDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SceneContext.NativeFieldInfoPtr_onNextSceneContextAwake, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0012AB4C File Offset: 0x00128D4C
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x0000E50C File Offset: 0x0000C70C
		public unsafe PlayerState _PlayerState_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PlayerState_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PlayerState_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0012AB7C File Offset: 0x00128D7C
		// (set) Token: 0x06001805 RID: 6149 RVA: 0x0000E52B File Offset: 0x0000C72B
		public unsafe PlortEconomyDirector _PlortEconomyDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PlortEconomyDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortEconomyDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PlortEconomyDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0012ABAC File Offset: 0x00128DAC
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x0000E54A File Offset: 0x0000C74A
		public unsafe PediaDirector _PediaDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PediaDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PediaDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0012ABDC File Offset: 0x00128DDC
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0000E569 File Offset: 0x0000C769
		public unsafe TutorialDirector _TutorialDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TutorialDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TutorialDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0012AC0C File Offset: 0x00128E0C
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x0000E588 File Offset: 0x0000C788
		public unsafe TimeDirector _TimeDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TimeDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TimeDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0012AC3C File Offset: 0x00128E3C
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x0000E5A7 File Offset: 0x0000C7A7
		public unsafe TimedEventDirector _TimedEventDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TimedEventDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimedEventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TimedEventDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x0012AC6C File Offset: 0x00128E6C
		// (set) Token: 0x0600180F RID: 6159 RVA: 0x0000E5C6 File Offset: 0x0000C7C6
		public unsafe AmbianceDirector _AmbianceDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__AmbianceDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmbianceDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__AmbianceDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x0012AC9C File Offset: 0x00128E9C
		// (set) Token: 0x06001811 RID: 6161 RVA: 0x0000E5E5 File Offset: 0x0000C7E5
		public unsafe GadgetDirector _GadgetDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__GadgetDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__GadgetDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x0012ACCC File Offset: 0x00128ECC
		// (set) Token: 0x06001813 RID: 6163 RVA: 0x0000E604 File Offset: 0x0000C804
		public unsafe ShopDirector _ShopDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ShopDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ShopDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x0012ACFC File Offset: 0x00128EFC
		// (set) Token: 0x06001815 RID: 6165 RVA: 0x0000E623 File Offset: 0x0000C823
		public unsafe PopupDirector _PopupDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PopupDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PopupDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PopupDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x0012AD2C File Offset: 0x00128F2C
		// (set) Token: 0x06001817 RID: 6167 RVA: 0x0000E642 File Offset: 0x0000C842
		public unsafe TeleportNetwork _TeleportNetwork_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TeleportNetwork_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleportNetwork>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__TeleportNetwork_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x0012AD5C File Offset: 0x00128F5C
		// (set) Token: 0x06001819 RID: 6169 RVA: 0x0000E661 File Offset: 0x0000C861
		public unsafe SceneParticleDirector _SceneParticleDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SceneParticleDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneParticleDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SceneParticleDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x0012AD8C File Offset: 0x00128F8C
		// (set) Token: 0x0600181B RID: 6171 RVA: 0x0000E680 File Offset: 0x0000C880
		public unsafe ActorRegistry _ActorRegistry_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ActorRegistry_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ActorRegistry_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x0012ADBC File Offset: 0x00128FBC
		// (set) Token: 0x0600181D RID: 6173 RVA: 0x0000E69F File Offset: 0x0000C89F
		public unsafe RegionRegistry _RegionRegistry_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__RegionRegistry_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__RegionRegistry_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x0012ADEC File Offset: 0x00128FEC
		// (set) Token: 0x0600181F RID: 6175 RVA: 0x0000E6BE File Offset: 0x0000C8BE
		public unsafe GameModel _GameModel_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__GameModel_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__GameModel_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x0012AE1C File Offset: 0x0012901C
		// (set) Token: 0x06001821 RID: 6177 RVA: 0x0000E6DD File Offset: 0x0000C8DD
		public unsafe PaletteDirector _PaletteDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PaletteDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PaletteDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001822 RID: 6178 RVA: 0x0012AE4C File Offset: 0x0012904C
		// (set) Token: 0x06001823 RID: 6179 RVA: 0x0000E6FC File Offset: 0x0000C8FC
		public unsafe SpendableDirector _SpendableDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SpendableDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpendableDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SpendableDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001824 RID: 6180 RVA: 0x0012AE7C File Offset: 0x0012907C
		// (set) Token: 0x06001825 RID: 6181 RVA: 0x0000E71B File Offset: 0x0000C91B
		public unsafe PauseMenuDirector _PauseMenuDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PauseMenuDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PauseMenuDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PauseMenuDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001826 RID: 6182 RVA: 0x0012AEAC File Offset: 0x001290AC
		// (set) Token: 0x06001827 RID: 6183 RVA: 0x0000E73A File Offset: 0x0000C93A
		public unsafe SceneAnalyticsSender _SceneAnalyticsSender_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SceneAnalyticsSender_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneAnalyticsSender>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SceneAnalyticsSender_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x0012AEDC File Offset: 0x001290DC
		// (set) Token: 0x06001829 RID: 6185 RVA: 0x0000E759 File Offset: 0x0000C959
		public unsafe SlimePlexerRaycastScheduler _SlimePlexerRaycastScheduler_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SlimePlexerRaycastScheduler_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimePlexerRaycastScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SlimePlexerRaycastScheduler_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x0012AF0C File Offset: 0x0012910C
		// (set) Token: 0x0600182B RID: 6187 RVA: 0x0000E778 File Offset: 0x0000C978
		public unsafe ActiveActorTracker _ActiveActorTracker_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ActiveActorTracker_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActiveActorTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ActiveActorTracker_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x0012AF3C File Offset: 0x0012913C
		// (set) Token: 0x0600182D RID: 6189 RVA: 0x0000E797 File Offset: 0x0000C997
		public unsafe FXDirector _FXDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__FXDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FXDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__FXDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x0012AF6C File Offset: 0x0012916C
		// (set) Token: 0x0600182F RID: 6191 RVA: 0x0000E7B6 File Offset: 0x0000C9B6
		public unsafe PrismaDirector _PrismaDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PrismaDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PrismaDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001830 RID: 6192 RVA: 0x0012AF9C File Offset: 0x0012919C
		// (set) Token: 0x06001831 RID: 6193 RVA: 0x0000E7D5 File Offset: 0x0000C9D5
		public unsafe EnergyBeamDirector _EnergyBeamDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__EnergyBeamDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnergyBeamDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__EnergyBeamDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x0012AFCC File Offset: 0x001291CC
		// (set) Token: 0x06001833 RID: 6195 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
		public unsafe CullingGroupManager _CullingGroupManager_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__CullingGroupManager_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CullingGroupManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__CullingGroupManager_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x0012AFFC File Offset: 0x001291FC
		// (set) Token: 0x06001835 RID: 6197 RVA: 0x0000E813 File Offset: 0x0000CA13
		public unsafe DroneDirector _DroneDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__DroneDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__DroneDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x0012B02C File Offset: 0x0012922C
		// (set) Token: 0x06001837 RID: 6199 RVA: 0x0000E832 File Offset: 0x0000CA32
		public unsafe ExplorerDronePointDirector _ExplorerDronePointDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ExplorerDronePointDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDronePointDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__ExplorerDronePointDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x0012B05C File Offset: 0x0012925C
		// (set) Token: 0x06001839 RID: 6201 RVA: 0x0000E851 File Offset: 0x0000CA51
		public unsafe RadiantSlimeDirector _RadiantSlimeDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__RadiantSlimeDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__RadiantSlimeDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x0012B08C File Offset: 0x0012928C
		// (set) Token: 0x0600183B RID: 6203 RVA: 0x0000E870 File Offset: 0x0000CA70
		public unsafe SanctuaryRoomDirector _SanctuaryRoomDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SanctuaryRoomDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SanctuaryRoomDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x0012B0BC File Offset: 0x001292BC
		// (set) Token: 0x0600183D RID: 6205 RVA: 0x0000E88F File Offset: 0x0000CA8F
		public unsafe SanctuaryDirector _SanctuaryDirector_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SanctuaryDirector_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__SanctuaryDirector_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x0012B0EC File Offset: 0x001292EC
		// (set) Token: 0x0600183F RID: 6207 RVA: 0x0000E8AE File Offset: 0x0000CAAE
		public unsafe PinnedRecipeDirector _pinnedRecipeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__pinnedRecipeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PinnedRecipeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__pinnedRecipeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x0012B11C File Offset: 0x0012931C
		// (set) Token: 0x06001841 RID: 6209 RVA: 0x0000E8CD File Offset: 0x0000CACD
		public unsafe MapDirector mapDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_mapDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MapDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_mapDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001842 RID: 6210 RVA: 0x0012B14C File Offset: 0x0012934C
		// (set) Token: 0x06001843 RID: 6211 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		public unsafe AreaDirector areaDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_areaDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AreaDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_areaDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x0012B17C File Offset: 0x0012937C
		// (set) Token: 0x06001845 RID: 6213 RVA: 0x0000E90B File Offset: 0x0000CB0B
		public unsafe GameObject player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x0012B1AC File Offset: 0x001293AC
		// (set) Token: 0x06001847 RID: 6215 RVA: 0x0000E92A File Offset: 0x0000CB2A
		public unsafe SceneContext.PlayerUpdatedDelegate OnPlayerUpdated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_OnPlayerUpdated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.PlayerUpdatedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_OnPlayerUpdated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x0012B1DC File Offset: 0x001293DC
		// (set) Token: 0x06001849 RID: 6217 RVA: 0x0000E949 File Offset: 0x0000CB49
		public unsafe GameObject sceneCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_sceneCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_sceneCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x0012B20C File Offset: 0x0012940C
		// (set) Token: 0x0600184B RID: 6219 RVA: 0x0000E968 File Offset: 0x0000CB68
		public unsafe PlayerZoneTracker _PlayerZoneTracker_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PlayerZoneTracker_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerZoneTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__PlayerZoneTracker_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x0012B23C File Offset: 0x0012943C
		// (set) Token: 0x0600184D RID: 6221 RVA: 0x0000E987 File Offset: 0x0000CB87
		public unsafe ObjectPool fxPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_fxPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_fxPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x0012B26C File Offset: 0x0012946C
		// (set) Token: 0x0600184F RID: 6223 RVA: 0x0000E9A6 File Offset: 0x0000CBA6
		public unsafe ObjectPool appearanceObjectPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_appearanceObjectPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_appearanceObjectPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x0012B29C File Offset: 0x0012949C
		// (set) Token: 0x06001851 RID: 6225 RVA: 0x0000E9C5 File Offset: 0x0000CBC5
		public unsafe SlimeAppearanceDirector SlimeAppearanceDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_SlimeAppearanceDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeAppearanceDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_SlimeAppearanceDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x0012B2CC File Offset: 0x001294CC
		// (set) Token: 0x06001853 RID: 6227 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		public unsafe EventDirector eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001854 RID: 6228 RVA: 0x0012B2FC File Offset: 0x001294FC
		// (set) Token: 0x06001855 RID: 6229 RVA: 0x0000EA03 File Offset: 0x0000CC03
		public unsafe ZoneEventProducer zoneUnlockEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_zoneUnlockEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_zoneUnlockEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001856 RID: 6230 RVA: 0x0012B32C File Offset: 0x0012952C
		// (set) Token: 0x06001857 RID: 6231 RVA: 0x0000EA22 File Offset: 0x0000CC22
		public unsafe ScriptedBool _vacVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__vacVisible);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__vacVisible), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001858 RID: 6232 RVA: 0x0012B35C File Offset: 0x0012955C
		// (set) Token: 0x06001859 RID: 6233 RVA: 0x0000EA41 File Offset: 0x0000CC41
		public unsafe InputEvent _toggleVacVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__toggleVacVisible);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__toggleVacVisible), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x0600185A RID: 6234 RVA: 0x0012B38C File Offset: 0x0012958C
		// (set) Token: 0x0600185B RID: 6235 RVA: 0x0000EA60 File Offset: 0x0000CC60
		public unsafe ScriptedBool _hudVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__hudVisible);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__hudVisible), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x0012B3BC File Offset: 0x001295BC
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x0000EA7F File Offset: 0x0000CC7F
		public unsafe InputEvent _toggleHudVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__toggleHudVisible);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__toggleHudVisible), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x0012B3EC File Offset: 0x001295EC
		// (set) Token: 0x0600185F RID: 6239 RVA: 0x0000EA9E File Offset: 0x0000CC9E
		public unsafe SceneContext.OnSessionChanged_Delegate onEarlySessionEnded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_onEarlySessionEnded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.OnSessionChanged_Delegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_onEarlySessionEnded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x0012B41C File Offset: 0x0012961C
		// (set) Token: 0x06001861 RID: 6241 RVA: 0x0000EABD File Offset: 0x0000CCBD
		public unsafe SceneContext.OnSessionChanged_Delegate onSessionEnded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_onSessionEnded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.OnSessionChanged_Delegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_onSessionEnded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x0012B44C File Offset: 0x0012964C
		// (set) Token: 0x06001863 RID: 6243 RVA: 0x0000EADC File Offset: 0x0000CCDC
		public unsafe SceneContext.OnSessionChanged_Delegate onSessionStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_onSessionStarted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneContext.OnSessionChanged_Delegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr_onSessionStarted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x0012B47C File Offset: 0x0012967C
		// (set) Token: 0x06001865 RID: 6245 RVA: 0x0000EAFB File Offset: 0x0000CCFB
		public unsafe WeatherRegistry _WeatherRegistry_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__WeatherRegistry_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__WeatherRegistry_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x0012B4AC File Offset: 0x001296AC
		// (set) Token: 0x06001867 RID: 6247 RVA: 0x0000EB1A File Offset: 0x0000CD1A
		public unsafe LiquidSourceRegistry _LiquidRegistry_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__LiquidRegistry_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LiquidSourceRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneContext.NativeFieldInfoPtr__LiquidRegistry_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EDF RID: 3807
		private static readonly IntPtr NativeFieldInfoPtr_beforeSceneContextLoaded;

		// Token: 0x04000EE0 RID: 3808
		private static readonly IntPtr NativeFieldInfoPtr_onSceneContextLoaded;

		// Token: 0x04000EE1 RID: 3809
		private static readonly IntPtr NativeFieldInfoPtr_onNextSceneContextAwake;

		// Token: 0x04000EE2 RID: 3810
		private static readonly IntPtr NativeFieldInfoPtr__PlayerState_k__BackingField;

		// Token: 0x04000EE3 RID: 3811
		private static readonly IntPtr NativeFieldInfoPtr__PlortEconomyDirector_k__BackingField;

		// Token: 0x04000EE4 RID: 3812
		private static readonly IntPtr NativeFieldInfoPtr__PediaDirector_k__BackingField;

		// Token: 0x04000EE5 RID: 3813
		private static readonly IntPtr NativeFieldInfoPtr__TutorialDirector_k__BackingField;

		// Token: 0x04000EE6 RID: 3814
		private static readonly IntPtr NativeFieldInfoPtr__TimeDirector_k__BackingField;

		// Token: 0x04000EE7 RID: 3815
		private static readonly IntPtr NativeFieldInfoPtr__TimedEventDirector_k__BackingField;

		// Token: 0x04000EE8 RID: 3816
		private static readonly IntPtr NativeFieldInfoPtr__AmbianceDirector_k__BackingField;

		// Token: 0x04000EE9 RID: 3817
		private static readonly IntPtr NativeFieldInfoPtr__GadgetDirector_k__BackingField;

		// Token: 0x04000EEA RID: 3818
		private static readonly IntPtr NativeFieldInfoPtr__ShopDirector_k__BackingField;

		// Token: 0x04000EEB RID: 3819
		private static readonly IntPtr NativeFieldInfoPtr__PopupDirector_k__BackingField;

		// Token: 0x04000EEC RID: 3820
		private static readonly IntPtr NativeFieldInfoPtr__TeleportNetwork_k__BackingField;

		// Token: 0x04000EED RID: 3821
		private static readonly IntPtr NativeFieldInfoPtr__SceneParticleDirector_k__BackingField;

		// Token: 0x04000EEE RID: 3822
		private static readonly IntPtr NativeFieldInfoPtr__ActorRegistry_k__BackingField;

		// Token: 0x04000EEF RID: 3823
		private static readonly IntPtr NativeFieldInfoPtr__RegionRegistry_k__BackingField;

		// Token: 0x04000EF0 RID: 3824
		private static readonly IntPtr NativeFieldInfoPtr__GameModel_k__BackingField;

		// Token: 0x04000EF1 RID: 3825
		private static readonly IntPtr NativeFieldInfoPtr__PaletteDirector_k__BackingField;

		// Token: 0x04000EF2 RID: 3826
		private static readonly IntPtr NativeFieldInfoPtr__SpendableDirector_k__BackingField;

		// Token: 0x04000EF3 RID: 3827
		private static readonly IntPtr NativeFieldInfoPtr__PauseMenuDirector_k__BackingField;

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeFieldInfoPtr__SceneAnalyticsSender_k__BackingField;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeFieldInfoPtr__SlimePlexerRaycastScheduler_k__BackingField;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeFieldInfoPtr__ActiveActorTracker_k__BackingField;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeFieldInfoPtr__FXDirector_k__BackingField;

		// Token: 0x04000EF8 RID: 3832
		private static readonly IntPtr NativeFieldInfoPtr__PrismaDirector_k__BackingField;

		// Token: 0x04000EF9 RID: 3833
		private static readonly IntPtr NativeFieldInfoPtr__EnergyBeamDirector_k__BackingField;

		// Token: 0x04000EFA RID: 3834
		private static readonly IntPtr NativeFieldInfoPtr__CullingGroupManager_k__BackingField;

		// Token: 0x04000EFB RID: 3835
		private static readonly IntPtr NativeFieldInfoPtr__DroneDirector_k__BackingField;

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeFieldInfoPtr__ExplorerDronePointDirector_k__BackingField;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeFieldInfoPtr__RadiantSlimeDirector_k__BackingField;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeFieldInfoPtr__SanctuaryRoomDirector_k__BackingField;

		// Token: 0x04000EFF RID: 3839
		private static readonly IntPtr NativeFieldInfoPtr__SanctuaryDirector_k__BackingField;

		// Token: 0x04000F00 RID: 3840
		private static readonly IntPtr NativeFieldInfoPtr__pinnedRecipeDirector;

		// Token: 0x04000F01 RID: 3841
		private static readonly IntPtr NativeFieldInfoPtr_mapDirector;

		// Token: 0x04000F02 RID: 3842
		private static readonly IntPtr NativeFieldInfoPtr_areaDirector;

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeFieldInfoPtr_player;

		// Token: 0x04000F04 RID: 3844
		private static readonly IntPtr NativeFieldInfoPtr_OnPlayerUpdated;

		// Token: 0x04000F05 RID: 3845
		private static readonly IntPtr NativeFieldInfoPtr_sceneCamera;

		// Token: 0x04000F06 RID: 3846
		private static readonly IntPtr NativeFieldInfoPtr__PlayerZoneTracker_k__BackingField;

		// Token: 0x04000F07 RID: 3847
		private static readonly IntPtr NativeFieldInfoPtr_fxPool;

		// Token: 0x04000F08 RID: 3848
		private static readonly IntPtr NativeFieldInfoPtr_appearanceObjectPool;

		// Token: 0x04000F09 RID: 3849
		private static readonly IntPtr NativeFieldInfoPtr_SlimeAppearanceDirector;

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeFieldInfoPtr_eventDirector;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeFieldInfoPtr_zoneUnlockEvent;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeFieldInfoPtr__vacVisible;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeFieldInfoPtr__toggleVacVisible;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeFieldInfoPtr__hudVisible;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeFieldInfoPtr__toggleHudVisible;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeFieldInfoPtr_onEarlySessionEnded;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeFieldInfoPtr_onSessionEnded;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeFieldInfoPtr_onSessionStarted;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeFieldInfoPtr__WeatherRegistry_k__BackingField;

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeFieldInfoPtr__LiquidRegistry_k__BackingField;

		// Token: 0x04000F15 RID: 3861
		private static readonly IntPtr NativeMethodInfoPtr_get_PlayerState_Public_get_PlayerState_0;

		// Token: 0x04000F16 RID: 3862
		private static readonly IntPtr NativeMethodInfoPtr_set_PlayerState_Private_set_Void_PlayerState_0;

		// Token: 0x04000F17 RID: 3863
		private static readonly IntPtr NativeMethodInfoPtr_get_PlortEconomyDirector_Public_get_PlortEconomyDirector_0;

		// Token: 0x04000F18 RID: 3864
		private static readonly IntPtr NativeMethodInfoPtr_set_PlortEconomyDirector_Private_set_Void_PlortEconomyDirector_0;

		// Token: 0x04000F19 RID: 3865
		private static readonly IntPtr NativeMethodInfoPtr_get_PediaDirector_Public_get_PediaDirector_0;

		// Token: 0x04000F1A RID: 3866
		private static readonly IntPtr NativeMethodInfoPtr_set_PediaDirector_Private_set_Void_PediaDirector_0;

		// Token: 0x04000F1B RID: 3867
		private static readonly IntPtr NativeMethodInfoPtr_get_TutorialDirector_Public_get_TutorialDirector_0;

		// Token: 0x04000F1C RID: 3868
		private static readonly IntPtr NativeMethodInfoPtr_set_TutorialDirector_Private_set_Void_TutorialDirector_0;

		// Token: 0x04000F1D RID: 3869
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeDirector_Public_get_TimeDirector_0;

		// Token: 0x04000F1E RID: 3870
		private static readonly IntPtr NativeMethodInfoPtr_set_TimeDirector_Private_set_Void_TimeDirector_0;

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeMethodInfoPtr_get_TimedEventDirector_Public_get_TimedEventDirector_0;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeMethodInfoPtr_set_TimedEventDirector_Private_set_Void_TimedEventDirector_0;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeMethodInfoPtr_get_AmbianceDirector_Public_get_AmbianceDirector_0;

		// Token: 0x04000F22 RID: 3874
		private static readonly IntPtr NativeMethodInfoPtr_set_AmbianceDirector_Private_set_Void_AmbianceDirector_0;

		// Token: 0x04000F23 RID: 3875
		private static readonly IntPtr NativeMethodInfoPtr_get_GadgetDirector_Public_get_GadgetDirector_0;

		// Token: 0x04000F24 RID: 3876
		private static readonly IntPtr NativeMethodInfoPtr_set_GadgetDirector_Private_set_Void_GadgetDirector_0;

		// Token: 0x04000F25 RID: 3877
		private static readonly IntPtr NativeMethodInfoPtr_get_ShopDirector_Public_get_ShopDirector_0;

		// Token: 0x04000F26 RID: 3878
		private static readonly IntPtr NativeMethodInfoPtr_set_ShopDirector_Private_set_Void_ShopDirector_0;

		// Token: 0x04000F27 RID: 3879
		private static readonly IntPtr NativeMethodInfoPtr_get_PopupDirector_Public_get_PopupDirector_0;

		// Token: 0x04000F28 RID: 3880
		private static readonly IntPtr NativeMethodInfoPtr_set_PopupDirector_Private_set_Void_PopupDirector_0;

		// Token: 0x04000F29 RID: 3881
		private static readonly IntPtr NativeMethodInfoPtr_get_TeleportNetwork_Public_get_TeleportNetwork_0;

		// Token: 0x04000F2A RID: 3882
		private static readonly IntPtr NativeMethodInfoPtr_set_TeleportNetwork_Public_set_Void_TeleportNetwork_0;

		// Token: 0x04000F2B RID: 3883
		private static readonly IntPtr NativeMethodInfoPtr_get_SceneParticleDirector_Public_get_SceneParticleDirector_0;

		// Token: 0x04000F2C RID: 3884
		private static readonly IntPtr NativeMethodInfoPtr_set_SceneParticleDirector_Public_set_Void_SceneParticleDirector_0;

		// Token: 0x04000F2D RID: 3885
		private static readonly IntPtr NativeMethodInfoPtr_get_ActorRegistry_Public_get_ActorRegistry_0;

		// Token: 0x04000F2E RID: 3886
		private static readonly IntPtr NativeMethodInfoPtr_set_ActorRegistry_Private_set_Void_ActorRegistry_0;

		// Token: 0x04000F2F RID: 3887
		private static readonly IntPtr NativeMethodInfoPtr_get_RegionRegistry_Public_get_RegionRegistry_0;

		// Token: 0x04000F30 RID: 3888
		private static readonly IntPtr NativeMethodInfoPtr_set_RegionRegistry_Private_set_Void_RegionRegistry_0;

		// Token: 0x04000F31 RID: 3889
		private static readonly IntPtr NativeMethodInfoPtr_get_GameModel_Public_get_GameModel_0;

		// Token: 0x04000F32 RID: 3890
		private static readonly IntPtr NativeMethodInfoPtr_set_GameModel_Private_set_Void_GameModel_0;

		// Token: 0x04000F33 RID: 3891
		private static readonly IntPtr NativeMethodInfoPtr_get_SECTRDirector_Public_get_SECTRDirector_0;

		// Token: 0x04000F34 RID: 3892
		private static readonly IntPtr NativeMethodInfoPtr_get_PaletteDirector_Public_get_PaletteDirector_0;

		// Token: 0x04000F35 RID: 3893
		private static readonly IntPtr NativeMethodInfoPtr_set_PaletteDirector_Private_set_Void_PaletteDirector_0;

		// Token: 0x04000F36 RID: 3894
		private static readonly IntPtr NativeMethodInfoPtr_get_SpendableDirector_Public_get_SpendableDirector_0;

		// Token: 0x04000F37 RID: 3895
		private static readonly IntPtr NativeMethodInfoPtr_set_SpendableDirector_Private_set_Void_SpendableDirector_0;

		// Token: 0x04000F38 RID: 3896
		private static readonly IntPtr NativeMethodInfoPtr_get_PauseMenuDirector_Public_get_PauseMenuDirector_0;

		// Token: 0x04000F39 RID: 3897
		private static readonly IntPtr NativeMethodInfoPtr_set_PauseMenuDirector_Private_set_Void_PauseMenuDirector_0;

		// Token: 0x04000F3A RID: 3898
		private static readonly IntPtr NativeMethodInfoPtr_get_SceneAnalyticsSender_Public_get_SceneAnalyticsSender_0;

		// Token: 0x04000F3B RID: 3899
		private static readonly IntPtr NativeMethodInfoPtr_set_SceneAnalyticsSender_Private_set_Void_SceneAnalyticsSender_0;

		// Token: 0x04000F3C RID: 3900
		private static readonly IntPtr NativeMethodInfoPtr_get_SlimePlexerRaycastScheduler_Public_get_SlimePlexerRaycastScheduler_0;

		// Token: 0x04000F3D RID: 3901
		private static readonly IntPtr NativeMethodInfoPtr_set_SlimePlexerRaycastScheduler_Private_set_Void_SlimePlexerRaycastScheduler_0;

		// Token: 0x04000F3E RID: 3902
		private static readonly IntPtr NativeMethodInfoPtr_get_ActiveActorTracker_Public_get_ActiveActorTracker_0;

		// Token: 0x04000F3F RID: 3903
		private static readonly IntPtr NativeMethodInfoPtr_set_ActiveActorTracker_Private_set_Void_ActiveActorTracker_0;

		// Token: 0x04000F40 RID: 3904
		private static readonly IntPtr NativeMethodInfoPtr_get_FXDirector_Public_get_FXDirector_0;

		// Token: 0x04000F41 RID: 3905
		private static readonly IntPtr NativeMethodInfoPtr_set_FXDirector_Private_set_Void_FXDirector_0;

		// Token: 0x04000F42 RID: 3906
		private static readonly IntPtr NativeMethodInfoPtr_get_PrismaDirector_Public_get_PrismaDirector_0;

		// Token: 0x04000F43 RID: 3907
		private static readonly IntPtr NativeMethodInfoPtr_set_PrismaDirector_Private_set_Void_PrismaDirector_0;

		// Token: 0x04000F44 RID: 3908
		private static readonly IntPtr NativeMethodInfoPtr_get_EnergyBeamDirector_Public_get_EnergyBeamDirector_0;

		// Token: 0x04000F45 RID: 3909
		private static readonly IntPtr NativeMethodInfoPtr_set_EnergyBeamDirector_Private_set_Void_EnergyBeamDirector_0;

		// Token: 0x04000F46 RID: 3910
		private static readonly IntPtr NativeMethodInfoPtr_get_CullingGroupManager_Public_get_CullingGroupManager_0;

		// Token: 0x04000F47 RID: 3911
		private static readonly IntPtr NativeMethodInfoPtr_set_CullingGroupManager_Private_set_Void_CullingGroupManager_0;

		// Token: 0x04000F48 RID: 3912
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneDirector_Public_get_DroneDirector_0;

		// Token: 0x04000F49 RID: 3913
		private static readonly IntPtr NativeMethodInfoPtr_set_DroneDirector_Private_set_Void_DroneDirector_0;

		// Token: 0x04000F4A RID: 3914
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDronePointDirector_Public_get_ExplorerDronePointDirector_0;

		// Token: 0x04000F4B RID: 3915
		private static readonly IntPtr NativeMethodInfoPtr_set_ExplorerDronePointDirector_Private_set_Void_ExplorerDronePointDirector_0;

		// Token: 0x04000F4C RID: 3916
		private static readonly IntPtr NativeMethodInfoPtr_get_RadiantSlimeDirector_Public_get_RadiantSlimeDirector_0;

		// Token: 0x04000F4D RID: 3917
		private static readonly IntPtr NativeMethodInfoPtr_set_RadiantSlimeDirector_Private_set_Void_RadiantSlimeDirector_0;

		// Token: 0x04000F4E RID: 3918
		private static readonly IntPtr NativeMethodInfoPtr_get_SanctuaryRoomDirector_Public_get_SanctuaryRoomDirector_0;

		// Token: 0x04000F4F RID: 3919
		private static readonly IntPtr NativeMethodInfoPtr_set_SanctuaryRoomDirector_Private_set_Void_SanctuaryRoomDirector_0;

		// Token: 0x04000F50 RID: 3920
		private static readonly IntPtr NativeMethodInfoPtr_get_SanctuaryDirector_Public_get_SanctuaryDirector_0;

		// Token: 0x04000F51 RID: 3921
		private static readonly IntPtr NativeMethodInfoPtr_set_SanctuaryDirector_Private_set_Void_SanctuaryDirector_0;

		// Token: 0x04000F52 RID: 3922
		private static readonly IntPtr NativeMethodInfoPtr_get_PinnedRecipeDirector_Public_get_PinnedRecipeDirector_0;

		// Token: 0x04000F53 RID: 3923
		private static readonly IntPtr NativeMethodInfoPtr_get_MapDirector_Public_get_MapDirector_0;

		// Token: 0x04000F54 RID: 3924
		private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_get_GameObject_0;

		// Token: 0x04000F55 RID: 3925
		private static readonly IntPtr NativeMethodInfoPtr_set_Player_Public_set_Void_GameObject_0;

		// Token: 0x04000F56 RID: 3926
		private static readonly IntPtr NativeMethodInfoPtr_get_Camera_Public_get_GameObject_0;

		// Token: 0x04000F57 RID: 3927
		private static readonly IntPtr NativeMethodInfoPtr_set_Camera_Public_set_Void_GameObject_0;

		// Token: 0x04000F58 RID: 3928
		private static readonly IntPtr NativeMethodInfoPtr_get_PlayerZoneTracker_Public_get_PlayerZoneTracker_0;

		// Token: 0x04000F59 RID: 3929
		private static readonly IntPtr NativeMethodInfoPtr_set_PlayerZoneTracker_Private_set_Void_PlayerZoneTracker_0;

		// Token: 0x04000F5A RID: 3930
		private static readonly IntPtr NativeMethodInfoPtr_get_VacVisible_Public_get_ScriptedBool_0;

		// Token: 0x04000F5B RID: 3931
		private static readonly IntPtr NativeMethodInfoPtr_get_HudVisible_Public_get_ScriptedBool_0;

		// Token: 0x04000F5C RID: 3932
		private static readonly IntPtr NativeMethodInfoPtr_add_onEarlySessionEnded_Public_add_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04000F5D RID: 3933
		private static readonly IntPtr NativeMethodInfoPtr_remove_onEarlySessionEnded_Public_rem_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04000F5E RID: 3934
		private static readonly IntPtr NativeMethodInfoPtr_add_onSessionEnded_Public_add_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04000F5F RID: 3935
		private static readonly IntPtr NativeMethodInfoPtr_remove_onSessionEnded_Public_rem_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04000F60 RID: 3936
		private static readonly IntPtr NativeMethodInfoPtr_add_onSessionStarted_Public_add_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04000F61 RID: 3937
		private static readonly IntPtr NativeMethodInfoPtr_remove_onSessionStarted_Public_rem_Void_OnSessionChanged_Delegate_0;

		// Token: 0x04000F62 RID: 3938
		private static readonly IntPtr NativeMethodInfoPtr_get_WeatherRegistry_Public_get_WeatherRegistry_0;

		// Token: 0x04000F63 RID: 3939
		private static readonly IntPtr NativeMethodInfoPtr_set_WeatherRegistry_Private_set_Void_WeatherRegistry_0;

		// Token: 0x04000F64 RID: 3940
		private static readonly IntPtr NativeMethodInfoPtr_get_LiquidRegistry_Public_get_LiquidSourceRegistry_0;

		// Token: 0x04000F65 RID: 3941
		private static readonly IntPtr NativeMethodInfoPtr_InitializeForPlayInEditor_Private_Static_Void_0;

		// Token: 0x04000F66 RID: 3942
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_Void_0;

		// Token: 0x04000F67 RID: 3943
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000F68 RID: 3944
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000F69 RID: 3945
		private static readonly IntPtr NativeMethodInfoPtr_ToggleVacVisible_Private_Void_InputEventData_0;

		// Token: 0x04000F6A RID: 3946
		private static readonly IntPtr NativeMethodInfoPtr_ToggleHudVisible_Private_Void_InputEventData_0;

		// Token: 0x04000F6B RID: 3947
		private static readonly IntPtr NativeMethodInfoPtr_PreloadObjectPoolOnState_Private_Void_ObjectPool_String_StartupPoolMode_0;

		// Token: 0x04000F6C RID: 3948
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04000F6D RID: 3949
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Public_Void_0;

		// Token: 0x04000F6E RID: 3950
		private static readonly IntPtr NativeMethodInfoPtr_NoteGameFullyLoaded_Public_Void_0;

		// Token: 0x04000F6F RID: 3951
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0;

		// Token: 0x04000F70 RID: 3952
		private static readonly IntPtr NativeMethodInfoPtr_OnSessionStarted_Public_Void_0;

		// Token: 0x04000F71 RID: 3953
		private static readonly IntPtr NativeMethodInfoPtr_OnSessionEnded_Public_Void_0;

		// Token: 0x04000F72 RID: 3954
		private static readonly IntPtr NativeMethodInfoPtr_IsZoneUnlocked_Public_Boolean_ZoneDefinition_0;

		// Token: 0x04000F73 RID: 3955
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F98 RID: 3992
		public sealed class SceneLoadDelegate : MulticastDelegate
		{
			// Token: 0x06014285 RID: 82565 RVA: 0x004EBD9C File Offset: 0x004E9F9C
			// Note: this type is marked as 'beforefieldinit'.
			static SceneLoadDelegate()
			{
				Il2CppClassPointerStore<SceneContext.SceneLoadDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "SceneLoadDelegate");
				SceneContext.SceneLoadDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.SceneLoadDelegate>.NativeClassPtr, 100666056);
				SceneContext.SceneLoadDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SceneContext_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.SceneLoadDelegate>.NativeClassPtr, 100666057);
				SceneContext.SceneLoadDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_SceneContext_Action_1_SceneLoadErrorData_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.SceneLoadDelegate>.NativeClassPtr, 100666058);
				SceneContext.SceneLoadDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.SceneLoadDelegate>.NativeClassPtr, 100666059);
			}

			// Token: 0x06014286 RID: 82566 RVA: 0x004EBE10 File Offset: 0x004EA010
			[CallerCount(513)]
			[CachedScanResults(RefRangeStart = 33100, RefRangeEnd = 33613, XrefRangeStart = 33100, XrefRangeEnd = 33613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SceneLoadDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneContext.SceneLoadDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.SceneLoadDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014287 RID: 82567 RVA: 0x004EBE6C File Offset: 0x004EA06C
			[CallerCount(0)]
			public unsafe void Invoke(SceneContext ctx, Action<SceneLoadErrorData> onFail = null)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.SceneLoadDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SceneContext_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014288 RID: 82568 RVA: 0x004EBEC0 File Offset: 0x004EA0C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(SceneContext ctx, Action<SceneLoadErrorData> onFail, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.SceneLoadDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_SceneContext_Action_1_SceneLoadErrorData_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06014289 RID: 82569 RVA: 0x004EBF48 File Offset: 0x004EA148
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.SceneLoadDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601428A RID: 82570 RVA: 0x000AD6ED File Offset: 0x000AB8ED
			public SceneLoadDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601428B RID: 82571 RVA: 0x000AD6F6 File Offset: 0x000AB8F6
			public static implicit operator SceneContext.SceneLoadDelegate(Action<SceneContext, Action<SceneLoadErrorData>> A_0)
			{
				return DelegateSupport.ConvertDelegate<SceneContext.SceneLoadDelegate>(A_0);
			}

			// Token: 0x0601428C RID: 82572 RVA: 0x000AD6FE File Offset: 0x000AB8FE
			public static SceneContext.SceneLoadDelegate operator +(SceneContext.SceneLoadDelegate A_0, SceneContext.SceneLoadDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<SceneContext.SceneLoadDelegate>();
			}

			// Token: 0x0601428D RID: 82573 RVA: 0x000AD70C File Offset: 0x000AB90C
			public static SceneContext.SceneLoadDelegate operator -(SceneContext.SceneLoadDelegate A_0, SceneContext.SceneLoadDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<SceneContext.SceneLoadDelegate>();
				}
				return result;
			}

			// Token: 0x0400D033 RID: 53299
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400D034 RID: 53300
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SceneContext_Action_1_SceneLoadErrorData_0;

			// Token: 0x0400D035 RID: 53301
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_SceneContext_Action_1_SceneLoadErrorData_AsyncCallback_Object_0;

			// Token: 0x0400D036 RID: 53302
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000F99 RID: 3993
		public sealed class PlayerUpdatedDelegate : MulticastDelegate
		{
			// Token: 0x0601428E RID: 82574 RVA: 0x004EBF8C File Offset: 0x004EA18C
			// Note: this type is marked as 'beforefieldinit'.
			static PlayerUpdatedDelegate()
			{
				Il2CppClassPointerStore<SceneContext.PlayerUpdatedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "PlayerUpdatedDelegate");
				SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.PlayerUpdatedDelegate>.NativeClassPtr, 100666060);
				SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.PlayerUpdatedDelegate>.NativeClassPtr, 100666061);
				SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GameObject_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.PlayerUpdatedDelegate>.NativeClassPtr, 100666062);
				SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.PlayerUpdatedDelegate>.NativeClassPtr, 100666063);
			}

			// Token: 0x0601428F RID: 82575 RVA: 0x004EC000 File Offset: 0x004EA200
			[CallerCount(31)]
			[CachedScanResults(RefRangeStart = 56896, RefRangeEnd = 56927, XrefRangeStart = 56896, XrefRangeEnd = 56927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlayerUpdatedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneContext.PlayerUpdatedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014290 RID: 82576 RVA: 0x004EC05C File Offset: 0x004EA25C
			[CallerCount(0)]
			public unsafe void Invoke(GameObject player)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014291 RID: 82577 RVA: 0x004EC0A0 File Offset: 0x004EA2A0
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(GameObject player, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GameObject_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06014292 RID: 82578 RVA: 0x004EC114 File Offset: 0x004EA314
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.PlayerUpdatedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014293 RID: 82579 RVA: 0x000AD71D File Offset: 0x000AB91D
			public PlayerUpdatedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06014294 RID: 82580 RVA: 0x000AD726 File Offset: 0x000AB926
			public static implicit operator SceneContext.PlayerUpdatedDelegate(Action<GameObject> A_0)
			{
				return DelegateSupport.ConvertDelegate<SceneContext.PlayerUpdatedDelegate>(A_0);
			}

			// Token: 0x06014295 RID: 82581 RVA: 0x000AD72E File Offset: 0x000AB92E
			public static SceneContext.PlayerUpdatedDelegate operator +(SceneContext.PlayerUpdatedDelegate A_0, SceneContext.PlayerUpdatedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<SceneContext.PlayerUpdatedDelegate>();
			}

			// Token: 0x06014296 RID: 82582 RVA: 0x000AD73C File Offset: 0x000AB93C
			public static SceneContext.PlayerUpdatedDelegate operator -(SceneContext.PlayerUpdatedDelegate A_0, SceneContext.PlayerUpdatedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<SceneContext.PlayerUpdatedDelegate>();
				}
				return result;
			}

			// Token: 0x0400D037 RID: 53303
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400D038 RID: 53304
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GameObject_0;

			// Token: 0x0400D039 RID: 53305
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GameObject_AsyncCallback_Object_0;

			// Token: 0x0400D03A RID: 53306
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000F9A RID: 3994
		public sealed class OnSessionChanged_Delegate : MulticastDelegate
		{
			// Token: 0x06014297 RID: 82583 RVA: 0x004EC158 File Offset: 0x004EA358
			// Note: this type is marked as 'beforefieldinit'.
			static OnSessionChanged_Delegate()
			{
				Il2CppClassPointerStore<SceneContext.OnSessionChanged_Delegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SceneContext>.NativeClassPtr, "OnSessionChanged_Delegate");
				SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.OnSessionChanged_Delegate>.NativeClassPtr, 100666064);
				SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.OnSessionChanged_Delegate>.NativeClassPtr, 100666065);
				SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.OnSessionChanged_Delegate>.NativeClassPtr, 100666066);
				SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneContext.OnSessionChanged_Delegate>.NativeClassPtr, 100666067);
			}

			// Token: 0x06014298 RID: 82584 RVA: 0x004EC1CC File Offset: 0x004EA3CC
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnSessionChanged_Delegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneContext.OnSessionChanged_Delegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014299 RID: 82585 RVA: 0x004EC228 File Offset: 0x004EA428
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601429A RID: 82586 RVA: 0x004EC25C File Offset: 0x004EA45C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0601429B RID: 82587 RVA: 0x004EC2C0 File Offset: 0x004EA4C0
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneContext.OnSessionChanged_Delegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601429C RID: 82588 RVA: 0x000AD74D File Offset: 0x000AB94D
			public OnSessionChanged_Delegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601429D RID: 82589 RVA: 0x000AD756 File Offset: 0x000AB956
			public static implicit operator SceneContext.OnSessionChanged_Delegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<SceneContext.OnSessionChanged_Delegate>(A_0);
			}

			// Token: 0x0601429E RID: 82590 RVA: 0x000AD75E File Offset: 0x000AB95E
			public static SceneContext.OnSessionChanged_Delegate operator +(SceneContext.OnSessionChanged_Delegate A_0, SceneContext.OnSessionChanged_Delegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<SceneContext.OnSessionChanged_Delegate>();
			}

			// Token: 0x0601429F RID: 82591 RVA: 0x000AD76C File Offset: 0x000AB96C
			public static SceneContext.OnSessionChanged_Delegate operator -(SceneContext.OnSessionChanged_Delegate A_0, SceneContext.OnSessionChanged_Delegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<SceneContext.OnSessionChanged_Delegate>();
				}
				return result;
			}

			// Token: 0x0400D03B RID: 53307
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400D03C RID: 53308
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x0400D03D RID: 53309
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x0400D03E RID: 53310
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
