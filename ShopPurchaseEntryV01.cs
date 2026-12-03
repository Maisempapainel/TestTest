using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE5 RID: 2789
	public class ShopPurchaseEntryV01 : PersistedDataSet
	{
		// Token: 0x0600E585 RID: 58757 RVA: 0x003C2E50 File Offset: 0x003C1050
		// Note: this type is marked as 'beforefieldinit'.
		static ShopPurchaseEntryV01()
		{
			Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ShopPurchaseEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr);
			ShopPurchaseEntryV01.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, "Count");
			ShopPurchaseEntryV01.NativeFieldInfoPtr_UnlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, "UnlockType");
			ShopPurchaseEntryV01.NativeFieldInfoPtr_UniqueItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, "UniqueItemId");
			ShopPurchaseEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690885);
			ShopPurchaseEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690886);
			ShopPurchaseEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690887);
			ShopPurchaseEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690888);
			ShopPurchaseEntryV01.NativeMethodInfoPtr_Load_Public_Static_ShopPurchaseEntryV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690889);
			ShopPurchaseEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopPurchaseEntryV01_ShopPurchaseEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690890);
			ShopPurchaseEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr, 100690891);
		}

		// Token: 0x17004977 RID: 18807
		// (get) Token: 0x0600E586 RID: 58758 RVA: 0x003C2F48 File Offset: 0x003C1148
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287723, XrefRangeEnd = 287725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004978 RID: 18808
		// (get) Token: 0x0600E587 RID: 58759 RVA: 0x003C2F8C File Offset: 0x003C118C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E588 RID: 58760 RVA: 0x003C2FD4 File Offset: 0x003C11D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287725, XrefRangeEnd = 287752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E589 RID: 58761 RVA: 0x003C3024 File Offset: 0x003C1224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287752, XrefRangeEnd = 287753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E58A RID: 58762 RVA: 0x003C3074 File Offset: 0x003C1274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287753, XrefRangeEnd = 287758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ShopPurchaseEntryV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseEntryV01.NativeMethodInfoPtr_Load_Public_Static_ShopPurchaseEntryV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopPurchaseEntryV01>(intPtr3) : null;
		}

		// Token: 0x0600E58B RID: 58763 RVA: 0x003C30B8 File Offset: 0x003C12B8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ShopPurchaseEntryV01 expected, ShopPurchaseEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopPurchaseEntryV01_ShopPurchaseEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E58C RID: 58764 RVA: 0x003C3100 File Offset: 0x003C1300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287759, RefRangeEnd = 287760, XrefRangeStart = 287758, XrefRangeEnd = 287759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopPurchaseEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopPurchaseEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E58D RID: 58765 RVA: 0x0007B678 File Offset: 0x00079878
		public ShopPurchaseEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004974 RID: 18804
		// (get) Token: 0x0600E58E RID: 58766 RVA: 0x003C313C File Offset: 0x003C133C
		// (set) Token: 0x0600E58F RID: 58767 RVA: 0x0007B681 File Offset: 0x00079881
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseEntryV01.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseEntryV01.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x17004975 RID: 18805
		// (get) Token: 0x0600E590 RID: 58768 RVA: 0x003C3164 File Offset: 0x003C1364
		// (set) Token: 0x0600E591 RID: 58769 RVA: 0x0007B69C File Offset: 0x0007989C
		public unsafe AcquireGadgetType UnlockType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseEntryV01.NativeFieldInfoPtr_UnlockType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseEntryV01.NativeFieldInfoPtr_UnlockType)) = value;
			}
		}

		// Token: 0x17004976 RID: 18806
		// (get) Token: 0x0600E592 RID: 58770 RVA: 0x003C318C File Offset: 0x003C138C
		// (set) Token: 0x0600E593 RID: 58771 RVA: 0x0007B6B7 File Offset: 0x000798B7
		public ShopItemId UniqueItemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseEntryV01.NativeFieldInfoPtr_UniqueItemId);
				return new ShopItemId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseEntryV01.NativeFieldInfoPtr_UniqueItemId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04009522 RID: 38178
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x04009523 RID: 38179
		private static readonly IntPtr NativeFieldInfoPtr_UnlockType;

		// Token: 0x04009524 RID: 38180
		private static readonly IntPtr NativeFieldInfoPtr_UniqueItemId;

		// Token: 0x04009525 RID: 38181
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009526 RID: 38182
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009527 RID: 38183
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009528 RID: 38184
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009529 RID: 38185
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ShopPurchaseEntryV01_BinaryReader_0;

		// Token: 0x0400952A RID: 38186
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopPurchaseEntryV01_ShopPurchaseEntryV01_0;

		// Token: 0x0400952B RID: 38187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
