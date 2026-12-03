using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA8 RID: 2984
	public class InputInterruptedHandler : MonoBehaviour
	{
		// Token: 0x0600F3EF RID: 62447 RVA: 0x003F1CCC File Offset: 0x003EFECC
		// Note: this type is marked as 'beforefieldinit'.
		static InputInterruptedHandler()
		{
			Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputInterruptedHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr);
			InputInterruptedHandler.NativeFieldInfoPtr__deviceDisconnectedPopupConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_deviceDisconnectedPopupConfig");
			InputInterruptedHandler.NativeFieldInfoPtr__userChangedPromptConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_userChangedPromptConfig");
			InputInterruptedHandler.NativeFieldInfoPtr__inputDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_inputDir");
			InputInterruptedHandler.NativeFieldInfoPtr__platformContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_platformContext");
			InputInterruptedHandler.NativeFieldInfoPtr__sceneLoader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_sceneLoader");
			InputInterruptedHandler.NativeFieldInfoPtr__userChangedPopupInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_userChangedPopupInstance");
			InputInterruptedHandler.NativeFieldInfoPtr__deviceDisconnectedPopupInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_deviceDisconnectedPopupInstance");
			InputInterruptedHandler.NativeFieldInfoPtr__hadDeviceDisconnectedPopupOnUnload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_hadDeviceDisconnectedPopupOnUnload");
			InputInterruptedHandler.NativeFieldInfoPtr__hadUserChangedPopupOnUnload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_hadUserChangedPopupOnUnload");
			InputInterruptedHandler.NativeFieldInfoPtr__pendingDisconnectedDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, "_pendingDisconnectedDevice");
			InputInterruptedHandler.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693330);
			InputInterruptedHandler.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693331);
			InputInterruptedHandler.NativeMethodInfoPtr_BeforeScenegroupUnloaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693332);
			InputInterruptedHandler.NativeMethodInfoPtr_OnScenegroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693333);
			InputInterruptedHandler.NativeMethodInfoPtr_HandleDeviceDisconnectPostSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693334);
			InputInterruptedHandler.NativeMethodInfoPtr_HandleDeviceDisconnectAfterDeathLockChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693335);
			InputInterruptedHandler.NativeMethodInfoPtr_RetryNotifyDeviceDisconnected_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693336);
			InputInterruptedHandler.NativeMethodInfoPtr_OnDeviceDisconnected_Private_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693337);
			InputInterruptedHandler.NativeMethodInfoPtr_HandleDeviceDisconnected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693338);
			InputInterruptedHandler.NativeMethodInfoPtr_HandleUserChangedAfterDeathLockedChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693339);
			InputInterruptedHandler.NativeMethodInfoPtr_OnUserChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693340);
			InputInterruptedHandler.NativeMethodInfoPtr_HandleUserChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693341);
			InputInterruptedHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693342);
			InputInterruptedHandler.NativeMethodInfoPtr_Method_Internal_Static_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr, 100693343);
		}

		// Token: 0x0600F3F0 RID: 62448 RVA: 0x003F1EDC File Offset: 0x003F00DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312248, XrefRangeEnd = 312306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F1 RID: 62449 RVA: 0x003F1F10 File Offset: 0x003F0110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312306, XrefRangeEnd = 312390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F2 RID: 62450 RVA: 0x003F1F44 File Offset: 0x003F0144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312390, XrefRangeEnd = 312397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeforeScenegroupUnloaded(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_BeforeScenegroupUnloaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F3 RID: 62451 RVA: 0x003F1F98 File Offset: 0x003F0198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312397, XrefRangeEnd = 312403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnScenegroupLoaded(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_OnScenegroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F4 RID: 62452 RVA: 0x003F1FEC File Offset: 0x003F01EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312403, XrefRangeEnd = 312419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDeviceDisconnectPostSceneGroupLoaded(SceneGroup group, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_HandleDeviceDisconnectPostSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F5 RID: 62453 RVA: 0x003F2040 File Offset: 0x003F0240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312419, XrefRangeEnd = 312437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDeviceDisconnectAfterDeathLockChanged(bool locked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref locked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_HandleDeviceDisconnectAfterDeathLockChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F6 RID: 62454 RVA: 0x003F2080 File Offset: 0x003F0280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312437, XrefRangeEnd = 312439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RetryNotifyDeviceDisconnected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_RetryNotifyDeviceDisconnected_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F7 RID: 62455 RVA: 0x003F20B4 File Offset: 0x003F02B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 312470, RefRangeEnd = 312473, XrefRangeStart = 312439, XrefRangeEnd = 312470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeviceDisconnected(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_OnDeviceDisconnected_Private_Void_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F8 RID: 62456 RVA: 0x003F20F8 File Offset: 0x003F02F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312473, XrefRangeEnd = 312479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDeviceDisconnected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_HandleDeviceDisconnected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3F9 RID: 62457 RVA: 0x003F212C File Offset: 0x003F032C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312479, XrefRangeEnd = 312496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleUserChangedAfterDeathLockedChanged(bool locked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref locked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_HandleUserChangedAfterDeathLockedChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3FA RID: 62458 RVA: 0x003F216C File Offset: 0x003F036C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 312526, RefRangeEnd = 312527, XrefRangeStart = 312496, XrefRangeEnd = 312526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnUserChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_OnUserChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3FB RID: 62459 RVA: 0x003F21A0 File Offset: 0x003F03A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 312546, RefRangeEnd = 312547, XrefRangeStart = 312527, XrefRangeEnd = 312546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleUserChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_HandleUserChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3FC RID: 62460 RVA: 0x003F21D4 File Offset: 0x003F03D4
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputInterruptedHandler() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputInterruptedHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3FD RID: 62461 RVA: 0x003F2210 File Offset: 0x003F0410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312547, XrefRangeEnd = 312560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Method_Internal_Static_Void_PDM_0()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputInterruptedHandler.NativeMethodInfoPtr_Method_Internal_Static_Void_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3FE RID: 62462 RVA: 0x0008306A File Offset: 0x0008126A
		public InputInterruptedHandler(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E8C RID: 20108
		// (get) Token: 0x0600F3FF RID: 62463 RVA: 0x003F2238 File Offset: 0x003F0438
		// (set) Token: 0x0600F400 RID: 62464 RVA: 0x00083073 File Offset: 0x00081273
		public unsafe PositivePopupPromptConfig _deviceDisconnectedPopupConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__deviceDisconnectedPopupConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositivePopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__deviceDisconnectedPopupConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E8D RID: 20109
		// (get) Token: 0x0600F401 RID: 62465 RVA: 0x003F2268 File Offset: 0x003F0468
		// (set) Token: 0x0600F402 RID: 62466 RVA: 0x00083092 File Offset: 0x00081292
		public unsafe PopupPromptConfig _userChangedPromptConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__userChangedPromptConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PopupPromptConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__userChangedPromptConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E8E RID: 20110
		// (get) Token: 0x0600F403 RID: 62467 RVA: 0x003F2298 File Offset: 0x003F0498
		// (set) Token: 0x0600F404 RID: 62468 RVA: 0x000830B1 File Offset: 0x000812B1
		public unsafe InputDirector _inputDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__inputDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__inputDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E8F RID: 20111
		// (get) Token: 0x0600F405 RID: 62469 RVA: 0x003F22C8 File Offset: 0x003F04C8
		// (set) Token: 0x0600F406 RID: 62470 RVA: 0x000830D0 File Offset: 0x000812D0
		public unsafe IPlatformContext _platformContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__platformContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPlatformContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__platformContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E90 RID: 20112
		// (get) Token: 0x0600F407 RID: 62471 RVA: 0x003F22F8 File Offset: 0x003F04F8
		// (set) Token: 0x0600F408 RID: 62472 RVA: 0x000830EF File Offset: 0x000812EF
		public unsafe SceneLoader _sceneLoader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__sceneLoader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneLoader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__sceneLoader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E91 RID: 20113
		// (get) Token: 0x0600F409 RID: 62473 RVA: 0x003F2328 File Offset: 0x003F0528
		// (set) Token: 0x0600F40A RID: 62474 RVA: 0x0008310E File Offset: 0x0008130E
		public unsafe GameObject _userChangedPopupInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__userChangedPopupInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__userChangedPopupInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E92 RID: 20114
		// (get) Token: 0x0600F40B RID: 62475 RVA: 0x003F2358 File Offset: 0x003F0558
		// (set) Token: 0x0600F40C RID: 62476 RVA: 0x0008312D File Offset: 0x0008132D
		public unsafe GameObject _deviceDisconnectedPopupInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__deviceDisconnectedPopupInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__deviceDisconnectedPopupInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E93 RID: 20115
		// (get) Token: 0x0600F40D RID: 62477 RVA: 0x003F2388 File Offset: 0x003F0588
		// (set) Token: 0x0600F40E RID: 62478 RVA: 0x0008314C File Offset: 0x0008134C
		public unsafe bool _hadDeviceDisconnectedPopupOnUnload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__hadDeviceDisconnectedPopupOnUnload);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__hadDeviceDisconnectedPopupOnUnload)) = value;
			}
		}

		// Token: 0x17004E94 RID: 20116
		// (get) Token: 0x0600F40F RID: 62479 RVA: 0x003F23B0 File Offset: 0x003F05B0
		// (set) Token: 0x0600F410 RID: 62480 RVA: 0x00083167 File Offset: 0x00081367
		public unsafe bool _hadUserChangedPopupOnUnload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__hadUserChangedPopupOnUnload);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__hadUserChangedPopupOnUnload)) = value;
			}
		}

		// Token: 0x17004E95 RID: 20117
		// (get) Token: 0x0600F411 RID: 62481 RVA: 0x003F23D8 File Offset: 0x003F05D8
		// (set) Token: 0x0600F412 RID: 62482 RVA: 0x00083182 File Offset: 0x00081382
		public unsafe InputDevice _pendingDisconnectedDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__pendingDisconnectedDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputInterruptedHandler.NativeFieldInfoPtr__pendingDisconnectedDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E5F RID: 40543
		private static readonly IntPtr NativeFieldInfoPtr__deviceDisconnectedPopupConfig;

		// Token: 0x04009E60 RID: 40544
		private static readonly IntPtr NativeFieldInfoPtr__userChangedPromptConfig;

		// Token: 0x04009E61 RID: 40545
		private static readonly IntPtr NativeFieldInfoPtr__inputDir;

		// Token: 0x04009E62 RID: 40546
		private static readonly IntPtr NativeFieldInfoPtr__platformContext;

		// Token: 0x04009E63 RID: 40547
		private static readonly IntPtr NativeFieldInfoPtr__sceneLoader;

		// Token: 0x04009E64 RID: 40548
		private static readonly IntPtr NativeFieldInfoPtr__userChangedPopupInstance;

		// Token: 0x04009E65 RID: 40549
		private static readonly IntPtr NativeFieldInfoPtr__deviceDisconnectedPopupInstance;

		// Token: 0x04009E66 RID: 40550
		private static readonly IntPtr NativeFieldInfoPtr__hadDeviceDisconnectedPopupOnUnload;

		// Token: 0x04009E67 RID: 40551
		private static readonly IntPtr NativeFieldInfoPtr__hadUserChangedPopupOnUnload;

		// Token: 0x04009E68 RID: 40552
		private static readonly IntPtr NativeFieldInfoPtr__pendingDisconnectedDevice;

		// Token: 0x04009E69 RID: 40553
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04009E6A RID: 40554
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04009E6B RID: 40555
		private static readonly IntPtr NativeMethodInfoPtr_BeforeScenegroupUnloaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x04009E6C RID: 40556
		private static readonly IntPtr NativeMethodInfoPtr_OnScenegroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x04009E6D RID: 40557
		private static readonly IntPtr NativeMethodInfoPtr_HandleDeviceDisconnectPostSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x04009E6E RID: 40558
		private static readonly IntPtr NativeMethodInfoPtr_HandleDeviceDisconnectAfterDeathLockChanged_Private_Void_Boolean_0;

		// Token: 0x04009E6F RID: 40559
		private static readonly IntPtr NativeMethodInfoPtr_RetryNotifyDeviceDisconnected_Private_Void_0;

		// Token: 0x04009E70 RID: 40560
		private static readonly IntPtr NativeMethodInfoPtr_OnDeviceDisconnected_Private_Void_InputDevice_0;

		// Token: 0x04009E71 RID: 40561
		private static readonly IntPtr NativeMethodInfoPtr_HandleDeviceDisconnected_Public_Void_0;

		// Token: 0x04009E72 RID: 40562
		private static readonly IntPtr NativeMethodInfoPtr_HandleUserChangedAfterDeathLockedChanged_Private_Void_Boolean_0;

		// Token: 0x04009E73 RID: 40563
		private static readonly IntPtr NativeMethodInfoPtr_OnUserChanged_Private_Void_0;

		// Token: 0x04009E74 RID: 40564
		private static readonly IntPtr NativeMethodInfoPtr_HandleUserChanged_Private_Void_0;

		// Token: 0x04009E75 RID: 40565
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009E76 RID: 40566
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Static_Void_PDM_0;
	}
}
