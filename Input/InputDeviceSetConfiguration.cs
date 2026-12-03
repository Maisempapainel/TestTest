using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B9F RID: 2975
	public class InputDeviceSetConfiguration : ScriptableObject
	{
		// Token: 0x0600F2CE RID: 62158 RVA: 0x003EDA24 File Offset: 0x003EBC24
		// Note: this type is marked as 'beforefieldinit'.
		static InputDeviceSetConfiguration()
		{
			Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputDeviceSetConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr);
			InputDeviceSetConfiguration.NativeFieldInfoPtr__defaultDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, "_defaultDevice");
			InputDeviceSetConfiguration.NativeFieldInfoPtr__fallbackGamepadDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, "_fallbackGamepadDevice");
			InputDeviceSetConfiguration.NativeFieldInfoPtr__fallbackJoystickDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, "_fallbackJoystickDevice");
			InputDeviceSetConfiguration.NativeFieldInfoPtr__inputDeviceAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, "_inputDeviceAssets");
			InputDeviceSetConfiguration.NativeFieldInfoPtr__inputActionController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, "_inputActionController");
			InputDeviceSetConfiguration.NativeFieldInfoPtr__inputActionTempList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, "_inputActionTempList");
			InputDeviceSetConfiguration.NativeMethodInfoPtr_get_DefaultDevice_Public_get_InputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, 100693149);
			InputDeviceSetConfiguration.NativeMethodInfoPtr_get_FallbackGamepadDevice_Public_get_GamepadDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, 100693150);
			InputDeviceSetConfiguration.NativeMethodInfoPtr_get_FallbackJoystickDevice_Public_get_GamepadDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, 100693151);
			InputDeviceSetConfiguration.NativeMethodInfoPtr_get_InputDeviceAssets_Public_get_IReadOnlyList_1_InputDeviceAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, 100693152);
			InputDeviceSetConfiguration.NativeMethodInfoPtr_get_InputActionController_Public_get_InputActionController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, 100693153);
			InputDeviceSetConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr, 100693154);
		}

		// Token: 0x17004E3C RID: 20028
		// (get) Token: 0x0600F2CF RID: 62159 RVA: 0x003EDB44 File Offset: 0x003EBD44
		public unsafe InputDeviceAsset DefaultDevice
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceSetConfiguration.NativeMethodInfoPtr_get_DefaultDevice_Public_get_InputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputDeviceAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17004E3D RID: 20029
		// (get) Token: 0x0600F2D0 RID: 62160 RVA: 0x003EDB84 File Offset: 0x003EBD84
		public unsafe GamepadDeviceAsset FallbackGamepadDevice
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceSetConfiguration.NativeMethodInfoPtr_get_FallbackGamepadDevice_Public_get_GamepadDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GamepadDeviceAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17004E3E RID: 20030
		// (get) Token: 0x0600F2D1 RID: 62161 RVA: 0x003EDBC4 File Offset: 0x003EBDC4
		public unsafe GamepadDeviceAsset FallbackJoystickDevice
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceSetConfiguration.NativeMethodInfoPtr_get_FallbackJoystickDevice_Public_get_GamepadDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GamepadDeviceAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17004E3F RID: 20031
		// (get) Token: 0x0600F2D2 RID: 62162 RVA: 0x003EDC04 File Offset: 0x003EBE04
		public unsafe IReadOnlyList<InputDeviceAsset> InputDeviceAssets
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceSetConfiguration.NativeMethodInfoPtr_get_InputDeviceAssets_Public_get_IReadOnlyList_1_InputDeviceAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<InputDeviceAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x17004E40 RID: 20032
		// (get) Token: 0x0600F2D3 RID: 62163 RVA: 0x003EDC44 File Offset: 0x003EBE44
		public unsafe InputActionController InputActionController
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceSetConfiguration.NativeMethodInfoPtr_get_InputActionController_Public_get_InputActionController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputActionController>(intPtr3) : null;
			}
		}

		// Token: 0x0600F2D4 RID: 62164 RVA: 0x003EDC84 File Offset: 0x003EBE84
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputDeviceSetConfiguration() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceSetConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceSetConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2D5 RID: 62165 RVA: 0x0008285E File Offset: 0x00080A5E
		public InputDeviceSetConfiguration(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E36 RID: 20022
		// (get) Token: 0x0600F2D6 RID: 62166 RVA: 0x003EDCC0 File Offset: 0x003EBEC0
		// (set) Token: 0x0600F2D7 RID: 62167 RVA: 0x00082867 File Offset: 0x00080A67
		public unsafe InputDeviceAsset _defaultDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__defaultDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDeviceAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__defaultDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E37 RID: 20023
		// (get) Token: 0x0600F2D8 RID: 62168 RVA: 0x003EDCF0 File Offset: 0x003EBEF0
		// (set) Token: 0x0600F2D9 RID: 62169 RVA: 0x00082886 File Offset: 0x00080A86
		public unsafe GamepadDeviceAsset _fallbackGamepadDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__fallbackGamepadDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadDeviceAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__fallbackGamepadDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E38 RID: 20024
		// (get) Token: 0x0600F2DA RID: 62170 RVA: 0x003EDD20 File Offset: 0x003EBF20
		// (set) Token: 0x0600F2DB RID: 62171 RVA: 0x000828A5 File Offset: 0x00080AA5
		public unsafe GamepadDeviceAsset _fallbackJoystickDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__fallbackJoystickDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadDeviceAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__fallbackJoystickDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E39 RID: 20025
		// (get) Token: 0x0600F2DC RID: 62172 RVA: 0x003EDD50 File Offset: 0x003EBF50
		// (set) Token: 0x0600F2DD RID: 62173 RVA: 0x000828C4 File Offset: 0x00080AC4
		public unsafe List<InputDeviceAsset> _inputDeviceAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__inputDeviceAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InputDeviceAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__inputDeviceAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E3A RID: 20026
		// (get) Token: 0x0600F2DE RID: 62174 RVA: 0x003EDD80 File Offset: 0x003EBF80
		// (set) Token: 0x0600F2DF RID: 62175 RVA: 0x000828E3 File Offset: 0x00080AE3
		public unsafe InputActionController _inputActionController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__inputActionController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceSetConfiguration.NativeFieldInfoPtr__inputActionController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E3B RID: 20027
		// (get) Token: 0x0600F2E0 RID: 62176 RVA: 0x003EDDB0 File Offset: 0x003EBFB0
		// (set) Token: 0x0600F2E1 RID: 62177 RVA: 0x00082902 File Offset: 0x00080B02
		public unsafe static List<InputAction> _inputActionTempList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputDeviceSetConfiguration.NativeFieldInfoPtr__inputActionTempList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InputAction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputDeviceSetConfiguration.NativeFieldInfoPtr__inputActionTempList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D86 RID: 40326
		private static readonly IntPtr NativeFieldInfoPtr__defaultDevice;

		// Token: 0x04009D87 RID: 40327
		private static readonly IntPtr NativeFieldInfoPtr__fallbackGamepadDevice;

		// Token: 0x04009D88 RID: 40328
		private static readonly IntPtr NativeFieldInfoPtr__fallbackJoystickDevice;

		// Token: 0x04009D89 RID: 40329
		private static readonly IntPtr NativeFieldInfoPtr__inputDeviceAssets;

		// Token: 0x04009D8A RID: 40330
		private static readonly IntPtr NativeFieldInfoPtr__inputActionController;

		// Token: 0x04009D8B RID: 40331
		private static readonly IntPtr NativeFieldInfoPtr__inputActionTempList;

		// Token: 0x04009D8C RID: 40332
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultDevice_Public_get_InputDeviceAsset_0;

		// Token: 0x04009D8D RID: 40333
		private static readonly IntPtr NativeMethodInfoPtr_get_FallbackGamepadDevice_Public_get_GamepadDeviceAsset_0;

		// Token: 0x04009D8E RID: 40334
		private static readonly IntPtr NativeMethodInfoPtr_get_FallbackJoystickDevice_Public_get_GamepadDeviceAsset_0;

		// Token: 0x04009D8F RID: 40335
		private static readonly IntPtr NativeMethodInfoPtr_get_InputDeviceAssets_Public_get_IReadOnlyList_1_InputDeviceAsset_0;

		// Token: 0x04009D90 RID: 40336
		private static readonly IntPtr NativeMethodInfoPtr_get_InputActionController_Public_get_InputActionController_0;

		// Token: 0x04009D91 RID: 40337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
