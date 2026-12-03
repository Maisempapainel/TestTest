using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A73 RID: 2675
	public class BindingsV01 : PersistedDataSet
	{
		// Token: 0x0600D9C2 RID: 55746 RVA: 0x0039DF70 File Offset: 0x0039C170
		// Note: this type is marked as 'beforefieldinit'.
		static BindingsV01()
		{
			Il2CppClassPointerStore<BindingsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "BindingsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr);
			BindingsV01.NativeFieldInfoPtr_Bindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, "Bindings");
			BindingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, 100689477);
			BindingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, 100689478);
			BindingsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, 100689479);
			BindingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, 100689480);
			BindingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, 100689481);
			BindingsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_BindingsV01_BindingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, 100689482);
		}

		// Token: 0x17004501 RID: 17665
		// (get) Token: 0x0600D9C3 RID: 55747 RVA: 0x0039E02C File Offset: 0x0039C22C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262176, XrefRangeEnd = 262178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004502 RID: 17666
		// (get) Token: 0x0600D9C4 RID: 55748 RVA: 0x0039E070 File Offset: 0x0039C270
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D9C5 RID: 55749 RVA: 0x0039E0B8 File Offset: 0x0039C2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262178, XrefRangeEnd = 262186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9C6 RID: 55750 RVA: 0x0039E0F4 File Offset: 0x0039C2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262186, XrefRangeEnd = 262190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9C7 RID: 55751 RVA: 0x0039E144 File Offset: 0x0039C344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262190, XrefRangeEnd = 262193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BindingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9C8 RID: 55752 RVA: 0x0039E194 File Offset: 0x0039C394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262193, XrefRangeEnd = 262213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(BindingsV01 expected, BindingsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_BindingsV01_BindingsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9C9 RID: 55753 RVA: 0x000744D5 File Offset: 0x000726D5
		public BindingsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004500 RID: 17664
		// (get) Token: 0x0600D9CA RID: 55754 RVA: 0x0039E1DC File Offset: 0x0039C3DC
		// (set) Token: 0x0600D9CB RID: 55755 RVA: 0x000744DE File Offset: 0x000726DE
		public unsafe List<BindingV01> Bindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingsV01.NativeFieldInfoPtr_Bindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BindingV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BindingsV01.NativeFieldInfoPtr_Bindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008DEC RID: 36332
		private static readonly IntPtr NativeFieldInfoPtr_Bindings;

		// Token: 0x04008DED RID: 36333
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DEE RID: 36334
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DEF RID: 36335
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008DF0 RID: 36336
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DF1 RID: 36337
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DF2 RID: 36338
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_BindingsV01_BindingsV01_0;

		// Token: 0x02001685 RID: 5765
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.BindingsV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017EF1 RID: 98033 RVA: 0x005A343C File Offset: 0x005A163C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BindingsV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr);
				BindingsV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr, "<>9");
				BindingsV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr, "<>9__8_0");
				BindingsV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr, 100689484);
				BindingsV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__8_0_Internal_Void_BindingV01_BindingV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr, 100689485);
			}

			// Token: 0x06017EF2 RID: 98034 RVA: 0x005A34B8 File Offset: 0x005A16B8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BindingsV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingsV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EF3 RID: 98035 RVA: 0x005A34F4 File Offset: 0x005A16F4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__8_0(BindingV01 e, BindingV01 a, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BindingsV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__8_0_Internal_Void_BindingV01_BindingV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EF4 RID: 98036 RVA: 0x000CA7F2 File Offset: 0x000C89F2
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AC4 RID: 31428
			// (get) Token: 0x06017EF5 RID: 98037 RVA: 0x005A355C File Offset: 0x005A175C
			// (set) Token: 0x06017EF6 RID: 98038 RVA: 0x000CA7FB File Offset: 0x000C89FB
			public unsafe static BindingsV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BindingsV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BindingsV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BindingsV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC5 RID: 31429
			// (get) Token: 0x06017EF7 RID: 98039 RVA: 0x005A3584 File Offset: 0x005A1784
			// (set) Token: 0x06017EF8 RID: 98040 RVA: 0x000CA80D File Offset: 0x000C8A0D
			public unsafe static Action<BindingV01, BindingV01, string> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BindingsV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BindingV01, BindingV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BindingsV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7CF RID: 63439
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7D0 RID: 63440
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400F7D1 RID: 63441
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7D2 RID: 63442
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__8_0_Internal_Void_BindingV01_BindingV01_String_0;
		}
	}
}
