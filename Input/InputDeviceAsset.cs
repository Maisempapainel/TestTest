using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B9C RID: 2972
	public class InputDeviceAsset : ScriptableObject
	{
		// Token: 0x0600F2A4 RID: 62116 RVA: 0x003ECFC8 File Offset: 0x003EB1C8
		// Note: this type is marked as 'beforefieldinit'.
		static InputDeviceAsset()
		{
			Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputDeviceAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr);
			InputDeviceAsset.NativeFieldInfoPtr__controlScheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, "_controlScheme");
			InputDeviceAsset.NativeMethodInfoPtr_get_IconSet_Public_Abstract_Virtual_New_get_IInputIconSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693118);
			InputDeviceAsset.NativeMethodInfoPtr_get_BindingMask_Public_Virtual_Final_New_get_Nullable_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693119);
			InputDeviceAsset.NativeMethodInfoPtr_get_ControlScheme_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693120);
			InputDeviceAsset.NativeMethodInfoPtr_get_Identifier_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693121);
			InputDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Abstract_Virtual_New_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693122);
			InputDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Abstract_Virtual_New_LocalizedString_PediaEntryDetail_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693123);
			InputDeviceAsset.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr, 100693124);
		}

		// Token: 0x17004E2C RID: 20012
		// (get) Token: 0x0600F2A5 RID: 62117 RVA: 0x003ED098 File Offset: 0x003EB298
		public unsafe virtual IInputIconSet IconSet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceAsset.NativeMethodInfoPtr_get_IconSet_Public_Abstract_Virtual_New_get_IInputIconSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIconSet>(intPtr3) : null;
			}
		}

		// Token: 0x17004E2D RID: 20013
		// (get) Token: 0x0600F2A6 RID: 62118 RVA: 0x003ED0E4 File Offset: 0x003EB2E4
		public unsafe virtual Nullable<InputBinding> BindingMask
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310540, XrefRangeEnd = 310544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(InputDeviceAsset.NativeMethodInfoPtr_get_BindingMask_Public_Virtual_Final_New_get_Nullable_1_InputBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new Nullable<InputBinding>(pointer);
			}
		}

		// Token: 0x17004E2E RID: 20014
		// (get) Token: 0x0600F2A7 RID: 62119 RVA: 0x003ED11C File Offset: 0x003EB31C
		public unsafe virtual string ControlScheme
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAsset.NativeMethodInfoPtr_get_ControlScheme_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004E2F RID: 20015
		// (get) Token: 0x0600F2A8 RID: 62120 RVA: 0x003ED154 File Offset: 0x003EB354
		public unsafe virtual string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310544, XrefRangeEnd = 310548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAsset.NativeMethodInfoPtr_get_Identifier_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600F2A9 RID: 62121 RVA: 0x003ED18C File Offset: 0x003EB38C
		[CallerCount(0)]
		public unsafe virtual bool IsForDevice(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Abstract_Virtual_New_Boolean_InputDevice_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F2AA RID: 62122 RVA: 0x003ED1E4 File Offset: 0x003EB3E4
		[CallerCount(0)]
		public unsafe virtual LocalizedString TextForPage(PediaEntryDetail page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InputDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Abstract_Virtual_New_LocalizedString_PediaEntryDetail_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600F2AB RID: 62123 RVA: 0x003ED240 File Offset: 0x003EB440
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputDeviceAsset() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputDeviceAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputDeviceAsset.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F2AC RID: 62124 RVA: 0x00082777 File Offset: 0x00080977
		public InputDeviceAsset(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E2B RID: 20011
		// (get) Token: 0x0600F2AD RID: 62125 RVA: 0x003ED27C File Offset: 0x003EB47C
		// (set) Token: 0x0600F2AE RID: 62126 RVA: 0x00082780 File Offset: 0x00080980
		public unsafe string _controlScheme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAsset.NativeFieldInfoPtr__controlScheme);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputDeviceAsset.NativeFieldInfoPtr__controlScheme), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04009D69 RID: 40297
		private static readonly IntPtr NativeFieldInfoPtr__controlScheme;

		// Token: 0x04009D6A RID: 40298
		private static readonly IntPtr NativeMethodInfoPtr_get_IconSet_Public_Abstract_Virtual_New_get_IInputIconSet_0;

		// Token: 0x04009D6B RID: 40299
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingMask_Public_Virtual_Final_New_get_Nullable_1_InputBinding_0;

		// Token: 0x04009D6C RID: 40300
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlScheme_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04009D6D RID: 40301
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04009D6E RID: 40302
		private static readonly IntPtr NativeMethodInfoPtr_IsForDevice_Public_Abstract_Virtual_New_Boolean_InputDevice_0;

		// Token: 0x04009D6F RID: 40303
		private static readonly IntPtr NativeMethodInfoPtr_TextForPage_Public_Abstract_Virtual_New_LocalizedString_PediaEntryDetail_0;

		// Token: 0x04009D70 RID: 40304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
