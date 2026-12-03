using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000664 RID: 1636
	public class IActivatableOptionControl : Il2CppObjectBase
	{
		// Token: 0x06008481 RID: 33921 RVA: 0x000480C6 File Offset: 0x000462C6
		// Note: this type is marked as 'beforefieldinit'.
		static IActivatableOptionControl()
		{
			Il2CppClassPointerStore<IActivatableOptionControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "IActivatableOptionControl");
			IActivatableOptionControl.NativeMethodInfoPtr_Activate_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IActivatableOptionControl>.NativeClassPtr, 100679537);
		}

		// Token: 0x06008482 RID: 33922 RVA: 0x002839D8 File Offset: 0x00281BD8
		[CallerCount(0)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IActivatableOptionControl.NativeMethodInfoPtr_Activate_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008483 RID: 33923 RVA: 0x000480F5 File Offset: 0x000462F5
		public IActivatableOptionControl(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040055AF RID: 21935
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Abstract_Virtual_New_Void_0;
	}
}
