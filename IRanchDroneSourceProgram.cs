using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C0D RID: 3085
	public class IRanchDroneSourceProgram : Il2CppObjectBase
	{
		// Token: 0x0600FC05 RID: 64517 RVA: 0x0040B9F4 File Offset: 0x00409BF4
		// Note: this type is marked as 'beforefieldinit'.
		static IRanchDroneSourceProgram()
		{
			Il2CppClassPointerStore<IRanchDroneSourceProgram>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "IRanchDroneSourceProgram");
			IRanchDroneSourceProgram.NativeMethodInfoPtr_SetSinkPrograms_Public_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSourceProgram>.NativeClassPtr, 100694226);
			IRanchDroneSourceProgram.NativeMethodInfoPtr_GetFastForwardGroups_Public_Abstract_Virtual_New_IEnumerable_1_GatherGroup_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSourceProgram>.NativeClassPtr, 100694227);
			IRanchDroneSourceProgram.NativeMethodInfoPtr_GetTargetOrientations_Public_Abstract_Virtual_New_IEnumerable_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneSourceProgram>.NativeClassPtr, 100694228);
		}

		// Token: 0x0600FC06 RID: 64518 RVA: 0x0040BA58 File Offset: 0x00409C58
		[CallerCount(0)]
		public unsafe virtual void SetSinkPrograms(Il2CppReferenceArray<IRanchDroneSinkProgram> programs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(programs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSourceProgram.NativeMethodInfoPtr_SetSinkPrograms_Public_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC07 RID: 64519 RVA: 0x0040BAA8 File Offset: 0x00409CA8
		[CallerCount(0)]
		public unsafe virtual IEnumerable<DroneFastForwarder.GatherGroup> GetFastForwardGroups(double startTime, double endTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSourceProgram.NativeMethodInfoPtr_GetFastForwardGroups_Public_Abstract_Virtual_New_IEnumerable_1_GatherGroup_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
		}

		// Token: 0x0600FC08 RID: 64520 RVA: 0x0040BB10 File Offset: 0x00409D10
		[CallerCount(0)]
		public unsafe virtual IEnumerable<Orientation> GetTargetOrientations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneSourceProgram.NativeMethodInfoPtr_GetTargetOrientations_Public_Abstract_Virtual_New_IEnumerable_1_Orientation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x0600FC09 RID: 64521 RVA: 0x00087673 File Offset: 0x00085873
		public IRanchDroneSourceProgram(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A3A6 RID: 41894
		private static readonly IntPtr NativeMethodInfoPtr_SetSinkPrograms_Public_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0;

		// Token: 0x0400A3A7 RID: 41895
		private static readonly IntPtr NativeMethodInfoPtr_GetFastForwardGroups_Public_Abstract_Virtual_New_IEnumerable_1_GatherGroup_Double_Double_0;

		// Token: 0x0400A3A8 RID: 41896
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Public_Abstract_Virtual_New_IEnumerable_1_Orientation_0;
	}
}
