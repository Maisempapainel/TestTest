using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppSystem;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B95 RID: 2965
	public class IInputDeviceAsset : Il2CppObjectBase
	{
		// Token: 0x0600F275 RID: 62069 RVA: 0x003EC4E0 File Offset: 0x003EA6E0
		// Note: this type is marked as 'beforefieldinit'.
		static IInputDeviceAsset()
		{
			Il2CppClassPointerStore<IInputDeviceAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "IInputDeviceAsset");
			IInputDeviceAsset.NativeMethodInfoPtr_get_Identifier_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceAsset>.NativeClassPtr, 100693089);
			IInputDeviceAsset.NativeMethodInfoPtr_get_ControlScheme_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceAsset>.NativeClassPtr, 100693090);
			IInputDeviceAsset.NativeMethodInfoPtr_get_BindingMask_Public_Abstract_Virtual_New_get_Nullable_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceAsset>.NativeClassPtr, 100693091);
			IInputDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Abstract_Virtual_New_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceAsset>.NativeClassPtr, 100693092);
			IInputDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Abstract_Virtual_New_LocalizedString_PediaEntryDetail_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceAsset>.NativeClassPtr, 100693093);
		}

		// Token: 0x17004E21 RID: 20001
		// (get) Token: 0x0600F276 RID: 62070 RVA: 0x003EC56C File Offset: 0x003EA76C
		public unsafe virtual string Identifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceAsset.NativeMethodInfoPtr_get_Identifier_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004E22 RID: 20002
		// (get) Token: 0x0600F277 RID: 62071 RVA: 0x003EC5B0 File Offset: 0x003EA7B0
		public unsafe virtual string ControlScheme
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceAsset.NativeMethodInfoPtr_get_ControlScheme_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004E23 RID: 20003
		// (get) Token: 0x0600F278 RID: 62072 RVA: 0x003EC5F4 File Offset: 0x003EA7F4
		public unsafe virtual Nullable<InputBinding> BindingMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceAsset.NativeMethodInfoPtr_get_BindingMask_Public_Abstract_Virtual_New_get_Nullable_1_InputBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new Nullable<InputBinding>(pointer);
			}
		}

		// Token: 0x0600F279 RID: 62073 RVA: 0x003EC638 File Offset: 0x003EA838
		[CallerCount(0)]
		public unsafe virtual bool IsForDevice(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceAsset.NativeMethodInfoPtr_IsForDevice_Public_Abstract_Virtual_New_Boolean_InputDevice_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F27A RID: 62074 RVA: 0x003EC690 File Offset: 0x003EA890
		[CallerCount(0)]
		public unsafe virtual LocalizedString TextForPage(PediaEntryDetail page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceAsset.NativeMethodInfoPtr_TextForPage_Public_Abstract_Virtual_New_LocalizedString_PediaEntryDetail_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600F27B RID: 62075 RVA: 0x0008264C File Offset: 0x0008084C
		public IInputDeviceAsset(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009D4D RID: 40269
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04009D4E RID: 40270
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlScheme_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04009D4F RID: 40271
		private static readonly IntPtr NativeMethodInfoPtr_get_BindingMask_Public_Abstract_Virtual_New_get_Nullable_1_InputBinding_0;

		// Token: 0x04009D50 RID: 40272
		private static readonly IntPtr NativeMethodInfoPtr_IsForDevice_Public_Abstract_Virtual_New_Boolean_InputDevice_0;

		// Token: 0x04009D51 RID: 40273
		private static readonly IntPtr NativeMethodInfoPtr_TextForPage_Public_Abstract_Virtual_New_LocalizedString_PediaEntryDetail_0;
	}
}
