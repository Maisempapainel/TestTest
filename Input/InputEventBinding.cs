using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA5 RID: 2981
	[Serializable]
	public class InputEventBinding : Il2CppSystem.Object
	{
		// Token: 0x0600F3B7 RID: 62391 RVA: 0x003F1014 File Offset: 0x003EF214
		// Note: this type is marked as 'beforefieldinit'.
		static InputEventBinding()
		{
			Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputEventBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr);
			InputEventBinding.NativeFieldInfoPtr__input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "_input");
			InputEventBinding.NativeFieldInfoPtr__inputEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "_inputEvents");
			InputEventBinding.NativeFieldInfoPtr__overrideValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "_overrideValue");
			InputEventBinding.NativeFieldInfoPtr__triggerValuePassed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "_triggerValuePassed");
			InputEventBinding.NativeFieldInfoPtr__unboundDefaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "_unboundDefaultValue");
			InputEventBinding.NativeFieldInfoPtr__clonedInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "_clonedInput");
			InputEventBinding.NativeFieldInfoPtr__ActionInstance_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, "<ActionInstance>k__BackingField");
			InputEventBinding.NativeMethodInfoPtr_get_ActionInstance_Public_get_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693296);
			InputEventBinding.NativeMethodInfoPtr_set_ActionInstance_Private_set_Void_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693297);
			InputEventBinding.NativeMethodInfoPtr_get_InputEvents_Public_get_Il2CppReferenceArray_1_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693298);
			InputEventBinding.NativeMethodInfoPtr_BindInput_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693299);
			InputEventBinding.NativeMethodInfoPtr_UnbindInput_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693300);
			InputEventBinding.NativeMethodInfoPtr_StartAction_Private_Void_CallbackContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693301);
			InputEventBinding.NativeMethodInfoPtr_MakeInputEventData_Private_InputEventData_CallbackContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693302);
			InputEventBinding.NativeMethodInfoPtr_PerformAction_Private_Void_CallbackContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693303);
			InputEventBinding.NativeMethodInfoPtr_CancelAction_Private_Void_CallbackContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693304);
			InputEventBinding.NativeMethodInfoPtr_ContainsInputEvent_Public_Boolean_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693305);
			InputEventBinding.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693306);
			InputEventBinding.NativeMethodInfoPtr__BindInput_b__12_0_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693307);
			InputEventBinding.NativeMethodInfoPtr__BindInput_b__12_1_Private_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693308);
			InputEventBinding.NativeMethodInfoPtr__BindInput_b__12_2_Private_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693309);
			InputEventBinding.NativeMethodInfoPtr__UnbindInput_b__13_0_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr, 100693310);
		}

		// Token: 0x17004E85 RID: 20101
		// (get) Token: 0x0600F3B8 RID: 62392 RVA: 0x003F11FC File Offset: 0x003EF3FC
		// (set) Token: 0x0600F3B9 RID: 62393 RVA: 0x003F123C File Offset: 0x003EF43C
		public unsafe InputAction ActionInstance
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_get_ActionInstance_Public_get_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputAction>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_set_ActionInstance_Private_set_Void_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17004E86 RID: 20102
		// (get) Token: 0x0600F3BA RID: 62394 RVA: 0x003F1280 File Offset: 0x003EF480
		public unsafe Il2CppReferenceArray<InputEvent> InputEvents
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_get_InputEvents_Public_get_Il2CppReferenceArray_1_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputEvent>>(intPtr3) : null;
			}
		}

		// Token: 0x0600F3BB RID: 62395 RVA: 0x003F12C0 File Offset: 0x003EF4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312042, XrefRangeEnd = 312092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_BindInput_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3BC RID: 62396 RVA: 0x003F12F4 File Offset: 0x003EF4F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312092, XrefRangeEnd = 312120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_UnbindInput_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3BD RID: 62397 RVA: 0x003F1328 File Offset: 0x003EF528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312120, XrefRangeEnd = 312122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartAction(InputAction.CallbackContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_StartAction_Private_Void_CallbackContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3BE RID: 62398 RVA: 0x003F1370 File Offset: 0x003EF570
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 312149, RefRangeEnd = 312152, XrefRangeStart = 312122, XrefRangeEnd = 312149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputEventData MakeInputEventData(InputAction.CallbackContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_MakeInputEventData_Private_InputEventData_CallbackContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3BF RID: 62399 RVA: 0x003F13C4 File Offset: 0x003EF5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312152, XrefRangeEnd = 312154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformAction(InputAction.CallbackContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_PerformAction_Private_Void_CallbackContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3C0 RID: 62400 RVA: 0x003F140C File Offset: 0x003EF60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312154, XrefRangeEnd = 312156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelAction(InputAction.CallbackContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_CancelAction_Private_Void_CallbackContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3C1 RID: 62401 RVA: 0x003F1454 File Offset: 0x003EF654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312156, XrefRangeEnd = 312159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsInputEvent(InputEvent inputEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr_ContainsInputEvent_Public_Boolean_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3C2 RID: 62402 RVA: 0x003F14A4 File Offset: 0x003EF6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312159, XrefRangeEnd = 312160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputEventBinding() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputEventBinding>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3C3 RID: 62403 RVA: 0x003F14E0 File Offset: 0x003EF6E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312160, XrefRangeEnd = 312161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float _BindInput_b__12_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr__BindInput_b__12_0_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3C4 RID: 62404 RVA: 0x003F151C File Offset: 0x003EF71C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312161, XrefRangeEnd = 312164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 _BindInput_b__12_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr__BindInput_b__12_1_Private_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3C5 RID: 62405 RVA: 0x003F1558 File Offset: 0x003EF758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312164, XrefRangeEnd = 312170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type _BindInput_b__12_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr__BindInput_b__12_2_Private_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x0600F3C6 RID: 62406 RVA: 0x003F1598 File Offset: 0x003EF798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29080, RefRangeEnd = 29081, XrefRangeStart = 29080, XrefRangeEnd = 29081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float _UnbindInput_b__13_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventBinding.NativeMethodInfoPtr__UnbindInput_b__13_0_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3C7 RID: 62407 RVA: 0x00082EEF File Offset: 0x000810EF
		public InputEventBinding(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E7E RID: 20094
		// (get) Token: 0x0600F3C8 RID: 62408 RVA: 0x003F15D4 File Offset: 0x003EF7D4
		// (set) Token: 0x0600F3C9 RID: 62409 RVA: 0x00082EF8 File Offset: 0x000810F8
		public unsafe InputActionReference _input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E7F RID: 20095
		// (get) Token: 0x0600F3CA RID: 62410 RVA: 0x003F1604 File Offset: 0x003EF804
		// (set) Token: 0x0600F3CB RID: 62411 RVA: 0x00082F17 File Offset: 0x00081117
		public unsafe Il2CppReferenceArray<InputEvent> _inputEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__inputEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__inputEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E80 RID: 20096
		// (get) Token: 0x0600F3CC RID: 62412 RVA: 0x003F1634 File Offset: 0x003EF834
		// (set) Token: 0x0600F3CD RID: 62413 RVA: 0x00082F36 File Offset: 0x00081136
		public unsafe bool _overrideValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__overrideValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__overrideValue)) = value;
			}
		}

		// Token: 0x17004E81 RID: 20097
		// (get) Token: 0x0600F3CE RID: 62414 RVA: 0x003F165C File Offset: 0x003EF85C
		// (set) Token: 0x0600F3CF RID: 62415 RVA: 0x00082F51 File Offset: 0x00081151
		public unsafe float _triggerValuePassed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__triggerValuePassed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__triggerValuePassed)) = value;
			}
		}

		// Token: 0x17004E82 RID: 20098
		// (get) Token: 0x0600F3D0 RID: 62416 RVA: 0x003F1684 File Offset: 0x003EF884
		// (set) Token: 0x0600F3D1 RID: 62417 RVA: 0x00082F6C File Offset: 0x0008116C
		public unsafe float _unboundDefaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__unboundDefaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__unboundDefaultValue)) = value;
			}
		}

		// Token: 0x17004E83 RID: 20099
		// (get) Token: 0x0600F3D2 RID: 62418 RVA: 0x003F16AC File Offset: 0x003EF8AC
		// (set) Token: 0x0600F3D3 RID: 62419 RVA: 0x00082F87 File Offset: 0x00081187
		public unsafe InputActionReference _clonedInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__clonedInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__clonedInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E84 RID: 20100
		// (get) Token: 0x0600F3D4 RID: 62420 RVA: 0x003F16DC File Offset: 0x003EF8DC
		// (set) Token: 0x0600F3D5 RID: 62421 RVA: 0x00082FA6 File Offset: 0x000811A6
		public unsafe InputAction _ActionInstance_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__ActionInstance_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputAction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventBinding.NativeFieldInfoPtr__ActionInstance_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E39 RID: 40505
		private static readonly IntPtr NativeFieldInfoPtr__input;

		// Token: 0x04009E3A RID: 40506
		private static readonly IntPtr NativeFieldInfoPtr__inputEvents;

		// Token: 0x04009E3B RID: 40507
		private static readonly IntPtr NativeFieldInfoPtr__overrideValue;

		// Token: 0x04009E3C RID: 40508
		private static readonly IntPtr NativeFieldInfoPtr__triggerValuePassed;

		// Token: 0x04009E3D RID: 40509
		private static readonly IntPtr NativeFieldInfoPtr__unboundDefaultValue;

		// Token: 0x04009E3E RID: 40510
		private static readonly IntPtr NativeFieldInfoPtr__clonedInput;

		// Token: 0x04009E3F RID: 40511
		private static readonly IntPtr NativeFieldInfoPtr__ActionInstance_k__BackingField;

		// Token: 0x04009E40 RID: 40512
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionInstance_Public_get_InputAction_0;

		// Token: 0x04009E41 RID: 40513
		private static readonly IntPtr NativeMethodInfoPtr_set_ActionInstance_Private_set_Void_InputAction_0;

		// Token: 0x04009E42 RID: 40514
		private static readonly IntPtr NativeMethodInfoPtr_get_InputEvents_Public_get_Il2CppReferenceArray_1_InputEvent_0;

		// Token: 0x04009E43 RID: 40515
		private static readonly IntPtr NativeMethodInfoPtr_BindInput_Public_Void_0;

		// Token: 0x04009E44 RID: 40516
		private static readonly IntPtr NativeMethodInfoPtr_UnbindInput_Public_Void_0;

		// Token: 0x04009E45 RID: 40517
		private static readonly IntPtr NativeMethodInfoPtr_StartAction_Private_Void_CallbackContext_0;

		// Token: 0x04009E46 RID: 40518
		private static readonly IntPtr NativeMethodInfoPtr_MakeInputEventData_Private_InputEventData_CallbackContext_0;

		// Token: 0x04009E47 RID: 40519
		private static readonly IntPtr NativeMethodInfoPtr_PerformAction_Private_Void_CallbackContext_0;

		// Token: 0x04009E48 RID: 40520
		private static readonly IntPtr NativeMethodInfoPtr_CancelAction_Private_Void_CallbackContext_0;

		// Token: 0x04009E49 RID: 40521
		private static readonly IntPtr NativeMethodInfoPtr_ContainsInputEvent_Public_Boolean_InputEvent_0;

		// Token: 0x04009E4A RID: 40522
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009E4B RID: 40523
		private static readonly IntPtr NativeMethodInfoPtr__BindInput_b__12_0_Private_Single_0;

		// Token: 0x04009E4C RID: 40524
		private static readonly IntPtr NativeMethodInfoPtr__BindInput_b__12_1_Private_Vector2_0;

		// Token: 0x04009E4D RID: 40525
		private static readonly IntPtr NativeMethodInfoPtr__BindInput_b__12_2_Private_Type_0;

		// Token: 0x04009E4E RID: 40526
		private static readonly IntPtr NativeMethodInfoPtr__UnbindInput_b__13_0_Private_Single_0;
	}
}
