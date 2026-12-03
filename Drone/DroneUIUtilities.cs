using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000890 RID: 2192
	public static class DroneUIUtilities : Object
	{
		// Token: 0x0600B214 RID: 45588 RVA: 0x0005F40B File Offset: 0x0005D60B
		// Note: this type is marked as 'beforefieldinit'.
		static DroneUIUtilities()
		{
			Il2CppClassPointerStore<DroneUIUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneUIUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIUtilities>.NativeClassPtr);
			DroneUIUtilities.NativeMethodInfoPtr_GetFuelLevelAsPercentage_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIUtilities>.NativeClassPtr, 100685105);
		}

		// Token: 0x0600B215 RID: 45589 RVA: 0x0031E51C File Offset: 0x0031C71C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226463, RefRangeEnd = 226464, XrefRangeStart = 226463, XrefRangeEnd = 226463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetFuelLevelAsPercentage(float totalFuel)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref totalFuel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIUtilities.NativeMethodInfoPtr_GetFuelLevelAsPercentage_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B216 RID: 45590 RVA: 0x0005F444 File Offset: 0x0005D644
		public DroneUIUtilities(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400748A RID: 29834
		private static readonly IntPtr NativeMethodInfoPtr_GetFuelLevelAsPercentage_Public_Static_Single_Single_0;
	}
}
