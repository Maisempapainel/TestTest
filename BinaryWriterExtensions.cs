using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A71 RID: 2673
	public static class BinaryWriterExtensions : Object
	{
		// Token: 0x0600D9AA RID: 55722 RVA: 0x0039DAC8 File Offset: 0x0039BCC8
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryWriterExtensions()
		{
			Il2CppClassPointerStore<BinaryWriterExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "BinaryWriterExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryWriterExtensions>.NativeClassPtr);
			BinaryWriterExtensions.NativeMethodInfoPtr_Write_Public_Static_Void_BinaryWriter_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryWriterExtensions>.NativeClassPtr, 100689469);
			BinaryWriterExtensions.NativeMethodInfoPtr_Write_Public_Static_Void_BinaryWriter_HashSet_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryWriterExtensions>.NativeClassPtr, 100689470);
		}

		// Token: 0x0600D9AB RID: 55723 RVA: 0x0039DB20 File Offset: 0x0039BD20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 262150, RefRangeEnd = 262153, XrefRangeStart = 262135, XrefRangeEnd = 262150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(this BinaryWriter writer, HashSet<string> items)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryWriterExtensions.NativeMethodInfoPtr_Write_Public_Static_Void_BinaryWriter_HashSet_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9AC RID: 55724 RVA: 0x0039DB68 File Offset: 0x0039BD68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 262168, RefRangeEnd = 262172, XrefRangeStart = 262153, XrefRangeEnd = 262168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Write(this BinaryWriter writer, HashSet<int> items)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryWriterExtensions.NativeMethodInfoPtr_Write_Public_Static_Void_BinaryWriter_HashSet_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9AD RID: 55725 RVA: 0x0007441D File Offset: 0x0007261D
		public BinaryWriterExtensions(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008DDE RID: 36318
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_BinaryWriter_HashSet_1_String_0;

		// Token: 0x04008DDF RID: 36319
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_Void_BinaryWriter_HashSet_1_Int32_0;
	}
}
