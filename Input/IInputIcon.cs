using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B97 RID: 2967
	public class IInputIcon : Il2CppObjectBase
	{
		// Token: 0x0600F280 RID: 62080 RVA: 0x0008265E File Offset: 0x0008085E
		// Note: this type is marked as 'beforefieldinit'.
		static IInputIcon()
		{
			Il2CppClassPointerStore<IInputIcon>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "IInputIcon");
			IInputIcon.NativeMethodInfoPtr_IsForBinding_Public_Abstract_Virtual_New_Boolean_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputIcon>.NativeClassPtr, 100693096);
		}

		// Token: 0x0600F281 RID: 62081 RVA: 0x003EC7FC File Offset: 0x003EA9FC
		[CallerCount(0)]
		public unsafe virtual bool IsForBinding(InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputIcon.NativeMethodInfoPtr_IsForBinding_Public_Abstract_Virtual_New_Boolean_InputBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F282 RID: 62082 RVA: 0x0008268D File Offset: 0x0008088D
		public IInputIcon(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009D54 RID: 40276
		private static readonly IntPtr NativeMethodInfoPtr_IsForBinding_Public_Abstract_Virtual_New_Boolean_InputBinding_0;
	}
}
