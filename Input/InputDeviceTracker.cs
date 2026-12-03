using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA0 RID: 2976
	[Serializable]
	public class InputDeviceTracker : MonoBehaviour
	{
		// Token: 0x0600F2E2 RID: 62178 RVA: 0x003EDDD8 File Offset: 0x003EBFD8
		// Note: this type is marked as 'beforefieldinit'.
		static InputDeviceTracker()
		{
			Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputDeviceTracker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr);
			InputDeviceTracker.NativeFieldInfoPtr_OnDeviceChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "OnDeviceChanged");
			InputDeviceTracker.NativeFieldInfoPtr_OnDeviceDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "OnDeviceDisconnected");
			InputDeviceTracker.NativeFieldInfoPtr__deviceSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "_deviceSet");
			InputDeviceTracker.NativeFieldInfoPtr__enableDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "_enableDevice");
			InputDeviceTracker.NativeFieldInfoPtr__gamepadEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "_gamepadEnabled");
			InputDeviceTracker.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "_participant");
			InputDeviceTracker.NativeFieldInfoPtr__currentDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "_currentDevice");
			InputDeviceTracker.NativeMethodInfoPtr_add_OnDeviceChanged_Public_add_Void_OnDeviceChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693156);
			InputDeviceTracker.NativeMethodInfoPtr_remove_OnDeviceChanged_Public_rem_Void_OnDeviceChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693157);
			InputDeviceTracker.NativeMethodInfoPtr_add_OnDeviceDisconnected_Public_add_Void_OnDeviceDisconnectedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693158);
			InputDeviceTracker.NativeMethodInfoPtr_remove_OnDeviceDisconnected_Public_rem_Void_OnDeviceDisconnectedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693159);
			InputDeviceTracker.NativeMethodInfoPtr_get_CurrentDevice_Public_get_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693160);
			InputDeviceTracker.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693161);
			InputDeviceTracker.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693162);
			InputDeviceTracker.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693163);
			InputDeviceTracker.NativeMethodInfoPtr_UnbindAllEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693164);
			InputDeviceTracker.NativeMethodInfoPtr_SetParticipant_Public_Void_IParticipant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693165);
			InputDeviceTracker.NativeMethodInfoPtr_ClearParticipant_Public_Void_IParticipant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693166);
			InputDeviceTracker.NativeMethodInfoPtr_OnEnableDevicePerformed_Private_Void_CallbackContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693167);
			InputDeviceTracker.NativeMethodInfoPtr_GamepadEnabledValueChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693168);
			InputDeviceTracker.NativeMethodInfoPtr_OnDeviceChange_Private_Void_InputDevice_InputDeviceChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693169);
			InputDeviceTracker.NativeMethodInfoPtr_SetInputDevice_Private_Boolean_InputDevice_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693170);
			InputDeviceTracker.NativeMethodInfoPtr_SetToDefaultDevice_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693171);
			InputDeviceTracker.NativeMethodInfoPtr_NotifyDeviceChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693172);
			InputDeviceTracker.NativeMethodInfoPtr_NotifyDeviceDisconnected_Private_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693173);
			InputDeviceTracker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, 100693174);
		}

		// Token: 0x0600F2E3 RID: 62179 RVA: 0x003EE010 File Offset: 0x003EC210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310781, XrefRangeEnd = 310785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDeviceChanged(InputDeviceTracker.OnDeviceChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_add_OnDeviceChanged_Public_add_Void_OnDeviceChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2E4 RID: 62180 RVA: 0x003EE054 File Offset: 0x003EC254
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310789, RefRangeEnd = 310790, XrefRangeStart = 310785, XrefRangeEnd = 310789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDeviceChanged(InputDeviceTracker.OnDeviceChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_remove_OnDeviceChanged_Public_rem_Void_OnDeviceChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2E5 RID: 62181 RVA: 0x003EE098 File Offset: 0x003EC298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310790, XrefRangeEnd = 310794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDeviceDisconnected(InputDeviceTracker.OnDeviceDisconnectedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_add_OnDeviceDisconnected_Public_add_Void_OnDeviceDisconnectedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2E6 RID: 62182 RVA: 0x003EE0DC File Offset: 0x003EC2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310794, XrefRangeEnd = 310798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDeviceDisconnected(InputDeviceTracker.OnDeviceDisconnectedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_remove_OnDeviceDisconnected_Public_rem_Void_OnDeviceDisconnectedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004E48 RID: 20040
		// (get) Token: 0x0600F2E7 RID: 62183 RVA: 0x003EE120 File Offset: 0x003EC320
		public unsafe InputDevice CurrentDevice
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_get_CurrentDevice_Public_get_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputDevice>(intPtr3) : null;
			}
		}

		// Token: 0x0600F2E8 RID: 62184 RVA: 0x003EE160 File Offset: 0x003EC360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310798, XrefRangeEnd = 310833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2E9 RID: 62185 RVA: 0x003EE194 File Offset: 0x003EC394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310833, XrefRangeEnd = 310834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2EA RID: 62186 RVA: 0x003EE1C8 File Offset: 0x003EC3C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2EB RID: 62187 RVA: 0x003EE1FC File Offset: 0x003EC3FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 310863, RefRangeEnd = 310865, XrefRangeStart = 310834, XrefRangeEnd = 310863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindAllEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_UnbindAllEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2EC RID: 62188 RVA: 0x003EE230 File Offset: 0x003EC430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310865, XrefRangeEnd = 310871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(InputDeviceTracker.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_SetParticipant_Public_Void_IParticipant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2ED RID: 62189 RVA: 0x003EE274 File Offset: 0x003EC474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310871, XrefRangeEnd = 310873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearParticipant(InputDeviceTracker.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_ClearParticipant_Public_Void_IParticipant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2EE RID: 62190 RVA: 0x003EE2B8 File Offset: 0x003EC4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310873, XrefRangeEnd = 310875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnableDevicePerformed(InputAction.CallbackContext callbackContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(callbackContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_OnEnableDevicePerformed_Private_Void_CallbackContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2EF RID: 62191 RVA: 0x003EE300 File Offset: 0x003EC500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310875, XrefRangeEnd = 310876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GamepadEnabledValueChanged(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_GamepadEnabledValueChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2F0 RID: 62192 RVA: 0x003EE340 File Offset: 0x003EC540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310876, XrefRangeEnd = 310882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeviceChange(InputDevice device, InputDeviceChange deviceChange)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceChange;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_OnDeviceChange_Private_Void_InputDevice_InputDeviceChange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2F1 RID: 62193 RVA: 0x003EE390 File Offset: 0x003EC590
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 310899, RefRangeEnd = 310904, XrefRangeStart = 310882, XrefRangeEnd = 310899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetInputDevice(InputDevice device, bool firstDevice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstDevice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_SetInputDevice_Private_Boolean_InputDevice_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F2F2 RID: 62194 RVA: 0x003EE3EC File Offset: 0x003EC5EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 310927, RefRangeEnd = 310933, XrefRangeStart = 310904, XrefRangeEnd = 310927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetToDefaultDevice(bool firstDevice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref firstDevice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_SetToDefaultDevice_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2F3 RID: 62195 RVA: 0x003EE42C File Offset: 0x003EC62C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310933, XrefRangeEnd = 310936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyDeviceChanged(bool firstDevice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref firstDevice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_NotifyDeviceChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2F4 RID: 62196 RVA: 0x003EE46C File Offset: 0x003EC66C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310936, XrefRangeEnd = 310941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyDeviceDisconnected(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr_NotifyDeviceDisconnected_Private_Void_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2F5 RID: 62197 RVA: 0x003EE4B0 File Offset: 0x003EC6B0
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputDeviceTracker() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2F6 RID: 62198 RVA: 0x00082914 File Offset: 0x00080B14
		public InputDeviceTracker(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E41 RID: 20033
		// (get) Token: 0x0600F2F7 RID: 62199 RVA: 0x003EE4EC File Offset: 0x003EC6EC
		// (set) Token: 0x0600F2F8 RID: 62200 RVA: 0x0008291D File Offset: 0x00080B1D
		public unsafe InputDeviceTracker.OnDeviceChangedDelegate OnDeviceChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr_OnDeviceChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceTracker.OnDeviceChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr_OnDeviceChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E42 RID: 20034
		// (get) Token: 0x0600F2F9 RID: 62201 RVA: 0x003EE51C File Offset: 0x003EC71C
		// (set) Token: 0x0600F2FA RID: 62202 RVA: 0x0008293C File Offset: 0x00080B3C
		public unsafe InputDeviceTracker.OnDeviceDisconnectedDelegate OnDeviceDisconnected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr_OnDeviceDisconnected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceTracker.OnDeviceDisconnectedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr_OnDeviceDisconnected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E43 RID: 20035
		// (get) Token: 0x0600F2FB RID: 62203 RVA: 0x003EE54C File Offset: 0x003EC74C
		// (set) Token: 0x0600F2FC RID: 62204 RVA: 0x0008295B File Offset: 0x00080B5B
		public unsafe InputDeviceSetConfiguration _deviceSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__deviceSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceSetConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__deviceSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E44 RID: 20036
		// (get) Token: 0x0600F2FD RID: 62205 RVA: 0x003EE57C File Offset: 0x003EC77C
		// (set) Token: 0x0600F2FE RID: 62206 RVA: 0x0008297A File Offset: 0x00080B7A
		public unsafe InputActionReference _enableDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__enableDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__enableDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E45 RID: 20037
		// (get) Token: 0x0600F2FF RID: 62207 RVA: 0x003EE5AC File Offset: 0x003EC7AC
		// (set) Token: 0x0600F300 RID: 62208 RVA: 0x00082999 File Offset: 0x00080B99
		public unsafe ScriptedBool _gamepadEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__gamepadEnabled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedBool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__gamepadEnabled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E46 RID: 20038
		// (get) Token: 0x0600F301 RID: 62209 RVA: 0x003EE5DC File Offset: 0x003EC7DC
		// (set) Token: 0x0600F302 RID: 62210 RVA: 0x000829B8 File Offset: 0x00080BB8
		public unsafe InputDeviceTracker.IParticipant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceTracker.IParticipant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E47 RID: 20039
		// (get) Token: 0x0600F303 RID: 62211 RVA: 0x003EE60C File Offset: 0x003EC80C
		// (set) Token: 0x0600F304 RID: 62212 RVA: 0x000829D7 File Offset: 0x00080BD7
		public unsafe InputDevice _currentDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__currentDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceTracker.NativeFieldInfoPtr__currentDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D92 RID: 40338
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceChanged;

		// Token: 0x04009D93 RID: 40339
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceDisconnected;

		// Token: 0x04009D94 RID: 40340
		private static readonly IntPtr NativeFieldInfoPtr__deviceSet;

		// Token: 0x04009D95 RID: 40341
		private static readonly IntPtr NativeFieldInfoPtr__enableDevice;

		// Token: 0x04009D96 RID: 40342
		private static readonly IntPtr NativeFieldInfoPtr__gamepadEnabled;

		// Token: 0x04009D97 RID: 40343
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x04009D98 RID: 40344
		private static readonly IntPtr NativeFieldInfoPtr__currentDevice;

		// Token: 0x04009D99 RID: 40345
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDeviceChanged_Public_add_Void_OnDeviceChangedDelegate_0;

		// Token: 0x04009D9A RID: 40346
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDeviceChanged_Public_rem_Void_OnDeviceChangedDelegate_0;

		// Token: 0x04009D9B RID: 40347
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDeviceDisconnected_Public_add_Void_OnDeviceDisconnectedDelegate_0;

		// Token: 0x04009D9C RID: 40348
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDeviceDisconnected_Public_rem_Void_OnDeviceDisconnectedDelegate_0;

		// Token: 0x04009D9D RID: 40349
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDevice_Public_get_InputDevice_0;

		// Token: 0x04009D9E RID: 40350
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04009D9F RID: 40351
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x04009DA0 RID: 40352
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04009DA1 RID: 40353
		private static readonly IntPtr NativeMethodInfoPtr_UnbindAllEvents_Private_Void_0;

		// Token: 0x04009DA2 RID: 40354
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_IParticipant_0;

		// Token: 0x04009DA3 RID: 40355
		private static readonly IntPtr NativeMethodInfoPtr_ClearParticipant_Public_Void_IParticipant_0;

		// Token: 0x04009DA4 RID: 40356
		private static readonly IntPtr NativeMethodInfoPtr_OnEnableDevicePerformed_Private_Void_CallbackContext_0;

		// Token: 0x04009DA5 RID: 40357
		private static readonly IntPtr NativeMethodInfoPtr_GamepadEnabledValueChanged_Private_Void_Boolean_0;

		// Token: 0x04009DA6 RID: 40358
		private static readonly IntPtr NativeMethodInfoPtr_OnDeviceChange_Private_Void_InputDevice_InputDeviceChange_0;

		// Token: 0x04009DA7 RID: 40359
		private static readonly IntPtr NativeMethodInfoPtr_SetInputDevice_Private_Boolean_InputDevice_Boolean_0;

		// Token: 0x04009DA8 RID: 40360
		private static readonly IntPtr NativeMethodInfoPtr_SetToDefaultDevice_Private_Void_Boolean_0;

		// Token: 0x04009DA9 RID: 40361
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeviceChanged_Private_Void_Boolean_0;

		// Token: 0x04009DAA RID: 40362
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeviceDisconnected_Private_Void_InputDevice_0;

		// Token: 0x04009DAB RID: 40363
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001758 RID: 5976
		public sealed class OnDeviceChangedDelegate : MulticastDelegate
		{
			// Token: 0x0601918F RID: 102799 RVA: 0x005DE180 File Offset: 0x005DC380
			// Note: this type is marked as 'beforefieldinit'.
			static OnDeviceChangedDelegate()
			{
				Il2CppClassPointerStore<InputDeviceTracker.OnDeviceChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "OnDeviceChangedDelegate");
				InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceChangedDelegate>.NativeClassPtr, 100693175);
				InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceChangedDelegate>.NativeClassPtr, 100693176);
				InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_InputDevice_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceChangedDelegate>.NativeClassPtr, 100693177);
				InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceChangedDelegate>.NativeClassPtr, 100693178);
			}

			// Token: 0x06019190 RID: 102800 RVA: 0x005DE1F4 File Offset: 0x005DC3F4
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47076, XrefRangeEnd = 47356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDeviceChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019191 RID: 102801 RVA: 0x005DE250 File Offset: 0x005DC450
			[CallerCount(0)]
			public unsafe void Invoke(InputDevice device)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019192 RID: 102802 RVA: 0x005DE294 File Offset: 0x005DC494
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(InputDevice device, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_InputDevice_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019193 RID: 102803 RVA: 0x005DE308 File Offset: 0x005DC508
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019194 RID: 102804 RVA: 0x000D1F38 File Offset: 0x000D0138
			public OnDeviceChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019195 RID: 102805 RVA: 0x000D1F41 File Offset: 0x000D0141
			public static implicit operator InputDeviceTracker.OnDeviceChangedDelegate(Action<InputDevice> A_0)
			{
				return DelegateSupport.ConvertDelegate<InputDeviceTracker.OnDeviceChangedDelegate>(A_0);
			}

			// Token: 0x06019196 RID: 102806 RVA: 0x000D1F49 File Offset: 0x000D0149
			public static InputDeviceTracker.OnDeviceChangedDelegate operator +(InputDeviceTracker.OnDeviceChangedDelegate A_0, InputDeviceTracker.OnDeviceChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<InputDeviceTracker.OnDeviceChangedDelegate>();
			}

			// Token: 0x06019197 RID: 102807 RVA: 0x000D1F57 File Offset: 0x000D0157
			public static InputDeviceTracker.OnDeviceChangedDelegate operator -(InputDeviceTracker.OnDeviceChangedDelegate A_0, InputDeviceTracker.OnDeviceChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<InputDeviceTracker.OnDeviceChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010387 RID: 66439
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010388 RID: 66440
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InputDevice_0;

			// Token: 0x04010389 RID: 66441
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_InputDevice_AsyncCallback_Object_0;

			// Token: 0x0401038A RID: 66442
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001759 RID: 5977
		public sealed class OnDeviceDisconnectedDelegate : MulticastDelegate
		{
			// Token: 0x06019198 RID: 102808 RVA: 0x005DE34C File Offset: 0x005DC54C
			// Note: this type is marked as 'beforefieldinit'.
			static OnDeviceDisconnectedDelegate()
			{
				Il2CppClassPointerStore<InputDeviceTracker.OnDeviceDisconnectedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "OnDeviceDisconnectedDelegate");
				InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceDisconnectedDelegate>.NativeClassPtr, 100693179);
				InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceDisconnectedDelegate>.NativeClassPtr, 100693180);
				InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_InputDevice_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceDisconnectedDelegate>.NativeClassPtr, 100693181);
				InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceDisconnectedDelegate>.NativeClassPtr, 100693182);
			}

			// Token: 0x06019199 RID: 102809 RVA: 0x005DE3C0 File Offset: 0x005DC5C0
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47076, XrefRangeEnd = 47356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDeviceDisconnectedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceTracker.OnDeviceDisconnectedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601919A RID: 102810 RVA: 0x005DE41C File Offset: 0x005DC61C
			[CallerCount(0)]
			public unsafe void Invoke(InputDevice device)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601919B RID: 102811 RVA: 0x005DE460 File Offset: 0x005DC660
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(InputDevice device, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_InputDevice_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0601919C RID: 102812 RVA: 0x005DE4D4 File Offset: 0x005DC6D4
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceTracker.OnDeviceDisconnectedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601919D RID: 102813 RVA: 0x000D1F68 File Offset: 0x000D0168
			public OnDeviceDisconnectedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601919E RID: 102814 RVA: 0x000D1F71 File Offset: 0x000D0171
			public static implicit operator InputDeviceTracker.OnDeviceDisconnectedDelegate(Action<InputDevice> A_0)
			{
				return DelegateSupport.ConvertDelegate<InputDeviceTracker.OnDeviceDisconnectedDelegate>(A_0);
			}

			// Token: 0x0601919F RID: 102815 RVA: 0x000D1F79 File Offset: 0x000D0179
			public static InputDeviceTracker.OnDeviceDisconnectedDelegate operator +(InputDeviceTracker.OnDeviceDisconnectedDelegate A_0, InputDeviceTracker.OnDeviceDisconnectedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<InputDeviceTracker.OnDeviceDisconnectedDelegate>();
			}

			// Token: 0x060191A0 RID: 102816 RVA: 0x000D1F87 File Offset: 0x000D0187
			public static InputDeviceTracker.OnDeviceDisconnectedDelegate operator -(InputDeviceTracker.OnDeviceDisconnectedDelegate A_0, InputDeviceTracker.OnDeviceDisconnectedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<InputDeviceTracker.OnDeviceDisconnectedDelegate>();
				}
				return result;
			}

			// Token: 0x0401038B RID: 66443
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401038C RID: 66444
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_InputDevice_0;

			// Token: 0x0401038D RID: 66445
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_InputDevice_AsyncCallback_Object_0;

			// Token: 0x0401038E RID: 66446
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200175A RID: 5978
		[OriginalName("Assembly-CSharp.dll", "", "RemapResult")]
		public enum RemapResult
		{
			// Token: 0x04010390 RID: 66448
			UNSUPPORTED_DEVICE,
			// Token: 0x04010391 RID: 66449
			MISSING_ICON_SET,
			// Token: 0x04010392 RID: 66450
			MISSING_PAIRED_DEVICE,
			// Token: 0x04010393 RID: 66451
			SETTINGS_DISABLED_DEVICE,
			// Token: 0x04010394 RID: 66452
			SUCCESS
		}

		// Token: 0x0200175B RID: 5979
		public class IParticipant : Il2CppObjectBase
		{
			// Token: 0x060191A1 RID: 102817 RVA: 0x005DE518 File Offset: 0x005DC718
			// Note: this type is marked as 'beforefieldinit'.
			static IParticipant()
			{
				Il2CppClassPointerStore<InputDeviceTracker.IParticipant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputDeviceTracker>.NativeClassPtr, "IParticipant");
				InputDeviceTracker.IParticipant.NativeMethodInfoPtr_RemapDevice_Public_Abstract_Virtual_New_RemapResult_InputDevice_byref_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.IParticipant>.NativeClassPtr, 100693183);
				InputDeviceTracker.IParticipant.NativeMethodInfoPtr_OnDeviceChanged_Public_Abstract_Virtual_New_Void_InputDevice_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.IParticipant>.NativeClassPtr, 100693184);
				InputDeviceTracker.IParticipant.NativeMethodInfoPtr_OnDeviceDisconnected_Public_Abstract_Virtual_New_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceTracker.IParticipant>.NativeClassPtr, 100693185);
			}

			// Token: 0x060191A2 RID: 102818 RVA: 0x005DE578 File Offset: 0x005DC778
			[CallerCount(0)]
			public unsafe virtual InputDeviceTracker.RemapResult RemapDevice(InputDevice device, out InputDevice remappedDevice)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceTracker.IParticipant.NativeMethodInfoPtr_RemapDevice_Public_Abstract_Virtual_New_RemapResult_InputDevice_byref_InputDevice_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				remappedDevice = ((intPtr4 == 0) ? null : new InputDevice(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060191A3 RID: 102819 RVA: 0x005DE5F4 File Offset: 0x005DC7F4
			[CallerCount(0)]
			public unsafe virtual void OnDeviceChanged(InputDevice device, bool firstDevice)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstDevice;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceTracker.IParticipant.NativeMethodInfoPtr_OnDeviceChanged_Public_Abstract_Virtual_New_Void_InputDevice_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191A4 RID: 102820 RVA: 0x005DE650 File Offset: 0x005DC850
			[CallerCount(0)]
			public unsafe virtual void OnDeviceDisconnected(InputDevice device)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceTracker.IParticipant.NativeMethodInfoPtr_OnDeviceDisconnected_Public_Abstract_Virtual_New_Void_InputDevice_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191A5 RID: 102821 RVA: 0x000D1F98 File Offset: 0x000D0198
			public IParticipant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010395 RID: 66453
			private static readonly IntPtr NativeMethodInfoPtr_RemapDevice_Public_Abstract_Virtual_New_RemapResult_InputDevice_byref_InputDevice_0;

			// Token: 0x04010396 RID: 66454
			private static readonly IntPtr NativeMethodInfoPtr_OnDeviceChanged_Public_Abstract_Virtual_New_Void_InputDevice_Boolean_0;

			// Token: 0x04010397 RID: 66455
			private static readonly IntPtr NativeMethodInfoPtr_OnDeviceDisconnected_Public_Abstract_Virtual_New_Void_InputDevice_0;
		}
	}
}
