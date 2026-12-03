using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B91 RID: 2961
	[Serializable]
	public class GamepadIcon : Il2CppSystem.Object
	{
		// Token: 0x0600F251 RID: 62033 RVA: 0x003EBE20 File Offset: 0x003EA020
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadIcon()
		{
			Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "GamepadIcon");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr);
			GamepadIcon.NativeFieldInfoPtr__control = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr, "_control");
			GamepadIcon.NativeFieldInfoPtr__buttonSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr, "_buttonSprite");
			GamepadIcon.NativeMethodInfoPtr_get_ButtonSprite_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr, 100693077);
			GamepadIcon.NativeMethodInfoPtr_IsForBinding_Public_Virtual_New_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr, 100693078);
			GamepadIcon.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr, 100693079);
		}

		// Token: 0x17004E1A RID: 19994
		// (get) Token: 0x0600F252 RID: 62034 RVA: 0x003EBEB4 File Offset: 0x003EA0B4
		public unsafe Sprite ButtonSprite
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadIcon.NativeMethodInfoPtr_get_ButtonSprite_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x0600F253 RID: 62035 RVA: 0x003EBEF4 File Offset: 0x003EA0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310297, XrefRangeEnd = 310308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsForBinding(InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadIcon.NativeMethodInfoPtr_IsForBinding_Public_Virtual_New_Boolean_InputBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F254 RID: 62036 RVA: 0x003EBF54 File Offset: 0x003EA154
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadIcon() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadIcon>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadIcon.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F255 RID: 62037 RVA: 0x000824F7 File Offset: 0x000806F7
		public GamepadIcon(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E18 RID: 19992
		// (get) Token: 0x0600F256 RID: 62038 RVA: 0x003EBF90 File Offset: 0x003EA190
		// (set) Token: 0x0600F257 RID: 62039 RVA: 0x00082500 File Offset: 0x00080700
		public unsafe string _control
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadIcon.NativeFieldInfoPtr__control);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadIcon.NativeFieldInfoPtr__control), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004E19 RID: 19993
		// (get) Token: 0x0600F258 RID: 62040 RVA: 0x003EBFB8 File Offset: 0x003EA1B8
		// (set) Token: 0x0600F259 RID: 62041 RVA: 0x0008251F File Offset: 0x0008071F
		public unsafe Sprite _buttonSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadIcon.NativeFieldInfoPtr__buttonSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadIcon.NativeFieldInfoPtr__buttonSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D39 RID: 40249
		private static readonly IntPtr NativeFieldInfoPtr__control;

		// Token: 0x04009D3A RID: 40250
		private static readonly IntPtr NativeFieldInfoPtr__buttonSprite;

		// Token: 0x04009D3B RID: 40251
		private static readonly IntPtr NativeMethodInfoPtr_get_ButtonSprite_Public_get_Sprite_0;

		// Token: 0x04009D3C RID: 40252
		private static readonly IntPtr NativeMethodInfoPtr_IsForBinding_Public_Virtual_New_Boolean_InputBinding_0;

		// Token: 0x04009D3D RID: 40253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
