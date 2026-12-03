using System;
using System.Runtime.InteropServices;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D41 RID: 3393
	public class ShopDataModel : Object
	{
		// Token: 0x06011851 RID: 71761 RVA: 0x0046CBFC File Offset: 0x0046ADFC
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataModel()
		{
			Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ShopDataModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr);
			ShopDataModel.NativeFieldInfoPtr__shopPurchasesByCategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, "_shopPurchasesByCategory");
			ShopDataModel.NativeFieldInfoPtr__itemsPendingSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, "_itemsPendingSpawn");
			ShopDataModel.NativeMethodInfoPtr_get_ItemsPendingSpawnPerSource_Public_get_IReadOnlyDictionary_2_String_Queue_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697813);
			ShopDataModel.NativeMethodInfoPtr_TryGetItemsPendingSpawn_Public_Boolean_String_byref_IReadOnlyCollection_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697814);
			ShopDataModel.NativeMethodInfoPtr_TrackItemPurchase_Public_Void_byref_ShopDataCategoryInfo_byref_ShopDataItemInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697815);
			ShopDataModel.NativeMethodInfoPtr_GetCountPurchased_Public_Int32_byref_ShopDataCategoryInfo_byref_ShopDataItemInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697816);
			ShopDataModel.NativeMethodInfoPtr_GetCountPurchasedByCategory_Public_Int32_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697817);
			ShopDataModel.NativeMethodInfoPtr_GetOrCreateQueueForSource_Private_Queue_1_IdentifiableType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697818);
			ShopDataModel.NativeMethodInfoPtr_QueueToSpawnItem_Public_IReadOnlyCollection_1_IdentifiableType_String_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697819);
			ShopDataModel.NativeMethodInfoPtr_DequeuePendingSpawnItem_Public_IdentifiableType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697820);
			ShopDataModel.NativeMethodInfoPtr_LoadFrom_Public_Void_ShopDataV02_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697821);
			ShopDataModel.NativeMethodInfoPtr_SaveTo_Public_Void_ShopDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697822);
			ShopDataModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, 100697823);
		}

		// Token: 0x17005A6D RID: 23149
		// (get) Token: 0x06011852 RID: 71762 RVA: 0x0046CD30 File Offset: 0x0046AF30
		public unsafe IReadOnlyDictionary<string, Queue<IdentifiableType>> ItemsPendingSpawnPerSource
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_get_ItemsPendingSpawnPerSource_Public_get_IReadOnlyDictionary_2_String_Queue_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, Queue<IdentifiableType>>>(intPtr3) : null;
			}
		}

		// Token: 0x06011853 RID: 71763 RVA: 0x0046CD70 File Offset: 0x0046AF70
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 351586, RefRangeEnd = 351591, XrefRangeStart = 351582, XrefRangeEnd = 351586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetItemsPendingSpawn(string sourceId, out IReadOnlyCollection<IdentifiableType> collection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceId);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_TryGetItemsPendingSpawn_Public_Boolean_String_byref_IReadOnlyCollection_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			collection = ((intPtr4 == 0) ? null : new IReadOnlyCollection<IdentifiableType>(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06011854 RID: 71764 RVA: 0x0046CDE0 File Offset: 0x0046AFE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351635, RefRangeEnd = 351636, XrefRangeStart = 351591, XrefRangeEnd = 351635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackItemPurchase([In] ref ShopDataCategoryInfo categoryInfo, [In] ref ShopDataItemInfo item, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(categoryInfo));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_TrackItemPurchase_Public_Void_byref_ShopDataCategoryInfo_byref_ShopDataItemInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011855 RID: 71765 RVA: 0x0046CE50 File Offset: 0x0046B050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351636, XrefRangeEnd = 351656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCountPurchased([In] ref ShopDataCategoryInfo categoryInfo, [In] ref ShopDataItemInfo item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(categoryInfo));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_GetCountPurchased_Public_Int32_byref_ShopDataCategoryInfo_byref_ShopDataItemInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011856 RID: 71766 RVA: 0x0046CEBC File Offset: 0x0046B0BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351659, RefRangeEnd = 351661, XrefRangeStart = 351656, XrefRangeEnd = 351659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCountPurchasedByCategory([In] ref string categoryAssetGuid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(categoryAssetGuid);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_GetCountPurchasedByCategory_Public_Int32_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			categoryAssetGuid = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06011857 RID: 71767 RVA: 0x0046CF18 File Offset: 0x0046B118
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351673, RefRangeEnd = 351675, XrefRangeStart = 351661, XrefRangeEnd = 351673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Queue<IdentifiableType> GetOrCreateQueueForSource(string sourceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_GetOrCreateQueueForSource_Private_Queue_1_IdentifiableType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06011858 RID: 71768 RVA: 0x0046CF68 File Offset: 0x0046B168
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351679, RefRangeEnd = 351680, XrefRangeStart = 351675, XrefRangeEnd = 351679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyCollection<IdentifiableType> QueueToSpawnItem(string sourceId, IdentifiableType item, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_QueueToSpawnItem_Public_IReadOnlyCollection_1_IdentifiableType_String_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyCollection<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06011859 RID: 71769 RVA: 0x0046CFD8 File Offset: 0x0046B1D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351686, RefRangeEnd = 351687, XrefRangeStart = 351680, XrefRangeEnd = 351686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType DequeuePendingSpawnItem(string sourceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_DequeuePendingSpawnItem_Public_IdentifiableType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x0601185A RID: 71770 RVA: 0x0046D028 File Offset: 0x0046B228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351794, RefRangeEnd = 351795, XrefRangeStart = 351687, XrefRangeEnd = 351794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFrom(ShopDataV02 source, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_LoadFrom_Public_Void_ShopDataV02_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601185B RID: 71771 RVA: 0x0046D07C File Offset: 0x0046B27C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351931, RefRangeEnd = 351932, XrefRangeStart = 351795, XrefRangeEnd = 351931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTo(ShopDataV02 dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr_SaveTo_Public_Void_ShopDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601185C RID: 71772 RVA: 0x0046D0C0 File Offset: 0x0046B2C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351947, RefRangeEnd = 351948, XrefRangeStart = 351932, XrefRangeEnd = 351947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601185D RID: 71773 RVA: 0x00095EF1 File Offset: 0x000940F1
		public ShopDataModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A6B RID: 23147
		// (get) Token: 0x0601185E RID: 71774 RVA: 0x0046D0FC File Offset: 0x0046B2FC
		// (set) Token: 0x0601185F RID: 71775 RVA: 0x00095EFA File Offset: 0x000940FA
		public unsafe Dictionary<string, ShopDataPurchaseSet> _shopPurchasesByCategory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataModel.NativeFieldInfoPtr__shopPurchasesByCategory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ShopDataPurchaseSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataModel.NativeFieldInfoPtr__shopPurchasesByCategory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A6C RID: 23148
		// (get) Token: 0x06011860 RID: 71776 RVA: 0x0046D12C File Offset: 0x0046B32C
		// (set) Token: 0x06011861 RID: 71777 RVA: 0x00095F19 File Offset: 0x00094119
		public unsafe Dictionary<string, Queue<IdentifiableType>> _itemsPendingSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataModel.NativeFieldInfoPtr__itemsPendingSpawn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Queue<IdentifiableType>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataModel.NativeFieldInfoPtr__itemsPendingSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B61E RID: 46622
		private static readonly IntPtr NativeFieldInfoPtr__shopPurchasesByCategory;

		// Token: 0x0400B61F RID: 46623
		private static readonly IntPtr NativeFieldInfoPtr__itemsPendingSpawn;

		// Token: 0x0400B620 RID: 46624
		private static readonly IntPtr NativeMethodInfoPtr_get_ItemsPendingSpawnPerSource_Public_get_IReadOnlyDictionary_2_String_Queue_1_IdentifiableType_0;

		// Token: 0x0400B621 RID: 46625
		private static readonly IntPtr NativeMethodInfoPtr_TryGetItemsPendingSpawn_Public_Boolean_String_byref_IReadOnlyCollection_1_IdentifiableType_0;

		// Token: 0x0400B622 RID: 46626
		private static readonly IntPtr NativeMethodInfoPtr_TrackItemPurchase_Public_Void_byref_ShopDataCategoryInfo_byref_ShopDataItemInfo_Int32_0;

		// Token: 0x0400B623 RID: 46627
		private static readonly IntPtr NativeMethodInfoPtr_GetCountPurchased_Public_Int32_byref_ShopDataCategoryInfo_byref_ShopDataItemInfo_0;

		// Token: 0x0400B624 RID: 46628
		private static readonly IntPtr NativeMethodInfoPtr_GetCountPurchasedByCategory_Public_Int32_byref_String_0;

		// Token: 0x0400B625 RID: 46629
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateQueueForSource_Private_Queue_1_IdentifiableType_String_0;

		// Token: 0x0400B626 RID: 46630
		private static readonly IntPtr NativeMethodInfoPtr_QueueToSpawnItem_Public_IReadOnlyCollection_1_IdentifiableType_String_IdentifiableType_Int32_0;

		// Token: 0x0400B627 RID: 46631
		private static readonly IntPtr NativeMethodInfoPtr_DequeuePendingSpawnItem_Public_IdentifiableType_String_0;

		// Token: 0x0400B628 RID: 46632
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_ShopDataV02_ILoadReferenceTranslation_0;

		// Token: 0x0400B629 RID: 46633
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_ShopDataV02_0;

		// Token: 0x0400B62A RID: 46634
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018A2 RID: 6306
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ShopDataModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019CC0 RID: 105664 RVA: 0x005FF21C File Offset: 0x005FD41C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr);
				ShopDataModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr, "<>9");
				ShopDataModel.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr, "<>9__12_0");
				ShopDataModel.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr, "<>9__12_1");
				ShopDataModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr, 100697825);
				ShopDataModel.__c.NativeMethodInfoPtr__SaveTo_b__12_0_Internal_ShopPurchaseSetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr, 100697826);
				ShopDataModel.__c.NativeMethodInfoPtr__SaveTo_b__12_1_Internal_IdentifiableType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr, 100697827);
			}

			// Token: 0x06019CC1 RID: 105665 RVA: 0x005FF2C0 File Offset: 0x005FD4C0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CC2 RID: 105666 RVA: 0x005FF2FC File Offset: 0x005FD4FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351578, XrefRangeEnd = 351582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShopPurchaseSetV01 _SaveTo_b__12_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.__c.NativeMethodInfoPtr__SaveTo_b__12_0_Internal_ShopPurchaseSetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopPurchaseSetV01>(intPtr3) : null;
			}

			// Token: 0x06019CC3 RID: 105667 RVA: 0x005FF33C File Offset: 0x005FD53C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableType _SaveTo_b__12_1(IdentifiableType item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataModel.__c.NativeMethodInfoPtr__SaveTo_b__12_1_Internal_IdentifiableType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x06019CC4 RID: 105668 RVA: 0x000D7725 File Offset: 0x000D5925
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008342 RID: 33602
			// (get) Token: 0x06019CC5 RID: 105669 RVA: 0x005FF38C File Offset: 0x005FD58C
			// (set) Token: 0x06019CC6 RID: 105670 RVA: 0x000D772E File Offset: 0x000D592E
			public unsafe static ShopDataModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008343 RID: 33603
			// (get) Token: 0x06019CC7 RID: 105671 RVA: 0x005FF3B4 File Offset: 0x005FD5B4
			// (set) Token: 0x06019CC8 RID: 105672 RVA: 0x000D7740 File Offset: 0x000D5940
			public unsafe static Func<ShopPurchaseSetV01> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataModel.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ShopPurchaseSetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataModel.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008344 RID: 33604
			// (get) Token: 0x06019CC9 RID: 105673 RVA: 0x005FF3DC File Offset: 0x005FD5DC
			// (set) Token: 0x06019CCA RID: 105674 RVA: 0x000D7752 File Offset: 0x000D5952
			public unsafe static Func<IdentifiableType, IdentifiableType> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataModel.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IdentifiableType, IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataModel.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A5B RID: 68187
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A5C RID: 68188
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x04010A5D RID: 68189
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x04010A5E RID: 68190
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A5F RID: 68191
			private static readonly IntPtr NativeMethodInfoPtr__SaveTo_b__12_0_Internal_ShopPurchaseSetV01_0;

			// Token: 0x04010A60 RID: 68192
			private static readonly IntPtr NativeMethodInfoPtr__SaveTo_b__12_1_Internal_IdentifiableType_IdentifiableType_0;
		}
	}
}
