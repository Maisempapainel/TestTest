using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.Map;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Animation;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Audio;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Components;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Interaction.Focus;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000889 RID: 2185
	public class DroneProgramMenu : MonoBehaviour
	{
		// Token: 0x0600B0E3 RID: 45283 RVA: 0x0031ACCC File Offset: 0x00318ECC
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramMenu()
		{
			Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneProgramMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr);
			DroneProgramMenu.NativeFieldInfoPtr_OptionPickerOpenChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "OptionPickerOpenChanged");
			DroneProgramMenu.NativeFieldInfoPtr__targetButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_targetButton");
			DroneProgramMenu.NativeFieldInfoPtr__targetSourceButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_targetSourceButton");
			DroneProgramMenu.NativeFieldInfoPtr__destinationButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_destinationButton");
			DroneProgramMenu.NativeFieldInfoPtr__batteryWidget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_batteryWidget");
			DroneProgramMenu.NativeFieldInfoPtr__modeWidget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_modeWidget");
			DroneProgramMenu.NativeFieldInfoPtr__locationWidget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_locationWidget");
			DroneProgramMenu.NativeFieldInfoPtr__headerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_headerLabel");
			DroneProgramMenu.NativeFieldInfoPtr__descriptionLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_descriptionLabel");
			DroneProgramMenu.NativeFieldInfoPtr__activeLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_activeLabel");
			DroneProgramMenu.NativeFieldInfoPtr__activeLabelIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_activeLabelIcon");
			DroneProgramMenu.NativeFieldInfoPtr__droneLargeIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_droneLargeIcon");
			DroneProgramMenu.NativeFieldInfoPtr__droneActiveFader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_droneActiveFader");
			DroneProgramMenu.NativeFieldInfoPtr__warningContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_warningContainer");
			DroneProgramMenu.NativeFieldInfoPtr__warningLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_warningLabel");
			DroneProgramMenu.NativeFieldInfoPtr__viewSwitcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_viewSwitcher");
			DroneProgramMenu.NativeFieldInfoPtr__optionPicker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_optionPicker");
			DroneProgramMenu.NativeFieldInfoPtr__optionSubPageFocusTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_optionSubPageFocusTarget");
			DroneProgramMenu.NativeFieldInfoPtr__targetPickerSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_targetPickerSetup");
			DroneProgramMenu.NativeFieldInfoPtr__sourcePickerSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_sourcePickerSetup");
			DroneProgramMenu.NativeFieldInfoPtr__destinationPickerSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_destinationPickerSetup");
			DroneProgramMenu.NativeFieldInfoPtr__inputLegend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_inputLegend");
			DroneProgramMenu.NativeFieldInfoPtr__revertAllEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_revertAllEvent");
			DroneProgramMenu.NativeFieldInfoPtr__activateEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_activateEvent");
			DroneProgramMenu.NativeFieldInfoPtr__programPageInputRegistrar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_programPageInputRegistrar");
			DroneProgramMenu.NativeFieldInfoPtr__revertAllCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_revertAllCue");
			DroneProgramMenu.NativeFieldInfoPtr__applyProgramCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_applyProgramCue");
			DroneProgramMenu.NativeFieldInfoPtr__validProgramReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_validProgramReady");
			DroneProgramMenu.NativeFieldInfoPtr__optionConfirmed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_optionConfirmed");
			DroneProgramMenu.NativeFieldInfoPtr__invalidSelectionAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_invalidSelectionAudioCue");
			DroneProgramMenu.NativeFieldInfoPtr__eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_eventDirector");
			DroneProgramMenu.NativeFieldInfoPtr__zoneMappings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_zoneMappings");
			DroneProgramMenu.NativeFieldInfoPtr__conservatoryZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_conservatoryZone");
			DroneProgramMenu.NativeFieldInfoPtr__displayConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_displayConfiguration");
			DroneProgramMenu.NativeFieldInfoPtr__droneActiveConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_droneActiveConfiguration");
			DroneProgramMenu.NativeFieldInfoPtr__droneInactiveConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_droneInactiveConfiguration");
			DroneProgramMenu.NativeFieldInfoPtr__iconConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_iconConfig");
			DroneProgramMenu.NativeFieldInfoPtr__targetTypeGroupSortOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_targetTypeGroupSortOrder");
			DroneProgramMenu.NativeFieldInfoPtr__marketConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_marketConfig");
			DroneProgramMenu.NativeFieldInfoPtr__batteryLevelFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_batteryLevelFormat");
			DroneProgramMenu.NativeFieldInfoPtr__rancherDroneDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_rancherDroneDescription");
			DroneProgramMenu.NativeFieldInfoPtr__explorerDroneDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_explorerDroneDescription");
			DroneProgramMenu.NativeFieldInfoPtr__droneTitleFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_droneTitleFormat");
			DroneProgramMenu.NativeFieldInfoPtr__noOptionsInArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_noOptionsInArea");
			DroneProgramMenu.NativeFieldInfoPtr__incompleteProgramWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_incompleteProgramWarning");
			DroneProgramMenu.NativeFieldInfoPtr__cargoDropWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_cargoDropWarning");
			DroneProgramMenu.NativeFieldInfoPtr__activeStateSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_activeStateSprite");
			DroneProgramMenu.NativeFieldInfoPtr__inactiveStateSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_inactiveStateSprite");
			DroneProgramMenu.NativeFieldInfoPtr__viewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_viewModel");
			DroneProgramMenu.NativeFieldInfoPtr__hadValidSelectedProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_hadValidSelectedProgram");
			DroneProgramMenu.NativeFieldInfoPtr__hadValidAppliedProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_hadValidAppliedProgram");
			DroneProgramMenu.NativeFieldInfoPtr__playSelectionInvalidNextFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_playSelectionInvalidNextFrame");
			DroneProgramMenu.NativeFieldInfoPtr__sortedTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_sortedTargets");
			DroneProgramMenu.NativeFieldInfoPtr__sortedDestinations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_sortedDestinations");
			DroneProgramMenu.NativeFieldInfoPtr__sortedSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "_sortedSources");
			DroneProgramMenu.NativeMethodInfoPtr_add_OptionPickerOpenChanged_Public_add_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685010);
			DroneProgramMenu.NativeMethodInfoPtr_remove_OptionPickerOpenChanged_Public_rem_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685011);
			DroneProgramMenu.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685012);
			DroneProgramMenu.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685013);
			DroneProgramMenu.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685014);
			DroneProgramMenu.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685015);
			DroneProgramMenu.NativeMethodInfoPtr_HandleDestinationOptionsChanged_Private_Void_DroneProgramDestinationViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685016);
			DroneProgramMenu.NativeMethodInfoPtr_HandleSourceOptionsChanged_Private_Void_DroneProgramSourceViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685017);
			DroneProgramMenu.NativeMethodInfoPtr_HandleTargetOptionsChanged_Private_Void_DroneProgramTargetViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685018);
			DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneBattery_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685019);
			DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneMode_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685020);
			DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneLocation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685021);
			DroneProgramMenu.NativeMethodInfoPtr_UnbindViewModel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685022);
			DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneActiveState_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685023);
			DroneProgramMenu.NativeMethodInfoPtr_HandleAnyOptionValueChanged_Private_Void_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685024);
			DroneProgramMenu.NativeMethodInfoPtr_HandleClearAllOptions_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685025);
			DroneProgramMenu.NativeMethodInfoPtr_HandleActivateDrone_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685026);
			DroneProgramMenu.NativeMethodInfoPtr_HandleSelectionsApplied_Private_Void_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685027);
			DroneProgramMenu.NativeMethodInfoPtr_GetSortedTargetOptions_Private_IReadOnlyList_1_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685028);
			DroneProgramMenu.NativeMethodInfoPtr_CompareOptionsGeneric_Private_Static_Int32_IDroneUIProgramDefinition_IDroneUIProgramDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685029);
			DroneProgramMenu.NativeMethodInfoPtr_GetSortedSourceOptions_Public_IReadOnlyList_1_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685030);
			DroneProgramMenu.NativeMethodInfoPtr_GetSortedDestinationOptions_Public_IReadOnlyList_1_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685031);
			DroneProgramMenu.NativeMethodInfoPtr_ChangeDestination_Private_Void_DroneProgramOptionButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685032);
			DroneProgramMenu.NativeMethodInfoPtr_HandleDestinationSubmitted_Private_Void_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685033);
			DroneProgramMenu.NativeMethodInfoPtr_ChangeSource_Private_Void_DroneProgramOptionButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685034);
			DroneProgramMenu.NativeMethodInfoPtr_HandleSourceSubmitted_Private_Void_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685035);
			DroneProgramMenu.NativeMethodInfoPtr_ChangeTarget_Private_Void_DroneProgramOptionButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685036);
			DroneProgramMenu.NativeMethodInfoPtr_HandleTargetSubmitted_Private_Void_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685037);
			DroneProgramMenu.NativeMethodInfoPtr_OpenOptionPicker_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685038);
			DroneProgramMenu.NativeMethodInfoPtr_CloseOptionPicker_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685039);
			DroneProgramMenu.NativeMethodInfoPtr_UpdateWarning_Private_Void_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685040);
			DroneProgramMenu.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685041);
			DroneProgramMenu.NativeMethodInfoPtr_UnityEngine_EventSystems_ICancelHandler_OnCancel_Private_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685042);
			DroneProgramMenu.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, 100685043);
		}

		// Token: 0x0600B0E4 RID: 45284 RVA: 0x0031B3F0 File Offset: 0x003195F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225346, XrefRangeEnd = 225351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OptionPickerOpenChanged(Action<bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_add_OptionPickerOpenChanged_Public_add_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0E5 RID: 45285 RVA: 0x0031B434 File Offset: 0x00319634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225351, XrefRangeEnd = 225356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OptionPickerOpenChanged(Action<bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_remove_OptionPickerOpenChanged_Public_rem_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0E6 RID: 45286 RVA: 0x0031B478 File Offset: 0x00319678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225356, XrefRangeEnd = 225361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0E7 RID: 45287 RVA: 0x0031B4AC File Offset: 0x003196AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225361, XrefRangeEnd = 225406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0E8 RID: 45288 RVA: 0x0031B4E0 File Offset: 0x003196E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225406, XrefRangeEnd = 225407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0E9 RID: 45289 RVA: 0x0031B514 File Offset: 0x00319714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225535, RefRangeEnd = 225536, XrefRangeStart = 225407, XrefRangeEnd = 225535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewModel(DroneProgramViewModel viewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(viewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0EA RID: 45290 RVA: 0x0031B558 File Offset: 0x00319758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225554, RefRangeEnd = 225555, XrefRangeStart = 225536, XrefRangeEnd = 225554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDestinationOptionsChanged(DroneProgramDestinationViewModel destinationViewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinationViewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleDestinationOptionsChanged_Private_Void_DroneProgramDestinationViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0EB RID: 45291 RVA: 0x0031B59C File Offset: 0x0031979C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225573, RefRangeEnd = 225574, XrefRangeStart = 225555, XrefRangeEnd = 225573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSourceOptionsChanged(DroneProgramSourceViewModel sourceViewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceViewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleSourceOptionsChanged_Private_Void_DroneProgramSourceViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0EC RID: 45292 RVA: 0x0031B5E0 File Offset: 0x003197E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225589, RefRangeEnd = 225590, XrefRangeStart = 225574, XrefRangeEnd = 225589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTargetOptionsChanged(DroneProgramTargetViewModel targetViewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetViewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleTargetOptionsChanged_Private_Void_DroneProgramTargetViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0ED RID: 45293 RVA: 0x0031B624 File Offset: 0x00319824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225619, RefRangeEnd = 225620, XrefRangeStart = 225590, XrefRangeEnd = 225619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDroneBattery()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneBattery_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0EE RID: 45294 RVA: 0x0031B658 File Offset: 0x00319858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225620, XrefRangeEnd = 225629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDroneMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneMode_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0EF RID: 45295 RVA: 0x0031B68C File Offset: 0x0031988C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225647, RefRangeEnd = 225648, XrefRangeStart = 225629, XrefRangeEnd = 225647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDroneLocation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneLocation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F0 RID: 45296 RVA: 0x0031B6C0 File Offset: 0x003198C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 225672, RefRangeEnd = 225674, XrefRangeStart = 225648, XrefRangeEnd = 225672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindViewModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UnbindViewModel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F1 RID: 45297 RVA: 0x0031B6F4 File Offset: 0x003198F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 225698, RefRangeEnd = 225700, XrefRangeStart = 225674, XrefRangeEnd = 225698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDroneActiveState(bool applyImmediately = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref applyImmediately;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UpdateDroneActiveState_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F2 RID: 45298 RVA: 0x0031B734 File Offset: 0x00319934
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 225751, RefRangeEnd = 225754, XrefRangeStart = 225700, XrefRangeEnd = 225751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleAnyOptionValueChanged(ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleAnyOptionValueChanged_Private_Void_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F3 RID: 45299 RVA: 0x0031B774 File Offset: 0x00319974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225754, XrefRangeEnd = 225812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleClearAllOptions(InputEventData evtData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref evtData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleClearAllOptions_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F4 RID: 45300 RVA: 0x0031B7B4 File Offset: 0x003199B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225812, XrefRangeEnd = 225815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleActivateDrone(InputEventData arg0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref arg0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleActivateDrone_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F5 RID: 45301 RVA: 0x0031B7F4 File Offset: 0x003199F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225815, XrefRangeEnd = 225817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSelectionsApplied(DroneProgramViewModel obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleSelectionsApplied_Private_Void_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0F6 RID: 45302 RVA: 0x0031B838 File Offset: 0x00319A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225817, XrefRangeEnd = 225819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<DroneTargetOptionEntry> GetSortedTargetOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_GetSortedTargetOptions_Private_IReadOnlyList_1_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneTargetOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B0F7 RID: 45303 RVA: 0x0031B878 File Offset: 0x00319A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225819, XrefRangeEnd = 225824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOptionsGeneric(IDroneUIProgramDefinition a, IDroneUIProgramDefinition b)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_CompareOptionsGeneric_Private_Static_Int32_IDroneUIProgramDefinition_IDroneUIProgramDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B0F8 RID: 45304 RVA: 0x0031B8CC File Offset: 0x00319ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225824, XrefRangeEnd = 225842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<DroneSourceOptionEntry> GetSortedSourceOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_GetSortedSourceOptions_Public_IReadOnlyList_1_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneSourceOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B0F9 RID: 45305 RVA: 0x0031B90C File Offset: 0x00319B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225842, XrefRangeEnd = 225860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<DroneDestinationOptionEntry> GetSortedDestinationOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_GetSortedDestinationOptions_Public_IReadOnlyList_1_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneDestinationOptionEntry>>(intPtr3) : null;
		}

		// Token: 0x0600B0FA RID: 45306 RVA: 0x0031B94C File Offset: 0x00319B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225860, XrefRangeEnd = 225895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeDestination(DroneProgramOptionButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_ChangeDestination_Private_Void_DroneProgramOptionButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0FB RID: 45307 RVA: 0x0031B990 File Offset: 0x00319B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225895, XrefRangeEnd = 225903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDestinationSubmitted(IUIDisplayData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleDestinationSubmitted_Private_Void_IUIDisplayData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0FC RID: 45308 RVA: 0x0031B9D4 File Offset: 0x00319BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225903, XrefRangeEnd = 225938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeSource(DroneProgramOptionButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_ChangeSource_Private_Void_DroneProgramOptionButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0FD RID: 45309 RVA: 0x0031BA18 File Offset: 0x00319C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225938, XrefRangeEnd = 225946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSourceSubmitted(IUIDisplayData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleSourceSubmitted_Private_Void_IUIDisplayData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0FE RID: 45310 RVA: 0x0031BA5C File Offset: 0x00319C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225946, XrefRangeEnd = 225964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeTarget(DroneProgramOptionButton button)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_ChangeTarget_Private_Void_DroneProgramOptionButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0FF RID: 45311 RVA: 0x0031BAA0 File Offset: 0x00319CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225964, XrefRangeEnd = 225972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTargetSubmitted(IUIDisplayData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_HandleTargetSubmitted_Private_Void_IUIDisplayData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B100 RID: 45312 RVA: 0x0031BAE4 File Offset: 0x00319CE4
		[CallerCount(0)]
		public unsafe bool OpenOptionPicker()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_OpenOptionPicker_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B101 RID: 45313 RVA: 0x0031BB20 File Offset: 0x00319D20
		[CallerCount(0)]
		public unsafe bool CloseOptionPicker()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_CloseOptionPicker_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B102 RID: 45314 RVA: 0x0031BB5C File Offset: 0x00319D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225972, XrefRangeEnd = 225976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateWarning(LocalizedString warning)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(warning);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UpdateWarning_Private_Void_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B103 RID: 45315 RVA: 0x0031BBA0 File Offset: 0x00319DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225976, XrefRangeEnd = 225977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B104 RID: 45316 RVA: 0x0031BBD4 File Offset: 0x00319DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225977, XrefRangeEnd = 225978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_EventSystems_ICancelHandler_OnCancel(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr_UnityEngine_EventSystems_ICancelHandler_OnCancel_Private_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B105 RID: 45317 RVA: 0x0031BC18 File Offset: 0x00319E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225978, XrefRangeEnd = 226007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramMenu() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B106 RID: 45318 RVA: 0x0005E6E0 File Offset: 0x0005C8E0
		public DroneProgramMenu(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003787 RID: 14215
		// (get) Token: 0x0600B107 RID: 45319 RVA: 0x0031BC54 File Offset: 0x00319E54
		// (set) Token: 0x0600B108 RID: 45320 RVA: 0x0005E6E9 File Offset: 0x0005C8E9
		public unsafe Action<bool> OptionPickerOpenChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr_OptionPickerOpenChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr_OptionPickerOpenChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003788 RID: 14216
		// (get) Token: 0x0600B109 RID: 45321 RVA: 0x0031BC84 File Offset: 0x00319E84
		// (set) Token: 0x0600B10A RID: 45322 RVA: 0x0005E708 File Offset: 0x0005C908
		public unsafe DroneProgramOptionButton _targetButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramOptionButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003789 RID: 14217
		// (get) Token: 0x0600B10B RID: 45323 RVA: 0x0031BCB4 File Offset: 0x00319EB4
		// (set) Token: 0x0600B10C RID: 45324 RVA: 0x0005E727 File Offset: 0x0005C927
		public unsafe DroneProgramOptionButton _targetSourceButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetSourceButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramOptionButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetSourceButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700378A RID: 14218
		// (get) Token: 0x0600B10D RID: 45325 RVA: 0x0031BCE4 File Offset: 0x00319EE4
		// (set) Token: 0x0600B10E RID: 45326 RVA: 0x0005E746 File Offset: 0x0005C946
		public unsafe DroneProgramOptionButton _destinationButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__destinationButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramOptionButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__destinationButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700378B RID: 14219
		// (get) Token: 0x0600B10F RID: 45327 RVA: 0x0031BD14 File Offset: 0x00319F14
		// (set) Token: 0x0600B110 RID: 45328 RVA: 0x0005E765 File Offset: 0x0005C965
		public unsafe DroneInfoWidget _batteryWidget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__batteryWidget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneInfoWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__batteryWidget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700378C RID: 14220
		// (get) Token: 0x0600B111 RID: 45329 RVA: 0x0031BD44 File Offset: 0x00319F44
		// (set) Token: 0x0600B112 RID: 45330 RVA: 0x0005E784 File Offset: 0x0005C984
		public unsafe DroneInfoWidget _modeWidget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__modeWidget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneInfoWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__modeWidget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700378D RID: 14221
		// (get) Token: 0x0600B113 RID: 45331 RVA: 0x0031BD74 File Offset: 0x00319F74
		// (set) Token: 0x0600B114 RID: 45332 RVA: 0x0005E7A3 File Offset: 0x0005C9A3
		public unsafe DroneInfoWidget _locationWidget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__locationWidget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneInfoWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__locationWidget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700378E RID: 14222
		// (get) Token: 0x0600B115 RID: 45333 RVA: 0x0031BDA4 File Offset: 0x00319FA4
		// (set) Token: 0x0600B116 RID: 45334 RVA: 0x0005E7C2 File Offset: 0x0005C9C2
		public unsafe LocalizeStringEvent _headerLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__headerLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__headerLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700378F RID: 14223
		// (get) Token: 0x0600B117 RID: 45335 RVA: 0x0031BDD4 File Offset: 0x00319FD4
		// (set) Token: 0x0600B118 RID: 45336 RVA: 0x0005E7E1 File Offset: 0x0005C9E1
		public unsafe LocalizeStringEvent _descriptionLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__descriptionLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__descriptionLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003790 RID: 14224
		// (get) Token: 0x0600B119 RID: 45337 RVA: 0x0031BE04 File Offset: 0x0031A004
		// (set) Token: 0x0600B11A RID: 45338 RVA: 0x0005E800 File Offset: 0x0005CA00
		public unsafe LocalizeStringEvent _activeLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activeLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activeLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003791 RID: 14225
		// (get) Token: 0x0600B11B RID: 45339 RVA: 0x0031BE34 File Offset: 0x0031A034
		// (set) Token: 0x0600B11C RID: 45340 RVA: 0x0005E81F File Offset: 0x0005CA1F
		public unsafe Image _activeLabelIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activeLabelIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activeLabelIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003792 RID: 14226
		// (get) Token: 0x0600B11D RID: 45341 RVA: 0x0031BE64 File Offset: 0x0031A064
		// (set) Token: 0x0600B11E RID: 45342 RVA: 0x0005E83E File Offset: 0x0005CA3E
		public unsafe Image _droneLargeIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneLargeIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneLargeIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003793 RID: 14227
		// (get) Token: 0x0600B11F RID: 45343 RVA: 0x0031BE94 File Offset: 0x0031A094
		// (set) Token: 0x0600B120 RID: 45344 RVA: 0x0005E85D File Offset: 0x0005CA5D
		public unsafe ComponentInterface<IAnimatedFader> _droneActiveFader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneActiveFader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IAnimatedFader>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneActiveFader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003794 RID: 14228
		// (get) Token: 0x0600B121 RID: 45345 RVA: 0x0031BEC4 File Offset: 0x0031A0C4
		// (set) Token: 0x0600B122 RID: 45346 RVA: 0x0005E87C File Offset: 0x0005CA7C
		public unsafe GameObject _warningContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__warningContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__warningContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003795 RID: 14229
		// (get) Token: 0x0600B123 RID: 45347 RVA: 0x0031BEF4 File Offset: 0x0031A0F4
		// (set) Token: 0x0600B124 RID: 45348 RVA: 0x0005E89B File Offset: 0x0005CA9B
		public unsafe LocalizeStringEvent _warningLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__warningLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__warningLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003796 RID: 14230
		// (get) Token: 0x0600B125 RID: 45349 RVA: 0x0031BF24 File Offset: 0x0031A124
		// (set) Token: 0x0600B126 RID: 45350 RVA: 0x0005E8BA File Offset: 0x0005CABA
		public unsafe ViewSwitcher _viewSwitcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__viewSwitcher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewSwitcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__viewSwitcher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003797 RID: 14231
		// (get) Token: 0x0600B127 RID: 45351 RVA: 0x0031BF54 File Offset: 0x0031A154
		// (set) Token: 0x0600B128 RID: 45352 RVA: 0x0005E8D9 File Offset: 0x0005CAD9
		public unsafe DroneOptionPickerUI _optionPicker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__optionPicker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneOptionPickerUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__optionPicker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003798 RID: 14232
		// (get) Token: 0x0600B129 RID: 45353 RVA: 0x0031BF84 File Offset: 0x0031A184
		// (set) Token: 0x0600B12A RID: 45354 RVA: 0x0005E8F8 File Offset: 0x0005CAF8
		public unsafe FocusTarget _optionSubPageFocusTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__optionSubPageFocusTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__optionSubPageFocusTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003799 RID: 14233
		// (get) Token: 0x0600B12B RID: 45355 RVA: 0x0031BFB4 File Offset: 0x0031A1B4
		// (set) Token: 0x0600B12C RID: 45356 RVA: 0x0005E917 File Offset: 0x0005CB17
		public DroneOptionPickerUI.Setup _targetPickerSetup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetPickerSetup);
				return new DroneOptionPickerUI.Setup(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetPickerSetup), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700379A RID: 14234
		// (get) Token: 0x0600B12D RID: 45357 RVA: 0x0031BFE4 File Offset: 0x0031A1E4
		// (set) Token: 0x0600B12E RID: 45358 RVA: 0x0005E945 File Offset: 0x0005CB45
		public DroneOptionPickerUI.Setup _sourcePickerSetup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sourcePickerSetup);
				return new DroneOptionPickerUI.Setup(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sourcePickerSetup), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700379B RID: 14235
		// (get) Token: 0x0600B12F RID: 45359 RVA: 0x0031C014 File Offset: 0x0031A214
		// (set) Token: 0x0600B130 RID: 45360 RVA: 0x0005E973 File Offset: 0x0005CB73
		public DroneOptionPickerUI.Setup _destinationPickerSetup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__destinationPickerSetup);
				return new DroneOptionPickerUI.Setup(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__destinationPickerSetup), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700379C RID: 14236
		// (get) Token: 0x0600B131 RID: 45361 RVA: 0x0031C044 File Offset: 0x0031A244
		// (set) Token: 0x0600B132 RID: 45362 RVA: 0x0005E9A1 File Offset: 0x0005CBA1
		public unsafe ComponentInterface<IInputLegend> _inputLegend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__inputLegend);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IInputLegend>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__inputLegend), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700379D RID: 14237
		// (get) Token: 0x0600B133 RID: 45363 RVA: 0x0031C074 File Offset: 0x0031A274
		// (set) Token: 0x0600B134 RID: 45364 RVA: 0x0005E9C0 File Offset: 0x0005CBC0
		public unsafe InputEvent _revertAllEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__revertAllEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__revertAllEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700379E RID: 14238
		// (get) Token: 0x0600B135 RID: 45365 RVA: 0x0031C0A4 File Offset: 0x0031A2A4
		// (set) Token: 0x0600B136 RID: 45366 RVA: 0x0005E9DF File Offset: 0x0005CBDF
		public unsafe InputEvent _activateEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activateEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activateEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700379F RID: 14239
		// (get) Token: 0x0600B137 RID: 45367 RVA: 0x0031C0D4 File Offset: 0x0031A2D4
		// (set) Token: 0x0600B138 RID: 45368 RVA: 0x0005E9FE File Offset: 0x0005CBFE
		public unsafe UIInputFocusRegistrar _programPageInputRegistrar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__programPageInputRegistrar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIInputFocusRegistrar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__programPageInputRegistrar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037A0 RID: 14240
		// (get) Token: 0x0600B139 RID: 45369 RVA: 0x0031C104 File Offset: 0x0031A304
		// (set) Token: 0x0600B13A RID: 45370 RVA: 0x0005EA1D File Offset: 0x0005CC1D
		public UIAudioCueHandle _revertAllCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__revertAllCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__revertAllCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037A1 RID: 14241
		// (get) Token: 0x0600B13B RID: 45371 RVA: 0x0031C134 File Offset: 0x0031A334
		// (set) Token: 0x0600B13C RID: 45372 RVA: 0x0005EA4B File Offset: 0x0005CC4B
		public UIAudioCueHandle _applyProgramCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__applyProgramCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__applyProgramCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037A2 RID: 14242
		// (get) Token: 0x0600B13D RID: 45373 RVA: 0x0031C164 File Offset: 0x0031A364
		// (set) Token: 0x0600B13E RID: 45374 RVA: 0x0005EA79 File Offset: 0x0005CC79
		public UIAudioCueHandle _validProgramReady
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__validProgramReady);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__validProgramReady), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037A3 RID: 14243
		// (get) Token: 0x0600B13F RID: 45375 RVA: 0x0031C194 File Offset: 0x0031A394
		// (set) Token: 0x0600B140 RID: 45376 RVA: 0x0005EAA7 File Offset: 0x0005CCA7
		public UIAudioCueHandle _optionConfirmed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__optionConfirmed);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__optionConfirmed), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037A4 RID: 14244
		// (get) Token: 0x0600B141 RID: 45377 RVA: 0x0031C1C4 File Offset: 0x0031A3C4
		// (set) Token: 0x0600B142 RID: 45378 RVA: 0x0005EAD5 File Offset: 0x0005CCD5
		public UIAudioCueHandle _invalidSelectionAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__invalidSelectionAudioCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__invalidSelectionAudioCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037A5 RID: 14245
		// (get) Token: 0x0600B143 RID: 45379 RVA: 0x0031C1F4 File Offset: 0x0031A3F4
		// (set) Token: 0x0600B144 RID: 45380 RVA: 0x0005EB03 File Offset: 0x0005CD03
		public unsafe EventDirector _eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037A6 RID: 14246
		// (get) Token: 0x0600B145 RID: 45381 RVA: 0x0031C224 File Offset: 0x0031A424
		// (set) Token: 0x0600B146 RID: 45382 RVA: 0x0005EB22 File Offset: 0x0005CD22
		public unsafe ZoneSceneGroupMapping _zoneMappings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__zoneMappings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneSceneGroupMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__zoneMappings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037A7 RID: 14247
		// (get) Token: 0x0600B147 RID: 45383 RVA: 0x0031C254 File Offset: 0x0031A454
		// (set) Token: 0x0600B148 RID: 45384 RVA: 0x0005EB41 File Offset: 0x0005CD41
		public unsafe ZoneDefinition _conservatoryZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__conservatoryZone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__conservatoryZone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037A8 RID: 14248
		// (get) Token: 0x0600B149 RID: 45385 RVA: 0x0031C284 File Offset: 0x0031A484
		// (set) Token: 0x0600B14A RID: 45386 RVA: 0x0005EB60 File Offset: 0x0005CD60
		public unsafe DroneTypeDisplayConfiguration _displayConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__displayConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTypeDisplayConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__displayConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037A9 RID: 14249
		// (get) Token: 0x0600B14B RID: 45387 RVA: 0x0031C2B4 File Offset: 0x0031A4B4
		// (set) Token: 0x0600B14C RID: 45388 RVA: 0x0005EB7F File Offset: 0x0005CD7F
		public unsafe DroneTypeDisplayConfiguration _droneActiveConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneActiveConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTypeDisplayConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneActiveConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037AA RID: 14250
		// (get) Token: 0x0600B14D RID: 45389 RVA: 0x0031C2E4 File Offset: 0x0031A4E4
		// (set) Token: 0x0600B14E RID: 45390 RVA: 0x0005EB9E File Offset: 0x0005CD9E
		public unsafe DroneTypeDisplayConfiguration _droneInactiveConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneInactiveConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTypeDisplayConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneInactiveConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037AB RID: 14251
		// (get) Token: 0x0600B14F RID: 45391 RVA: 0x0031C314 File Offset: 0x0031A514
		// (set) Token: 0x0600B150 RID: 45392 RVA: 0x0005EBBD File Offset: 0x0005CDBD
		public unsafe DroneIconsConfiguration _iconConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__iconConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneIconsConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__iconConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037AC RID: 14252
		// (get) Token: 0x0600B151 RID: 45393 RVA: 0x0031C344 File Offset: 0x0031A544
		// (set) Token: 0x0600B152 RID: 45394 RVA: 0x0005EBDC File Offset: 0x0005CDDC
		public unsafe IdentifiableTypeGroupList _targetTypeGroupSortOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetTypeGroupSortOrder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroupList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__targetTypeGroupSortOrder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037AD RID: 14253
		// (get) Token: 0x0600B153 RID: 45395 RVA: 0x0031C374 File Offset: 0x0031A574
		// (set) Token: 0x0600B154 RID: 45396 RVA: 0x0005EBFB File Offset: 0x0005CDFB
		public unsafe MarketUIConfiguration _marketConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__marketConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarketUIConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__marketConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037AE RID: 14254
		// (get) Token: 0x0600B155 RID: 45397 RVA: 0x0031C3A4 File Offset: 0x0031A5A4
		// (set) Token: 0x0600B156 RID: 45398 RVA: 0x0005EC1A File Offset: 0x0005CE1A
		public unsafe LocalizedString _batteryLevelFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__batteryLevelFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__batteryLevelFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037AF RID: 14255
		// (get) Token: 0x0600B157 RID: 45399 RVA: 0x0031C3D4 File Offset: 0x0031A5D4
		// (set) Token: 0x0600B158 RID: 45400 RVA: 0x0005EC39 File Offset: 0x0005CE39
		public unsafe LocalizedString _rancherDroneDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__rancherDroneDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__rancherDroneDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B0 RID: 14256
		// (get) Token: 0x0600B159 RID: 45401 RVA: 0x0031C404 File Offset: 0x0031A604
		// (set) Token: 0x0600B15A RID: 45402 RVA: 0x0005EC58 File Offset: 0x0005CE58
		public unsafe LocalizedString _explorerDroneDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__explorerDroneDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__explorerDroneDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B1 RID: 14257
		// (get) Token: 0x0600B15B RID: 45403 RVA: 0x0031C434 File Offset: 0x0031A634
		// (set) Token: 0x0600B15C RID: 45404 RVA: 0x0005EC77 File Offset: 0x0005CE77
		public unsafe LocalizedString _droneTitleFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneTitleFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__droneTitleFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B2 RID: 14258
		// (get) Token: 0x0600B15D RID: 45405 RVA: 0x0031C464 File Offset: 0x0031A664
		// (set) Token: 0x0600B15E RID: 45406 RVA: 0x0005EC96 File Offset: 0x0005CE96
		public unsafe LocalizedString _noOptionsInArea
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__noOptionsInArea);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__noOptionsInArea), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B3 RID: 14259
		// (get) Token: 0x0600B15F RID: 45407 RVA: 0x0031C494 File Offset: 0x0031A694
		// (set) Token: 0x0600B160 RID: 45408 RVA: 0x0005ECB5 File Offset: 0x0005CEB5
		public unsafe LocalizedString _incompleteProgramWarning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__incompleteProgramWarning);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__incompleteProgramWarning), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B4 RID: 14260
		// (get) Token: 0x0600B161 RID: 45409 RVA: 0x0031C4C4 File Offset: 0x0031A6C4
		// (set) Token: 0x0600B162 RID: 45410 RVA: 0x0005ECD4 File Offset: 0x0005CED4
		public unsafe LocalizedString _cargoDropWarning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__cargoDropWarning);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__cargoDropWarning), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B5 RID: 14261
		// (get) Token: 0x0600B163 RID: 45411 RVA: 0x0031C4F4 File Offset: 0x0031A6F4
		// (set) Token: 0x0600B164 RID: 45412 RVA: 0x0005ECF3 File Offset: 0x0005CEF3
		public unsafe Sprite _activeStateSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activeStateSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__activeStateSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B6 RID: 14262
		// (get) Token: 0x0600B165 RID: 45413 RVA: 0x0031C524 File Offset: 0x0031A724
		// (set) Token: 0x0600B166 RID: 45414 RVA: 0x0005ED12 File Offset: 0x0005CF12
		public unsafe Sprite _inactiveStateSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__inactiveStateSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__inactiveStateSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B7 RID: 14263
		// (get) Token: 0x0600B167 RID: 45415 RVA: 0x0031C554 File Offset: 0x0031A754
		// (set) Token: 0x0600B168 RID: 45416 RVA: 0x0005ED31 File Offset: 0x0005CF31
		public unsafe DroneProgramViewModel _viewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__viewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__viewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037B8 RID: 14264
		// (get) Token: 0x0600B169 RID: 45417 RVA: 0x0031C584 File Offset: 0x0031A784
		// (set) Token: 0x0600B16A RID: 45418 RVA: 0x0005ED50 File Offset: 0x0005CF50
		public unsafe bool _hadValidSelectedProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__hadValidSelectedProgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__hadValidSelectedProgram)) = value;
			}
		}

		// Token: 0x170037B9 RID: 14265
		// (get) Token: 0x0600B16B RID: 45419 RVA: 0x0031C5AC File Offset: 0x0031A7AC
		// (set) Token: 0x0600B16C RID: 45420 RVA: 0x0005ED6B File Offset: 0x0005CF6B
		public unsafe bool _hadValidAppliedProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__hadValidAppliedProgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__hadValidAppliedProgram)) = value;
			}
		}

		// Token: 0x170037BA RID: 14266
		// (get) Token: 0x0600B16D RID: 45421 RVA: 0x0031C5D4 File Offset: 0x0031A7D4
		// (set) Token: 0x0600B16E RID: 45422 RVA: 0x0005ED86 File Offset: 0x0005CF86
		public unsafe bool _playSelectionInvalidNextFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__playSelectionInvalidNextFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__playSelectionInvalidNextFrame)) = value;
			}
		}

		// Token: 0x170037BB RID: 14267
		// (get) Token: 0x0600B16F RID: 45423 RVA: 0x0031C5FC File Offset: 0x0031A7FC
		// (set) Token: 0x0600B170 RID: 45424 RVA: 0x0005EDA1 File Offset: 0x0005CFA1
		public unsafe DroneProgramTargetSortHelper _sortedTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sortedTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramTargetSortHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sortedTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037BC RID: 14268
		// (get) Token: 0x0600B171 RID: 45425 RVA: 0x0031C62C File Offset: 0x0031A82C
		// (set) Token: 0x0600B172 RID: 45426 RVA: 0x0005EDC0 File Offset: 0x0005CFC0
		public unsafe List<DroneDestinationOptionEntry> _sortedDestinations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sortedDestinations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneDestinationOptionEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sortedDestinations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037BD RID: 14269
		// (get) Token: 0x0600B173 RID: 45427 RVA: 0x0031C65C File Offset: 0x0031A85C
		// (set) Token: 0x0600B174 RID: 45428 RVA: 0x0005EDDF File Offset: 0x0005CFDF
		public unsafe List<DroneSourceOptionEntry> _sortedSources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sortedSources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneSourceOptionEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramMenu.NativeFieldInfoPtr__sortedSources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040073CD RID: 29645
		private static readonly IntPtr NativeFieldInfoPtr_OptionPickerOpenChanged;

		// Token: 0x040073CE RID: 29646
		private static readonly IntPtr NativeFieldInfoPtr__targetButton;

		// Token: 0x040073CF RID: 29647
		private static readonly IntPtr NativeFieldInfoPtr__targetSourceButton;

		// Token: 0x040073D0 RID: 29648
		private static readonly IntPtr NativeFieldInfoPtr__destinationButton;

		// Token: 0x040073D1 RID: 29649
		private static readonly IntPtr NativeFieldInfoPtr__batteryWidget;

		// Token: 0x040073D2 RID: 29650
		private static readonly IntPtr NativeFieldInfoPtr__modeWidget;

		// Token: 0x040073D3 RID: 29651
		private static readonly IntPtr NativeFieldInfoPtr__locationWidget;

		// Token: 0x040073D4 RID: 29652
		private static readonly IntPtr NativeFieldInfoPtr__headerLabel;

		// Token: 0x040073D5 RID: 29653
		private static readonly IntPtr NativeFieldInfoPtr__descriptionLabel;

		// Token: 0x040073D6 RID: 29654
		private static readonly IntPtr NativeFieldInfoPtr__activeLabel;

		// Token: 0x040073D7 RID: 29655
		private static readonly IntPtr NativeFieldInfoPtr__activeLabelIcon;

		// Token: 0x040073D8 RID: 29656
		private static readonly IntPtr NativeFieldInfoPtr__droneLargeIcon;

		// Token: 0x040073D9 RID: 29657
		private static readonly IntPtr NativeFieldInfoPtr__droneActiveFader;

		// Token: 0x040073DA RID: 29658
		private static readonly IntPtr NativeFieldInfoPtr__warningContainer;

		// Token: 0x040073DB RID: 29659
		private static readonly IntPtr NativeFieldInfoPtr__warningLabel;

		// Token: 0x040073DC RID: 29660
		private static readonly IntPtr NativeFieldInfoPtr__viewSwitcher;

		// Token: 0x040073DD RID: 29661
		private static readonly IntPtr NativeFieldInfoPtr__optionPicker;

		// Token: 0x040073DE RID: 29662
		private static readonly IntPtr NativeFieldInfoPtr__optionSubPageFocusTarget;

		// Token: 0x040073DF RID: 29663
		private static readonly IntPtr NativeFieldInfoPtr__targetPickerSetup;

		// Token: 0x040073E0 RID: 29664
		private static readonly IntPtr NativeFieldInfoPtr__sourcePickerSetup;

		// Token: 0x040073E1 RID: 29665
		private static readonly IntPtr NativeFieldInfoPtr__destinationPickerSetup;

		// Token: 0x040073E2 RID: 29666
		private static readonly IntPtr NativeFieldInfoPtr__inputLegend;

		// Token: 0x040073E3 RID: 29667
		private static readonly IntPtr NativeFieldInfoPtr__revertAllEvent;

		// Token: 0x040073E4 RID: 29668
		private static readonly IntPtr NativeFieldInfoPtr__activateEvent;

		// Token: 0x040073E5 RID: 29669
		private static readonly IntPtr NativeFieldInfoPtr__programPageInputRegistrar;

		// Token: 0x040073E6 RID: 29670
		private static readonly IntPtr NativeFieldInfoPtr__revertAllCue;

		// Token: 0x040073E7 RID: 29671
		private static readonly IntPtr NativeFieldInfoPtr__applyProgramCue;

		// Token: 0x040073E8 RID: 29672
		private static readonly IntPtr NativeFieldInfoPtr__validProgramReady;

		// Token: 0x040073E9 RID: 29673
		private static readonly IntPtr NativeFieldInfoPtr__optionConfirmed;

		// Token: 0x040073EA RID: 29674
		private static readonly IntPtr NativeFieldInfoPtr__invalidSelectionAudioCue;

		// Token: 0x040073EB RID: 29675
		private static readonly IntPtr NativeFieldInfoPtr__eventDirector;

		// Token: 0x040073EC RID: 29676
		private static readonly IntPtr NativeFieldInfoPtr__zoneMappings;

		// Token: 0x040073ED RID: 29677
		private static readonly IntPtr NativeFieldInfoPtr__conservatoryZone;

		// Token: 0x040073EE RID: 29678
		private static readonly IntPtr NativeFieldInfoPtr__displayConfiguration;

		// Token: 0x040073EF RID: 29679
		private static readonly IntPtr NativeFieldInfoPtr__droneActiveConfiguration;

		// Token: 0x040073F0 RID: 29680
		private static readonly IntPtr NativeFieldInfoPtr__droneInactiveConfiguration;

		// Token: 0x040073F1 RID: 29681
		private static readonly IntPtr NativeFieldInfoPtr__iconConfig;

		// Token: 0x040073F2 RID: 29682
		private static readonly IntPtr NativeFieldInfoPtr__targetTypeGroupSortOrder;

		// Token: 0x040073F3 RID: 29683
		private static readonly IntPtr NativeFieldInfoPtr__marketConfig;

		// Token: 0x040073F4 RID: 29684
		private static readonly IntPtr NativeFieldInfoPtr__batteryLevelFormat;

		// Token: 0x040073F5 RID: 29685
		private static readonly IntPtr NativeFieldInfoPtr__rancherDroneDescription;

		// Token: 0x040073F6 RID: 29686
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneDescription;

		// Token: 0x040073F7 RID: 29687
		private static readonly IntPtr NativeFieldInfoPtr__droneTitleFormat;

		// Token: 0x040073F8 RID: 29688
		private static readonly IntPtr NativeFieldInfoPtr__noOptionsInArea;

		// Token: 0x040073F9 RID: 29689
		private static readonly IntPtr NativeFieldInfoPtr__incompleteProgramWarning;

		// Token: 0x040073FA RID: 29690
		private static readonly IntPtr NativeFieldInfoPtr__cargoDropWarning;

		// Token: 0x040073FB RID: 29691
		private static readonly IntPtr NativeFieldInfoPtr__activeStateSprite;

		// Token: 0x040073FC RID: 29692
		private static readonly IntPtr NativeFieldInfoPtr__inactiveStateSprite;

		// Token: 0x040073FD RID: 29693
		private static readonly IntPtr NativeFieldInfoPtr__viewModel;

		// Token: 0x040073FE RID: 29694
		private static readonly IntPtr NativeFieldInfoPtr__hadValidSelectedProgram;

		// Token: 0x040073FF RID: 29695
		private static readonly IntPtr NativeFieldInfoPtr__hadValidAppliedProgram;

		// Token: 0x04007400 RID: 29696
		private static readonly IntPtr NativeFieldInfoPtr__playSelectionInvalidNextFrame;

		// Token: 0x04007401 RID: 29697
		private static readonly IntPtr NativeFieldInfoPtr__sortedTargets;

		// Token: 0x04007402 RID: 29698
		private static readonly IntPtr NativeFieldInfoPtr__sortedDestinations;

		// Token: 0x04007403 RID: 29699
		private static readonly IntPtr NativeFieldInfoPtr__sortedSources;

		// Token: 0x04007404 RID: 29700
		private static readonly IntPtr NativeMethodInfoPtr_add_OptionPickerOpenChanged_Public_add_Void_Action_1_Boolean_0;

		// Token: 0x04007405 RID: 29701
		private static readonly IntPtr NativeMethodInfoPtr_remove_OptionPickerOpenChanged_Public_rem_Void_Action_1_Boolean_0;

		// Token: 0x04007406 RID: 29702
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04007407 RID: 29703
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04007408 RID: 29704
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04007409 RID: 29705
		private static readonly IntPtr NativeMethodInfoPtr_SetViewModel_Public_Void_DroneProgramViewModel_0;

		// Token: 0x0400740A RID: 29706
		private static readonly IntPtr NativeMethodInfoPtr_HandleDestinationOptionsChanged_Private_Void_DroneProgramDestinationViewModel_0;

		// Token: 0x0400740B RID: 29707
		private static readonly IntPtr NativeMethodInfoPtr_HandleSourceOptionsChanged_Private_Void_DroneProgramSourceViewModel_0;

		// Token: 0x0400740C RID: 29708
		private static readonly IntPtr NativeMethodInfoPtr_HandleTargetOptionsChanged_Private_Void_DroneProgramTargetViewModel_0;

		// Token: 0x0400740D RID: 29709
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDroneBattery_Private_Void_0;

		// Token: 0x0400740E RID: 29710
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDroneMode_Private_Void_0;

		// Token: 0x0400740F RID: 29711
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDroneLocation_Private_Void_0;

		// Token: 0x04007410 RID: 29712
		private static readonly IntPtr NativeMethodInfoPtr_UnbindViewModel_Private_Void_0;

		// Token: 0x04007411 RID: 29713
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDroneActiveState_Private_Void_Boolean_0;

		// Token: 0x04007412 RID: 29714
		private static readonly IntPtr NativeMethodInfoPtr_HandleAnyOptionValueChanged_Private_Void_ProgramChangeReason_0;

		// Token: 0x04007413 RID: 29715
		private static readonly IntPtr NativeMethodInfoPtr_HandleClearAllOptions_Private_Void_InputEventData_0;

		// Token: 0x04007414 RID: 29716
		private static readonly IntPtr NativeMethodInfoPtr_HandleActivateDrone_Private_Void_InputEventData_0;

		// Token: 0x04007415 RID: 29717
		private static readonly IntPtr NativeMethodInfoPtr_HandleSelectionsApplied_Private_Void_DroneProgramViewModel_0;

		// Token: 0x04007416 RID: 29718
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedTargetOptions_Private_IReadOnlyList_1_DroneTargetOptionEntry_0;

		// Token: 0x04007417 RID: 29719
		private static readonly IntPtr NativeMethodInfoPtr_CompareOptionsGeneric_Private_Static_Int32_IDroneUIProgramDefinition_IDroneUIProgramDefinition_0;

		// Token: 0x04007418 RID: 29720
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedSourceOptions_Public_IReadOnlyList_1_DroneSourceOptionEntry_0;

		// Token: 0x04007419 RID: 29721
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedDestinationOptions_Public_IReadOnlyList_1_DroneDestinationOptionEntry_0;

		// Token: 0x0400741A RID: 29722
		private static readonly IntPtr NativeMethodInfoPtr_ChangeDestination_Private_Void_DroneProgramOptionButton_0;

		// Token: 0x0400741B RID: 29723
		private static readonly IntPtr NativeMethodInfoPtr_HandleDestinationSubmitted_Private_Void_IUIDisplayData_0;

		// Token: 0x0400741C RID: 29724
		private static readonly IntPtr NativeMethodInfoPtr_ChangeSource_Private_Void_DroneProgramOptionButton_0;

		// Token: 0x0400741D RID: 29725
		private static readonly IntPtr NativeMethodInfoPtr_HandleSourceSubmitted_Private_Void_IUIDisplayData_0;

		// Token: 0x0400741E RID: 29726
		private static readonly IntPtr NativeMethodInfoPtr_ChangeTarget_Private_Void_DroneProgramOptionButton_0;

		// Token: 0x0400741F RID: 29727
		private static readonly IntPtr NativeMethodInfoPtr_HandleTargetSubmitted_Private_Void_IUIDisplayData_0;

		// Token: 0x04007420 RID: 29728
		private static readonly IntPtr NativeMethodInfoPtr_OpenOptionPicker_Private_Boolean_0;

		// Token: 0x04007421 RID: 29729
		private static readonly IntPtr NativeMethodInfoPtr_CloseOptionPicker_Private_Boolean_0;

		// Token: 0x04007422 RID: 29730
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWarning_Private_Void_LocalizedString_0;

		// Token: 0x04007423 RID: 29731
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04007424 RID: 29732
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_ICancelHandler_OnCancel_Private_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x04007425 RID: 29733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200159B RID: 5531
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneProgramMenu+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601768D RID: 95885 RVA: 0x0058A1D8 File Offset: 0x005883D8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneProgramMenu>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr);
				DroneProgramMenu.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr, "<>9");
				DroneProgramMenu.__c.NativeFieldInfoPtr___9__64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr, "<>9__64_0");
				DroneProgramMenu.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr, 100685045);
				DroneProgramMenu.__c.NativeMethodInfoPtr__UpdateDroneBattery_b__64_0_Internal_Variable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr, 100685046);
			}

			// Token: 0x0601768E RID: 95886 RVA: 0x0058A254 File Offset: 0x00588454
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramMenu.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601768F RID: 95887 RVA: 0x0058A290 File Offset: 0x00588490
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225342, XrefRangeEnd = 225346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Variable<int> _UpdateDroneBattery_b__64_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramMenu.__c.NativeMethodInfoPtr__UpdateDroneBattery_b__64_0_Internal_Variable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Variable<int>>(intPtr3) : null;
			}

			// Token: 0x06017690 RID: 95888 RVA: 0x000C6919 File Offset: 0x000C4B19
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700785E RID: 30814
			// (get) Token: 0x06017691 RID: 95889 RVA: 0x0058A2D0 File Offset: 0x005884D0
			// (set) Token: 0x06017692 RID: 95890 RVA: 0x000C6922 File Offset: 0x000C4B22
			public unsafe static DroneProgramMenu.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneProgramMenu.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramMenu.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneProgramMenu.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700785F RID: 30815
			// (get) Token: 0x06017693 RID: 95891 RVA: 0x0058A2F8 File Offset: 0x005884F8
			// (set) Token: 0x06017694 RID: 95892 RVA: 0x000C6934 File Offset: 0x000C4B34
			public unsafe static Func<Variable<int>> __9__64_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneProgramMenu.__c.NativeFieldInfoPtr___9__64_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Variable<int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneProgramMenu.__c.NativeFieldInfoPtr___9__64_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F267 RID: 62055
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F268 RID: 62056
			private static readonly IntPtr NativeFieldInfoPtr___9__64_0;

			// Token: 0x0400F269 RID: 62057
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F26A RID: 62058
			private static readonly IntPtr NativeMethodInfoPtr__UpdateDroneBattery_b__64_0_Internal_Variable_1_Int32_0;
		}
	}
}
