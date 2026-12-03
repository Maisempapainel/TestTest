using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C0A RID: 3082
	public class IRanchDroneBehaviour : Il2CppObjectBase
	{
		// Token: 0x0600FBF1 RID: 64497 RVA: 0x0040B3F0 File Offset: 0x004095F0
		// Note: this type is marked as 'beforefieldinit'.
		static IRanchDroneBehaviour()
		{
			Il2CppClassPointerStore<IRanchDroneBehaviour>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "IRanchDroneBehaviour");
			IRanchDroneBehaviour.NativeMethodInfoPtr_Selected_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneBehaviour>.NativeClassPtr, 100694211);
			IRanchDroneBehaviour.NativeMethodInfoPtr_Deselected_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneBehaviour>.NativeClassPtr, 100694212);
			IRanchDroneBehaviour.NativeMethodInfoPtr_Relevancy_Public_Abstract_Virtual_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneBehaviour>.NativeClassPtr, 100694213);
			IRanchDroneBehaviour.NativeMethodInfoPtr_FixedTick_Public_Abstract_Virtual_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneBehaviour>.NativeClassPtr, 100694214);
			IRanchDroneBehaviour.NativeMethodInfoPtr_GetProgramStateStr_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRanchDroneBehaviour>.NativeClassPtr, 100694215);
		}

		// Token: 0x0600FBF2 RID: 64498 RVA: 0x0040B47C File Offset: 0x0040967C
		[CallerCount(0)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneBehaviour.NativeMethodInfoPtr_Selected_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBF3 RID: 64499 RVA: 0x0040B4B8 File Offset: 0x004096B8
		[CallerCount(0)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneBehaviour.NativeMethodInfoPtr_Deselected_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBF4 RID: 64500 RVA: 0x0040B4F4 File Offset: 0x004096F4
		[CallerCount(0)]
		public unsafe virtual bool Relevancy(bool readOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneBehaviour.NativeMethodInfoPtr_Relevancy_Public_Abstract_Virtual_New_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FBF5 RID: 64501 RVA: 0x0040B548 File Offset: 0x00409748
		[CallerCount(0)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneBehaviour.NativeMethodInfoPtr_FixedTick_Public_Abstract_Virtual_New_Boolean_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FBF6 RID: 64502 RVA: 0x0040B59C File Offset: 0x0040979C
		[CallerCount(0)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRanchDroneBehaviour.NativeMethodInfoPtr_GetProgramStateStr_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FBF7 RID: 64503 RVA: 0x00087658 File Offset: 0x00085858
		public IRanchDroneBehaviour(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A398 RID: 41880
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A399 RID: 41881
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400A39A RID: 41882
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Abstract_Virtual_New_Boolean_Boolean_0;

		// Token: 0x0400A39B RID: 41883
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Abstract_Virtual_New_Boolean_Single_0;

		// Token: 0x0400A39C RID: 41884
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Abstract_Virtual_New_String_0;
	}
}
