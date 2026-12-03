using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x02000401 RID: 1025
	public class RanchDroneDebugDisplay : GenericDebugTextHUD<RanchDroneDebugDisplay>
	{
		// Token: 0x06005A2D RID: 23085 RVA: 0x00030C42 File Offset: 0x0002EE42
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneDebugDisplay()
		{
			Il2CppClassPointerStore<RanchDroneDebugDisplay>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "RanchDroneDebugDisplay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneDebugDisplay>.NativeClassPtr);
			RanchDroneDebugDisplay.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneDebugDisplay>.NativeClassPtr, 100675176);
		}

		// Token: 0x06005A2E RID: 23086 RVA: 0x001FF02C File Offset: 0x001FD22C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 136488, XrefRangeEnd = 136491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneDebugDisplay() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneDebugDisplay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneDebugDisplay.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A2F RID: 23087 RVA: 0x00030C7B File Offset: 0x0002EE7B
		public RanchDroneDebugDisplay(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003B5D RID: 15197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
