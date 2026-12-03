using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B94 RID: 2964
	public class GamepadSwapSticksController : ScriptedValueReactor<ScriptedBool, bool>
	{
		// Token: 0x0600F264 RID: 62052 RVA: 0x003EC1A0 File Offset: 0x003EA3A0
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadSwapSticksController()
		{
			Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "GamepadSwapSticksController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr);
			GamepadSwapSticksController.NativeFieldInfoPtr__moveHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, "_moveHorizontal");
			GamepadSwapSticksController.NativeFieldInfoPtr__moveVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, "_moveVertical");
			GamepadSwapSticksController.NativeFieldInfoPtr__lookHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, "_lookHorizontal");
			GamepadSwapSticksController.NativeFieldInfoPtr__lookVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, "_lookVertical");
			GamepadSwapSticksController.NativeFieldInfoPtr__gamepadGroupMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, "_gamepadGroupMask");
			GamepadSwapSticksController.NativeMethodInfoPtr_OnValueChanged_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, 100693084);
			GamepadSwapSticksController.NativeMethodInfoPtr_SwapControls_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, 100693085);
			GamepadSwapSticksController.NativeMethodInfoPtr_ApplySwappedBindings_Private_Void_InputAction_Int32_InputAction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, 100693086);
			GamepadSwapSticksController.NativeMethodInfoPtr_UnswapControls_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, 100693087);
			GamepadSwapSticksController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr, 100693088);
		}

		// Token: 0x0600F265 RID: 62053 RVA: 0x003EC298 File Offset: 0x003EA498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310343, XrefRangeEnd = 310345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnValueChanged(bool swap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref swap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadSwapSticksController.NativeMethodInfoPtr_OnValueChanged_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F266 RID: 62054 RVA: 0x003EC2E4 File Offset: 0x003EA4E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310363, RefRangeEnd = 310364, XrefRangeStart = 310345, XrefRangeEnd = 310363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwapControls()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadSwapSticksController.NativeMethodInfoPtr_SwapControls_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F267 RID: 62055 RVA: 0x003EC318 File Offset: 0x003EA518
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 310373, RefRangeEnd = 310375, XrefRangeStart = 310364, XrefRangeEnd = 310373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySwappedBindings(InputAction actionOne, int indexOne, InputAction actionTwo, int indexTwo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actionOne);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexOne;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actionTwo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexTwo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadSwapSticksController.NativeMethodInfoPtr_ApplySwappedBindings_Private_Void_InputAction_Int32_InputAction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F268 RID: 62056 RVA: 0x003EC388 File Offset: 0x003EA588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310396, RefRangeEnd = 310397, XrefRangeStart = 310375, XrefRangeEnd = 310396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnswapControls()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadSwapSticksController.NativeMethodInfoPtr_UnswapControls_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F269 RID: 62057 RVA: 0x003EC3BC File Offset: 0x003EA5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310397, XrefRangeEnd = 310404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadSwapSticksController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadSwapSticksController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadSwapSticksController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F26A RID: 62058 RVA: 0x000825A8 File Offset: 0x000807A8
		public GamepadSwapSticksController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E1C RID: 19996
		// (get) Token: 0x0600F26B RID: 62059 RVA: 0x003EC3F8 File Offset: 0x003EA5F8
		// (set) Token: 0x0600F26C RID: 62060 RVA: 0x000825B1 File Offset: 0x000807B1
		public unsafe InputActionReference _moveHorizontal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__moveHorizontal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__moveHorizontal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E1D RID: 19997
		// (get) Token: 0x0600F26D RID: 62061 RVA: 0x003EC428 File Offset: 0x003EA628
		// (set) Token: 0x0600F26E RID: 62062 RVA: 0x000825D0 File Offset: 0x000807D0
		public unsafe InputActionReference _moveVertical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__moveVertical);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__moveVertical), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E1E RID: 19998
		// (get) Token: 0x0600F26F RID: 62063 RVA: 0x003EC458 File Offset: 0x003EA658
		// (set) Token: 0x0600F270 RID: 62064 RVA: 0x000825EF File Offset: 0x000807EF
		public unsafe InputActionReference _lookHorizontal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__lookHorizontal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__lookHorizontal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E1F RID: 19999
		// (get) Token: 0x0600F271 RID: 62065 RVA: 0x003EC488 File Offset: 0x003EA688
		// (set) Token: 0x0600F272 RID: 62066 RVA: 0x0008260E File Offset: 0x0008080E
		public unsafe InputActionReference _lookVertical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__lookVertical);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__lookVertical), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E20 RID: 20000
		// (get) Token: 0x0600F273 RID: 62067 RVA: 0x003EC4B8 File Offset: 0x003EA6B8
		// (set) Token: 0x0600F274 RID: 62068 RVA: 0x0008262D File Offset: 0x0008082D
		public unsafe string _gamepadGroupMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__gamepadGroupMask);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadSwapSticksController.NativeFieldInfoPtr__gamepadGroupMask), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009D43 RID: 40259
		private static readonly IntPtr NativeFieldInfoPtr__moveHorizontal;

		// Token: 0x04009D44 RID: 40260
		private static readonly IntPtr NativeFieldInfoPtr__moveVertical;

		// Token: 0x04009D45 RID: 40261
		private static readonly IntPtr NativeFieldInfoPtr__lookHorizontal;

		// Token: 0x04009D46 RID: 40262
		private static readonly IntPtr NativeFieldInfoPtr__lookVertical;

		// Token: 0x04009D47 RID: 40263
		private static readonly IntPtr NativeFieldInfoPtr__gamepadGroupMask;

		// Token: 0x04009D48 RID: 40264
		private static readonly IntPtr NativeMethodInfoPtr_OnValueChanged_Public_Virtual_Void_Boolean_0;

		// Token: 0x04009D49 RID: 40265
		private static readonly IntPtr NativeMethodInfoPtr_SwapControls_Private_Void_0;

		// Token: 0x04009D4A RID: 40266
		private static readonly IntPtr NativeMethodInfoPtr_ApplySwappedBindings_Private_Void_InputAction_Int32_InputAction_Int32_0;

		// Token: 0x04009D4B RID: 40267
		private static readonly IntPtr NativeMethodInfoPtr_UnswapControls_Private_Void_0;

		// Token: 0x04009D4C RID: 40268
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
