using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA9 RID: 2985
	public static class InputUtils : Object
	{
		// Token: 0x0600F413 RID: 62483 RVA: 0x003F2408 File Offset: 0x003F0608
		// Note: this type is marked as 'beforefieldinit'.
		static InputUtils()
		{
			Il2CppClassPointerStore<InputUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputUtils>.NativeClassPtr);
			InputUtils.NativeFieldInfoPtr_INPUT_GROUP_KEYBOARD_MOUSE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, "INPUT_GROUP_KEYBOARD_MOUSE");
			InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_XBOX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, "INPUT_GROUP_GAMEPAD_XBOX");
			InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_SWITCH2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, "INPUT_GROUP_GAMEPAD_SWITCH2");
			InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_DUALSHOCK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, "INPUT_GROUP_GAMEPAD_DUALSHOCK");
			InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_JOYSTICK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, "INPUT_GROUP_GAMEPAD_JOYSTICK");
			InputUtils.NativeMethodInfoPtr_IsEmptyBindingPath_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693344);
			InputUtils.NativeMethodInfoPtr_IsBindingInGroup_Public_Static_Boolean_InputBinding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693345);
			InputUtils.NativeMethodInfoPtr_IsBindingInGroup_Public_Static_Boolean_InputBinding_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693346);
			InputUtils.NativeMethodInfoPtr_IsBindingForKeyboardMouse_Public_Static_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693347);
			InputUtils.NativeMethodInfoPtr_IsBindingForGamepad_Public_Static_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693348);
			InputUtils.NativeMethodInfoPtr_GetCompositeBindingPartIndex_Public_Static_Int32_InputAction_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693349);
			InputUtils.NativeMethodInfoPtr_FindMatchingCompositeBindingParts_Public_Static_IEnumerable_1_InputBinding_InputAction_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693350);
			InputUtils.NativeMethodInfoPtr_FindMatchingCompositeBindingParts_Public_Static_Void_InputAction_String_String_String_List_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693351);
			InputUtils.NativeMethodInfoPtr_GetFirstNonCompositeBindingIndex_Public_Static_Int32_InputAction_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693352);
			InputUtils.NativeMethodInfoPtr_IsValidBinding_Public_Static_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, 100693353);
		}

		// Token: 0x0600F414 RID: 62484 RVA: 0x003F2564 File Offset: 0x003F0764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312620, XrefRangeEnd = 312622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEmptyBindingPath(string bindPath)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(bindPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_IsEmptyBindingPath_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F415 RID: 62485 RVA: 0x003F25A8 File Offset: 0x003F07A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312622, XrefRangeEnd = 312624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBindingInGroup(InputBinding binding, string groupName)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(groupName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_IsBindingInGroup_Public_Static_Boolean_InputBinding_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F416 RID: 62486 RVA: 0x003F2600 File Offset: 0x003F0800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312624, XrefRangeEnd = 312626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBindingInGroup(InputBinding binding, [Optional] Il2CppStringArray groups)
		{
			if (groups == null)
			{
				groups = new Il2CppStringArray(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(groups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_IsBindingInGroup_Public_Static_Boolean_InputBinding_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F417 RID: 62487 RVA: 0x003F2668 File Offset: 0x003F0868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312626, XrefRangeEnd = 312630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBindingForKeyboardMouse(InputBinding binding)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_IsBindingForKeyboardMouse_Public_Static_Boolean_InputBinding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F418 RID: 62488 RVA: 0x003F26B0 File Offset: 0x003F08B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312630, XrefRangeEnd = 312647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBindingForGamepad(InputBinding binding)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_IsBindingForGamepad_Public_Static_Boolean_InputBinding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F419 RID: 62489 RVA: 0x003F26F8 File Offset: 0x003F08F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 312677, RefRangeEnd = 312679, XrefRangeStart = 312647, XrefRangeEnd = 312677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCompositeBindingPartIndex(InputAction action, string compositeName, string compositePartName, string controlGroupName)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(compositeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(compositePartName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(controlGroupName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_GetCompositeBindingPartIndex_Public_Static_Int32_InputAction_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F41A RID: 62490 RVA: 0x003F2770 File Offset: 0x003F0970
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 312688, RefRangeEnd = 312689, XrefRangeStart = 312679, XrefRangeEnd = 312688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<InputBinding> FindMatchingCompositeBindingParts(InputAction action, string compositeName, string compositePartName, string controlGroupName)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(compositeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(compositePartName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(controlGroupName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_FindMatchingCompositeBindingParts_Public_Static_IEnumerable_1_InputBinding_InputAction_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<InputBinding>>(intPtr3) : null;
		}

		// Token: 0x0600F41B RID: 62491 RVA: 0x003F27EC File Offset: 0x003F09EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 312723, RefRangeEnd = 312724, XrefRangeStart = 312689, XrefRangeEnd = 312723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindMatchingCompositeBindingParts(InputAction action, string compositeName, string compositePartName, string controlGroupName, List<InputBinding> outResult)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(compositeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(compositePartName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(controlGroupName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_FindMatchingCompositeBindingParts_Public_Static_Void_InputAction_String_String_String_List_1_InputBinding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F41C RID: 62492 RVA: 0x003F286C File Offset: 0x003F0A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312724, XrefRangeEnd = 312743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetFirstNonCompositeBindingIndex(InputAction action, string controlGroupName)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(controlGroupName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_GetFirstNonCompositeBindingIndex_Public_Static_Int32_InputAction_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F41D RID: 62493 RVA: 0x003F28C0 File Offset: 0x003F0AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312743, XrefRangeEnd = 312746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidBinding(InputBinding bind)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bind));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils.NativeMethodInfoPtr_IsValidBinding_Public_Static_Boolean_InputBinding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F41E RID: 62494 RVA: 0x000831A1 File Offset: 0x000813A1
		public static bool IsBindingInGroup(InputBinding binding, params string[] groups)
		{
			return InputUtils.IsBindingInGroup(binding, new Il2CppStringArray(groups));
		}

		// Token: 0x0600F41F RID: 62495 RVA: 0x000831AF File Offset: 0x000813AF
		public InputUtils(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E96 RID: 20118
		// (get) Token: 0x0600F420 RID: 62496 RVA: 0x003F2908 File Offset: 0x003F0B08
		// (set) Token: 0x0600F421 RID: 62497 RVA: 0x000831B8 File Offset: 0x000813B8
		public unsafe static string INPUT_GROUP_KEYBOARD_MOUSE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_KEYBOARD_MOUSE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_KEYBOARD_MOUSE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E97 RID: 20119
		// (get) Token: 0x0600F422 RID: 62498 RVA: 0x003F2928 File Offset: 0x003F0B28
		// (set) Token: 0x0600F423 RID: 62499 RVA: 0x000831CA File Offset: 0x000813CA
		public unsafe static string INPUT_GROUP_GAMEPAD_XBOX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_XBOX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_XBOX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E98 RID: 20120
		// (get) Token: 0x0600F424 RID: 62500 RVA: 0x003F2948 File Offset: 0x003F0B48
		// (set) Token: 0x0600F425 RID: 62501 RVA: 0x000831DC File Offset: 0x000813DC
		public unsafe static string INPUT_GROUP_GAMEPAD_SWITCH2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_SWITCH2, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_SWITCH2, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E99 RID: 20121
		// (get) Token: 0x0600F426 RID: 62502 RVA: 0x003F2968 File Offset: 0x003F0B68
		// (set) Token: 0x0600F427 RID: 62503 RVA: 0x000831EE File Offset: 0x000813EE
		public unsafe static string INPUT_GROUP_GAMEPAD_DUALSHOCK
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_DUALSHOCK, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_DUALSHOCK, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E9A RID: 20122
		// (get) Token: 0x0600F428 RID: 62504 RVA: 0x003F2988 File Offset: 0x003F0B88
		// (set) Token: 0x0600F429 RID: 62505 RVA: 0x00083200 File Offset: 0x00081400
		public unsafe static string INPUT_GROUP_GAMEPAD_JOYSTICK
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_JOYSTICK, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InputUtils.NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_JOYSTICK, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009E77 RID: 40567
		private static readonly IntPtr NativeFieldInfoPtr_INPUT_GROUP_KEYBOARD_MOUSE;

		// Token: 0x04009E78 RID: 40568
		private static readonly IntPtr NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_XBOX;

		// Token: 0x04009E79 RID: 40569
		private static readonly IntPtr NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_SWITCH2;

		// Token: 0x04009E7A RID: 40570
		private static readonly IntPtr NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_DUALSHOCK;

		// Token: 0x04009E7B RID: 40571
		private static readonly IntPtr NativeFieldInfoPtr_INPUT_GROUP_GAMEPAD_JOYSTICK;

		// Token: 0x04009E7C RID: 40572
		private static readonly IntPtr NativeMethodInfoPtr_IsEmptyBindingPath_Public_Static_Boolean_String_0;

		// Token: 0x04009E7D RID: 40573
		private static readonly IntPtr NativeMethodInfoPtr_IsBindingInGroup_Public_Static_Boolean_InputBinding_String_0;

		// Token: 0x04009E7E RID: 40574
		private static readonly IntPtr NativeMethodInfoPtr_IsBindingInGroup_Public_Static_Boolean_InputBinding_Il2CppStringArray_0;

		// Token: 0x04009E7F RID: 40575
		private static readonly IntPtr NativeMethodInfoPtr_IsBindingForKeyboardMouse_Public_Static_Boolean_InputBinding_0;

		// Token: 0x04009E80 RID: 40576
		private static readonly IntPtr NativeMethodInfoPtr_IsBindingForGamepad_Public_Static_Boolean_InputBinding_0;

		// Token: 0x04009E81 RID: 40577
		private static readonly IntPtr NativeMethodInfoPtr_GetCompositeBindingPartIndex_Public_Static_Int32_InputAction_String_String_String_0;

		// Token: 0x04009E82 RID: 40578
		private static readonly IntPtr NativeMethodInfoPtr_FindMatchingCompositeBindingParts_Public_Static_IEnumerable_1_InputBinding_InputAction_String_String_String_0;

		// Token: 0x04009E83 RID: 40579
		private static readonly IntPtr NativeMethodInfoPtr_FindMatchingCompositeBindingParts_Public_Static_Void_InputAction_String_String_String_List_1_InputBinding_0;

		// Token: 0x04009E84 RID: 40580
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstNonCompositeBindingIndex_Public_Static_Int32_InputAction_String_0;

		// Token: 0x04009E85 RID: 40581
		private static readonly IntPtr NativeMethodInfoPtr_IsValidBinding_Public_Static_Boolean_InputBinding_0;

		// Token: 0x02001761 RID: 5985
		[ObfuscatedName("MonomiPark.SlimeRancher.Input.InputUtils+<FindMatchingCompositeBindingParts>d__11")]
		public sealed class _FindMatchingCompositeBindingParts_d__11 : Object
		{
			// Token: 0x060191F1 RID: 102897 RVA: 0x005DF530 File Offset: 0x005DD730
			// Note: this type is marked as 'beforefieldinit'.
			static _FindMatchingCompositeBindingParts_d__11()
			{
				Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InputUtils>.NativeClassPtr, "<FindMatchingCompositeBindingParts>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>1__state");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>2__current");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>l__initialThreadId");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "action");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>3__action");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_compositeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "compositeName");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__compositeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>3__compositeName");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_compositePartName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "compositePartName");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__compositePartName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>3__compositePartName");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_controlGroupName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "controlGroupName");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__controlGroupName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<>3__controlGroupName");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__bindings_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<bindings>5__2");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__bindIndex_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<bindIndex>5__3");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__groupMask_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, "<groupMask>5__4");
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693354);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693355);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693356);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_InputSystem_InputBinding__get_Current_Private_Virtual_Final_New_get_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693357);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693358);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693359);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_InputSystem_InputBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693360);
				InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr, 100693361);
			}

			// Token: 0x060191F2 RID: 102898 RVA: 0x005DF714 File Offset: 0x005DD914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312560, XrefRangeEnd = 312562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FindMatchingCompositeBindingParts_d__11(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputUtils._FindMatchingCompositeBindingParts_d__11>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191F3 RID: 102899 RVA: 0x005DF75C File Offset: 0x005DD95C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060191F4 RID: 102900 RVA: 0x005DF790 File Offset: 0x005DD990
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312562, XrefRangeEnd = 312601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170080A9 RID: 32937
			// (get) Token: 0x060191F5 RID: 102901 RVA: 0x005DF7CC File Offset: 0x005DD9CC
			public unsafe InputBinding Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr;
					IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_InputSystem_InputBinding__get_Current_Private_Virtual_Final_New_get_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
					Il2CppException.RaiseExceptionIfNecessary(intPtr);
					return new InputBinding(pointer);
				}
			}

			// Token: 0x060191F6 RID: 102902 RVA: 0x005DF804 File Offset: 0x005DDA04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312601, XrefRangeEnd = 312606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170080AA RID: 32938
			// (get) Token: 0x060191F7 RID: 102903 RVA: 0x005DF838 File Offset: 0x005DDA38
			public unsafe Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312606, XrefRangeEnd = 312609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060191F8 RID: 102904 RVA: 0x005DF878 File Offset: 0x005DDA78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312609, XrefRangeEnd = 312620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<InputBinding> System_Collections_Generic_IEnumerable_UnityEngine_InputSystem_InputBinding__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_InputSystem_InputBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<InputBinding>>(intPtr3) : null;
			}

			// Token: 0x060191F9 RID: 102905 RVA: 0x005DF8B8 File Offset: 0x005DDAB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060191FA RID: 102906 RVA: 0x000D21E5 File Offset: 0x000D03E5
			public _FindMatchingCompositeBindingParts_d__11(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700809B RID: 32923
			// (get) Token: 0x060191FB RID: 102907 RVA: 0x005DF8F8 File Offset: 0x005DDAF8
			// (set) Token: 0x060191FC RID: 102908 RVA: 0x000D21EE File Offset: 0x000D03EE
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700809C RID: 32924
			// (get) Token: 0x060191FD RID: 102909 RVA: 0x005DF920 File Offset: 0x005DDB20
			// (set) Token: 0x060191FE RID: 102910 RVA: 0x000D2209 File Offset: 0x000D0409
			public InputBinding __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___2__current);
					return new InputBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___2__current), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InputBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700809D RID: 32925
			// (get) Token: 0x060191FF RID: 102911 RVA: 0x005DF950 File Offset: 0x005DDB50
			// (set) Token: 0x06019200 RID: 102912 RVA: 0x000D2237 File Offset: 0x000D0437
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x1700809E RID: 32926
			// (get) Token: 0x06019201 RID: 102913 RVA: 0x005DF978 File Offset: 0x005DDB78
			// (set) Token: 0x06019202 RID: 102914 RVA: 0x000D2252 File Offset: 0x000D0452
			public unsafe InputAction action
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_action);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputAction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_action), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700809F RID: 32927
			// (get) Token: 0x06019203 RID: 102915 RVA: 0x005DF9A8 File Offset: 0x005DDBA8
			// (set) Token: 0x06019204 RID: 102916 RVA: 0x000D2271 File Offset: 0x000D0471
			public unsafe InputAction __3__action
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__action);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputAction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__action), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080A0 RID: 32928
			// (get) Token: 0x06019205 RID: 102917 RVA: 0x005DF9D8 File Offset: 0x005DDBD8
			// (set) Token: 0x06019206 RID: 102918 RVA: 0x000D2290 File Offset: 0x000D0490
			public unsafe string compositeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_compositeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_compositeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080A1 RID: 32929
			// (get) Token: 0x06019207 RID: 102919 RVA: 0x005DFA00 File Offset: 0x005DDC00
			// (set) Token: 0x06019208 RID: 102920 RVA: 0x000D22AF File Offset: 0x000D04AF
			public unsafe string __3__compositeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__compositeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__compositeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080A2 RID: 32930
			// (get) Token: 0x06019209 RID: 102921 RVA: 0x005DFA28 File Offset: 0x005DDC28
			// (set) Token: 0x0601920A RID: 102922 RVA: 0x000D22CE File Offset: 0x000D04CE
			public unsafe string compositePartName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_compositePartName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_compositePartName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080A3 RID: 32931
			// (get) Token: 0x0601920B RID: 102923 RVA: 0x005DFA50 File Offset: 0x005DDC50
			// (set) Token: 0x0601920C RID: 102924 RVA: 0x000D22ED File Offset: 0x000D04ED
			public unsafe string __3__compositePartName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__compositePartName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__compositePartName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080A4 RID: 32932
			// (get) Token: 0x0601920D RID: 102925 RVA: 0x005DFA78 File Offset: 0x005DDC78
			// (set) Token: 0x0601920E RID: 102926 RVA: 0x000D230C File Offset: 0x000D050C
			public unsafe string controlGroupName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_controlGroupName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr_controlGroupName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080A5 RID: 32933
			// (get) Token: 0x0601920F RID: 102927 RVA: 0x005DFAA0 File Offset: 0x005DDCA0
			// (set) Token: 0x06019210 RID: 102928 RVA: 0x000D232B File Offset: 0x000D052B
			public unsafe string __3__controlGroupName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__controlGroupName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr___3__controlGroupName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170080A6 RID: 32934
			// (get) Token: 0x06019211 RID: 102929 RVA: 0x005DFAC8 File Offset: 0x005DDCC8
			// (set) Token: 0x06019212 RID: 102930 RVA: 0x000D234A File Offset: 0x000D054A
			public ReadOnlyArray<InputBinding> _bindings_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__bindings_5__2);
					return new ReadOnlyArray<InputBinding>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlyArray<InputBinding>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__bindings_5__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlyArray<InputBinding>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170080A7 RID: 32935
			// (get) Token: 0x06019213 RID: 102931 RVA: 0x005DFAF8 File Offset: 0x005DDCF8
			// (set) Token: 0x06019214 RID: 102932 RVA: 0x000D2378 File Offset: 0x000D0578
			public unsafe int _bindIndex_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__bindIndex_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__bindIndex_5__3)) = value;
				}
			}

			// Token: 0x170080A8 RID: 32936
			// (get) Token: 0x06019215 RID: 102933 RVA: 0x005DFB20 File Offset: 0x005DDD20
			// (set) Token: 0x06019216 RID: 102934 RVA: 0x000D2393 File Offset: 0x000D0593
			public Nullable<InputBinding> _groupMask_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__groupMask_5__4);
					return new Nullable<InputBinding>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<InputBinding>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputUtils._FindMatchingCompositeBindingParts_d__11.NativeFieldInfoPtr__groupMask_5__4), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<InputBinding>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040103C3 RID: 66499
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040103C4 RID: 66500
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040103C5 RID: 66501
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040103C6 RID: 66502
			private static readonly IntPtr NativeFieldInfoPtr_action;

			// Token: 0x040103C7 RID: 66503
			private static readonly IntPtr NativeFieldInfoPtr___3__action;

			// Token: 0x040103C8 RID: 66504
			private static readonly IntPtr NativeFieldInfoPtr_compositeName;

			// Token: 0x040103C9 RID: 66505
			private static readonly IntPtr NativeFieldInfoPtr___3__compositeName;

			// Token: 0x040103CA RID: 66506
			private static readonly IntPtr NativeFieldInfoPtr_compositePartName;

			// Token: 0x040103CB RID: 66507
			private static readonly IntPtr NativeFieldInfoPtr___3__compositePartName;

			// Token: 0x040103CC RID: 66508
			private static readonly IntPtr NativeFieldInfoPtr_controlGroupName;

			// Token: 0x040103CD RID: 66509
			private static readonly IntPtr NativeFieldInfoPtr___3__controlGroupName;

			// Token: 0x040103CE RID: 66510
			private static readonly IntPtr NativeFieldInfoPtr__bindings_5__2;

			// Token: 0x040103CF RID: 66511
			private static readonly IntPtr NativeFieldInfoPtr__bindIndex_5__3;

			// Token: 0x040103D0 RID: 66512
			private static readonly IntPtr NativeFieldInfoPtr__groupMask_5__4;

			// Token: 0x040103D1 RID: 66513
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040103D2 RID: 66514
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040103D3 RID: 66515
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040103D4 RID: 66516
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_InputSystem_InputBinding__get_Current_Private_Virtual_Final_New_get_InputBinding_0;

			// Token: 0x040103D5 RID: 66517
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040103D6 RID: 66518
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040103D7 RID: 66519
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_InputSystem_InputBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_InputBinding_0;

			// Token: 0x040103D8 RID: 66520
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
