using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA8 RID: 2728
	public class PediaV01 : PersistedDataSet
	{
		// Token: 0x0600DEFF RID: 57087 RVA: 0x003AEACC File Offset: 0x003ACCCC
		// Note: this type is marked as 'beforefieldinit'.
		static PediaV01()
		{
			Il2CppClassPointerStore<PediaV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PediaV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaV01>.NativeClassPtr);
			PediaV01.NativeFieldInfoPtr_UnlockedIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, "UnlockedIds");
			PediaV01.NativeFieldInfoPtr_ProgressGivenForPediaCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, "ProgressGivenForPediaCount");
			PediaV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689992);
			PediaV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689993);
			PediaV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689994);
			PediaV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689995);
			PediaV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689996);
			PediaV01.NativeMethodInfoPtr_Load_Public_Static_PediaV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689997);
			PediaV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PediaV01_PediaV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, 100689998);
		}

		// Token: 0x170046FD RID: 18173
		// (get) Token: 0x0600DF00 RID: 57088 RVA: 0x003AEBB0 File Offset: 0x003ACDB0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269740, XrefRangeEnd = 269742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046FE RID: 18174
		// (get) Token: 0x0600DF01 RID: 57089 RVA: 0x003AEBF4 File Offset: 0x003ACDF4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DF02 RID: 57090 RVA: 0x003AEC3C File Offset: 0x003ACE3C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 269750, RefRangeEnd = 269764, XrefRangeStart = 269742, XrefRangeEnd = 269750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF03 RID: 57091 RVA: 0x003AEC78 File Offset: 0x003ACE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269764, XrefRangeEnd = 269784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF04 RID: 57092 RVA: 0x003AECC8 File Offset: 0x003ACEC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269784, XrefRangeEnd = 269803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF05 RID: 57093 RVA: 0x003AED18 File Offset: 0x003ACF18
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 269807, RefRangeEnd = 269816, XrefRangeStart = 269803, XrefRangeEnd = 269807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PediaV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaV01.NativeMethodInfoPtr_Load_Public_Static_PediaV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaV01>(intPtr3) : null;
		}

		// Token: 0x0600DF06 RID: 57094 RVA: 0x003AED5C File Offset: 0x003ACF5C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 269822, RefRangeEnd = 269831, XrefRangeStart = 269816, XrefRangeEnd = 269822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PediaV01 expected, PediaV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PediaV01_PediaV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF07 RID: 57095 RVA: 0x00077646 File Offset: 0x00075846
		public PediaV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046FB RID: 18171
		// (get) Token: 0x0600DF08 RID: 57096 RVA: 0x003AEDA4 File Offset: 0x003ACFA4
		// (set) Token: 0x0600DF09 RID: 57097 RVA: 0x0007764F File Offset: 0x0007584F
		public unsafe List<string> UnlockedIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaV01.NativeFieldInfoPtr_UnlockedIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaV01.NativeFieldInfoPtr_UnlockedIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046FC RID: 18172
		// (get) Token: 0x0600DF0A RID: 57098 RVA: 0x003AEDD4 File Offset: 0x003ACFD4
		// (set) Token: 0x0600DF0B RID: 57099 RVA: 0x0007766E File Offset: 0x0007586E
		public unsafe int ProgressGivenForPediaCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaV01.NativeFieldInfoPtr_ProgressGivenForPediaCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaV01.NativeFieldInfoPtr_ProgressGivenForPediaCount)) = value;
			}
		}

		// Token: 0x04009128 RID: 37160
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedIds;

		// Token: 0x04009129 RID: 37161
		private static readonly IntPtr NativeFieldInfoPtr_ProgressGivenForPediaCount;

		// Token: 0x0400912A RID: 37162
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400912B RID: 37163
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400912C RID: 37164
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400912D RID: 37165
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400912E RID: 37166
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400912F RID: 37167
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PediaV01_BinaryReader_0;

		// Token: 0x04009130 RID: 37168
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PediaV01_PediaV01_0;

		// Token: 0x020016A4 RID: 5796
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PediaV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018025 RID: 98341 RVA: 0x005A69F0 File Offset: 0x005A4BF0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PediaV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr);
				PediaV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr, "<>9");
				PediaV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr, "<>9__7_0");
				PediaV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr, "<>9__8_0");
				PediaV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr, 100690000);
				PediaV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr, 100690001);
				PediaV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr, 100690002);
			}

			// Token: 0x06018026 RID: 98342 RVA: 0x005A6A94 File Offset: 0x005A4C94
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018027 RID: 98343 RVA: 0x005A6AD0 File Offset: 0x005A4CD0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__7_0(string val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018028 RID: 98344 RVA: 0x005A6B18 File Offset: 0x005A4D18
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__8_0(string val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018029 RID: 98345 RVA: 0x000CB07D File Offset: 0x000C927D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B18 RID: 31512
			// (get) Token: 0x0601802A RID: 98346 RVA: 0x005A6B60 File Offset: 0x005A4D60
			// (set) Token: 0x0601802B RID: 98347 RVA: 0x000CB086 File Offset: 0x000C9286
			public unsafe static PediaV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B19 RID: 31513
			// (get) Token: 0x0601802C RID: 98348 RVA: 0x005A6B88 File Offset: 0x005A4D88
			// (set) Token: 0x0601802D RID: 98349 RVA: 0x000CB098 File Offset: 0x000C9298
			public unsafe static Func<string, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B1A RID: 31514
			// (get) Token: 0x0601802E RID: 98350 RVA: 0x005A6BB0 File Offset: 0x005A4DB0
			// (set) Token: 0x0601802F RID: 98351 RVA: 0x000CB0AA File Offset: 0x000C92AA
			public unsafe static Func<string, string> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PediaV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PediaV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F88C RID: 63628
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F88D RID: 63629
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F88E RID: 63630
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400F88F RID: 63631
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F890 RID: 63632
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_String_String_0;

			// Token: 0x0400F891 RID: 63633
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_0_Internal_String_String_0;
		}
	}
}
