using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C0B RID: 3083
	public class IRanchDroneProgramBehaviour : Il2CppObjectBase
	{
		// Token: 0x0600FBF8 RID: 64504 RVA: 0x0040B5E0 File Offset: 0x004097E0
		// Note: this type is marked as 'beforefieldinit'.
		static IRanchDroneProgramBehaviour()
		{
			Il2CppClassPointerStore<IRanchDroneProgramBehaviour>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "IRanchDroneProgramBehaviour");
			IRanchDroneProgramBehaviour.NativeMethodInfoPtr_get_CanTarget_Public_Abstract_Virtual_New_get_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneProgramBehaviour>.NativeClassPtr, 100694216);
			IRanchDroneProgramBehaviour.NativeMethodInfoPtr_set_CanTarget_Public_Abstract_Virtual_New_set_Void_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneProgramBehaviour>.NativeClassPtr, 100694217);
			IRanchDroneProgramBehaviour.NativeMethodInfoPtr_get_IsCompatible_Public_Abstract_Virtual_New_get_Predicate_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneProgramBehaviour>.NativeClassPtr, 100694218);
			IRanchDroneProgramBehaviour.NativeMethodInfoPtr_set_IsCompatible_Public_Abstract_Virtual_New_set_Void_Predicate_1_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneProgramBehaviour>.NativeClassPtr, 100694219);
		}

		// Token: 0x17005158 RID: 20824
		// (get) Token: 0x0600FBF9 RID: 64505 RVA: 0x0040B658 File Offset: 0x00409858
		// (set) Token: 0x0600FBFA RID: 64506 RVA: 0x0040B6A4 File Offset: 0x004098A4
		public unsafe virtual Predicate<IdentifiableType> CanTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneProgramBehaviour.NativeMethodInfoPtr_get_CanTarget_Public_Abstract_Virtual_New_get_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneProgramBehaviour.NativeMethodInfoPtr_set_CanTarget_Public_Abstract_Virtual_New_set_Void_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005159 RID: 20825
		// (get) Token: 0x0600FBFB RID: 64507 RVA: 0x0040B6F4 File Offset: 0x004098F4
		// (set) Token: 0x0600FBFC RID: 64508 RVA: 0x0040B740 File Offset: 0x00409940
		public unsafe virtual Predicate<DroneTaskTarget> IsCompatible
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneProgramBehaviour.NativeMethodInfoPtr_get_IsCompatible_Public_Abstract_Virtual_New_get_Predicate_1_DroneTaskTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<DroneTaskTarget>>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneProgramBehaviour.NativeMethodInfoPtr_set_IsCompatible_Public_Abstract_Virtual_New_set_Void_Predicate_1_DroneTaskTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FBFD RID: 64509 RVA: 0x00087661 File Offset: 0x00085861
		public IRanchDroneProgramBehaviour(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A39D RID: 41885
		private static readonly IntPtr NativeMethodInfoPtr_get_CanTarget_Public_Abstract_Virtual_New_get_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A39E RID: 41886
		private static readonly IntPtr NativeMethodInfoPtr_set_CanTarget_Public_Abstract_Virtual_New_set_Void_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A39F RID: 41887
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompatible_Public_Abstract_Virtual_New_get_Predicate_1_DroneTaskTarget_0;

		// Token: 0x0400A3A0 RID: 41888
		private static readonly IntPtr NativeMethodInfoPtr_set_IsCompatible_Public_Abstract_Virtual_New_set_Void_Predicate_1_DroneTaskTarget_0;
	}
}
