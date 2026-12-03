using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000665 RID: 1637
	public class IEnableableOptionControl : Il2CppObjectBase
	{
		// Token: 0x06008484 RID: 33924 RVA: 0x000480FE File Offset: 0x000462FE
		// Note: this type is marked as 'beforefieldinit'.
		static IEnableableOptionControl()
		{
			Il2CppClassPointerStore<IEnableableOptionControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "IEnableableOptionControl");
			IEnableableOptionControl.NativeMethodInfoPtr_SetEnabled_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEnableableOptionControl>.NativeClassPtr, 100679538);
		}

		// Token: 0x06008485 RID: 33925 RVA: 0x00283A14 File Offset: 0x00281C14
		[CallerCount(0)]
		public unsafe virtual void SetEnabled(bool shouldBeEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref shouldBeEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEnableableOptionControl.NativeMethodInfoPtr_SetEnabled_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008486 RID: 33926 RVA: 0x0004812D File Offset: 0x0004632D
		public IEnableableOptionControl(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040055B0 RID: 21936
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabled_Public_Abstract_Virtual_New_Void_Boolean_0;
	}
}
