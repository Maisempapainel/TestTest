using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AAB RID: 2731
	public class PersistedDataReadException : Exception
	{
		// Token: 0x0600DF1C RID: 57116 RVA: 0x003AF228 File Offset: 0x003AD428
		// Note: this type is marked as 'beforefieldinit'.
		static PersistedDataReadException()
		{
			Il2CppClassPointerStore<PersistedDataReadException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PersistedDataReadException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataReadException>.NativeClassPtr);
			PersistedDataReadException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataReadException>.NativeClassPtr, 100690023);
			PersistedDataReadException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataReadException>.NativeClassPtr, 100690024);
		}

		// Token: 0x0600DF1D RID: 57117 RVA: 0x003AF280 File Offset: 0x003AD480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270027, XrefRangeEnd = 270031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistedDataReadException(string message) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataReadException>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataReadException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF1E RID: 57118 RVA: 0x003AF2CC File Offset: 0x003AD4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 270031, XrefRangeEnd = 270035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistedDataReadException(string message, Exception innerException) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataReadException>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataReadException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF1F RID: 57119 RVA: 0x000776BA File Offset: 0x000758BA
		public PersistedDataReadException(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400913C RID: 37180
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400913D RID: 37181
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;
	}
}
