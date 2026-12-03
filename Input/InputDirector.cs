using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA1 RID: 2977
	public class InputDirector : SRBehaviour
	{
		// Token: 0x0600F305 RID: 62213 RVA: 0x003EE63C File Offset: 0x003EC83C
		// Note: this type is marked as 'beforefieldinit'.
		static InputDirector()
		{
			Il2CppClassPointerStore<InputDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDirector>.NativeClassPtr);
			InputDirector.NativeFieldInfoPtr_OnKeysChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "OnKeysChanged");
			InputDirector.NativeFieldInfoPtr_OnDeviceChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "OnDeviceChanged");
			InputDirector.NativeFieldInfoPtr_OnDeviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "OnDeviceDisconnected");
			InputDirector.NativeFieldInfoPtr__inputDeviceConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_inputDeviceConfig");
			InputDirector.NativeFieldInfoPtr__mouseLookSensitivity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_mouseLookSensitivity");
			InputDirector.NativeFieldInfoPtr__gamepadLookSensitivityX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_gamepadLookSensitivityX");
			InputDirector.NativeFieldInfoPtr__gamepadLookSensitivityY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_gamepadLookSensitivityY");
			InputDirector.NativeFieldInfoPtr__gamepadLookDirectionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_gamepadLookDirectionX");
			InputDirector.NativeFieldInfoPtr__gamepadLookDirectionY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_gamepadLookDirectionY");
			InputDirector.NativeFieldInfoPtr__mouseLookDirectionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_mouseLookDirectionX");
			InputDirector.NativeFieldInfoPtr__mouseLookDirectionY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_mouseLookDirectionY");
			InputDirector.NativeFieldInfoPtr__inputActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_inputActions");
			InputDirector.NativeFieldInfoPtr__gamepadEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_gamepadEnabled");
			InputDirector.NativeFieldInfoPtr__controllerVibrationStrength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_controllerVibrationStrength");
			InputDirector.NativeFieldInfoPtr__controllerSpeakerVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_controllerSpeakerVolume");
			InputDirector.NativeFieldInfoPtr__adaptiveTriggerEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_adaptiveTriggerEnabled");
			InputDirector.NativeFieldInfoPtr__deviceMissingPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_deviceMissingPopupConfig");
			InputDirector.NativeFieldInfoPtr__supportedKeyboardLayouts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_supportedKeyboardLayouts");
			InputDirector.NativeFieldInfoPtr__defaultKeyboardLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_defaultKeyboardLayout");
			InputDirector.NativeFieldInfoPtr__iconMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_iconMapping");
			InputDirector.NativeFieldInfoPtr__mainGame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_mainGame");
			InputDirector.NativeFieldInfoPtr__paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_paused");
			InputDirector.NativeFieldInfoPtr__screenshot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_screenshot");
			InputDirector.NativeFieldInfoPtr__deviceMissingPopupInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_deviceMissingPopupInstance");
			InputDirector.NativeFieldInfoPtr__recentDeviceAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_recentDeviceAssets");
			InputDirector.NativeFieldInfoPtr__inputActionTempList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_inputActionTempList");
			InputDirector.NativeFieldInfoPtr__systemContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_systemContext");
			InputDirector.NativeFieldInfoPtr__controllerStickDeadZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_controllerStickDeadZone");
			InputDirector.NativeFieldInfoPtr__swapSticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_swapSticks");
			InputDirector.NativeFieldInfoPtr__invertGamepadLookY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_invertGamepadLookY");
			InputDirector.NativeFieldInfoPtr__invertMouseLookY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_invertMouseLookY");
			InputDirector.NativeFieldInfoPtr__disableMouseLookSmooth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_disableMouseLookSmooth");
			InputDirector.NativeFieldInfoPtr__currentDeviceAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_currentDeviceAsset");
			InputDirector.NativeFieldInfoPtr__currentKeyboardLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "_currentKeyboardLayout");
			InputDirector.NativeMethodInfoPtr_add_OnKeysChanged_Public_add_Void_OnKeysChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693186);
			InputDirector.NativeMethodInfoPtr_remove_OnKeysChanged_Public_rem_Void_OnKeysChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693187);
			InputDirector.NativeMethodInfoPtr_add_OnDeviceChanged_Public_add_Void_OnDeviceChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693188);
			InputDirector.NativeMethodInfoPtr_remove_OnDeviceChanged_Public_rem_Void_OnDeviceChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693189);
			InputDirector.NativeMethodInfoPtr_add_OnDeviceDisconnected_Public_add_Void_OnDeviceDisconnectedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693190);
			InputDirector.NativeMethodInfoPtr_remove_OnDeviceDisconnected_Public_rem_Void_OnDeviceDisconnectedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693191);
			InputDirector.NativeMethodInfoPtr_get_CurrentDeviceAsset_Public_get_IInputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693192);
			InputDirector.NativeMethodInfoPtr_get_CurrentDevice_Public_get_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693193);
			InputDirector.NativeMethodInfoPtr_get_InputActionController_Public_get_InputActionController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693194);
			InputDirector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693195);
			InputDirector.NativeMethodInfoPtr_BeforeSceneGroupUnLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693196);
			InputDirector.NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693197);
			InputDirector.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693198);
			InputDirector.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693199);
			InputDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693200);
			InputDirector.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693201);
			InputDirector.NativeMethodInfoPtr_UnbindEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693202);
			InputDirector.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693203);
			InputDirector.NativeMethodInfoPtr_OnPausedChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693204);
			InputDirector.NativeMethodInfoPtr_ForceUpdateInputMaps_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693205);
			InputDirector.NativeMethodInfoPtr_UpdateInputMaps_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693206);
			InputDirector.NativeMethodInfoPtr_DisableAllInputs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693207);
			InputDirector.NativeMethodInfoPtr_OnDeviceChange_Private_Void_InputDevice_InputDeviceChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693208);
			InputDirector.NativeMethodInfoPtr_HumanReadableControl_Public_String_String_HumanReadableStringOptions_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693209);
			InputDirector.NativeMethodInfoPtr_CurrentKeyboardLayoutImpl_Private_KeyboardLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693210);
			InputDirector.NativeMethodInfoPtr_GetCurrentKeyboardLayout_Public_KeyboardLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693211);
			InputDirector.NativeMethodInfoPtr_IsDeviceSupported_Public_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693212);
			InputDirector.NativeMethodInfoPtr_HandleMissingDevice_Public_GameObject_PositivePopupPromptConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693213);
			InputDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_RemapDevice_Private_Virtual_Final_New_RemapResult_InputDevice_byref_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693214);
			InputDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceChanged_Private_Virtual_Final_New_Void_InputDevice_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693215);
			InputDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceDisconnected_Private_Virtual_Final_New_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693216);
			InputDirector.NativeMethodInfoPtr_GetDeviceAsset_Private_IInputDeviceAsset_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693217);
			InputDirector.NativeMethodInfoPtr_ResetProfile_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693218);
			InputDirector.NativeMethodInfoPtr_IconForAction_Public_IInputIcon_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693219);
			InputDirector.NativeMethodInfoPtr_IconsForInputEvent_Public_IEnumerable_1_IInputIcon_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693220);
			InputDirector.NativeMethodInfoPtr_IconsForInputEvent_Public_Virtual_Final_New_Void_InputEvent_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693221);
			InputDirector.NativeMethodInfoPtr_IconsForInputBinding_Public_IEnumerable_1_IInputIcon_InputBindingSpecifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693222);
			InputDirector.NativeMethodInfoPtr_IconsForInputBinding_Public_Virtual_Final_New_Void_InputBindingSpecifier_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693223);
			InputDirector.NativeMethodInfoPtr_IconForBinding_Public_IInputIcon_InputBinding_IReadOnlyList_1_IInputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693224);
			InputDirector.NativeMethodInfoPtr_NotifyKeyBindingsChanged_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693225);
			InputDirector.NativeMethodInfoPtr_GetDefaultDeviceIcon_Private_Sprite_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693226);
			InputDirector.NativeMethodInfoPtr_GetSwapSticks_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693227);
			InputDirector.NativeMethodInfoPtr_SetSwapSticks_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693228);
			InputDirector.NativeMethodInfoPtr_GetInvertGamepadLookY_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693229);
			InputDirector.NativeMethodInfoPtr_SetInvertGamepadLookY_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693230);
			InputDirector.NativeMethodInfoPtr_GetInvertMouseLookY_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693231);
			InputDirector.NativeMethodInfoPtr_SetInvertMouseLookY_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693232);
			InputDirector.NativeMethodInfoPtr_GetDisableMouseLookSmooth_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693233);
			InputDirector.NativeMethodInfoPtr_SetDisableMouseLookSmooth_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693234);
			InputDirector.NativeMethodInfoPtr_get_ControllerStickDeadZone_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693235);
			InputDirector.NativeMethodInfoPtr_set_ControllerStickDeadZone_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693236);
			InputDirector.NativeMethodInfoPtr_get_MouseLookSensitivity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693237);
			InputDirector.NativeMethodInfoPtr_set_MouseLookSensitivity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693238);
			InputDirector.NativeMethodInfoPtr_get_MouseLookDirectionX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693239);
			InputDirector.NativeMethodInfoPtr_get_MouseLookDirectionY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693240);
			InputDirector.NativeMethodInfoPtr_get_GamepadLookDirectionX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693241);
			InputDirector.NativeMethodInfoPtr_get_GamepadLookDirectionY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693242);
			InputDirector.NativeMethodInfoPtr_get_GamepadLookSensitivityX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693243);
			InputDirector.NativeMethodInfoPtr_set_GamepadLookSensitivityX_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693244);
			InputDirector.NativeMethodInfoPtr_get_GamepadLookSensitivityY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693245);
			InputDirector.NativeMethodInfoPtr_set_GamepadLookSensitivityY_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693246);
			InputDirector.NativeMethodInfoPtr_UsingGamepad_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693247);
			InputDirector.NativeMethodInfoPtr_GetActiveDeviceIcon_Public_Sprite_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693248);
			InputDirector.NativeMethodInfoPtr_ResetKeyMouseDefaults_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693249);
			InputDirector.NativeMethodInfoPtr_ResetGamepadDefaults_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693250);
			InputDirector.NativeMethodInfoPtr_GetActionsForBinding_Public_IEnumerable_1_InputAction_InputBinding_InputActionMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693251);
			InputDirector.NativeMethodInfoPtr_GetControllerVibrationStrength_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693252);
			InputDirector.NativeMethodInfoPtr_GetControllerSpeakerVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693253);
			InputDirector.NativeMethodInfoPtr_GetAdaptiveTriggerEnabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693254);
			InputDirector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, 100693255);
		}

		// Token: 0x0600F306 RID: 62214 RVA: 0x003EEE8C File Offset: 0x003ED08C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 310963, RefRangeEnd = 310968, XrefRangeStart = 310959, XrefRangeEnd = 310963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnKeysChanged(InputDirector.OnKeysChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_add_OnKeysChanged_Public_add_Void_OnKeysChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F307 RID: 62215 RVA: 0x003EEED0 File Offset: 0x003ED0D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 310972, RefRangeEnd = 310978, XrefRangeStart = 310968, XrefRangeEnd = 310972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnKeysChanged(InputDirector.OnKeysChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_remove_OnKeysChanged_Public_rem_Void_OnKeysChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F308 RID: 62216 RVA: 0x003EEF14 File Offset: 0x003ED114
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 310982, RefRangeEnd = 310991, XrefRangeStart = 310978, XrefRangeEnd = 310982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDeviceChanged(InputDeviceTracker.OnDeviceChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_add_OnDeviceChanged_Public_add_Void_OnDeviceChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F309 RID: 62217 RVA: 0x003EEF58 File Offset: 0x003ED158
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 310995, RefRangeEnd = 311004, XrefRangeStart = 310991, XrefRangeEnd = 310995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDeviceChanged(InputDeviceTracker.OnDeviceChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_remove_OnDeviceChanged_Public_rem_Void_OnDeviceChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F30A RID: 62218 RVA: 0x003EEF9C File Offset: 0x003ED19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311004, XrefRangeEnd = 311008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDeviceDisconnected(InputDeviceTracker.OnDeviceDisconnectedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_add_OnDeviceDisconnected_Public_add_Void_OnDeviceDisconnectedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F30B RID: 62219 RVA: 0x003EEFE0 File Offset: 0x003ED1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311008, XrefRangeEnd = 311012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDeviceDisconnected(InputDeviceTracker.OnDeviceDisconnectedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_remove_OnDeviceDisconnected_Public_rem_Void_OnDeviceDisconnectedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004E6B RID: 20075
		// (get) Token: 0x0600F30C RID: 62220 RVA: 0x003EF024 File Offset: 0x003ED224
		public unsafe IInputDeviceAsset CurrentDeviceAsset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_CurrentDeviceAsset_Public_get_IInputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputDeviceAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17004E6C RID: 20076
		// (get) Token: 0x0600F30D RID: 62221 RVA: 0x003EF064 File Offset: 0x003ED264
		public unsafe InputDevice CurrentDevice
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 311019, RefRangeEnd = 311030, XrefRangeStart = 311012, XrefRangeEnd = 311019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_CurrentDevice_Public_get_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputDevice>(intPtr3) : null;
			}
		}

		// Token: 0x17004E6D RID: 20077
		// (get) Token: 0x0600F30E RID: 62222 RVA: 0x003EF0A4 File Offset: 0x003ED2A4
		public unsafe InputActionController InputActionController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_InputActionController_Public_get_InputActionController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputActionController>(intPtr3) : null;
			}
		}

		// Token: 0x0600F30F RID: 62223 RVA: 0x003EF0E4 File Offset: 0x003ED2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311030, XrefRangeEnd = 311072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F310 RID: 62224 RVA: 0x003EF118 File Offset: 0x003ED318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311072, XrefRangeEnd = 311074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeforeSceneGroupUnLoaded(SceneGroup scenegroup, Action<SceneLoadErrorData> onfail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(scenegroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onfail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_BeforeSceneGroupUnLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F311 RID: 62225 RVA: 0x003EF16C File Offset: 0x003ED36C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311074, XrefRangeEnd = 311104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneGroupLoaded(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F312 RID: 62226 RVA: 0x003EF1C0 File Offset: 0x003ED3C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311104, XrefRangeEnd = 311106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F313 RID: 62227 RVA: 0x003EF1F4 File Offset: 0x003ED3F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311106, XrefRangeEnd = 311108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F314 RID: 62228 RVA: 0x003EF228 File Offset: 0x003ED428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311108, XrefRangeEnd = 311109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F315 RID: 62229 RVA: 0x003EF25C File Offset: 0x003ED45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F316 RID: 62230 RVA: 0x003EF290 File Offset: 0x003ED490
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 311169, RefRangeEnd = 311171, XrefRangeStart = 311109, XrefRangeEnd = 311169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_UnbindEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F317 RID: 62231 RVA: 0x003EF2C4 File Offset: 0x003ED4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311171, XrefRangeEnd = 311195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F318 RID: 62232 RVA: 0x003EF2F8 File Offset: 0x003ED4F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311195, XrefRangeEnd = 311200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPausedChanged(bool paused)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref paused;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnPausedChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F319 RID: 62233 RVA: 0x003EF338 File Offset: 0x003ED538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceUpdateInputMaps(bool uiMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_ForceUpdateInputMaps_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F31A RID: 62234 RVA: 0x003EF378 File Offset: 0x003ED578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateInputMaps(bool uiMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref uiMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_UpdateInputMaps_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F31B RID: 62235 RVA: 0x003EF3B8 File Offset: 0x003ED5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311200, XrefRangeEnd = 311203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableAllInputs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_DisableAllInputs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F31C RID: 62236 RVA: 0x003EF3EC File Offset: 0x003ED5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311203, XrefRangeEnd = 311207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeviceChange(InputDevice device, InputDeviceChange deviceChange)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceChange;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_OnDeviceChange_Private_Void_InputDevice_InputDeviceChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F31D RID: 62237 RVA: 0x003EF43C File Offset: 0x003ED63C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311207, XrefRangeEnd = 311228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string HumanReadableControl(string controlPath, InputControlPath.HumanReadableStringOptions readableStringOptions, InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(controlPath);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readableStringOptions;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_HumanReadableControl_Public_String_String_HumanReadableStringOptions_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F31E RID: 62238 RVA: 0x003EF4A4 File Offset: 0x003ED6A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 311255, RefRangeEnd = 311258, XrefRangeStart = 311228, XrefRangeEnd = 311255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardLayout CurrentKeyboardLayoutImpl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_CurrentKeyboardLayoutImpl_Private_KeyboardLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<KeyboardLayout>(intPtr3) : null;
		}

		// Token: 0x0600F31F RID: 62239 RVA: 0x003EF4E4 File Offset: 0x003ED6E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 311260, RefRangeEnd = 311264, XrefRangeStart = 311258, XrefRangeEnd = 311260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardLayout GetCurrentKeyboardLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetCurrentKeyboardLayout_Public_KeyboardLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<KeyboardLayout>(intPtr3) : null;
		}

		// Token: 0x0600F320 RID: 62240 RVA: 0x003EF524 File Offset: 0x003ED724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311264, XrefRangeEnd = 311265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDeviceSupported(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IsDeviceSupported_Public_Boolean_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F321 RID: 62241 RVA: 0x003EF574 File Offset: 0x003ED774
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 311274, RefRangeEnd = 311277, XrefRangeStart = 311265, XrefRangeEnd = 311274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject HandleMissingDevice(PositivePopupPromptConfig popupConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(popupConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_HandleMissingDevice_Public_GameObject_PositivePopupPromptConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600F322 RID: 62242 RVA: 0x003EF5C4 File Offset: 0x003ED7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311277, XrefRangeEnd = 311295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual InputDeviceTracker.RemapResult MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_RemapDevice(InputDevice device, out InputDevice remappedDevice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_RemapDevice_Private_Virtual_Final_New_RemapResult_InputDevice_byref_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			remappedDevice = ((intPtr4 == 0) ? null : new InputDevice(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600F323 RID: 62243 RVA: 0x003EF634 File Offset: 0x003ED834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311295, XrefRangeEnd = 311325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceChanged(InputDevice device, bool firstDevice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstDevice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceChanged_Private_Virtual_Final_New_Void_InputDevice_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F324 RID: 62244 RVA: 0x003EF684 File Offset: 0x003ED884
		[CallerCount(0)]
		public unsafe virtual void MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceDisconnected(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceDisconnected_Private_Virtual_Final_New_Void_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F325 RID: 62245 RVA: 0x003EF6C8 File Offset: 0x003ED8C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 311341, RefRangeEnd = 311345, XrefRangeStart = 311325, XrefRangeEnd = 311341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IInputDeviceAsset GetDeviceAsset(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetDeviceAsset_Private_IInputDeviceAsset_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputDeviceAsset>(intPtr3) : null;
		}

		// Token: 0x0600F326 RID: 62246 RVA: 0x003EF718 File Offset: 0x003ED918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311345, XrefRangeEnd = 311360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetProfile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_ResetProfile_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F327 RID: 62247 RVA: 0x003EF74C File Offset: 0x003ED94C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 311369, RefRangeEnd = 311371, XrefRangeStart = 311360, XrefRangeEnd = 311369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IInputIcon IconForAction(InputAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IconForAction_Public_IInputIcon_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
		}

		// Token: 0x0600F328 RID: 62248 RVA: 0x003EF79C File Offset: 0x003ED99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311371, XrefRangeEnd = 311417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IInputIcon> IconsForInputEvent(InputEvent inputEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IconsForInputEvent_Public_IEnumerable_1_IInputIcon_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
		}

		// Token: 0x0600F329 RID: 62249 RVA: 0x003EF7EC File Offset: 0x003ED9EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311417, XrefRangeEnd = 311438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void IconsForInputEvent(InputEvent inputEvent, List<IInputIcon> outResults)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEvent);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IconsForInputEvent_Public_Virtual_Final_New_Void_InputEvent_List_1_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F32A RID: 62250 RVA: 0x003EF840 File Offset: 0x003EDA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311438, XrefRangeEnd = 311459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IInputIcon> IconsForInputBinding(InputBindingSpecifier inputBinding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBinding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IconsForInputBinding_Public_IEnumerable_1_IInputIcon_InputBindingSpecifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
		}

		// Token: 0x0600F32B RID: 62251 RVA: 0x003EF890 File Offset: 0x003EDA90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311459, XrefRangeEnd = 311460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void IconsForInputBinding(InputBindingSpecifier inputBinding, List<IInputIcon> outResults)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBinding);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IconsForInputBinding_Public_Virtual_Final_New_Void_InputBindingSpecifier_List_1_IInputIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F32C RID: 62252 RVA: 0x003EF8E4 File Offset: 0x003EDAE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 311478, RefRangeEnd = 311479, XrefRangeStart = 311460, XrefRangeEnd = 311478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IInputIcon IconForBinding(InputBinding binding, IReadOnlyList<IInputDeviceAsset> allowedDeviceAssets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(allowedDeviceAssets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_IconForBinding_Public_IInputIcon_InputBinding_IReadOnlyList_1_IInputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
		}

		// Token: 0x0600F32D RID: 62253 RVA: 0x003EF94C File Offset: 0x003EDB4C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 163375, RefRangeEnd = 163379, XrefRangeStart = 163375, XrefRangeEnd = 163379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyKeyBindingsChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_NotifyKeyBindingsChanged_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F32E RID: 62254 RVA: 0x003EF980 File Offset: 0x003EDB80
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sprite GetDefaultDeviceIcon(string actionStr, bool isPauseAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(actionStr);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPauseAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetDefaultDeviceIcon_Private_Sprite_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600F32F RID: 62255 RVA: 0x003EF9E0 File Offset: 0x003EDBE0
		[CallerCount(0)]
		public unsafe bool GetSwapSticks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetSwapSticks_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F330 RID: 62256 RVA: 0x003EFA1C File Offset: 0x003EDC1C
		[CallerCount(0)]
		public unsafe void SetSwapSticks(bool swap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref swap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_SetSwapSticks_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F331 RID: 62257 RVA: 0x003EFA5C File Offset: 0x003EDC5C
		[CallerCount(0)]
		public unsafe bool GetInvertGamepadLookY()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetInvertGamepadLookY_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F332 RID: 62258 RVA: 0x003EFA98 File Offset: 0x003EDC98
		[CallerCount(0)]
		public unsafe void SetInvertGamepadLookY(bool invert)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref invert;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_SetInvertGamepadLookY_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F333 RID: 62259 RVA: 0x003EFAD8 File Offset: 0x003EDCD8
		[CallerCount(0)]
		public unsafe bool GetInvertMouseLookY()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetInvertMouseLookY_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F334 RID: 62260 RVA: 0x003EFB14 File Offset: 0x003EDD14
		[CallerCount(0)]
		public unsafe void SetInvertMouseLookY(bool invert)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref invert;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_SetInvertMouseLookY_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F335 RID: 62261 RVA: 0x003EFB54 File Offset: 0x003EDD54
		[CallerCount(0)]
		public unsafe bool GetDisableMouseLookSmooth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetDisableMouseLookSmooth_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F336 RID: 62262 RVA: 0x003EFB90 File Offset: 0x003EDD90
		[CallerCount(0)]
		public unsafe void SetDisableMouseLookSmooth(bool smooth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref smooth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_SetDisableMouseLookSmooth_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004E6E RID: 20078
		// (get) Token: 0x0600F337 RID: 62263 RVA: 0x003EFBD0 File Offset: 0x003EDDD0
		// (set) Token: 0x0600F338 RID: 62264 RVA: 0x003EFC0C File Offset: 0x003EDE0C
		public unsafe float ControllerStickDeadZone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_ControllerStickDeadZone_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_set_ControllerStickDeadZone_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17004E6F RID: 20079
		// (get) Token: 0x0600F339 RID: 62265 RVA: 0x003EFC4C File Offset: 0x003EDE4C
		// (set) Token: 0x0600F33A RID: 62266 RVA: 0x003EFC88 File Offset: 0x003EDE88
		public unsafe float MouseLookSensitivity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311479, XrefRangeEnd = 311483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_MouseLookSensitivity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311483, XrefRangeEnd = 311487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_set_MouseLookSensitivity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17004E70 RID: 20080
		// (get) Token: 0x0600F33B RID: 62267 RVA: 0x003EFCC8 File Offset: 0x003EDEC8
		public unsafe float MouseLookDirectionX
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311487, XrefRangeEnd = 311491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_MouseLookDirectionX_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004E71 RID: 20081
		// (get) Token: 0x0600F33C RID: 62268 RVA: 0x003EFD04 File Offset: 0x003EDF04
		public unsafe float MouseLookDirectionY
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311491, XrefRangeEnd = 311495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_MouseLookDirectionY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004E72 RID: 20082
		// (get) Token: 0x0600F33D RID: 62269 RVA: 0x003EFD40 File Offset: 0x003EDF40
		public unsafe float GamepadLookDirectionX
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311495, XrefRangeEnd = 311499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_GamepadLookDirectionX_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004E73 RID: 20083
		// (get) Token: 0x0600F33E RID: 62270 RVA: 0x003EFD7C File Offset: 0x003EDF7C
		public unsafe float GamepadLookDirectionY
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311499, XrefRangeEnd = 311503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_GamepadLookDirectionY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004E74 RID: 20084
		// (get) Token: 0x0600F33F RID: 62271 RVA: 0x003EFDB8 File Offset: 0x003EDFB8
		// (set) Token: 0x0600F340 RID: 62272 RVA: 0x003EFDF4 File Offset: 0x003EDFF4
		public unsafe float GamepadLookSensitivityX
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311503, XrefRangeEnd = 311507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_GamepadLookSensitivityX_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311507, XrefRangeEnd = 311511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_set_GamepadLookSensitivityX_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17004E75 RID: 20085
		// (get) Token: 0x0600F341 RID: 62273 RVA: 0x003EFE34 File Offset: 0x003EE034
		// (set) Token: 0x0600F342 RID: 62274 RVA: 0x003EFE70 File Offset: 0x003EE070
		public unsafe float GamepadLookSensitivityY
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311511, XrefRangeEnd = 311515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_get_GamepadLookSensitivityY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311515, XrefRangeEnd = 311519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_set_GamepadLookSensitivityY_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600F343 RID: 62275 RVA: 0x003EFEB0 File Offset: 0x003EE0B0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 311521, RefRangeEnd = 311534, XrefRangeStart = 311519, XrefRangeEnd = 311521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UsingGamepad()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_UsingGamepad_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F344 RID: 62276 RVA: 0x003EFEEC File Offset: 0x003EE0EC
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sprite GetActiveDeviceIcon(string actionStr, bool isPauseAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(actionStr);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPauseAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetActiveDeviceIcon_Public_Sprite_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600F345 RID: 62277 RVA: 0x003EFF4C File Offset: 0x003EE14C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetKeyMouseDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_ResetKeyMouseDefaults_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F346 RID: 62278 RVA: 0x003EFF80 File Offset: 0x003EE180
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetGamepadDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_ResetGamepadDefaults_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F347 RID: 62279 RVA: 0x003EFFB4 File Offset: 0x003EE1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311534, XrefRangeEnd = 311552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<InputAction> GetActionsForBinding(InputBinding inputBinding, InputActionMap actionMap = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(inputBinding));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actionMap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetActionsForBinding_Public_IEnumerable_1_InputAction_InputBinding_InputActionMap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<InputAction>>(intPtr3) : null;
		}

		// Token: 0x0600F348 RID: 62280 RVA: 0x003F001C File Offset: 0x003EE21C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 311559, RefRangeEnd = 311560, XrefRangeStart = 311552, XrefRangeEnd = 311559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetControllerVibrationStrength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetControllerVibrationStrength_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F349 RID: 62281 RVA: 0x003F0058 File Offset: 0x003EE258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311560, XrefRangeEnd = 311567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetControllerSpeakerVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetControllerSpeakerVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F34A RID: 62282 RVA: 0x003F0094 File Offset: 0x003EE294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311567, XrefRangeEnd = 311574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetAdaptiveTriggerEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr_GetAdaptiveTriggerEnabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F34B RID: 62283 RVA: 0x003F00D0 File Offset: 0x003EE2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311574, XrefRangeEnd = 311586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputDirector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDirector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F34C RID: 62284 RVA: 0x000829F6 File Offset: 0x00080BF6
		public InputDirector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E49 RID: 20041
		// (get) Token: 0x0600F34D RID: 62285 RVA: 0x003F010C File Offset: 0x003EE30C
		// (set) Token: 0x0600F34E RID: 62286 RVA: 0x000829FF File Offset: 0x00080BFF
		public unsafe InputDirector.OnKeysChangedDelegate OnKeysChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr_OnKeysChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDirector.OnKeysChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr_OnKeysChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E4A RID: 20042
		// (get) Token: 0x0600F34F RID: 62287 RVA: 0x003F013C File Offset: 0x003EE33C
		// (set) Token: 0x0600F350 RID: 62288 RVA: 0x00082A1E File Offset: 0x00080C1E
		public unsafe InputDeviceTracker.OnDeviceChangedDelegate OnDeviceChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr_OnDeviceChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceTracker.OnDeviceChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr_OnDeviceChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E4B RID: 20043
		// (get) Token: 0x0600F351 RID: 62289 RVA: 0x003F016C File Offset: 0x003EE36C
		// (set) Token: 0x0600F352 RID: 62290 RVA: 0x00082A3D File Offset: 0x00080C3D
		public unsafe InputDeviceTracker.OnDeviceDisconnectedDelegate OnDeviceDisconnected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr_OnDeviceDisconnected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceTracker.OnDeviceDisconnectedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr_OnDeviceDisconnected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E4C RID: 20044
		// (get) Token: 0x0600F353 RID: 62291 RVA: 0x003F019C File Offset: 0x003EE39C
		// (set) Token: 0x0600F354 RID: 62292 RVA: 0x00082A5C File Offset: 0x00080C5C
		public unsafe InputDeviceSetConfiguration _inputDeviceConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__inputDeviceConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceSetConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__inputDeviceConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E4D RID: 20045
		// (get) Token: 0x0600F355 RID: 62293 RVA: 0x003F01CC File Offset: 0x003EE3CC
		// (set) Token: 0x0600F356 RID: 62294 RVA: 0x00082A7B File Offset: 0x00080C7B
		public unsafe ScriptedFloat _mouseLookSensitivity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mouseLookSensitivity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mouseLookSensitivity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E4E RID: 20046
		// (get) Token: 0x0600F357 RID: 62295 RVA: 0x003F01FC File Offset: 0x003EE3FC
		// (set) Token: 0x0600F358 RID: 62296 RVA: 0x00082A9A File Offset: 0x00080C9A
		public unsafe ScriptedFloat _gamepadLookSensitivityX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookSensitivityX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookSensitivityX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E4F RID: 20047
		// (get) Token: 0x0600F359 RID: 62297 RVA: 0x003F022C File Offset: 0x003EE42C
		// (set) Token: 0x0600F35A RID: 62298 RVA: 0x00082AB9 File Offset: 0x00080CB9
		public unsafe ScriptedFloat _gamepadLookSensitivityY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookSensitivityY);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookSensitivityY), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E50 RID: 20048
		// (get) Token: 0x0600F35B RID: 62299 RVA: 0x003F025C File Offset: 0x003EE45C
		// (set) Token: 0x0600F35C RID: 62300 RVA: 0x00082AD8 File Offset: 0x00080CD8
		public unsafe ScriptedFloat _gamepadLookDirectionX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookDirectionX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookDirectionX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E51 RID: 20049
		// (get) Token: 0x0600F35D RID: 62301 RVA: 0x003F028C File Offset: 0x003EE48C
		// (set) Token: 0x0600F35E RID: 62302 RVA: 0x00082AF7 File Offset: 0x00080CF7
		public unsafe ScriptedFloat _gamepadLookDirectionY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookDirectionY);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadLookDirectionY), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E52 RID: 20050
		// (get) Token: 0x0600F35F RID: 62303 RVA: 0x003F02BC File Offset: 0x003EE4BC
		// (set) Token: 0x0600F360 RID: 62304 RVA: 0x00082B16 File Offset: 0x00080D16
		public unsafe ScriptedFloat _mouseLookDirectionX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mouseLookDirectionX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mouseLookDirectionX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E53 RID: 20051
		// (get) Token: 0x0600F361 RID: 62305 RVA: 0x003F02EC File Offset: 0x003EE4EC
		// (set) Token: 0x0600F362 RID: 62306 RVA: 0x00082B35 File Offset: 0x00080D35
		public unsafe ScriptedFloat _mouseLookDirectionY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mouseLookDirectionY);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mouseLookDirectionY), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E54 RID: 20052
		// (get) Token: 0x0600F363 RID: 62307 RVA: 0x003F031C File Offset: 0x003EE51C
		// (set) Token: 0x0600F364 RID: 62308 RVA: 0x00082B54 File Offset: 0x00080D54
		public unsafe InputActionAsset _inputActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__inputActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__inputActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E55 RID: 20053
		// (get) Token: 0x0600F365 RID: 62309 RVA: 0x003F034C File Offset: 0x003EE54C
		// (set) Token: 0x0600F366 RID: 62310 RVA: 0x00082B73 File Offset: 0x00080D73
		public unsafe ScriptedBool _gamepadEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__gamepadEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E56 RID: 20054
		// (get) Token: 0x0600F367 RID: 62311 RVA: 0x003F037C File Offset: 0x003EE57C
		// (set) Token: 0x0600F368 RID: 62312 RVA: 0x00082B92 File Offset: 0x00080D92
		public unsafe ScriptedFloat _controllerVibrationStrength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__controllerVibrationStrength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__controllerVibrationStrength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E57 RID: 20055
		// (get) Token: 0x0600F369 RID: 62313 RVA: 0x003F03AC File Offset: 0x003EE5AC
		// (set) Token: 0x0600F36A RID: 62314 RVA: 0x00082BB1 File Offset: 0x00080DB1
		public unsafe ScriptedFloat _controllerSpeakerVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__controllerSpeakerVolume);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__controllerSpeakerVolume), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E58 RID: 20056
		// (get) Token: 0x0600F36B RID: 62315 RVA: 0x003F03DC File Offset: 0x003EE5DC
		// (set) Token: 0x0600F36C RID: 62316 RVA: 0x00082BD0 File Offset: 0x00080DD0
		public unsafe ScriptedBool _adaptiveTriggerEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__adaptiveTriggerEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__adaptiveTriggerEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E59 RID: 20057
		// (get) Token: 0x0600F36D RID: 62317 RVA: 0x003F040C File Offset: 0x003EE60C
		// (set) Token: 0x0600F36E RID: 62318 RVA: 0x00082BEF File Offset: 0x00080DEF
		public unsafe PositivePopupPromptConfig _deviceMissingPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__deviceMissingPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositivePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__deviceMissingPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E5A RID: 20058
		// (get) Token: 0x0600F36F RID: 62319 RVA: 0x003F043C File Offset: 0x003EE63C
		// (set) Token: 0x0600F370 RID: 62320 RVA: 0x00082C0E File Offset: 0x00080E0E
		public unsafe Il2CppReferenceArray<KeyboardLayoutGroup> _supportedKeyboardLayouts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__supportedKeyboardLayouts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeyboardLayoutGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__supportedKeyboardLayouts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E5B RID: 20059
		// (get) Token: 0x0600F371 RID: 62321 RVA: 0x003F046C File Offset: 0x003EE66C
		// (set) Token: 0x0600F372 RID: 62322 RVA: 0x00082C2D File Offset: 0x00080E2D
		public unsafe KeyboardLayout _defaultKeyboardLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__defaultKeyboardLayout);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardLayout>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__defaultKeyboardLayout), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E5C RID: 20060
		// (get) Token: 0x0600F373 RID: 62323 RVA: 0x003F049C File Offset: 0x003EE69C
		// (set) Token: 0x0600F374 RID: 62324 RVA: 0x00082C4C File Offset: 0x00080E4C
		public unsafe InputDeviceAssetIconMapping _iconMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__iconMapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceAssetIconMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__iconMapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E5D RID: 20061
		// (get) Token: 0x0600F375 RID: 62325 RVA: 0x003F04CC File Offset: 0x003EE6CC
		// (set) Token: 0x0600F376 RID: 62326 RVA: 0x00082C6B File Offset: 0x00080E6B
		public InputActionMapReference _mainGame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mainGame);
				return new InputActionMapReference(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__mainGame), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004E5E RID: 20062
		// (get) Token: 0x0600F377 RID: 62327 RVA: 0x003F04FC File Offset: 0x003EE6FC
		// (set) Token: 0x0600F378 RID: 62328 RVA: 0x00082C99 File Offset: 0x00080E99
		public InputActionMapReference _paused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__paused);
				return new InputActionMapReference(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__paused), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputActionMapReference>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17004E5F RID: 20063
		// (get) Token: 0x0600F379 RID: 62329 RVA: 0x003F052C File Offset: 0x003EE72C
		// (set) Token: 0x0600F37A RID: 62330 RVA: 0x00082CC7 File Offset: 0x00080EC7
		public unsafe InputActionReference _screenshot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__screenshot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__screenshot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E60 RID: 20064
		// (get) Token: 0x0600F37B RID: 62331 RVA: 0x003F055C File Offset: 0x003EE75C
		// (set) Token: 0x0600F37C RID: 62332 RVA: 0x00082CE6 File Offset: 0x00080EE6
		public unsafe GameObject _deviceMissingPopupInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__deviceMissingPopupInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__deviceMissingPopupInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E61 RID: 20065
		// (get) Token: 0x0600F37D RID: 62333 RVA: 0x003F058C File Offset: 0x003EE78C
		// (set) Token: 0x0600F37E RID: 62334 RVA: 0x00082D05 File Offset: 0x00080F05
		public unsafe List<IInputDeviceAsset> _recentDeviceAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__recentDeviceAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IInputDeviceAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__recentDeviceAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E62 RID: 20066
		// (get) Token: 0x0600F37F RID: 62335 RVA: 0x003F05BC File Offset: 0x003EE7BC
		// (set) Token: 0x0600F380 RID: 62336 RVA: 0x00082D24 File Offset: 0x00080F24
		public unsafe static List<InputAction> _inputActionTempList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputDirector.NativeFieldInfoPtr__inputActionTempList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InputAction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputDirector.NativeFieldInfoPtr__inputActionTempList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E63 RID: 20067
		// (get) Token: 0x0600F381 RID: 62337 RVA: 0x003F05E4 File Offset: 0x003EE7E4
		// (set) Token: 0x0600F382 RID: 62338 RVA: 0x00082D36 File Offset: 0x00080F36
		public unsafe SystemContext _systemContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__systemContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SystemContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__systemContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E64 RID: 20068
		// (get) Token: 0x0600F383 RID: 62339 RVA: 0x003F0614 File Offset: 0x003EE814
		// (set) Token: 0x0600F384 RID: 62340 RVA: 0x00082D55 File Offset: 0x00080F55
		public unsafe float _controllerStickDeadZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__controllerStickDeadZone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__controllerStickDeadZone)) = value;
			}
		}

		// Token: 0x17004E65 RID: 20069
		// (get) Token: 0x0600F385 RID: 62341 RVA: 0x003F063C File Offset: 0x003EE83C
		// (set) Token: 0x0600F386 RID: 62342 RVA: 0x00082D70 File Offset: 0x00080F70
		public unsafe bool _swapSticks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__swapSticks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__swapSticks)) = value;
			}
		}

		// Token: 0x17004E66 RID: 20070
		// (get) Token: 0x0600F387 RID: 62343 RVA: 0x003F0664 File Offset: 0x003EE864
		// (set) Token: 0x0600F388 RID: 62344 RVA: 0x00082D8B File Offset: 0x00080F8B
		public unsafe bool _invertGamepadLookY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__invertGamepadLookY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__invertGamepadLookY)) = value;
			}
		}

		// Token: 0x17004E67 RID: 20071
		// (get) Token: 0x0600F389 RID: 62345 RVA: 0x003F068C File Offset: 0x003EE88C
		// (set) Token: 0x0600F38A RID: 62346 RVA: 0x00082DA6 File Offset: 0x00080FA6
		public unsafe bool _invertMouseLookY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__invertMouseLookY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__invertMouseLookY)) = value;
			}
		}

		// Token: 0x17004E68 RID: 20072
		// (get) Token: 0x0600F38B RID: 62347 RVA: 0x003F06B4 File Offset: 0x003EE8B4
		// (set) Token: 0x0600F38C RID: 62348 RVA: 0x00082DC1 File Offset: 0x00080FC1
		public unsafe bool _disableMouseLookSmooth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__disableMouseLookSmooth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__disableMouseLookSmooth)) = value;
			}
		}

		// Token: 0x17004E69 RID: 20073
		// (get) Token: 0x0600F38D RID: 62349 RVA: 0x003F06DC File Offset: 0x003EE8DC
		// (set) Token: 0x0600F38E RID: 62350 RVA: 0x00082DDC File Offset: 0x00080FDC
		public unsafe IInputDeviceAsset _currentDeviceAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__currentDeviceAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInputDeviceAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__currentDeviceAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E6A RID: 20074
		// (get) Token: 0x0600F38F RID: 62351 RVA: 0x003F070C File Offset: 0x003EE90C
		// (set) Token: 0x0600F390 RID: 62352 RVA: 0x00082DFB File Offset: 0x00080FFB
		public unsafe KeyboardLayout _currentKeyboardLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__currentKeyboardLayout);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardLayout>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.NativeFieldInfoPtr__currentKeyboardLayout), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009DAC RID: 40364
		private static readonly IntPtr NativeFieldInfoPtr_OnKeysChanged;

		// Token: 0x04009DAD RID: 40365
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceChanged;

		// Token: 0x04009DAE RID: 40366
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceDisconnected;

		// Token: 0x04009DAF RID: 40367
		private static readonly IntPtr NativeFieldInfoPtr__inputDeviceConfig;

		// Token: 0x04009DB0 RID: 40368
		private static readonly IntPtr NativeFieldInfoPtr__mouseLookSensitivity;

		// Token: 0x04009DB1 RID: 40369
		private static readonly IntPtr NativeFieldInfoPtr__gamepadLookSensitivityX;

		// Token: 0x04009DB2 RID: 40370
		private static readonly IntPtr NativeFieldInfoPtr__gamepadLookSensitivityY;

		// Token: 0x04009DB3 RID: 40371
		private static readonly IntPtr NativeFieldInfoPtr__gamepadLookDirectionX;

		// Token: 0x04009DB4 RID: 40372
		private static readonly IntPtr NativeFieldInfoPtr__gamepadLookDirectionY;

		// Token: 0x04009DB5 RID: 40373
		private static readonly IntPtr NativeFieldInfoPtr__mouseLookDirectionX;

		// Token: 0x04009DB6 RID: 40374
		private static readonly IntPtr NativeFieldInfoPtr__mouseLookDirectionY;

		// Token: 0x04009DB7 RID: 40375
		private static readonly IntPtr NativeFieldInfoPtr__inputActions;

		// Token: 0x04009DB8 RID: 40376
		private static readonly IntPtr NativeFieldInfoPtr__gamepadEnabled;

		// Token: 0x04009DB9 RID: 40377
		private static readonly IntPtr NativeFieldInfoPtr__controllerVibrationStrength;

		// Token: 0x04009DBA RID: 40378
		private static readonly IntPtr NativeFieldInfoPtr__controllerSpeakerVolume;

		// Token: 0x04009DBB RID: 40379
		private static readonly IntPtr NativeFieldInfoPtr__adaptiveTriggerEnabled;

		// Token: 0x04009DBC RID: 40380
		private static readonly IntPtr NativeFieldInfoPtr__deviceMissingPopupConfig;

		// Token: 0x04009DBD RID: 40381
		private static readonly IntPtr NativeFieldInfoPtr__supportedKeyboardLayouts;

		// Token: 0x04009DBE RID: 40382
		private static readonly IntPtr NativeFieldInfoPtr__defaultKeyboardLayout;

		// Token: 0x04009DBF RID: 40383
		private static readonly IntPtr NativeFieldInfoPtr__iconMapping;

		// Token: 0x04009DC0 RID: 40384
		private static readonly IntPtr NativeFieldInfoPtr__mainGame;

		// Token: 0x04009DC1 RID: 40385
		private static readonly IntPtr NativeFieldInfoPtr__paused;

		// Token: 0x04009DC2 RID: 40386
		private static readonly IntPtr NativeFieldInfoPtr__screenshot;

		// Token: 0x04009DC3 RID: 40387
		private static readonly IntPtr NativeFieldInfoPtr__deviceMissingPopupInstance;

		// Token: 0x04009DC4 RID: 40388
		private static readonly IntPtr NativeFieldInfoPtr__recentDeviceAssets;

		// Token: 0x04009DC5 RID: 40389
		private static readonly IntPtr NativeFieldInfoPtr__inputActionTempList;

		// Token: 0x04009DC6 RID: 40390
		private static readonly IntPtr NativeFieldInfoPtr__systemContext;

		// Token: 0x04009DC7 RID: 40391
		private static readonly IntPtr NativeFieldInfoPtr__controllerStickDeadZone;

		// Token: 0x04009DC8 RID: 40392
		private static readonly IntPtr NativeFieldInfoPtr__swapSticks;

		// Token: 0x04009DC9 RID: 40393
		private static readonly IntPtr NativeFieldInfoPtr__invertGamepadLookY;

		// Token: 0x04009DCA RID: 40394
		private static readonly IntPtr NativeFieldInfoPtr__invertMouseLookY;

		// Token: 0x04009DCB RID: 40395
		private static readonly IntPtr NativeFieldInfoPtr__disableMouseLookSmooth;

		// Token: 0x04009DCC RID: 40396
		private static readonly IntPtr NativeFieldInfoPtr__currentDeviceAsset;

		// Token: 0x04009DCD RID: 40397
		private static readonly IntPtr NativeFieldInfoPtr__currentKeyboardLayout;

		// Token: 0x04009DCE RID: 40398
		private static readonly IntPtr NativeMethodInfoPtr_add_OnKeysChanged_Public_add_Void_OnKeysChangedDelegate_0;

		// Token: 0x04009DCF RID: 40399
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnKeysChanged_Public_rem_Void_OnKeysChangedDelegate_0;

		// Token: 0x04009DD0 RID: 40400
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDeviceChanged_Public_add_Void_OnDeviceChangedDelegate_0;

		// Token: 0x04009DD1 RID: 40401
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDeviceChanged_Public_rem_Void_OnDeviceChangedDelegate_0;

		// Token: 0x04009DD2 RID: 40402
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDeviceDisconnected_Public_add_Void_OnDeviceDisconnectedDelegate_0;

		// Token: 0x04009DD3 RID: 40403
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDeviceDisconnected_Public_rem_Void_OnDeviceDisconnectedDelegate_0;

		// Token: 0x04009DD4 RID: 40404
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDeviceAsset_Public_get_IInputDeviceAsset_0;

		// Token: 0x04009DD5 RID: 40405
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDevice_Public_get_InputDevice_0;

		// Token: 0x04009DD6 RID: 40406
		private static readonly IntPtr NativeMethodInfoPtr_get_InputActionController_Public_get_InputActionController_0;

		// Token: 0x04009DD7 RID: 40407
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04009DD8 RID: 40408
		private static readonly IntPtr NativeMethodInfoPtr_BeforeSceneGroupUnLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x04009DD9 RID: 40409
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x04009DDA RID: 40410
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04009DDB RID: 40411
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04009DDC RID: 40412
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04009DDD RID: 40413
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Public_Void_0;

		// Token: 0x04009DDE RID: 40414
		private static readonly IntPtr NativeMethodInfoPtr_UnbindEvents_Private_Void_0;

		// Token: 0x04009DDF RID: 40415
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04009DE0 RID: 40416
		private static readonly IntPtr NativeMethodInfoPtr_OnPausedChanged_Private_Void_Boolean_0;

		// Token: 0x04009DE1 RID: 40417
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateInputMaps_Public_Void_Boolean_0;

		// Token: 0x04009DE2 RID: 40418
		private static readonly IntPtr NativeMethodInfoPtr_UpdateInputMaps_Private_Void_Boolean_0;

		// Token: 0x04009DE3 RID: 40419
		private static readonly IntPtr NativeMethodInfoPtr_DisableAllInputs_Private_Void_0;

		// Token: 0x04009DE4 RID: 40420
		private static readonly IntPtr NativeMethodInfoPtr_OnDeviceChange_Private_Void_InputDevice_InputDeviceChange_0;

		// Token: 0x04009DE5 RID: 40421
		private static readonly IntPtr NativeMethodInfoPtr_HumanReadableControl_Public_String_String_HumanReadableStringOptions_InputDevice_0;

		// Token: 0x04009DE6 RID: 40422
		private static readonly IntPtr NativeMethodInfoPtr_CurrentKeyboardLayoutImpl_Private_KeyboardLayout_0;

		// Token: 0x04009DE7 RID: 40423
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentKeyboardLayout_Public_KeyboardLayout_0;

		// Token: 0x04009DE8 RID: 40424
		private static readonly IntPtr NativeMethodInfoPtr_IsDeviceSupported_Public_Boolean_InputDevice_0;

		// Token: 0x04009DE9 RID: 40425
		private static readonly IntPtr NativeMethodInfoPtr_HandleMissingDevice_Public_GameObject_PositivePopupPromptConfig_0;

		// Token: 0x04009DEA RID: 40426
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_RemapDevice_Private_Virtual_Final_New_RemapResult_InputDevice_byref_InputDevice_0;

		// Token: 0x04009DEB RID: 40427
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceChanged_Private_Virtual_Final_New_Void_InputDevice_Boolean_0;

		// Token: 0x04009DEC RID: 40428
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Input_InputDeviceTracker_IParticipant_OnDeviceDisconnected_Private_Virtual_Final_New_Void_InputDevice_0;

		// Token: 0x04009DED RID: 40429
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceAsset_Private_IInputDeviceAsset_InputDevice_0;

		// Token: 0x04009DEE RID: 40430
		private static readonly IntPtr NativeMethodInfoPtr_ResetProfile_Public_Void_0;

		// Token: 0x04009DEF RID: 40431
		private static readonly IntPtr NativeMethodInfoPtr_IconForAction_Public_IInputIcon_InputAction_0;

		// Token: 0x04009DF0 RID: 40432
		private static readonly IntPtr NativeMethodInfoPtr_IconsForInputEvent_Public_IEnumerable_1_IInputIcon_InputEvent_0;

		// Token: 0x04009DF1 RID: 40433
		private static readonly IntPtr NativeMethodInfoPtr_IconsForInputEvent_Public_Virtual_Final_New_Void_InputEvent_List_1_IInputIcon_0;

		// Token: 0x04009DF2 RID: 40434
		private static readonly IntPtr NativeMethodInfoPtr_IconsForInputBinding_Public_IEnumerable_1_IInputIcon_InputBindingSpecifier_0;

		// Token: 0x04009DF3 RID: 40435
		private static readonly IntPtr NativeMethodInfoPtr_IconsForInputBinding_Public_Virtual_Final_New_Void_InputBindingSpecifier_List_1_IInputIcon_0;

		// Token: 0x04009DF4 RID: 40436
		private static readonly IntPtr NativeMethodInfoPtr_IconForBinding_Public_IInputIcon_InputBinding_IReadOnlyList_1_IInputDeviceAsset_0;

		// Token: 0x04009DF5 RID: 40437
		private static readonly IntPtr NativeMethodInfoPtr_NotifyKeyBindingsChanged_Public_Void_0;

		// Token: 0x04009DF6 RID: 40438
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultDeviceIcon_Private_Sprite_String_Boolean_0;

		// Token: 0x04009DF7 RID: 40439
		private static readonly IntPtr NativeMethodInfoPtr_GetSwapSticks_Public_Boolean_0;

		// Token: 0x04009DF8 RID: 40440
		private static readonly IntPtr NativeMethodInfoPtr_SetSwapSticks_Public_Void_Boolean_0;

		// Token: 0x04009DF9 RID: 40441
		private static readonly IntPtr NativeMethodInfoPtr_GetInvertGamepadLookY_Public_Boolean_0;

		// Token: 0x04009DFA RID: 40442
		private static readonly IntPtr NativeMethodInfoPtr_SetInvertGamepadLookY_Public_Void_Boolean_0;

		// Token: 0x04009DFB RID: 40443
		private static readonly IntPtr NativeMethodInfoPtr_GetInvertMouseLookY_Public_Boolean_0;

		// Token: 0x04009DFC RID: 40444
		private static readonly IntPtr NativeMethodInfoPtr_SetInvertMouseLookY_Public_Void_Boolean_0;

		// Token: 0x04009DFD RID: 40445
		private static readonly IntPtr NativeMethodInfoPtr_GetDisableMouseLookSmooth_Public_Boolean_0;

		// Token: 0x04009DFE RID: 40446
		private static readonly IntPtr NativeMethodInfoPtr_SetDisableMouseLookSmooth_Public_Void_Boolean_0;

		// Token: 0x04009DFF RID: 40447
		private static readonly IntPtr NativeMethodInfoPtr_get_ControllerStickDeadZone_Public_get_Single_0;

		// Token: 0x04009E00 RID: 40448
		private static readonly IntPtr NativeMethodInfoPtr_set_ControllerStickDeadZone_Public_set_Void_Single_0;

		// Token: 0x04009E01 RID: 40449
		private static readonly IntPtr NativeMethodInfoPtr_get_MouseLookSensitivity_Public_get_Single_0;

		// Token: 0x04009E02 RID: 40450
		private static readonly IntPtr NativeMethodInfoPtr_set_MouseLookSensitivity_Public_set_Void_Single_0;

		// Token: 0x04009E03 RID: 40451
		private static readonly IntPtr NativeMethodInfoPtr_get_MouseLookDirectionX_Public_get_Single_0;

		// Token: 0x04009E04 RID: 40452
		private static readonly IntPtr NativeMethodInfoPtr_get_MouseLookDirectionY_Public_get_Single_0;

		// Token: 0x04009E05 RID: 40453
		private static readonly IntPtr NativeMethodInfoPtr_get_GamepadLookDirectionX_Public_get_Single_0;

		// Token: 0x04009E06 RID: 40454
		private static readonly IntPtr NativeMethodInfoPtr_get_GamepadLookDirectionY_Public_get_Single_0;

		// Token: 0x04009E07 RID: 40455
		private static readonly IntPtr NativeMethodInfoPtr_get_GamepadLookSensitivityX_Public_get_Single_0;

		// Token: 0x04009E08 RID: 40456
		private static readonly IntPtr NativeMethodInfoPtr_set_GamepadLookSensitivityX_Public_set_Void_Single_0;

		// Token: 0x04009E09 RID: 40457
		private static readonly IntPtr NativeMethodInfoPtr_get_GamepadLookSensitivityY_Public_get_Single_0;

		// Token: 0x04009E0A RID: 40458
		private static readonly IntPtr NativeMethodInfoPtr_set_GamepadLookSensitivityY_Public_set_Void_Single_0;

		// Token: 0x04009E0B RID: 40459
		private static readonly IntPtr NativeMethodInfoPtr_UsingGamepad_Public_Boolean_0;

		// Token: 0x04009E0C RID: 40460
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveDeviceIcon_Public_Sprite_String_Boolean_0;

		// Token: 0x04009E0D RID: 40461
		private static readonly IntPtr NativeMethodInfoPtr_ResetKeyMouseDefaults_Public_Void_0;

		// Token: 0x04009E0E RID: 40462
		private static readonly IntPtr NativeMethodInfoPtr_ResetGamepadDefaults_Public_Void_0;

		// Token: 0x04009E0F RID: 40463
		private static readonly IntPtr NativeMethodInfoPtr_GetActionsForBinding_Public_IEnumerable_1_InputAction_InputBinding_InputActionMap_0;

		// Token: 0x04009E10 RID: 40464
		private static readonly IntPtr NativeMethodInfoPtr_GetControllerVibrationStrength_Public_Single_0;

		// Token: 0x04009E11 RID: 40465
		private static readonly IntPtr NativeMethodInfoPtr_GetControllerSpeakerVolume_Public_Single_0;

		// Token: 0x04009E12 RID: 40466
		private static readonly IntPtr NativeMethodInfoPtr_GetAdaptiveTriggerEnabled_Public_Boolean_0;

		// Token: 0x04009E13 RID: 40467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200175C RID: 5980
		public sealed class OnKeysChangedDelegate : MulticastDelegate
		{
			// Token: 0x060191A6 RID: 102822 RVA: 0x005DE6A0 File Offset: 0x005DC8A0
			// Note: this type is marked as 'beforefieldinit'.
			static OnKeysChangedDelegate()
			{
				Il2CppClassPointerStore<InputDirector.OnKeysChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "OnKeysChangedDelegate");
				InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.OnKeysChangedDelegate>.NativeClassPtr, 100693257);
				InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.OnKeysChangedDelegate>.NativeClassPtr, 100693258);
				InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.OnKeysChangedDelegate>.NativeClassPtr, 100693259);
				InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.OnKeysChangedDelegate>.NativeClassPtr, 100693260);
			}

			// Token: 0x060191A7 RID: 102823 RVA: 0x005DE714 File Offset: 0x005DC914
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnKeysChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDirector.OnKeysChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191A8 RID: 102824 RVA: 0x005DE770 File Offset: 0x005DC970
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191A9 RID: 102825 RVA: 0x005DE7A4 File Offset: 0x005DC9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060191AA RID: 102826 RVA: 0x005DE808 File Offset: 0x005DCA08
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.OnKeysChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191AB RID: 102827 RVA: 0x000D1FA1 File Offset: 0x000D01A1
			public OnKeysChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060191AC RID: 102828 RVA: 0x000D1FAA File Offset: 0x000D01AA
			public static implicit operator InputDirector.OnKeysChangedDelegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<InputDirector.OnKeysChangedDelegate>(A_0);
			}

			// Token: 0x060191AD RID: 102829 RVA: 0x000D1FB2 File Offset: 0x000D01B2
			public static InputDirector.OnKeysChangedDelegate operator +(InputDirector.OnKeysChangedDelegate A_0, InputDirector.OnKeysChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<InputDirector.OnKeysChangedDelegate>();
			}

			// Token: 0x060191AE RID: 102830 RVA: 0x000D1FC0 File Offset: 0x000D01C0
			public static InputDirector.OnKeysChangedDelegate operator -(InputDirector.OnKeysChangedDelegate A_0, InputDirector.OnKeysChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<InputDirector.OnKeysChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010398 RID: 66456
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010399 RID: 66457
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x0401039A RID: 66458
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x0401039B RID: 66459
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200175D RID: 5981
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputDirector+<>c__DisplayClass111_0")]
		public sealed class __c__DisplayClass111_0 : Il2CppSystem.Object
		{
			// Token: 0x060191AF RID: 102831 RVA: 0x005DE84C File Offset: 0x005DCA4C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass111_0()
			{
				Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "<>c__DisplayClass111_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr);
				InputDirector.__c__DisplayClass111_0.NativeFieldInfoPtr_inputBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr, "inputBinding");
				InputDirector.__c__DisplayClass111_0.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr, "<>9__1");
				InputDirector.__c__DisplayClass111_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr, 100693261);
				InputDirector.__c__DisplayClass111_0.NativeMethodInfoPtr__GetActionsForBinding_b__0_Internal_Boolean_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr, 100693262);
				InputDirector.__c__DisplayClass111_0.NativeMethodInfoPtr__GetActionsForBinding_b__1_Internal_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr, 100693263);
			}

			// Token: 0x060191B0 RID: 102832 RVA: 0x005DE8DC File Offset: 0x005DCADC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass111_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDirector.__c__DisplayClass111_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.__c__DisplayClass111_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191B1 RID: 102833 RVA: 0x005DE918 File Offset: 0x005DCB18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310941, XrefRangeEnd = 310955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetActionsForBinding_b__0(InputAction action)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.__c__DisplayClass111_0.NativeMethodInfoPtr__GetActionsForBinding_b__0_Internal_Boolean_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060191B2 RID: 102834 RVA: 0x005DE968 File Offset: 0x005DCB68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310955, XrefRangeEnd = 310958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetActionsForBinding_b__1(InputBinding binding)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.__c__DisplayClass111_0.NativeMethodInfoPtr__GetActionsForBinding_b__1_Internal_Boolean_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060191B3 RID: 102835 RVA: 0x000D1FD1 File Offset: 0x000D01D1
			public __c__DisplayClass111_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008086 RID: 32902
			// (get) Token: 0x060191B4 RID: 102836 RVA: 0x005DE9BC File Offset: 0x005DCBBC
			// (set) Token: 0x060191B5 RID: 102837 RVA: 0x000D1FDA File Offset: 0x000D01DA
			public InputBinding inputBinding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.__c__DisplayClass111_0.NativeFieldInfoPtr_inputBinding);
					return new InputBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.__c__DisplayClass111_0.NativeFieldInfoPtr_inputBinding), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17008087 RID: 32903
			// (get) Token: 0x060191B6 RID: 102838 RVA: 0x005DE9EC File Offset: 0x005DCBEC
			// (set) Token: 0x060191B7 RID: 102839 RVA: 0x000D2008 File Offset: 0x000D0208
			public unsafe Func<InputBinding, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.__c__DisplayClass111_0.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<InputBinding, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.__c__DisplayClass111_0.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401039C RID: 66460
			private static readonly IntPtr NativeFieldInfoPtr_inputBinding;

			// Token: 0x0401039D RID: 66461
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x0401039E RID: 66462
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401039F RID: 66463
			private static readonly IntPtr NativeMethodInfoPtr__GetActionsForBinding_b__0_Internal_Boolean_InputAction_0;

			// Token: 0x040103A0 RID: 66464
			private static readonly IntPtr NativeMethodInfoPtr__GetActionsForBinding_b__1_Internal_Boolean_InputBinding_0;
		}

		// Token: 0x0200175E RID: 5982
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputDirector+<>c__DisplayClass69_0")]
		public sealed class __c__DisplayClass69_0 : Il2CppSystem.Object
		{
			// Token: 0x060191B8 RID: 102840 RVA: 0x005DEA1C File Offset: 0x005DCC1C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass69_0()
			{
				Il2CppClassPointerStore<InputDirector.__c__DisplayClass69_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDirector>.NativeClassPtr, "<>c__DisplayClass69_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDirector.__c__DisplayClass69_0>.NativeClassPtr);
				InputDirector.__c__DisplayClass69_0.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDirector.__c__DisplayClass69_0>.NativeClassPtr, "device");
				InputDirector.__c__DisplayClass69_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.__c__DisplayClass69_0>.NativeClassPtr, 100693264);
				InputDirector.__c__DisplayClass69_0.NativeMethodInfoPtr__GetDeviceAsset_b__0_Internal_Boolean_InputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDirector.__c__DisplayClass69_0>.NativeClassPtr, 100693265);
			}

			// Token: 0x060191B9 RID: 102841 RVA: 0x005DEA84 File Offset: 0x005DCC84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass69_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDirector.__c__DisplayClass69_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.__c__DisplayClass69_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191BA RID: 102842 RVA: 0x005DEAC0 File Offset: 0x005DCCC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310958, XrefRangeEnd = 310959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetDeviceAsset_b__0(InputDeviceAsset x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDirector.__c__DisplayClass69_0.NativeMethodInfoPtr__GetDeviceAsset_b__0_Internal_Boolean_InputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060191BB RID: 102843 RVA: 0x000D2027 File Offset: 0x000D0227
			public __c__DisplayClass69_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008088 RID: 32904
			// (get) Token: 0x060191BC RID: 102844 RVA: 0x005DEB10 File Offset: 0x005DCD10
			// (set) Token: 0x060191BD RID: 102845 RVA: 0x000D2030 File Offset: 0x000D0230
			public unsafe InputDevice device
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.__c__DisplayClass69_0.NativeFieldInfoPtr_device);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDevice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDirector.__c__DisplayClass69_0.NativeFieldInfoPtr_device), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040103A1 RID: 66465
			private static readonly IntPtr NativeFieldInfoPtr_device;

			// Token: 0x040103A2 RID: 66466
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040103A3 RID: 66467
			private static readonly IntPtr NativeMethodInfoPtr__GetDeviceAsset_b__0_Internal_Boolean_InputDeviceAsset_0;
		}
	}
}
