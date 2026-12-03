using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B31 RID: 2865
	public class OptionApplicationFailed : InvalidOperationException
	{
		// Token: 0x0600EB54 RID: 60244 RVA: 0x003D5B94 File Offset: 0x003D3D94
		// Note: this type is marked as 'beforefieldinit'.
		static OptionApplicationFailed()
		{
			Il2CppClassPointerStore<OptionApplicationFailed>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionApplicationFailed");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionApplicationFailed>.NativeClassPtr);
			OptionApplicationFailed.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionApplicationFailed>.NativeClassPtr, 100692268);
			OptionApplicationFailed.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionApplicationFailed>.NativeClassPtr, 100692269);
		}

		// Token: 0x0600EB55 RID: 60245 RVA: 0x003D5BEC File Offset: 0x003D3DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304516, XrefRangeEnd = 304517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionApplicationFailed(string message, Exception innerException) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionApplicationFailed>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionApplicationFailed.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB56 RID: 60246 RVA: 0x003D5C4C File Offset: 0x003D3E4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304518, RefRangeEnd = 304519, XrefRangeStart = 304517, XrefRangeEnd = 304518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionApplicationFailed(string message) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionApplicationFailed>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionApplicationFailed.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB57 RID: 60247 RVA: 0x0007EA63 File Offset: 0x0007CC63
		public OptionApplicationFailed(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040098C3 RID: 39107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x040098C4 RID: 39108
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
