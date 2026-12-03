using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A7 RID: 2215
	public class IDroneProgramOption : Il2CppObjectBase
	{
		// Token: 0x0600B3AA RID: 45994 RVA: 0x00324B7C File Offset: 0x00322D7C
		// Note: this type is marked as 'beforefieldinit'.
		static IDroneProgramOption()
		{
			Il2CppClassPointerStore<IDroneProgramOption>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "IDroneProgramOption");
			IDroneProgramOption.NativeMethodInfoPtr_add_SelectionChanged_Public_Abstract_Virtual_New_add_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneProgramOption>.NativeClassPtr, 100685357);
			IDroneProgramOption.NativeMethodInfoPtr_remove_SelectionChanged_Public_Abstract_Virtual_New_rem_Void_Action_1_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDroneProgramOption>.NativeClassPtr, 100685358);
		}

		// Token: 0x0600B3AB RID: 45995 RVA: 0x00324BCC File Offset: 0x00322DCC
		[CallerCount(0)]
		public unsafe virtual void add_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneProgramOption.NativeMethodInfoPtr_add_SelectionChanged_Public_Abstract_Virtual_New_add_Void_Action_1_ProgramChangeReason_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B3AC RID: 45996 RVA: 0x00324C1C File Offset: 0x00322E1C
		[CallerCount(0)]
		public unsafe virtual void remove_SelectionChanged(Action<ProgramChangeReason> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDroneProgramOption.NativeMethodInfoPtr_remove_SelectionChanged_Public_Abstract_Virtual_New_rem_Void_Action_1_ProgramChangeReason_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B3AD RID: 45997 RVA: 0x0005FE0C File Offset: 0x0005E00C
		public IDroneProgramOption(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040075AC RID: 30124
		private static readonly IntPtr NativeMethodInfoPtr_add_SelectionChanged_Public_Abstract_Virtual_New_add_Void_Action_1_ProgramChangeReason_0;

		// Token: 0x040075AD RID: 30125
		private static readonly IntPtr NativeMethodInfoPtr_remove_SelectionChanged_Public_Abstract_Virtual_New_rem_Void_Action_1_ProgramChangeReason_0;
	}
}
