using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA2 RID: 2722
	public class MetaGameDirectorDataV01 : PersistedDataSet
	{
		// Token: 0x0600DEB6 RID: 57014 RVA: 0x003AD8BC File Offset: 0x003ABABC
		// Note: this type is marked as 'beforefieldinit'.
		static MetaGameDirectorDataV01()
		{
			Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "MetaGameDirectorDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr);
			MetaGameDirectorDataV01.NativeFieldInfoPtr_FirstTimeLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, "FirstTimeLoaded");
			MetaGameDirectorDataV01.NativeFieldInfoPtr_ProgressPerAchievement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, "ProgressPerAchievement");
			MetaGameDirectorDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689944);
			MetaGameDirectorDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689945);
			MetaGameDirectorDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689946);
			MetaGameDirectorDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689947);
			MetaGameDirectorDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689948);
			MetaGameDirectorDataV01.NativeMethodInfoPtr_Load_Public_Static_MetaGameDirectorDataV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689949);
			MetaGameDirectorDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_MetaGameDirectorDataV01_MetaGameDirectorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, 100689950);
		}

		// Token: 0x170046E8 RID: 18152
		// (get) Token: 0x0600DEB7 RID: 57015 RVA: 0x003AD9A0 File Offset: 0x003ABBA0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269449, XrefRangeEnd = 269451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046E9 RID: 18153
		// (get) Token: 0x0600DEB8 RID: 57016 RVA: 0x003AD9E4 File Offset: 0x003ABBE4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DEB9 RID: 57017 RVA: 0x003ADA2C File Offset: 0x003ABC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269451, XrefRangeEnd = 269459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaGameDirectorDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEBA RID: 57018 RVA: 0x003ADA68 File Offset: 0x003ABC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269459, XrefRangeEnd = 269479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEBB RID: 57019 RVA: 0x003ADAB8 File Offset: 0x003ABCB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269479, XrefRangeEnd = 269497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEBC RID: 57020 RVA: 0x003ADB08 File Offset: 0x003ABD08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269497, XrefRangeEnd = 269508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MetaGameDirectorDataV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV01.NativeMethodInfoPtr_Load_Public_Static_MetaGameDirectorDataV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV01>(intPtr3) : null;
		}

		// Token: 0x0600DEBD RID: 57021 RVA: 0x003ADB4C File Offset: 0x003ABD4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269508, XrefRangeEnd = 269509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(MetaGameDirectorDataV01 expected, MetaGameDirectorDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_MetaGameDirectorDataV01_MetaGameDirectorDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEBE RID: 57022 RVA: 0x000774D9 File Offset: 0x000756D9
		public MetaGameDirectorDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046E6 RID: 18150
		// (get) Token: 0x0600DEBF RID: 57023 RVA: 0x003ADB94 File Offset: 0x003ABD94
		// (set) Token: 0x0600DEC0 RID: 57024 RVA: 0x000774E2 File Offset: 0x000756E2
		public unsafe bool FirstTimeLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV01.NativeFieldInfoPtr_FirstTimeLoaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV01.NativeFieldInfoPtr_FirstTimeLoaded)) = value;
			}
		}

		// Token: 0x170046E7 RID: 18151
		// (get) Token: 0x0600DEC1 RID: 57025 RVA: 0x003ADBBC File Offset: 0x003ABDBC
		// (set) Token: 0x0600DEC2 RID: 57026 RVA: 0x000774FD File Offset: 0x000756FD
		public unsafe List<int> ProgressPerAchievement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV01.NativeFieldInfoPtr_ProgressPerAchievement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV01.NativeFieldInfoPtr_ProgressPerAchievement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040090F6 RID: 37110
		private static readonly IntPtr NativeFieldInfoPtr_FirstTimeLoaded;

		// Token: 0x040090F7 RID: 37111
		private static readonly IntPtr NativeFieldInfoPtr_ProgressPerAchievement;

		// Token: 0x040090F8 RID: 37112
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040090F9 RID: 37113
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040090FA RID: 37114
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040090FB RID: 37115
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040090FC RID: 37116
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040090FD RID: 37117
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_MetaGameDirectorDataV01_BinaryReader_0;

		// Token: 0x040090FE RID: 37118
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_MetaGameDirectorDataV01_MetaGameDirectorDataV01_0;

		// Token: 0x020016A2 RID: 5794
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.MetaGameDirectorDataV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601800F RID: 98319 RVA: 0x005A6610 File Offset: 0x005A4810
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetaGameDirectorDataV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr);
				MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr, "<>9");
				MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr, "<>9__7_0");
				MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr, "<>9__8_0");
				MetaGameDirectorDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr, 100689952);
				MetaGameDirectorDataV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr, 100689953);
				MetaGameDirectorDataV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr, 100689954);
			}

			// Token: 0x06018010 RID: 98320 RVA: 0x005A66B4 File Offset: 0x005A48B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaGameDirectorDataV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018011 RID: 98321 RVA: 0x005A66F0 File Offset: 0x005A48F0
			[CallerCount(0)]
			public unsafe int _LoadData_b__7_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018012 RID: 98322 RVA: 0x005A673C File Offset: 0x005A493C
			[CallerCount(0)]
			public unsafe int _WriteData_b__8_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018013 RID: 98323 RVA: 0x000CAFFF File Offset: 0x000C91FF
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B12 RID: 31506
			// (get) Token: 0x06018014 RID: 98324 RVA: 0x005A6788 File Offset: 0x005A4988
			// (set) Token: 0x06018015 RID: 98325 RVA: 0x000CB008 File Offset: 0x000C9208
			public unsafe static MetaGameDirectorDataV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B13 RID: 31507
			// (get) Token: 0x06018016 RID: 98326 RVA: 0x005A67B0 File Offset: 0x005A49B0
			// (set) Token: 0x06018017 RID: 98327 RVA: 0x000CB01A File Offset: 0x000C921A
			public unsafe static Func<int, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B14 RID: 31508
			// (get) Token: 0x06018018 RID: 98328 RVA: 0x005A67D8 File Offset: 0x005A49D8
			// (set) Token: 0x06018019 RID: 98329 RVA: 0x000CB02C File Offset: 0x000C922C
			public unsafe static Func<int, int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MetaGameDirectorDataV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F880 RID: 63616
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F881 RID: 63617
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F882 RID: 63618
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400F883 RID: 63619
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F884 RID: 63620
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_Int32_0;

			// Token: 0x0400F885 RID: 63621
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_0_Internal_Int32_Int32_0;
		}
	}
}
