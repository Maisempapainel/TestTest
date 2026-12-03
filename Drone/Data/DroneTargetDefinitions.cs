using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A2 RID: 2210
	public class DroneTargetDefinitions : DroneUIProgramDefinitionSetBase<DroneTaskTargetType>
	{
		// Token: 0x0600B36B RID: 45931 RVA: 0x0005FC65 File Offset: 0x0005DE65
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTargetDefinitions()
		{
			Il2CppClassPointerStore<DroneTargetDefinitions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneTargetDefinitions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTargetDefinitions>.NativeClassPtr);
			DroneTargetDefinitions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetDefinitions>.NativeClassPtr, 100685326);
		}

		// Token: 0x0600B36C RID: 45932 RVA: 0x00323AF4 File Offset: 0x00321CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228196, XrefRangeEnd = 228199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTargetDefinitions() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTargetDefinitions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetDefinitions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B36D RID: 45933 RVA: 0x0005FC9E File Offset: 0x0005DE9E
		public DroneTargetDefinitions(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04007582 RID: 30082
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
