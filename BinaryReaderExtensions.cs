using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A70 RID: 2672
	public static class BinaryReaderExtensions : Object
	{
		// Token: 0x0600D9A6 RID: 55718 RVA: 0x0039D9C0 File Offset: 0x0039BBC0
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryReaderExtensions()
		{
			Il2CppClassPointerStore<BinaryReaderExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "BinaryReaderExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryReaderExtensions>.NativeClassPtr);
			BinaryReaderExtensions.NativeMethodInfoPtr_Read_Public_Static_Void_BinaryReader_byref_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReaderExtensions>.NativeClassPtr, 100689467);
			BinaryReaderExtensions.NativeMethodInfoPtr_Read_Public_Static_Void_BinaryReader_byref_HashSet_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryReaderExtensions>.NativeClassPtr, 100689468);
		}

		// Token: 0x0600D9A7 RID: 55719 RVA: 0x0039DA18 File Offset: 0x0039BC18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 262115, RefRangeEnd = 262118, XrefRangeStart = 262102, XrefRangeEnd = 262115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Read(this BinaryReader reader, out HashSet<string> items)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BinaryReaderExtensions.NativeMethodInfoPtr_Read_Public_Static_Void_BinaryReader_byref_HashSet_1_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			items = ((intPtr4 == 0) ? null : new HashSet<string>(intPtr4));
		}

		// Token: 0x0600D9A8 RID: 55720 RVA: 0x0039DA70 File Offset: 0x0039BC70
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 262131, RefRangeEnd = 262135, XrefRangeStart = 262118, XrefRangeEnd = 262131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Read(this BinaryReader reader, out HashSet<int> items)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BinaryReaderExtensions.NativeMethodInfoPtr_Read_Public_Static_Void_BinaryReader_byref_HashSet_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			items = ((intPtr4 == 0) ? null : new HashSet<int>(intPtr4));
		}

		// Token: 0x0600D9A9 RID: 55721 RVA: 0x00074414 File Offset: 0x00072614
		public BinaryReaderExtensions(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008DDC RID: 36316
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_Void_BinaryReader_byref_HashSet_1_String_0;

		// Token: 0x04008DDD RID: 36317
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_Void_BinaryReader_byref_HashSet_1_Int32_0;
	}
}
