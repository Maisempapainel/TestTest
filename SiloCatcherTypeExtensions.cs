using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2Cpp
{
	// Token: 0x020000EE RID: 238
	public static class SiloCatcherTypeExtensions : Object
	{
		// Token: 0x06001574 RID: 5492 RVA: 0x00121BC0 File Offset: 0x0011FDC0
		// Note: this type is marked as 'beforefieldinit'.
		static SiloCatcherTypeExtensions()
		{
			Il2CppClassPointerStore<SiloCatcherTypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SiloCatcherTypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SiloCatcherTypeExtensions>.NativeClassPtr);
			SiloCatcherTypeExtensions.NativeMethodInfoPtr_HasInput_Public_Static_Boolean_SiloCatcherType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcherTypeExtensions>.NativeClassPtr, 100665683);
			SiloCatcherTypeExtensions.NativeMethodInfoPtr_HasOutput_Public_Static_Boolean_SiloCatcherType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcherTypeExtensions>.NativeClassPtr, 100665684);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00121C18 File Offset: 0x0011FE18
		[CallerCount(0)]
		public unsafe static bool HasInput(this SiloCatcherType type)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcherTypeExtensions.NativeMethodInfoPtr_HasInput_Public_Static_Boolean_SiloCatcherType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x00121C58 File Offset: 0x0011FE58
		[CallerCount(0)]
		public unsafe static bool HasOutput(this SiloCatcherType type)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcherTypeExtensions.NativeMethodInfoPtr_HasOutput_Public_Static_Boolean_SiloCatcherType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0000D373 File Offset: 0x0000B573
		public SiloCatcherTypeExtensions(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeMethodInfoPtr_HasInput_Public_Static_Boolean_SiloCatcherType_0;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr_HasOutput_Public_Static_Boolean_SiloCatcherType_0;
	}
}
