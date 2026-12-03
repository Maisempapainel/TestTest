using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x0200089F RID: 2207
	public class DroneSinkDefinitions : DroneUIProgramDefinitionSetBase<DroneTaskSinkType>
	{
		// Token: 0x0600B355 RID: 45909 RVA: 0x0005FB9A File Offset: 0x0005DD9A
		// Note: this type is marked as 'beforefieldinit'.
		static DroneSinkDefinitions()
		{
			Il2CppClassPointerStore<DroneSinkDefinitions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneSinkDefinitions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneSinkDefinitions>.NativeClassPtr);
			DroneSinkDefinitions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSinkDefinitions>.NativeClassPtr, 100685314);
		}

		// Token: 0x0600B356 RID: 45910 RVA: 0x0032360C File Offset: 0x0032180C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228156, XrefRangeEnd = 228159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneSinkDefinitions() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneSinkDefinitions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSinkDefinitions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B357 RID: 45911 RVA: 0x0005FBD3 File Offset: 0x0005DDD3
		public DroneSinkDefinitions(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04007574 RID: 30068
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
