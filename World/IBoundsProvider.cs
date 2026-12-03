using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000436 RID: 1078
	public class IBoundsProvider : Il2CppObjectBase
	{
		// Token: 0x06005DE5 RID: 24037 RVA: 0x000330BC File Offset: 0x000312BC
		// Note: this type is marked as 'beforefieldinit'.
		static IBoundsProvider()
		{
			Il2CppClassPointerStore<IBoundsProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "IBoundsProvider");
			IBoundsProvider.NativeMethodInfoPtr_TryGetBounds_Public_Abstract_Virtual_New_Boolean_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBoundsProvider>.NativeClassPtr, 100675469);
		}

		// Token: 0x06005DE6 RID: 24038 RVA: 0x00209470 File Offset: 0x00207670
		[CallerCount(0)]
		public unsafe virtual bool TryGetBounds(out Bounds bounds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &bounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBoundsProvider.NativeMethodInfoPtr_TryGetBounds_Public_Abstract_Virtual_New_Boolean_byref_Bounds_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DE7 RID: 24039 RVA: 0x000330EB File Offset: 0x000312EB
		public IBoundsProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003D77 RID: 15735
		private static readonly IntPtr NativeMethodInfoPtr_TryGetBounds_Public_Abstract_Virtual_New_Boolean_byref_Bounds_0;
	}
}
