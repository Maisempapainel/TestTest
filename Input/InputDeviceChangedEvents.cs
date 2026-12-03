using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B9E RID: 2974
	public class InputDeviceChangedEvents : MonoBehaviour
	{
		// Token: 0x0600F2C1 RID: 62145 RVA: 0x003ED7A8 File Offset: 0x003EB9A8
		// Note: this type is marked as 'beforefieldinit'.
		static InputDeviceChangedEvents()
		{
			Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputDeviceChangedEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr);
			InputDeviceChangedEvents.NativeFieldInfoPtr__inputDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, "_inputDirector");
			InputDeviceChangedEvents.NativeFieldInfoPtr_OnDeviceChangedToKeyboard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, "OnDeviceChangedToKeyboard");
			InputDeviceChangedEvents.NativeFieldInfoPtr_OnDeviceChangedToGamepad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, "OnDeviceChangedToGamepad");
			InputDeviceChangedEvents.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, 100693144);
			InputDeviceChangedEvents.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, 100693145);
			InputDeviceChangedEvents.NativeMethodInfoPtr_OnDeviceChanged_Private_Void_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, 100693146);
			InputDeviceChangedEvents.NativeMethodInfoPtr_InvokeEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, 100693147);
			InputDeviceChangedEvents.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr, 100693148);
		}

		// Token: 0x0600F2C2 RID: 62146 RVA: 0x003ED878 File Offset: 0x003EBA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310731, XrefRangeEnd = 310758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceChangedEvents.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2C3 RID: 62147 RVA: 0x003ED8AC File Offset: 0x003EBAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310758, XrefRangeEnd = 310772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceChangedEvents.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2C4 RID: 62148 RVA: 0x003ED8E0 File Offset: 0x003EBAE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310772, XrefRangeEnd = 310773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeviceChanged(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceChangedEvents.NativeMethodInfoPtr_OnDeviceChanged_Private_Void_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2C5 RID: 62149 RVA: 0x003ED924 File Offset: 0x003EBB24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 310779, RefRangeEnd = 310781, XrefRangeStart = 310773, XrefRangeEnd = 310779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceChangedEvents.NativeMethodInfoPtr_InvokeEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2C6 RID: 62150 RVA: 0x003ED958 File Offset: 0x003EBB58
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputDeviceChangedEvents() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceChangedEvents>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceChangedEvents.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2C7 RID: 62151 RVA: 0x000827F8 File Offset: 0x000809F8
		public InputDeviceChangedEvents(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E33 RID: 20019
		// (get) Token: 0x0600F2C8 RID: 62152 RVA: 0x003ED994 File Offset: 0x003EBB94
		// (set) Token: 0x0600F2C9 RID: 62153 RVA: 0x00082801 File Offset: 0x00080A01
		public unsafe InputDirector _inputDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceChangedEvents.NativeFieldInfoPtr__inputDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceChangedEvents.NativeFieldInfoPtr__inputDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E34 RID: 20020
		// (get) Token: 0x0600F2CA RID: 62154 RVA: 0x003ED9C4 File Offset: 0x003EBBC4
		// (set) Token: 0x0600F2CB RID: 62155 RVA: 0x00082820 File Offset: 0x00080A20
		public unsafe UnityEvent OnDeviceChangedToKeyboard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceChangedEvents.NativeFieldInfoPtr_OnDeviceChangedToKeyboard);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceChangedEvents.NativeFieldInfoPtr_OnDeviceChangedToKeyboard), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E35 RID: 20021
		// (get) Token: 0x0600F2CC RID: 62156 RVA: 0x003ED9F4 File Offset: 0x003EBBF4
		// (set) Token: 0x0600F2CD RID: 62157 RVA: 0x0008283F File Offset: 0x00080A3F
		public unsafe UnityEvent OnDeviceChangedToGamepad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceChangedEvents.NativeFieldInfoPtr_OnDeviceChangedToGamepad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceChangedEvents.NativeFieldInfoPtr_OnDeviceChangedToGamepad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D7E RID: 40318
		private static readonly IntPtr NativeFieldInfoPtr__inputDirector;

		// Token: 0x04009D7F RID: 40319
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceChangedToKeyboard;

		// Token: 0x04009D80 RID: 40320
		private static readonly IntPtr NativeFieldInfoPtr_OnDeviceChangedToGamepad;

		// Token: 0x04009D81 RID: 40321
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04009D82 RID: 40322
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04009D83 RID: 40323
		private static readonly IntPtr NativeMethodInfoPtr_OnDeviceChanged_Private_Void_InputDevice_0;

		// Token: 0x04009D84 RID: 40324
		private static readonly IntPtr NativeMethodInfoPtr_InvokeEvent_Private_Void_0;

		// Token: 0x04009D85 RID: 40325
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
