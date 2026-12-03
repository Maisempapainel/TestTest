using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A0 RID: 2208
	public class DroneSourceDefinitions : DroneUIProgramDefinitionSetBase<DroneTaskSourceType>
	{
		// Token: 0x0600B358 RID: 45912 RVA: 0x0005FBDC File Offset: 0x0005DDDC
		// Note: this type is marked as 'beforefieldinit'.
		static DroneSourceDefinitions()
		{
			Il2CppClassPointerStore<DroneSourceDefinitions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneSourceDefinitions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneSourceDefinitions>.NativeClassPtr);
			DroneSourceDefinitions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceDefinitions>.NativeClassPtr, 100685315);
		}

		// Token: 0x0600B359 RID: 45913 RVA: 0x00323648 File Offset: 0x00321848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228159, XrefRangeEnd = 228162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneSourceDefinitions() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneSourceDefinitions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceDefinitions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B35A RID: 45914 RVA: 0x0005FC15 File Offset: 0x0005DE15
		public DroneSourceDefinitions(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04007575 RID: 30069
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
