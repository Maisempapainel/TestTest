using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BAC RID: 2988
	public class KeyboardMouseDeviceAsset : InputDeviceAsset
	{
		// Token: 0x0600F448 RID: 62536 RVA: 0x003F2F68 File Offset: 0x003F1168
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardMouseDeviceAsset()
		{
			Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "KeyboardMouseDeviceAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr);
			KeyboardMouseDeviceAsset.NativeFieldInfoPtr__iconSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr, "_iconSet");
			KeyboardMouseDeviceAsset.NativeMethodInfoPtr_get_IconSet_Public_Virtual_get_IInputIconSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr, 100693389);
			KeyboardMouseDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Virtual_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr, 100693390);
			KeyboardMouseDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Virtual_LocalizedString_PediaEntryDetail_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr, 100693391);
			KeyboardMouseDeviceAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr, 100693392);
			KeyboardMouseDeviceAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr, 100693393);
		}

		// Token: 0x17004EA8 RID: 20136
		// (get) Token: 0x0600F449 RID: 62537 RVA: 0x003F3010 File Offset: 0x003F1210
		public unsafe override IInputIconSet IconSet
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardMouseDeviceAsset.NativeMethodInfoPtr_get_IconSet_Public_Virtual_get_IInputIconSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIconSet>(intPtr3) : null;
			}
		}

		// Token: 0x0600F44A RID: 62538 RVA: 0x003F305C File Offset: 0x003F125C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312878, XrefRangeEnd = 312881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsForDevice(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardMouseDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Virtual_Boolean_InputDevice_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F44B RID: 62539 RVA: 0x003F30B4 File Offset: 0x003F12B4
		[CallerCount(0)]
		public unsafe override LocalizedString TextForPage(PediaEntryDetail page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardMouseDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Virtual_LocalizedString_PediaEntryDetail_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600F44C RID: 62540 RVA: 0x003F3110 File Offset: 0x003F1310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312881, XrefRangeEnd = 312883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardMouseDeviceAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F44D RID: 62541 RVA: 0x003F3154 File Offset: 0x003F1354
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardMouseDeviceAsset() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardMouseDeviceAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseDeviceAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F44E RID: 62542 RVA: 0x00083302 File Offset: 0x00081502
		public KeyboardMouseDeviceAsset(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004EA7 RID: 20135
		// (get) Token: 0x0600F44F RID: 62543 RVA: 0x003F3190 File Offset: 0x003F1390
		// (set) Token: 0x0600F450 RID: 62544 RVA: 0x0008330B File Offset: 0x0008150B
		public unsafe KeyboardMouseIconSet _iconSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseDeviceAsset.NativeFieldInfoPtr__iconSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardMouseIconSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardMouseDeviceAsset.NativeFieldInfoPtr__iconSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E98 RID: 40600
		private static readonly IntPtr NativeFieldInfoPtr__iconSet;

		// Token: 0x04009E99 RID: 40601
		private static readonly IntPtr NativeMethodInfoPtr_get_IconSet_Public_Virtual_get_IInputIconSet_0;

		// Token: 0x04009E9A RID: 40602
		private static readonly IntPtr NativeMethodInfoPtr_IsForDevice_Public_Virtual_Boolean_InputDevice_0;

		// Token: 0x04009E9B RID: 40603
		private static readonly IntPtr NativeMethodInfoPtr_TextForPage_Public_Virtual_LocalizedString_PediaEntryDetail_0;

		// Token: 0x04009E9C RID: 40604
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04009E9D RID: 40605
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
