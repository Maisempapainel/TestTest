using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A6D RID: 2669
	public class AmmoDataV01 : PersistedDataSet
	{
		// Token: 0x0600D973 RID: 55667 RVA: 0x0039CE30 File Offset: 0x0039B030
		// Note: this type is marked as 'beforefieldinit'.
		static AmmoDataV01()
		{
			Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "AmmoDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr);
			AmmoDataV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, "ID");
			AmmoDataV01.NativeFieldInfoPtr_EmotionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, "EmotionData");
			AmmoDataV01.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, "Count");
			AmmoDataV01.NativeFieldInfoPtr_Appearance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, "Appearance");
			AmmoDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689424);
			AmmoDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689425);
			AmmoDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689426);
			AmmoDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689427);
			AmmoDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689428);
			AmmoDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AmmoDataV01_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689429);
			AmmoDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_List_1_AmmoDataV01_List_1_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, 100689430);
		}

		// Token: 0x170044EB RID: 17643
		// (get) Token: 0x0600D974 RID: 55668 RVA: 0x0039CF3C File Offset: 0x0039B13C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261740, XrefRangeEnd = 261742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044EC RID: 17644
		// (get) Token: 0x0600D975 RID: 55669 RVA: 0x0039CF80 File Offset: 0x0039B180
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D976 RID: 55670 RVA: 0x0039CFC8 File Offset: 0x0039B1C8
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmmoDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D977 RID: 55671 RVA: 0x0039D004 File Offset: 0x0039B204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261742, XrefRangeEnd = 261749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D978 RID: 55672 RVA: 0x0039D054 File Offset: 0x0039B254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261749, XrefRangeEnd = 261751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D979 RID: 55673 RVA: 0x0039D0A4 File Offset: 0x0039B2A4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 261753, RefRangeEnd = 261766, XrefRangeStart = 261751, XrefRangeEnd = 261753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(AmmoDataV01 expected, AmmoDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AmmoDataV01_AmmoDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D97A RID: 55674 RVA: 0x0039D0EC File Offset: 0x0039B2EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261786, RefRangeEnd = 261787, XrefRangeStart = 261766, XrefRangeEnd = 261786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<AmmoDataV01> expected, List<AmmoDataV01> actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_List_1_AmmoDataV01_List_1_AmmoDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D97B RID: 55675 RVA: 0x000742C0 File Offset: 0x000724C0
		public AmmoDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170044E7 RID: 17639
		// (get) Token: 0x0600D97C RID: 55676 RVA: 0x0039D134 File Offset: 0x0039B334
		// (set) Token: 0x0600D97D RID: 55677 RVA: 0x000742C9 File Offset: 0x000724C9
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x170044E8 RID: 17640
		// (get) Token: 0x0600D97E RID: 55678 RVA: 0x0039D15C File Offset: 0x0039B35C
		// (set) Token: 0x0600D97F RID: 55679 RVA: 0x000742E4 File Offset: 0x000724E4
		public unsafe SlimeEmotionDataV01 EmotionData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_EmotionData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeEmotionDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_EmotionData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044E9 RID: 17641
		// (get) Token: 0x0600D980 RID: 55680 RVA: 0x0039D18C File Offset: 0x0039B38C
		// (set) Token: 0x0600D981 RID: 55681 RVA: 0x00074303 File Offset: 0x00072503
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x170044EA RID: 17642
		// (get) Token: 0x0600D982 RID: 55682 RVA: 0x0039D1B4 File Offset: 0x0039B3B4
		// (set) Token: 0x0600D983 RID: 55683 RVA: 0x0007431E File Offset: 0x0007251E
		public unsafe SlimeAppearance.AppearanceSaveSet Appearance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_Appearance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV01.NativeFieldInfoPtr_Appearance)) = value;
			}
		}

		// Token: 0x04008DBA RID: 36282
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x04008DBB RID: 36283
		private static readonly IntPtr NativeFieldInfoPtr_EmotionData;

		// Token: 0x04008DBC RID: 36284
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x04008DBD RID: 36285
		private static readonly IntPtr NativeFieldInfoPtr_Appearance;

		// Token: 0x04008DBE RID: 36286
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DBF RID: 36287
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DC0 RID: 36288
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008DC1 RID: 36289
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DC2 RID: 36290
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DC3 RID: 36291
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AmmoDataV01_AmmoDataV01_0;

		// Token: 0x04008DC4 RID: 36292
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_List_1_AmmoDataV01_List_1_AmmoDataV01_0;

		// Token: 0x02001682 RID: 5762
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.AmmoDataV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017EB8 RID: 97976 RVA: 0x005A2928 File Offset: 0x005A0B28
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AmmoDataV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr);
				AmmoDataV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr, "<>9");
				AmmoDataV01.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr, "<>9__12_0");
				AmmoDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr, 100689432);
				AmmoDataV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_AmmoDataV01_AmmoDataV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr, 100689433);
			}

			// Token: 0x06017EB9 RID: 97977 RVA: 0x005A29A4 File Offset: 0x005A0BA4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmmoDataV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EBA RID: 97978 RVA: 0x005A29E0 File Offset: 0x005A0BE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261738, XrefRangeEnd = 261740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_0(AmmoDataV01 a, AmmoDataV01 b, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_AmmoDataV01_AmmoDataV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EBB RID: 97979 RVA: 0x000CA6A5 File Offset: 0x000C88A5
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AB3 RID: 31411
			// (get) Token: 0x06017EBC RID: 97980 RVA: 0x005A2A48 File Offset: 0x005A0C48
			// (set) Token: 0x06017EBD RID: 97981 RVA: 0x000CA6AE File Offset: 0x000C88AE
			public unsafe static AmmoDataV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AmmoDataV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoDataV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AmmoDataV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB4 RID: 31412
			// (get) Token: 0x06017EBE RID: 97982 RVA: 0x005A2A70 File Offset: 0x005A0C70
			// (set) Token: 0x06017EBF RID: 97983 RVA: 0x000CA6C0 File Offset: 0x000C88C0
			public unsafe static Action<AmmoDataV01, AmmoDataV01, string> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AmmoDataV01.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AmmoDataV01, AmmoDataV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AmmoDataV01.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7AD RID: 63405
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7AE RID: 63406
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400F7AF RID: 63407
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7B0 RID: 63408
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_AmmoDataV01_AmmoDataV01_String_0;
		}
	}
}
