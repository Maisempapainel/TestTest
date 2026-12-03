using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000437 RID: 1079
	public class IGadgetPlacementListener : Il2CppObjectBase
	{
		// Token: 0x06005DE8 RID: 24040 RVA: 0x000330F4 File Offset: 0x000312F4
		// Note: this type is marked as 'beforefieldinit'.
		static IGadgetPlacementListener()
		{
			Il2CppClassPointerStore<IGadgetPlacementListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "IGadgetPlacementListener");
			IGadgetPlacementListener.NativeMethodInfoPtr_OnGadgetPlaced_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGadgetPlacementListener>.NativeClassPtr, 100675470);
		}

		// Token: 0x06005DE9 RID: 24041 RVA: 0x002094C4 File Offset: 0x002076C4
		[CallerCount(0)]
		public unsafe virtual void OnGadgetPlaced()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGadgetPlacementListener.NativeMethodInfoPtr_OnGadgetPlaced_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DEA RID: 24042 RVA: 0x00033123 File Offset: 0x00031323
		public IGadgetPlacementListener(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003D78 RID: 15736
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetPlaced_Public_Abstract_Virtual_New_Void_0;
	}
}
