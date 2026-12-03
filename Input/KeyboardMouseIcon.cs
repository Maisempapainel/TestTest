using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BAD RID: 2989
	[Serializable]
	public class KeyboardMouseIcon : Il2CppSystem.Object
	{
		// Token: 0x0600F451 RID: 62545 RVA: 0x003F31C0 File Offset: 0x003F13C0
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardMouseIcon()
		{
			Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "KeyboardMouseIcon");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr);
			KeyboardMouseIcon.NativeFieldInfoPtr_HUMAN_READABLE_STRING_OPTIONS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, "HUMAN_READABLE_STRING_OPTIONS");
			KeyboardMouseIcon.NativeFieldInfoPtr__control = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, "_control");
			KeyboardMouseIcon.NativeFieldInfoPtr__isDoubleTap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, "_isDoubleTap");
			KeyboardMouseIcon.NativeFieldInfoPtr__buttonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, "_buttonSprite");
			KeyboardMouseIcon.NativeMethodInfoPtr_get_ButtonSprite_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693394);
			KeyboardMouseIcon.NativeMethodInfoPtr_get_ShowText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693395);
			KeyboardMouseIcon.NativeMethodInfoPtr_get_IsKey_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693396);
			KeyboardMouseIcon.NativeMethodInfoPtr_get_IsDoubleTap_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693397);
			KeyboardMouseIcon.NativeMethodInfoPtr_IsForBinding_Public_Virtual_New_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693398);
			KeyboardMouseIcon.NativeMethodInfoPtr_HumanReadableControl_Public_String_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693399);
			KeyboardMouseIcon.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr, 100693400);
		}

		// Token: 0x17004EAD RID: 20141
		// (get) Token: 0x0600F452 RID: 62546 RVA: 0x003F32CC File Offset: 0x003F14CC
		public unsafe Sprite ButtonSprite
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIcon.NativeMethodInfoPtr_get_ButtonSprite_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17004EAE RID: 20142
		// (get) Token: 0x0600F453 RID: 62547 RVA: 0x003F330C File Offset: 0x003F150C
		public unsafe bool ShowText
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 312887, RefRangeEnd = 312895, XrefRangeStart = 312883, XrefRangeEnd = 312887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIcon.NativeMethodInfoPtr_get_ShowText_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004EAF RID: 20143
		// (get) Token: 0x0600F454 RID: 62548 RVA: 0x003F3348 File Offset: 0x003F1548
		public unsafe bool IsKey
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 312899, RefRangeEnd = 312901, XrefRangeStart = 312895, XrefRangeEnd = 312899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIcon.NativeMethodInfoPtr_get_IsKey_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004EB0 RID: 20144
		// (get) Token: 0x0600F455 RID: 62549 RVA: 0x003F3384 File Offset: 0x003F1584
		public unsafe bool IsDoubleTap
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 29172, RefRangeEnd = 29177, XrefRangeStart = 29172, XrefRangeEnd = 29177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIcon.NativeMethodInfoPtr_get_IsDoubleTap_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600F456 RID: 62550 RVA: 0x003F33C0 File Offset: 0x003F15C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312901, XrefRangeEnd = 312925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsForBinding(InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardMouseIcon.NativeMethodInfoPtr_IsForBinding_Public_Virtual_New_Boolean_InputBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F457 RID: 62551 RVA: 0x003F3420 File Offset: 0x003F1620
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 312927, RefRangeEnd = 312929, XrefRangeStart = 312925, XrefRangeEnd = 312927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string HumanReadableControl(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIcon.NativeMethodInfoPtr_HumanReadableControl_Public_String_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F458 RID: 62552 RVA: 0x003F3468 File Offset: 0x003F1668
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardMouseIcon() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardMouseIcon>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIcon.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F459 RID: 62553 RVA: 0x0008332A File Offset: 0x0008152A
		public KeyboardMouseIcon(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004EA9 RID: 20137
		// (get) Token: 0x0600F45A RID: 62554 RVA: 0x003F34A4 File Offset: 0x003F16A4
		// (set) Token: 0x0600F45B RID: 62555 RVA: 0x00083333 File Offset: 0x00081533
		public unsafe static InputControlPath.HumanReadableStringOptions HUMAN_READABLE_STRING_OPTIONS
		{
			get
			{
				InputControlPath.HumanReadableStringOptions result;
				IL2CPP.il2cpp_field_static_get_value(KeyboardMouseIcon.NativeFieldInfoPtr_HUMAN_READABLE_STRING_OPTIONS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyboardMouseIcon.NativeFieldInfoPtr_HUMAN_READABLE_STRING_OPTIONS, (void*)(&value));
			}
		}

		// Token: 0x17004EAA RID: 20138
		// (get) Token: 0x0600F45C RID: 62556 RVA: 0x003F34C0 File Offset: 0x003F16C0
		// (set) Token: 0x0600F45D RID: 62557 RVA: 0x00083341 File Offset: 0x00081541
		public unsafe string _control
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseIcon.NativeFieldInfoPtr__control);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseIcon.NativeFieldInfoPtr__control), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004EAB RID: 20139
		// (get) Token: 0x0600F45E RID: 62558 RVA: 0x003F34E8 File Offset: 0x003F16E8
		// (set) Token: 0x0600F45F RID: 62559 RVA: 0x00083360 File Offset: 0x00081560
		public unsafe bool _isDoubleTap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseIcon.NativeFieldInfoPtr__isDoubleTap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseIcon.NativeFieldInfoPtr__isDoubleTap)) = value;
			}
		}

		// Token: 0x17004EAC RID: 20140
		// (get) Token: 0x0600F460 RID: 62560 RVA: 0x003F3510 File Offset: 0x003F1710
		// (set) Token: 0x0600F461 RID: 62561 RVA: 0x0008337B File Offset: 0x0008157B
		public unsafe Sprite _buttonSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseIcon.NativeFieldInfoPtr__buttonSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseIcon.NativeFieldInfoPtr__buttonSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E9E RID: 40606
		private static readonly IntPtr NativeFieldInfoPtr_HUMAN_READABLE_STRING_OPTIONS;

		// Token: 0x04009E9F RID: 40607
		private static readonly IntPtr NativeFieldInfoPtr__control;

		// Token: 0x04009EA0 RID: 40608
		private static readonly IntPtr NativeFieldInfoPtr__isDoubleTap;

		// Token: 0x04009EA1 RID: 40609
		private static readonly IntPtr NativeFieldInfoPtr__buttonSprite;

		// Token: 0x04009EA2 RID: 40610
		private static readonly IntPtr NativeMethodInfoPtr_get_ButtonSprite_Public_get_Sprite_0;

		// Token: 0x04009EA3 RID: 40611
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowText_Public_get_Boolean_0;

		// Token: 0x04009EA4 RID: 40612
		private static readonly IntPtr NativeMethodInfoPtr_get_IsKey_Public_get_Boolean_0;

		// Token: 0x04009EA5 RID: 40613
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDoubleTap_Public_get_Boolean_0;

		// Token: 0x04009EA6 RID: 40614
		private static readonly IntPtr NativeMethodInfoPtr_IsForBinding_Public_Virtual_New_Boolean_InputBinding_0;

		// Token: 0x04009EA7 RID: 40615
		private static readonly IntPtr NativeMethodInfoPtr_HumanReadableControl_Public_String_InputDevice_0;

		// Token: 0x04009EA8 RID: 40616
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
