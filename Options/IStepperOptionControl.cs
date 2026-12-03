using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000667 RID: 1639
	public class IStepperOptionControl : Il2CppObjectBase
	{
		// Token: 0x0600848B RID: 33931 RVA: 0x00283B50 File Offset: 0x00281D50
		// Note: this type is marked as 'beforefieldinit'.
		static IStepperOptionControl()
		{
			Il2CppClassPointerStore<IStepperOptionControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "IStepperOptionControl");
			IStepperOptionControl.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStepperOptionControl>.NativeClassPtr, 100679541);
			IStepperOptionControl.NativeMethodInfoPtr_Previous_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStepperOptionControl>.NativeClassPtr, 100679542);
		}

		// Token: 0x0600848C RID: 33932 RVA: 0x00283BA0 File Offset: 0x00281DA0
		[CallerCount(0)]
		public unsafe virtual void Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStepperOptionControl.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600848D RID: 33933 RVA: 0x00283BDC File Offset: 0x00281DDC
		[CallerCount(0)]
		public unsafe virtual void Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStepperOptionControl.NativeMethodInfoPtr_Previous_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600848E RID: 33934 RVA: 0x0004813F File Offset: 0x0004633F
		public IStepperOptionControl(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040055B3 RID: 21939
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040055B4 RID: 21940
		private static readonly IntPtr NativeMethodInfoPtr_Previous_Public_Abstract_Virtual_New_Void_0;
	}
}
