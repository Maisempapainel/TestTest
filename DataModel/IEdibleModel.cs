using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D1C RID: 3356
	public class IEdibleModel : Il2CppObjectBase
	{
		// Token: 0x060115A9 RID: 71081 RVA: 0x0046285C File Offset: 0x00460A5C
		// Note: this type is marked as 'beforefieldinit'.
		static IEdibleModel()
		{
			Il2CppClassPointerStore<IEdibleModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "IEdibleModel");
			IEdibleModel.NativeMethodInfoPtr_add_IsEdibleChanged_Public_Abstract_Virtual_New_add_Void_IsEdibleChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEdibleModel>.NativeClassPtr, 100697391);
			IEdibleModel.NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Abstract_Virtual_New_rem_Void_IsEdibleChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEdibleModel>.NativeClassPtr, 100697392);
		}

		// Token: 0x060115AA RID: 71082 RVA: 0x004628AC File Offset: 0x00460AAC
		[CallerCount(0)]
		public unsafe virtual void add_IsEdibleChanged(IsEdibleChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEdibleModel.NativeMethodInfoPtr_add_IsEdibleChanged_Public_Abstract_Virtual_New_add_Void_IsEdibleChangedDelegate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115AB RID: 71083 RVA: 0x004628FC File Offset: 0x00460AFC
		[CallerCount(0)]
		public unsafe virtual void remove_IsEdibleChanged(IsEdibleChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEdibleModel.NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Abstract_Virtual_New_rem_Void_IsEdibleChangedDelegate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115AC RID: 71084 RVA: 0x00094D1A File Offset: 0x00092F1A
		public IEdibleModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B44E RID: 46158
		private static readonly IntPtr NativeMethodInfoPtr_add_IsEdibleChanged_Public_Abstract_Virtual_New_add_Void_IsEdibleChangedDelegate_0;

		// Token: 0x0400B44F RID: 46159
		private static readonly IntPtr NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Abstract_Virtual_New_rem_Void_IsEdibleChangedDelegate_0;
	}
}
