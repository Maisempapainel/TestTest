using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B98 RID: 2968
	public class IInputIconSet : Il2CppObjectBase
	{
		// Token: 0x0600F283 RID: 62083 RVA: 0x003EC85C File Offset: 0x003EAA5C
		// Note: this type is marked as 'beforefieldinit'.
		static IInputIconSet()
		{
			Il2CppClassPointerStore<IInputIconSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "IInputIconSet");
			IInputIconSet.NativeMethodInfoPtr_IconForBinding_Public_Abstract_Virtual_New_IInputIcon_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputIconSet>.NativeClassPtr, 100693097);
			IInputIconSet.NativeMethodInfoPtr_IconsForBindings_Public_Abstract_Virtual_New_IEnumerable_1_IInputIcon_ReadOnlyArray_1_InputBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputIconSet>.NativeClassPtr, 100693098);
			IInputIconSet.NativeMethodInfoPtr_IconsForBindings_Public_Abstract_Virtual_New_Void_ReadOnlyArray_1_InputBinding_List_1_IInputIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInputIconSet>.NativeClassPtr, 100693099);
		}

		// Token: 0x0600F284 RID: 62084 RVA: 0x003EC8C0 File Offset: 0x003EAAC0
		[CallerCount(0)]
		public unsafe virtual IInputIcon IconForBinding(InputBinding binding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binding));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputIconSet.NativeMethodInfoPtr_IconForBinding_Public_Abstract_Virtual_New_IInputIcon_InputBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInputIcon>(intPtr3) : null;
		}

		// Token: 0x0600F285 RID: 62085 RVA: 0x003EC920 File Offset: 0x003EAB20
		[CallerCount(0)]
		public unsafe virtual IEnumerable<IInputIcon> IconsForBindings(ReadOnlyArray<InputBinding> bindings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bindings));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputIconSet.NativeMethodInfoPtr_IconsForBindings_Public_Abstract_Virtual_New_IEnumerable_1_IInputIcon_ReadOnlyArray_1_InputBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IInputIcon>>(intPtr3) : null;
		}

		// Token: 0x0600F286 RID: 62086 RVA: 0x003EC980 File Offset: 0x003EAB80
		[CallerCount(0)]
		public unsafe virtual void IconsForBindings(ReadOnlyArray<InputBinding> bindings, List<IInputIcon> outResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(bindings));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInputIconSet.NativeMethodInfoPtr_IconsForBindings_Public_Abstract_Virtual_New_Void_ReadOnlyArray_1_InputBinding_List_1_IInputIcon_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F287 RID: 62087 RVA: 0x00082696 File Offset: 0x00080896
		public IInputIconSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009D55 RID: 40277
		private static readonly IntPtr NativeMethodInfoPtr_IconForBinding_Public_Abstract_Virtual_New_IInputIcon_InputBinding_0;

		// Token: 0x04009D56 RID: 40278
		private static readonly IntPtr NativeMethodInfoPtr_IconsForBindings_Public_Abstract_Virtual_New_IEnumerable_1_IInputIcon_ReadOnlyArray_1_InputBinding_0;

		// Token: 0x04009D57 RID: 40279
		private static readonly IntPtr NativeMethodInfoPtr_IconsForBindings_Public_Abstract_Virtual_New_Void_ReadOnlyArray_1_InputBinding_List_1_IInputIcon_0;
	}
}
