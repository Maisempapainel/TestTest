using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x02000403 RID: 1027
	public class GhostDroneDebugDisplay : GenericDebugTextHUD<GhostDroneDebugDisplay>
	{
		// Token: 0x06005A36 RID: 23094 RVA: 0x00030CAC File Offset: 0x0002EEAC
		// Note: this type is marked as 'beforefieldinit'.
		static GhostDroneDebugDisplay()
		{
			Il2CppClassPointerStore<GhostDroneDebugDisplay>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GhostDroneDebugDisplay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GhostDroneDebugDisplay>.NativeClassPtr);
			GhostDroneDebugDisplay.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneDebugDisplay>.NativeClassPtr, 100675179);
		}

		// Token: 0x06005A37 RID: 23095 RVA: 0x001FF18C File Offset: 0x001FD38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 136527, XrefRangeEnd = 136530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GhostDroneDebugDisplay() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GhostDroneDebugDisplay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneDebugDisplay.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x00030CE5 File Offset: 0x0002EEE5
		public GhostDroneDebugDisplay(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003B61 RID: 15201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
