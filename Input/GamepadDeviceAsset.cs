using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B90 RID: 2960
	public class GamepadDeviceAsset : InputDeviceAsset
	{
		// Token: 0x0600F246 RID: 62022 RVA: 0x003EBB8C File Offset: 0x003E9D8C
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadDeviceAsset()
		{
			Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "GamepadDeviceAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr);
			GamepadDeviceAsset.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, "_type");
			GamepadDeviceAsset.NativeFieldInfoPtr__iconSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, "_iconSet");
			GamepadDeviceAsset.NativeMethodInfoPtr_get_IconSet_Public_Virtual_get_IInputIconSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, 100693072);
			GamepadDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Virtual_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, 100693073);
			GamepadDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Virtual_LocalizedString_PediaEntryDetail_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, 100693074);
			GamepadDeviceAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, 100693075);
			GamepadDeviceAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr, 100693076);
		}

		// Token: 0x17004E17 RID: 19991
		// (get) Token: 0x0600F247 RID: 62023 RVA: 0x003EBC48 File Offset: 0x003E9E48
		public unsafe override IInputIconSet IconSet
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadDeviceAsset.NativeMethodInfoPtr_get_IconSet_Public_Virtual_get_IInputIconSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIconSet>(intPtr3) : null;
			}
		}

		// Token: 0x0600F248 RID: 62024 RVA: 0x003EBC94 File Offset: 0x003E9E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310286, XrefRangeEnd = 310291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsForDevice(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Virtual_Boolean_InputDevice_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F249 RID: 62025 RVA: 0x003EBCEC File Offset: 0x003E9EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310291, XrefRangeEnd = 310294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override LocalizedString TextForPage(PediaEntryDetail page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Virtual_LocalizedString_PediaEntryDetail_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600F24A RID: 62026 RVA: 0x003EBD48 File Offset: 0x003E9F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310294, XrefRangeEnd = 310297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadDeviceAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F24B RID: 62027 RVA: 0x003EBD8C File Offset: 0x003E9F8C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadDeviceAsset() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadDeviceAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadDeviceAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F24C RID: 62028 RVA: 0x000824B4 File Offset: 0x000806B4
		public GamepadDeviceAsset(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E15 RID: 19989
		// (get) Token: 0x0600F24D RID: 62029 RVA: 0x003EBDC8 File Offset: 0x003E9FC8
		// (set) Token: 0x0600F24E RID: 62030 RVA: 0x000824BD File Offset: 0x000806BD
		public unsafe GamepadDeviceAsset.Type _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadDeviceAsset.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadDeviceAsset.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x17004E16 RID: 19990
		// (get) Token: 0x0600F24F RID: 62031 RVA: 0x003EBDF0 File Offset: 0x003E9FF0
		// (set) Token: 0x0600F250 RID: 62032 RVA: 0x000824D8 File Offset: 0x000806D8
		public unsafe GamepadIconSet _iconSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadDeviceAsset.NativeFieldInfoPtr__iconSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadIconSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadDeviceAsset.NativeFieldInfoPtr__iconSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D32 RID: 40242
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04009D33 RID: 40243
		private static readonly IntPtr NativeFieldInfoPtr__iconSet;

		// Token: 0x04009D34 RID: 40244
		private static readonly IntPtr NativeMethodInfoPtr_get_IconSet_Public_Virtual_get_IInputIconSet_0;

		// Token: 0x04009D35 RID: 40245
		private static readonly IntPtr NativeMethodInfoPtr_IsForDevice_Public_Virtual_Boolean_InputDevice_0;

		// Token: 0x04009D36 RID: 40246
		private static readonly IntPtr NativeMethodInfoPtr_TextForPage_Public_Virtual_LocalizedString_PediaEntryDetail_0;

		// Token: 0x04009D37 RID: 40247
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04009D38 RID: 40248
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001751 RID: 5969
		[OriginalName("Assembly-CSharp.dll", "", "Type")]
		public enum Type
		{
			// Token: 0x0401036F RID: 66415
			FALLBACK_GAMEPAD = 1,
			// Token: 0x04010370 RID: 66416
			XBOX,
			// Token: 0x04010371 RID: 66417
			DUAL_SHOCK,
			// Token: 0x04010372 RID: 66418
			JOYSTICK = 5
		}
	}
}
