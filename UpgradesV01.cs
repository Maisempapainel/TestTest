using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF4 RID: 2804
	public class UpgradesV01 : PersistedDataSet
	{
		// Token: 0x0600E676 RID: 58998 RVA: 0x003C651C File Offset: 0x003C471C
		// Note: this type is marked as 'beforefieldinit'.
		static UpgradesV01()
		{
			Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "UpgradesV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr);
			UpgradesV01.NativeFieldInfoPtr_UpgradesOwned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, "UpgradesOwned");
			UpgradesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, 100691027);
			UpgradesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, 100691028);
			UpgradesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, 100691029);
			UpgradesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, 100691030);
			UpgradesV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, 100691031);
		}

		// Token: 0x170049C6 RID: 18886
		// (get) Token: 0x0600E677 RID: 58999 RVA: 0x003C65C4 File Offset: 0x003C47C4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288985, XrefRangeEnd = 288987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049C7 RID: 18887
		// (get) Token: 0x0600E678 RID: 59000 RVA: 0x003C6608 File Offset: 0x003C4808
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E679 RID: 59001 RVA: 0x003C6650 File Offset: 0x003C4850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288987, XrefRangeEnd = 289020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E67A RID: 59002 RVA: 0x003C66A0 File Offset: 0x003C48A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289020, XrefRangeEnd = 289051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E67B RID: 59003 RVA: 0x003C66F0 File Offset: 0x003C48F0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 289059, RefRangeEnd = 289087, XrefRangeStart = 289051, XrefRangeEnd = 289059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpgradesV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradesV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E67C RID: 59004 RVA: 0x0007BCC2 File Offset: 0x00079EC2
		public UpgradesV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049C5 RID: 18885
		// (get) Token: 0x0600E67D RID: 59005 RVA: 0x003C672C File Offset: 0x003C492C
		// (set) Token: 0x0600E67E RID: 59006 RVA: 0x0007BCCB File Offset: 0x00079ECB
		public unsafe Dictionary<int, int> UpgradesOwned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradesV01.NativeFieldInfoPtr_UpgradesOwned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradesV01.NativeFieldInfoPtr_UpgradesOwned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040095C2 RID: 38338
		private static readonly IntPtr NativeFieldInfoPtr_UpgradesOwned;

		// Token: 0x040095C3 RID: 38339
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095C4 RID: 38340
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095C5 RID: 38341
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095C6 RID: 38342
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095C7 RID: 38343
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001702 RID: 5890
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.UpgradesV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601855C RID: 99676 RVA: 0x005B7440 File Offset: 0x005B5640
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradesV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr);
				UpgradesV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, "<>9");
				UpgradesV01.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, "<>9__5_0");
				UpgradesV01.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, "<>9__5_1");
				UpgradesV01.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, "<>9__6_0");
				UpgradesV01.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, "<>9__6_1");
				UpgradesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, 100691033);
				UpgradesV01.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, 100691034);
				UpgradesV01.__c.NativeMethodInfoPtr__LoadData_b__5_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, 100691035);
				UpgradesV01.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, 100691036);
				UpgradesV01.__c.NativeMethodInfoPtr__WriteData_b__6_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr, 100691037);
			}

			// Token: 0x0601855D RID: 99677 RVA: 0x005B7534 File Offset: 0x005B5734
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradesV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601855E RID: 99678 RVA: 0x005B7570 File Offset: 0x005B5770
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__5_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradesV01.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601855F RID: 99679 RVA: 0x005B75C0 File Offset: 0x005B57C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__5_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradesV01.__c.NativeMethodInfoPtr__LoadData_b__5_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018560 RID: 99680 RVA: 0x005B7610 File Offset: 0x005B5810
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__6_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradesV01.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018561 RID: 99681 RVA: 0x005B7660 File Offset: 0x005B5860
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__6_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradesV01.__c.NativeMethodInfoPtr__WriteData_b__6_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018562 RID: 99682 RVA: 0x000CD02A File Offset: 0x000CB22A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C99 RID: 31897
			// (get) Token: 0x06018563 RID: 99683 RVA: 0x005B76B0 File Offset: 0x005B58B0
			// (set) Token: 0x06018564 RID: 99684 RVA: 0x000CD033 File Offset: 0x000CB233
			public unsafe static UpgradesV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradesV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradesV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradesV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C9A RID: 31898
			// (get) Token: 0x06018565 RID: 99685 RVA: 0x005B76D8 File Offset: 0x005B58D8
			// (set) Token: 0x06018566 RID: 99686 RVA: 0x000CD045 File Offset: 0x000CB245
			public unsafe static Func<BinaryReader, int> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradesV01.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradesV01.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C9B RID: 31899
			// (get) Token: 0x06018567 RID: 99687 RVA: 0x005B7700 File Offset: 0x005B5900
			// (set) Token: 0x06018568 RID: 99688 RVA: 0x000CD057 File Offset: 0x000CB257
			public unsafe static Func<BinaryReader, int> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradesV01.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradesV01.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C9C RID: 31900
			// (get) Token: 0x06018569 RID: 99689 RVA: 0x005B7728 File Offset: 0x005B5928
			// (set) Token: 0x0601856A RID: 99690 RVA: 0x000CD069 File Offset: 0x000CB269
			public unsafe static Action<BinaryWriter, int> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradesV01.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradesV01.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C9D RID: 31901
			// (get) Token: 0x0601856B RID: 99691 RVA: 0x005B7750 File Offset: 0x005B5950
			// (set) Token: 0x0601856C RID: 99692 RVA: 0x000CD07B File Offset: 0x000CB27B
			public unsafe static Action<BinaryWriter, int> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradesV01.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradesV01.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FBBB RID: 64443
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FBBC RID: 64444
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400FBBD RID: 64445
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x0400FBBE RID: 64446
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400FBBF RID: 64447
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x0400FBC0 RID: 64448
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FBC1 RID: 64449
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FBC2 RID: 64450
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FBC3 RID: 64451
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__6_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FBC4 RID: 64452
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__6_1_Internal_Void_BinaryWriter_Int32_0;
		}
	}
}
