using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000438 RID: 1080
	public class IGadgetRangeSizeProvider : Il2CppObjectBase
	{
		// Token: 0x06005DEB RID: 24043 RVA: 0x0003312C File Offset: 0x0003132C
		// Note: this type is marked as 'beforefieldinit'.
		static IGadgetRangeSizeProvider()
		{
			Il2CppClassPointerStore<IGadgetRangeSizeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "IGadgetRangeSizeProvider");
			IGadgetRangeSizeProvider.NativeMethodInfoPtr_GetGadgetRangeSize_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGadgetRangeSizeProvider>.NativeClassPtr, 100675471);
		}

		// Token: 0x06005DEC RID: 24044 RVA: 0x00209500 File Offset: 0x00207700
		[CallerCount(0)]
		public unsafe virtual float GetGadgetRangeSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGadgetRangeSizeProvider.NativeMethodInfoPtr_GetGadgetRangeSize_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DED RID: 24045 RVA: 0x0003315B File Offset: 0x0003135B
		public IGadgetRangeSizeProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003D79 RID: 15737
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetRangeSize_Public_Abstract_Virtual_New_Single_0;
	}
}
