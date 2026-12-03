using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B9A RID: 2970
	public class InputActionController : ScriptableObject
	{
		// Token: 0x0600F28B RID: 62091 RVA: 0x003ECA30 File Offset: 0x003EAC30
		// Note: this type is marked as 'beforefieldinit'.
		static InputActionController()
		{
			Il2CppClassPointerStore<InputActionController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputActionController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputActionController>.NativeClassPtr);
			InputActionController.NativeFieldInfoPtr__inputBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, "_inputBindings");
			InputActionController.NativeMethodInfoPtr_get_InputBindings_Public_get_Il2CppReferenceArray_1_InputEventBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693101);
			InputActionController.NativeMethodInfoPtr_TryFindEvent_Public_Boolean_String_byref_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693102);
			InputActionController.NativeMethodInfoPtr_BindControls_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693103);
			InputActionController.NativeMethodInfoPtr_UnbindControls_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693104);
			InputActionController.NativeMethodInfoPtr_GetInputActionFromEvent_Public_IEnumerable_1_InputAction_InputEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693105);
			InputActionController.NativeMethodInfoPtr_GetInputActionFromEvent_Public_Void_InputEvent_List_1_InputAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693106);
			InputActionController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, 100693107);
		}

		// Token: 0x17004E26 RID: 20006
		// (get) Token: 0x0600F28C RID: 62092 RVA: 0x003ECB00 File Offset: 0x003EAD00
		public unsafe Il2CppReferenceArray<InputEventBinding> InputBindings
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr_get_InputBindings_Public_get_Il2CppReferenceArray_1_InputEventBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputEventBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x0600F28D RID: 62093 RVA: 0x003ECB40 File Offset: 0x003EAD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310408, XrefRangeEnd = 310413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryFindEvent(string eventName, out InputEvent inputEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(eventName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr_TryFindEvent_Public_Boolean_String_byref_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			inputEvent = ((intPtr4 == 0) ? null : new InputEvent(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600F28E RID: 62094 RVA: 0x003ECBB0 File Offset: 0x003EADB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310464, RefRangeEnd = 310465, XrefRangeStart = 310413, XrefRangeEnd = 310464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindControls()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr_BindControls_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F28F RID: 62095 RVA: 0x003ECBE4 File Offset: 0x003EADE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310494, RefRangeEnd = 310495, XrefRangeStart = 310465, XrefRangeEnd = 310494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindControls()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr_UnbindControls_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F290 RID: 62096 RVA: 0x003ECC18 File Offset: 0x003EAE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310527, RefRangeEnd = 310528, XrefRangeStart = 310495, XrefRangeEnd = 310527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<InputAction> GetInputActionFromEvent(InputEvent inputEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr_GetInputActionFromEvent_Public_IEnumerable_1_InputAction_InputEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<InputAction>>(intPtr3) : null;
		}

		// Token: 0x0600F291 RID: 62097 RVA: 0x003ECC68 File Offset: 0x003EAE68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 310535, RefRangeEnd = 310537, XrefRangeStart = 310528, XrefRangeEnd = 310535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetInputActionFromEvent(InputEvent inputEvent, List<InputAction> outResults)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEvent);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr_GetInputActionFromEvent_Public_Void_InputEvent_List_1_InputAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F292 RID: 62098 RVA: 0x003ECCBC File Offset: 0x003EAEBC
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputActionController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputActionController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F293 RID: 62099 RVA: 0x000826D7 File Offset: 0x000808D7
		public InputActionController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E25 RID: 20005
		// (get) Token: 0x0600F294 RID: 62100 RVA: 0x003ECCF8 File Offset: 0x003EAEF8
		// (set) Token: 0x0600F295 RID: 62101 RVA: 0x000826E0 File Offset: 0x000808E0
		public unsafe Il2CppReferenceArray<InputEventBinding> _inputBindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionController.NativeFieldInfoPtr__inputBindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InputEventBinding>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionController.NativeFieldInfoPtr__inputBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D59 RID: 40281
		private static readonly IntPtr NativeFieldInfoPtr__inputBindings;

		// Token: 0x04009D5A RID: 40282
		private static readonly IntPtr NativeMethodInfoPtr_get_InputBindings_Public_get_Il2CppReferenceArray_1_InputEventBinding_0;

		// Token: 0x04009D5B RID: 40283
		private static readonly IntPtr NativeMethodInfoPtr_TryFindEvent_Public_Boolean_String_byref_InputEvent_0;

		// Token: 0x04009D5C RID: 40284
		private static readonly IntPtr NativeMethodInfoPtr_BindControls_Public_Void_0;

		// Token: 0x04009D5D RID: 40285
		private static readonly IntPtr NativeMethodInfoPtr_UnbindControls_Public_Void_0;

		// Token: 0x04009D5E RID: 40286
		private static readonly IntPtr NativeMethodInfoPtr_GetInputActionFromEvent_Public_IEnumerable_1_InputAction_InputEvent_0;

		// Token: 0x04009D5F RID: 40287
		private static readonly IntPtr NativeMethodInfoPtr_GetInputActionFromEvent_Public_Void_InputEvent_List_1_InputAction_0;

		// Token: 0x04009D60 RID: 40288
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001752 RID: 5970
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputActionController+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019166 RID: 102758 RVA: 0x005DDA58 File Offset: 0x005DBC58
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr);
				InputActionController.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr, "<>9");
				InputActionController.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr, "<>9__6_1");
				InputActionController.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr, 100693109);
				InputActionController.__c.NativeMethodInfoPtr__GetInputActionFromEvent_b__6_1_Internal_InputAction_InputEventBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr, 100693110);
			}

			// Token: 0x06019167 RID: 102759 RVA: 0x005DDAD4 File Offset: 0x005DBCD4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputActionController.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019168 RID: 102760 RVA: 0x005DDB10 File Offset: 0x005DBD10
			[CallerCount(0)]
			public unsafe InputAction _GetInputActionFromEvent_b__6_1(InputEventBinding b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.__c.NativeMethodInfoPtr__GetInputActionFromEvent_b__6_1_Internal_InputAction_InputEventBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InputAction>(intPtr3) : null;
			}

			// Token: 0x06019169 RID: 102761 RVA: 0x000D1E1F File Offset: 0x000D001F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700807D RID: 32893
			// (get) Token: 0x0601916A RID: 102762 RVA: 0x005DDB60 File Offset: 0x005DBD60
			// (set) Token: 0x0601916B RID: 102763 RVA: 0x000D1E28 File Offset: 0x000D0028
			public unsafe static InputActionController.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputActionController.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputActionController.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputActionController.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700807E RID: 32894
			// (get) Token: 0x0601916C RID: 102764 RVA: 0x005DDB88 File Offset: 0x005DBD88
			// (set) Token: 0x0601916D RID: 102765 RVA: 0x000D1E3A File Offset: 0x000D003A
			public unsafe static Func<InputEventBinding, InputAction> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InputActionController.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<InputEventBinding, InputAction>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InputActionController.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010373 RID: 66419
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010374 RID: 66420
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04010375 RID: 66421
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010376 RID: 66422
			private static readonly IntPtr NativeMethodInfoPtr__GetInputActionFromEvent_b__6_1_Internal_InputAction_InputEventBinding_0;
		}

		// Token: 0x02001753 RID: 5971
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputActionController+<>c__DisplayClass6_0")]
		public sealed class __c__DisplayClass6_0 : Il2CppSystem.Object
		{
			// Token: 0x0601916E RID: 102766 RVA: 0x005DDBB0 File Offset: 0x005DBDB0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<InputActionController.__c__DisplayClass6_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputActionController>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputActionController.__c__DisplayClass6_0>.NativeClassPtr);
				InputActionController.__c__DisplayClass6_0.NativeFieldInfoPtr_inputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputActionController.__c__DisplayClass6_0>.NativeClassPtr, "inputEvent");
				InputActionController.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController.__c__DisplayClass6_0>.NativeClassPtr, 100693111);
				InputActionController.__c__DisplayClass6_0.NativeMethodInfoPtr__GetInputActionFromEvent_b__0_Internal_Boolean_InputEventBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputActionController.__c__DisplayClass6_0>.NativeClassPtr, 100693112);
			}

			// Token: 0x0601916F RID: 102767 RVA: 0x005DDC18 File Offset: 0x005DBE18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputActionController.__c__DisplayClass6_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019170 RID: 102768 RVA: 0x005DDC54 File Offset: 0x005DBE54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310404, XrefRangeEnd = 310408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetInputActionFromEvent_b__0(InputEventBinding binding)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binding);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputActionController.__c__DisplayClass6_0.NativeMethodInfoPtr__GetInputActionFromEvent_b__0_Internal_Boolean_InputEventBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019171 RID: 102769 RVA: 0x000D1E4C File Offset: 0x000D004C
			public __c__DisplayClass6_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700807F RID: 32895
			// (get) Token: 0x06019172 RID: 102770 RVA: 0x005DDCA4 File Offset: 0x005DBEA4
			// (set) Token: 0x06019173 RID: 102771 RVA: 0x000D1E55 File Offset: 0x000D0055
			public unsafe InputEvent inputEvent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionController.__c__DisplayClass6_0.NativeFieldInfoPtr_inputEvent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputActionController.__c__DisplayClass6_0.NativeFieldInfoPtr_inputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010377 RID: 66423
			private static readonly IntPtr NativeFieldInfoPtr_inputEvent;

			// Token: 0x04010378 RID: 66424
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010379 RID: 66425
			private static readonly IntPtr NativeMethodInfoPtr__GetInputActionFromEvent_b__0_Internal_Boolean_InputEventBinding_0;
		}
	}
}
