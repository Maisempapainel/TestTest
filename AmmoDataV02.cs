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
	// Token: 0x02000A6E RID: 2670
	public class AmmoDataV02 : VersionedPersistedDataSet<AmmoDataV01>
	{
		// Token: 0x0600D984 RID: 55684 RVA: 0x0039D1DC File Offset: 0x0039B3DC
		// Note: this type is marked as 'beforefieldinit'.
		static AmmoDataV02()
		{
			Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "AmmoDataV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr);
			AmmoDataV02.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, "ID");
			AmmoDataV02.NativeFieldInfoPtr_EmotionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, "EmotionData");
			AmmoDataV02.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, "Count");
			AmmoDataV02.NativeFieldInfoPtr_Appearance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, "Appearance");
			AmmoDataV02.NativeFieldInfoPtr_Radiant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, "Radiant");
			AmmoDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689434);
			AmmoDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689435);
			AmmoDataV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689436);
			AmmoDataV02.NativeMethodInfoPtr__ctor_Public_Void_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689437);
			AmmoDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689438);
			AmmoDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689439);
			AmmoDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AmmoDataV02_AmmoDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689440);
			AmmoDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_List_1_AmmoDataV02_List_1_AmmoDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689441);
			AmmoDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, 100689442);
		}

		// Token: 0x170044F2 RID: 17650
		// (get) Token: 0x0600D985 RID: 55685 RVA: 0x0039D324 File Offset: 0x0039B524
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261787, XrefRangeEnd = 261789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044F3 RID: 17651
		// (get) Token: 0x0600D986 RID: 55686 RVA: 0x0039D368 File Offset: 0x0039B568
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D987 RID: 55687 RVA: 0x0039D3B0 File Offset: 0x0039B5B0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 261792, RefRangeEnd = 261800, XrefRangeStart = 261789, XrefRangeEnd = 261792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmmoDataV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D988 RID: 55688 RVA: 0x0039D3EC File Offset: 0x0039B5EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 261803, RefRangeEnd = 261806, XrefRangeStart = 261800, XrefRangeEnd = 261803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmmoDataV02(AmmoDataV01 previous) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV02.NativeMethodInfoPtr__ctor_Public_Void_AmmoDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D989 RID: 55689 RVA: 0x0039D438 File Offset: 0x0039B638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261806, XrefRangeEnd = 261812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D98A RID: 55690 RVA: 0x0039D488 File Offset: 0x0039B688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261812, XrefRangeEnd = 261814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D98B RID: 55691 RVA: 0x0039D4D8 File Offset: 0x0039B6D8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 261753, RefRangeEnd = 261766, XrefRangeStart = 261753, XrefRangeEnd = 261766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(AmmoDataV02 expected, AmmoDataV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AmmoDataV02_AmmoDataV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D98C RID: 55692 RVA: 0x0039D520 File Offset: 0x0039B720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 261834, RefRangeEnd = 261835, XrefRangeStart = 261814, XrefRangeEnd = 261834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(List<AmmoDataV02> expected, List<AmmoDataV02> actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_List_1_AmmoDataV02_List_1_AmmoDataV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D98D RID: 55693 RVA: 0x0039D568 File Offset: 0x0039B768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261835, XrefRangeEnd = 261836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(AmmoDataV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AmmoDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_AmmoDataV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D98E RID: 55694 RVA: 0x00074339 File Offset: 0x00072539
		public AmmoDataV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170044ED RID: 17645
		// (get) Token: 0x0600D98F RID: 55695 RVA: 0x0039D5B8 File Offset: 0x0039B7B8
		// (set) Token: 0x0600D990 RID: 55696 RVA: 0x00074342 File Offset: 0x00072542
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x170044EE RID: 17646
		// (get) Token: 0x0600D991 RID: 55697 RVA: 0x0039D5E0 File Offset: 0x0039B7E0
		// (set) Token: 0x0600D992 RID: 55698 RVA: 0x0007435D File Offset: 0x0007255D
		public unsafe SlimeEmotionDataV01 EmotionData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_EmotionData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeEmotionDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_EmotionData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044EF RID: 17647
		// (get) Token: 0x0600D993 RID: 55699 RVA: 0x0039D610 File Offset: 0x0039B810
		// (set) Token: 0x0600D994 RID: 55700 RVA: 0x0007437C File Offset: 0x0007257C
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x170044F0 RID: 17648
		// (get) Token: 0x0600D995 RID: 55701 RVA: 0x0039D638 File Offset: 0x0039B838
		// (set) Token: 0x0600D996 RID: 55702 RVA: 0x00074397 File Offset: 0x00072597
		public unsafe SlimeAppearance.AppearanceSaveSet Appearance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_Appearance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_Appearance)) = value;
			}
		}

		// Token: 0x170044F1 RID: 17649
		// (get) Token: 0x0600D997 RID: 55703 RVA: 0x0039D660 File Offset: 0x0039B860
		// (set) Token: 0x0600D998 RID: 55704 RVA: 0x000743B2 File Offset: 0x000725B2
		public unsafe bool Radiant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_Radiant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AmmoDataV02.NativeFieldInfoPtr_Radiant)) = value;
			}
		}

		// Token: 0x04008DC5 RID: 36293
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x04008DC6 RID: 36294
		private static readonly IntPtr NativeFieldInfoPtr_EmotionData;

		// Token: 0x04008DC7 RID: 36295
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x04008DC8 RID: 36296
		private static readonly IntPtr NativeFieldInfoPtr_Appearance;

		// Token: 0x04008DC9 RID: 36297
		private static readonly IntPtr NativeFieldInfoPtr_Radiant;

		// Token: 0x04008DCA RID: 36298
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DCB RID: 36299
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DCC RID: 36300
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008DCD RID: 36301
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AmmoDataV01_0;

		// Token: 0x04008DCE RID: 36302
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DCF RID: 36303
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DD0 RID: 36304
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AmmoDataV02_AmmoDataV02_0;

		// Token: 0x04008DD1 RID: 36305
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_List_1_AmmoDataV02_List_1_AmmoDataV02_0;

		// Token: 0x04008DD2 RID: 36306
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_AmmoDataV01_0;

		// Token: 0x02001683 RID: 5763
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.AmmoDataV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017EC0 RID: 97984 RVA: 0x005A2A98 File Offset: 0x005A0C98
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AmmoDataV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr);
				AmmoDataV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr, "<>9");
				AmmoDataV02.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr, "<>9__14_0");
				AmmoDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr, 100689444);
				AmmoDataV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__14_0_Internal_Void_AmmoDataV02_AmmoDataV02_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr, 100689445);
			}

			// Token: 0x06017EC1 RID: 97985 RVA: 0x005A2B14 File Offset: 0x005A0D14
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AmmoDataV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EC2 RID: 97986 RVA: 0x005A2B50 File Offset: 0x005A0D50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__14_0(AmmoDataV02 a, AmmoDataV02 b, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AmmoDataV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__14_0_Internal_Void_AmmoDataV02_AmmoDataV02_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EC3 RID: 97987 RVA: 0x000CA6D2 File Offset: 0x000C88D2
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AB5 RID: 31413
			// (get) Token: 0x06017EC4 RID: 97988 RVA: 0x005A2BB8 File Offset: 0x005A0DB8
			// (set) Token: 0x06017EC5 RID: 97989 RVA: 0x000CA6DB File Offset: 0x000C88DB
			public unsafe static AmmoDataV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AmmoDataV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoDataV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AmmoDataV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB6 RID: 31414
			// (get) Token: 0x06017EC6 RID: 97990 RVA: 0x005A2BE0 File Offset: 0x005A0DE0
			// (set) Token: 0x06017EC7 RID: 97991 RVA: 0x000CA6ED File Offset: 0x000C88ED
			public unsafe static Action<AmmoDataV02, AmmoDataV02, string> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AmmoDataV02.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AmmoDataV02, AmmoDataV02, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AmmoDataV02.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7B1 RID: 63409
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7B2 RID: 63410
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x0400F7B3 RID: 63411
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7B4 RID: 63412
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__14_0_Internal_Void_AmmoDataV02_AmmoDataV02_String_0;
		}
	}
}
