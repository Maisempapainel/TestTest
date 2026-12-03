using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ADE RID: 2782
	public class SanctuaryRoomV02 : VersionedPersistedDataSet<SanctuaryRoomV01>
	{
		// Token: 0x0600E532 RID: 58674 RVA: 0x003C18D8 File Offset: 0x003BFAD8
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryRoomV02()
		{
			Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SanctuaryRoomV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr);
			SanctuaryRoomV02.NativeFieldInfoPtr_ThemeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, "ThemeId");
			SanctuaryRoomV02.NativeFieldInfoPtr_PreplacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, "PreplacedGadgets");
			SanctuaryRoomV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690817);
			SanctuaryRoomV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690818);
			SanctuaryRoomV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690819);
			SanctuaryRoomV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690820);
			SanctuaryRoomV02.NativeMethodInfoPtr_Load_Public_Static_SanctuaryRoomV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690821);
			SanctuaryRoomV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryRoomV02_SanctuaryRoomV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690822);
			SanctuaryRoomV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_SanctuaryRoomV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690823);
			SanctuaryRoomV02.NativeMethodInfoPtr_FromV01_Public_Static_SanctuaryRoomV02_SanctuaryRoomV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690824);
			SanctuaryRoomV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, 100690825);
		}

		// Token: 0x1700495E RID: 18782
		// (get) Token: 0x0600E533 RID: 58675 RVA: 0x003C19E4 File Offset: 0x003BFBE4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287106, XrefRangeEnd = 287108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700495F RID: 18783
		// (get) Token: 0x0600E534 RID: 58676 RVA: 0x003C1A28 File Offset: 0x003BFC28
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E535 RID: 58677 RVA: 0x003C1A70 File Offset: 0x003BFC70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287108, XrefRangeEnd = 287142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E536 RID: 58678 RVA: 0x003C1AC0 File Offset: 0x003BFCC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287142, XrefRangeEnd = 287174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E537 RID: 58679 RVA: 0x003C1B10 File Offset: 0x003BFD10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 287179, RefRangeEnd = 287182, XrefRangeStart = 287174, XrefRangeEnd = 287179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SanctuaryRoomV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.NativeMethodInfoPtr_Load_Public_Static_SanctuaryRoomV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV02>(intPtr3) : null;
		}

		// Token: 0x0600E538 RID: 58680 RVA: 0x003C1B54 File Offset: 0x003BFD54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 287199, RefRangeEnd = 287202, XrefRangeStart = 287182, XrefRangeEnd = 287199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(SanctuaryRoomV02 expected, SanctuaryRoomV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryRoomV02_SanctuaryRoomV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E539 RID: 58681 RVA: 0x003C1B9C File Offset: 0x003BFD9C
		[CallerCount(0)]
		public unsafe override void UpgradeFrom(SanctuaryRoomV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryRoomV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_SanctuaryRoomV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E53A RID: 58682 RVA: 0x003C1BEC File Offset: 0x003BFDEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287206, RefRangeEnd = 287207, XrefRangeStart = 287202, XrefRangeEnd = 287206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SanctuaryRoomV02 FromV01(SanctuaryRoomV01 value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.NativeMethodInfoPtr_FromV01_Public_Static_SanctuaryRoomV02_SanctuaryRoomV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV02>(intPtr3) : null;
		}

		// Token: 0x0600E53B RID: 58683 RVA: 0x003C1C30 File Offset: 0x003BFE30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 287217, RefRangeEnd = 287220, XrefRangeStart = 287207, XrefRangeEnd = 287217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryRoomV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E53C RID: 58684 RVA: 0x0007B507 File Offset: 0x00079707
		public SanctuaryRoomV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700495C RID: 18780
		// (get) Token: 0x0600E53D RID: 58685 RVA: 0x003C1C6C File Offset: 0x003BFE6C
		// (set) Token: 0x0600E53E RID: 58686 RVA: 0x0007B510 File Offset: 0x00079710
		public unsafe int ThemeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomV02.NativeFieldInfoPtr_ThemeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomV02.NativeFieldInfoPtr_ThemeId)) = value;
			}
		}

		// Token: 0x1700495D RID: 18781
		// (get) Token: 0x0600E53F RID: 58687 RVA: 0x003C1C94 File Offset: 0x003BFE94
		// (set) Token: 0x0600E540 RID: 58688 RVA: 0x0007B52B File Offset: 0x0007972B
		public unsafe Dictionary<string, long> PreplacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomV02.NativeFieldInfoPtr_PreplacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryRoomV02.NativeFieldInfoPtr_PreplacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040094E7 RID: 38119
		private static readonly IntPtr NativeFieldInfoPtr_ThemeId;

		// Token: 0x040094E8 RID: 38120
		private static readonly IntPtr NativeFieldInfoPtr_PreplacedGadgets;

		// Token: 0x040094E9 RID: 38121
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094EA RID: 38122
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094EB RID: 38123
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094EC RID: 38124
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094ED RID: 38125
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_SanctuaryRoomV02_BinaryReader_0;

		// Token: 0x040094EE RID: 38126
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryRoomV02_SanctuaryRoomV02_0;

		// Token: 0x040094EF RID: 38127
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_SanctuaryRoomV01_0;

		// Token: 0x040094F0 RID: 38128
		private static readonly IntPtr NativeMethodInfoPtr_FromV01_Public_Static_SanctuaryRoomV02_SanctuaryRoomV01_0;

		// Token: 0x040094F1 RID: 38129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016F3 RID: 5875
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.SanctuaryRoomV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060184B9 RID: 99513 RVA: 0x005B57FC File Offset: 0x005B39FC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SanctuaryRoomV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr);
				SanctuaryRoomV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, "<>9");
				SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, "<>9__6_0");
				SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, "<>9__6_1");
				SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, "<>9__7_0");
				SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, "<>9__7_1");
				SanctuaryRoomV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, 100690827);
				SanctuaryRoomV02.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, 100690828);
				SanctuaryRoomV02.__c.NativeMethodInfoPtr__LoadData_b__6_1_Internal_Int64_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, 100690829);
				SanctuaryRoomV02.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, 100690830);
				SanctuaryRoomV02.__c.NativeMethodInfoPtr__WriteData_b__7_1_Internal_Void_BinaryWriter_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr, 100690831);
			}

			// Token: 0x060184BA RID: 99514 RVA: 0x005B58F0 File Offset: 0x005B3AF0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryRoomV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184BB RID: 99515 RVA: 0x005B592C File Offset: 0x005B3B2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__6_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060184BC RID: 99516 RVA: 0x005B5974 File Offset: 0x005B3B74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long _LoadData_b__6_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.__c.NativeMethodInfoPtr__LoadData_b__6_1_Internal_Int64_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060184BD RID: 99517 RVA: 0x005B59C4 File Offset: 0x005B3BC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__7_0(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184BE RID: 99518 RVA: 0x005B5A18 File Offset: 0x005B3C18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287105, XrefRangeEnd = 287106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__7_1(BinaryWriter w, long v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryRoomV02.__c.NativeMethodInfoPtr__WriteData_b__7_1_Internal_Void_BinaryWriter_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184BF RID: 99519 RVA: 0x000CCBD0 File Offset: 0x000CADD0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C6C RID: 31852
			// (get) Token: 0x060184C0 RID: 99520 RVA: 0x005B5A68 File Offset: 0x005B3C68
			// (set) Token: 0x060184C1 RID: 99521 RVA: 0x000CCBD9 File Offset: 0x000CADD9
			public unsafe static SanctuaryRoomV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C6D RID: 31853
			// (get) Token: 0x060184C2 RID: 99522 RVA: 0x005B5A90 File Offset: 0x005B3C90
			// (set) Token: 0x060184C3 RID: 99523 RVA: 0x000CCBEB File Offset: 0x000CADEB
			public unsafe static Func<BinaryReader, string> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C6E RID: 31854
			// (get) Token: 0x060184C4 RID: 99524 RVA: 0x005B5AB8 File Offset: 0x005B3CB8
			// (set) Token: 0x060184C5 RID: 99525 RVA: 0x000CCBFD File Offset: 0x000CADFD
			public unsafe static Func<BinaryReader, long> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C6F RID: 31855
			// (get) Token: 0x060184C6 RID: 99526 RVA: 0x005B5AE0 File Offset: 0x005B3CE0
			// (set) Token: 0x060184C7 RID: 99527 RVA: 0x000CCC0F File Offset: 0x000CAE0F
			public unsafe static Action<BinaryWriter, string> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C70 RID: 31856
			// (get) Token: 0x060184C8 RID: 99528 RVA: 0x005B5B08 File Offset: 0x005B3D08
			// (set) Token: 0x060184C9 RID: 99529 RVA: 0x000CCC21 File Offset: 0x000CAE21
			public unsafe static Action<BinaryWriter, long> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SanctuaryRoomV02.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB65 RID: 64357
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB66 RID: 64358
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400FB67 RID: 64359
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x0400FB68 RID: 64360
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400FB69 RID: 64361
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400FB6A RID: 64362
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB6B RID: 64363
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__6_0_Internal_String_BinaryReader_0;

			// Token: 0x0400FB6C RID: 64364
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__6_1_Internal_Int64_BinaryReader_0;

			// Token: 0x0400FB6D RID: 64365
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_0_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB6E RID: 64366
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_1_Internal_Void_BinaryWriter_Int64_0;
		}
	}
}
