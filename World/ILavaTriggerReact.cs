using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000439 RID: 1081
	public class ILavaTriggerReact : Il2CppObjectBase
	{
		// Token: 0x06005DEE RID: 24046 RVA: 0x00209548 File Offset: 0x00207748
		// Note: this type is marked as 'beforefieldinit'.
		static ILavaTriggerReact()
		{
			Il2CppClassPointerStore<ILavaTriggerReact>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ILavaTriggerReact");
			ILavaTriggerReact.NativeMethodInfoPtr_OnLavaTriggerEnter_Public_Abstract_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILavaTriggerReact>.NativeClassPtr, 100675472);
			ILavaTriggerReact.NativeMethodInfoPtr_OnLavaTriggerExit_Public_Abstract_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILavaTriggerReact>.NativeClassPtr, 100675473);
			ILavaTriggerReact.NativeMethodInfoPtr_IsInLava_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILavaTriggerReact>.NativeClassPtr, 100675474);
		}

		// Token: 0x06005DEF RID: 24047 RVA: 0x002095AC File Offset: 0x002077AC
		[CallerCount(0)]
		public unsafe virtual void OnLavaTriggerEnter(GameObject lavaSource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lavaSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILavaTriggerReact.NativeMethodInfoPtr_OnLavaTriggerEnter_Public_Abstract_Virtual_New_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DF0 RID: 24048 RVA: 0x002095FC File Offset: 0x002077FC
		[CallerCount(0)]
		public unsafe virtual void OnLavaTriggerExit(GameObject lavaSource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lavaSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILavaTriggerReact.NativeMethodInfoPtr_OnLavaTriggerExit_Public_Abstract_Virtual_New_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DF1 RID: 24049 RVA: 0x0020964C File Offset: 0x0020784C
		[CallerCount(0)]
		public unsafe virtual bool IsInLava()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILavaTriggerReact.NativeMethodInfoPtr_IsInLava_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DF2 RID: 24050 RVA: 0x00033164 File Offset: 0x00031364
		public ILavaTriggerReact(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003D7A RID: 15738
		private static readonly IntPtr NativeMethodInfoPtr_OnLavaTriggerEnter_Public_Abstract_Virtual_New_Void_GameObject_0;

		// Token: 0x04003D7B RID: 15739
		private static readonly IntPtr NativeMethodInfoPtr_OnLavaTriggerExit_Public_Abstract_Virtual_New_Void_GameObject_0;

		// Token: 0x04003D7C RID: 15740
		private static readonly IntPtr NativeMethodInfoPtr_IsInLava_Public_Abstract_Virtual_New_Boolean_0;
	}
}
