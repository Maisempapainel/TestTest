using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000666 RID: 1638
	public class ISelectableOptionControl : Il2CppObjectBase
	{
		// Token: 0x06008487 RID: 33927 RVA: 0x00283A60 File Offset: 0x00281C60
		// Note: this type is marked as 'beforefieldinit'.
		static ISelectableOptionControl()
		{
			Il2CppClassPointerStore<ISelectableOptionControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "ISelectableOptionControl");
			ISelectableOptionControl.NativeMethodInfoPtr_add_ShouldBeSelected_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISelectableOptionControl>.NativeClassPtr, 100679539);
			ISelectableOptionControl.NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISelectableOptionControl>.NativeClassPtr, 100679540);
		}

		// Token: 0x06008488 RID: 33928 RVA: 0x00283AB0 File Offset: 0x00281CB0
		[CallerCount(0)]
		public unsafe virtual void add_ShouldBeSelected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISelectableOptionControl.NativeMethodInfoPtr_add_ShouldBeSelected_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008489 RID: 33929 RVA: 0x00283B00 File Offset: 0x00281D00
		[CallerCount(0)]
		public unsafe virtual void remove_ShouldBeSelected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISelectableOptionControl.NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600848A RID: 33930 RVA: 0x00048136 File Offset: 0x00046336
		public ISelectableOptionControl(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040055B1 RID: 21937
		private static readonly IntPtr NativeMethodInfoPtr_add_ShouldBeSelected_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x040055B2 RID: 21938
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Abstract_Virtual_New_rem_Void_Action_0;
	}
}
