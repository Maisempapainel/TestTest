using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A9E RID: 2718
	public class ItemEntryV01 : PersistedDataSet
	{
		// Token: 0x0600DE5C RID: 56924 RVA: 0x003AC7D0 File Offset: 0x003AA9D0
		// Note: this type is marked as 'beforefieldinit'.
		static ItemEntryV01()
		{
			Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ItemEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr);
			ItemEntryV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, "ID");
			ItemEntryV01.NativeFieldInfoPtr_NonIdentReward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, "NonIdentReward");
			ItemEntryV01.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, "Count");
			ItemEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, 100689893);
			ItemEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, 100689894);
			ItemEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, 100689895);
			ItemEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, 100689896);
			ItemEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, 100689897);
			ItemEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ItemEntryV01_ItemEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr, 100689898);
		}

		// Token: 0x170046C5 RID: 18117
		// (get) Token: 0x0600DE5D RID: 56925 RVA: 0x003AC8B4 File Offset: 0x003AAAB4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268832, XrefRangeEnd = 268834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ItemEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046C6 RID: 18118
		// (get) Token: 0x0600DE5E RID: 56926 RVA: 0x003AC8F8 File Offset: 0x003AAAF8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ItemEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DE5F RID: 56927 RVA: 0x003AC940 File Offset: 0x003AAB40
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ItemEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ItemEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ItemEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE60 RID: 56928 RVA: 0x003AC97C File Offset: 0x003AAB7C
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ItemEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE61 RID: 56929 RVA: 0x003AC9CC File Offset: 0x003AABCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ItemEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE62 RID: 56930 RVA: 0x003ACA1C File Offset: 0x003AAC1C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ItemEntryV01 expected, ItemEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ItemEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ItemEntryV01_ItemEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE63 RID: 56931 RVA: 0x0007719D File Offset: 0x0007539D
		public ItemEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046C2 RID: 18114
		// (get) Token: 0x0600DE64 RID: 56932 RVA: 0x003ACA64 File Offset: 0x003AAC64
		// (set) Token: 0x0600DE65 RID: 56933 RVA: 0x000771A6 File Offset: 0x000753A6
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ItemEntryV01.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ItemEntryV01.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x170046C3 RID: 18115
		// (get) Token: 0x0600DE66 RID: 56934 RVA: 0x003ACA8C File Offset: 0x003AAC8C
		// (set) Token: 0x0600DE67 RID: 56935 RVA: 0x000771C1 File Offset: 0x000753C1
		public unsafe int NonIdentReward
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ItemEntryV01.NativeFieldInfoPtr_NonIdentReward);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ItemEntryV01.NativeFieldInfoPtr_NonIdentReward)) = value;
			}
		}

		// Token: 0x170046C4 RID: 18116
		// (get) Token: 0x0600DE68 RID: 56936 RVA: 0x003ACAB4 File Offset: 0x003AACB4
		// (set) Token: 0x0600DE69 RID: 56937 RVA: 0x000771DC File Offset: 0x000753DC
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ItemEntryV01.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ItemEntryV01.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x040090C0 RID: 37056
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x040090C1 RID: 37057
		private static readonly IntPtr NativeFieldInfoPtr_NonIdentReward;

		// Token: 0x040090C2 RID: 37058
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x040090C3 RID: 37059
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040090C4 RID: 37060
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040090C5 RID: 37061
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040090C6 RID: 37062
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040090C7 RID: 37063
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040090C8 RID: 37064
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ItemEntryV01_ItemEntryV01_0;
	}
}
