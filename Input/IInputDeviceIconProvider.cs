using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B96 RID: 2966
	public class IInputDeviceIconProvider : Il2CppObjectBase
	{
		// Token: 0x0600F27C RID: 62076 RVA: 0x003EC6EC File Offset: 0x003EA8EC
		// Note: this type is marked as 'beforefieldinit'.
		static IInputDeviceIconProvider()
		{
			Il2CppClassPointerStore<IInputDeviceIconProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "IInputDeviceIconProvider");
			IInputDeviceIconProvider.NativeMethodInfoPtr_IconsForInputEvent_Public_Abstract_Virtual_New_Void_InputEvent_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceIconProvider>.NativeClassPtr, 100693094);
			IInputDeviceIconProvider.NativeMethodInfoPtr_IconsForInputBinding_Public_Abstract_Virtual_New_Void_InputBindingSpecifier_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputDeviceIconProvider>.NativeClassPtr, 100693095);
		}

		// Token: 0x0600F27D RID: 62077 RVA: 0x003EC73C File Offset: 0x003EA93C
		[CallerCount(0)]
		public unsafe virtual void IconsForInputEvent(InputEvent inputEvent, List<IInputIcon> outResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEvent);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceIconProvider.NativeMethodInfoPtr_IconsForInputEvent_Public_Abstract_Virtual_New_Void_InputEvent_List_1_IInputIcon_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F27E RID: 62078 RVA: 0x003EC79C File Offset: 0x003EA99C
		[CallerCount(0)]
		public unsafe virtual void IconsForInputBinding(InputBindingSpecifier inputBinding, List<IInputIcon> outResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputBinding);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputDeviceIconProvider.NativeMethodInfoPtr_IconsForInputBinding_Public_Abstract_Virtual_New_Void_InputBindingSpecifier_List_1_IInputIcon_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F27F RID: 62079 RVA: 0x00082655 File Offset: 0x00080855
		public IInputDeviceIconProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009D52 RID: 40274
		private static readonly IntPtr NativeMethodInfoPtr_IconsForInputEvent_Public_Abstract_Virtual_New_Void_InputEvent_List_1_IInputIcon_0;

		// Token: 0x04009D53 RID: 40275
		private static readonly IntPtr NativeMethodInfoPtr_IconsForInputBinding_Public_Abstract_Virtual_New_Void_InputBindingSpecifier_List_1_IInputIcon_0;
	}
}
