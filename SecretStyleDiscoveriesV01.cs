using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE1 RID: 2785
	public class SecretStyleDiscoveriesV01 : PersistedDataSet
	{
		// Token: 0x0600E556 RID: 58710 RVA: 0x003C2240 File Offset: 0x003C0440
		// Note: this type is marked as 'beforefieldinit'.
		static SecretStyleDiscoveriesV01()
		{
			Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SecretStyleDiscoveriesV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr);
			SecretStyleDiscoveriesV01.NativeFieldInfoPtr_DiscoveredIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, "DiscoveredIds");
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690845);
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690846);
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690847);
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690848);
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690849);
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr_Load_Public_Static_SecretStyleDiscoveriesV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690850);
			SecretStyleDiscoveriesV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SecretStyleDiscoveriesV01_SecretStyleDiscoveriesV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, 100690851);
		}

		// Token: 0x17004967 RID: 18791
		// (get) Token: 0x0600E557 RID: 58711 RVA: 0x003C2310 File Offset: 0x003C0510
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287291, XrefRangeEnd = 287293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecretStyleDiscoveriesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004968 RID: 18792
		// (get) Token: 0x0600E558 RID: 58712 RVA: 0x003C2354 File Offset: 0x003C0554
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecretStyleDiscoveriesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E559 RID: 58713 RVA: 0x003C239C File Offset: 0x003C059C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 287301, RefRangeEnd = 287313, XrefRangeStart = 287293, XrefRangeEnd = 287301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SecretStyleDiscoveriesV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E55A RID: 58714 RVA: 0x003C23D8 File Offset: 0x003C05D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287313, XrefRangeEnd = 287333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecretStyleDiscoveriesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E55B RID: 58715 RVA: 0x003C2428 File Offset: 0x003C0628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287333, XrefRangeEnd = 287351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SecretStyleDiscoveriesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E55C RID: 58716 RVA: 0x003C2478 File Offset: 0x003C0678
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 287363, RefRangeEnd = 287374, XrefRangeStart = 287351, XrefRangeEnd = 287363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SecretStyleDiscoveriesV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesV01.NativeMethodInfoPtr_Load_Public_Static_SecretStyleDiscoveriesV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01>(intPtr3) : null;
		}

		// Token: 0x0600E55D RID: 58717 RVA: 0x003C24BC File Offset: 0x003C06BC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 287380, RefRangeEnd = 287391, XrefRangeStart = 287374, XrefRangeEnd = 287380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(SecretStyleDiscoveriesV01 expected, SecretStyleDiscoveriesV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SecretStyleDiscoveriesV01_SecretStyleDiscoveriesV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E55E RID: 58718 RVA: 0x0007B59A File Offset: 0x0007979A
		public SecretStyleDiscoveriesV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004966 RID: 18790
		// (get) Token: 0x0600E55F RID: 58719 RVA: 0x003C2504 File Offset: 0x003C0704
		// (set) Token: 0x0600E560 RID: 58720 RVA: 0x0007B5A3 File Offset: 0x000797A3
		public unsafe List<int> DiscoveredIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesV01.NativeFieldInfoPtr_DiscoveredIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SecretStyleDiscoveriesV01.NativeFieldInfoPtr_DiscoveredIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009501 RID: 38145
		private static readonly IntPtr NativeFieldInfoPtr_DiscoveredIds;

		// Token: 0x04009502 RID: 38146
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009503 RID: 38147
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009504 RID: 38148
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009505 RID: 38149
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009506 RID: 38150
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009507 RID: 38151
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_SecretStyleDiscoveriesV01_BinaryReader_0;

		// Token: 0x04009508 RID: 38152
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SecretStyleDiscoveriesV01_SecretStyleDiscoveriesV01_0;

		// Token: 0x020016F4 RID: 5876
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.SecretStyleDiscoveriesV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060184CA RID: 99530 RVA: 0x005B5B30 File Offset: 0x005B3D30
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SecretStyleDiscoveriesV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr);
				SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr, "<>9");
				SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr, "<>9__6_0");
				SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr, "<>9__7_0");
				SecretStyleDiscoveriesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr, 100690853);
				SecretStyleDiscoveriesV01.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr, 100690854);
				SecretStyleDiscoveriesV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr, 100690855);
			}

			// Token: 0x060184CB RID: 99531 RVA: 0x005B5BD4 File Offset: 0x005B3DD4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SecretStyleDiscoveriesV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184CC RID: 99532 RVA: 0x005B5C10 File Offset: 0x005B3E10
			[CallerCount(0)]
			public unsafe int _LoadData_b__6_0(int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesV01.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060184CD RID: 99533 RVA: 0x005B5C5C File Offset: 0x005B3E5C
			[CallerCount(0)]
			public unsafe int _WriteData_b__7_0(int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SecretStyleDiscoveriesV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060184CE RID: 99534 RVA: 0x000CCC33 File Offset: 0x000CAE33
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C71 RID: 31857
			// (get) Token: 0x060184CF RID: 99535 RVA: 0x005B5CA8 File Offset: 0x005B3EA8
			// (set) Token: 0x060184D0 RID: 99536 RVA: 0x000CCC3C File Offset: 0x000CAE3C
			public unsafe static SecretStyleDiscoveriesV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C72 RID: 31858
			// (get) Token: 0x060184D1 RID: 99537 RVA: 0x005B5CD0 File Offset: 0x005B3ED0
			// (set) Token: 0x060184D2 RID: 99538 RVA: 0x000CCC4E File Offset: 0x000CAE4E
			public unsafe static Func<int, int> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C73 RID: 31859
			// (get) Token: 0x060184D3 RID: 99539 RVA: 0x005B5CF8 File Offset: 0x005B3EF8
			// (set) Token: 0x060184D4 RID: 99540 RVA: 0x000CCC60 File Offset: 0x000CAE60
			public unsafe static Func<int, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SecretStyleDiscoveriesV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB6F RID: 64367
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB70 RID: 64368
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400FB71 RID: 64369
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400FB72 RID: 64370
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB73 RID: 64371
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_Int32_0;

			// Token: 0x0400FB74 RID: 64372
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0;
		}
	}
}
