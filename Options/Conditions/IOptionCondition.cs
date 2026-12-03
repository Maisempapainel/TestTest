using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.Options.Conditions
{
	// Token: 0x02000B47 RID: 2887
	public class IOptionCondition : Il2CppObjectBase
	{
		// Token: 0x0600ECB3 RID: 60595 RVA: 0x0007F4B1 File Offset: 0x0007D6B1
		// Note: this type is marked as 'beforefieldinit'.
		static IOptionCondition()
		{
			Il2CppClassPointerStore<IOptionCondition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options.Conditions", "IOptionCondition");
			IOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOptionCondition>.NativeClassPtr, 100692488);
		}

		// Token: 0x0600ECB4 RID: 60596 RVA: 0x003DA560 File Offset: 0x003D8760
		[CallerCount(0)]
		public unsafe virtual bool IsSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECB5 RID: 60597 RVA: 0x0007F4E0 File Offset: 0x0007D6E0
		public IOptionCondition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040099AB RID: 39339
		private static readonly IntPtr NativeMethodInfoPtr_IsSatisfied_Public_Abstract_Virtual_New_Boolean_0;
	}
}
