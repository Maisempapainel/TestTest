using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D3F RID: 3391
	public class ShopDataPurchaseSet : Object
	{
		// Token: 0x0601182E RID: 71726 RVA: 0x0046C3AC File Offset: 0x0046A5AC
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataPurchaseSet()
		{
			Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ShopDataPurchaseSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr);
			ShopDataPurchaseSet.NativeFieldInfoPtr__categoryIdentifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, "_categoryIdentifier");
			ShopDataPurchaseSet.NativeFieldInfoPtr__seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, "_seed");
			ShopDataPurchaseSet.NativeFieldInfoPtr__purchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, "_purchases");
			ShopDataPurchaseSet.NativeMethodInfoPtr_get_CategoryIdentifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697786);
			ShopDataPurchaseSet.NativeMethodInfoPtr_get_Seed_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697787);
			ShopDataPurchaseSet.NativeMethodInfoPtr_get_Purchases_Public_get_List_1_ShopDataPurchaseEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697788);
			ShopDataPurchaseSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697789);
			ShopDataPurchaseSet.NativeMethodInfoPtr__ctor_Public_Void_byref_ShopDataCategoryInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697790);
			ShopDataPurchaseSet.NativeMethodInfoPtr_AddPurchase_Public_Void_byref_ShopDataItemInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697791);
			ShopDataPurchaseSet.NativeMethodInfoPtr_ClearPurchases_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697792);
			ShopDataPurchaseSet.NativeMethodInfoPtr_GetCountPurchased_Public_Int32_byref_ShopDataItemInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697793);
			ShopDataPurchaseSet.NativeMethodInfoPtr_GetCountPurchasedByCategory_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697794);
			ShopDataPurchaseSet.NativeMethodInfoPtr_LoadFrom_Public_Void_ShopPurchaseSetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697795);
			ShopDataPurchaseSet.NativeMethodInfoPtr_SaveTo_Public_Void_ShopPurchaseSetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, 100697796);
		}

		// Token: 0x17005A62 RID: 23138
		// (get) Token: 0x0601182F RID: 71727 RVA: 0x0046C4F4 File Offset: 0x0046A6F4
		public unsafe string CategoryIdentifier
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_get_CategoryIdentifier_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17005A63 RID: 23139
		// (get) Token: 0x06011830 RID: 71728 RVA: 0x0046C52C File Offset: 0x0046A72C
		public unsafe int Seed
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 269, RefRangeEnd = 276, XrefRangeStart = 269, XrefRangeEnd = 276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_get_Seed_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005A64 RID: 23140
		// (get) Token: 0x06011831 RID: 71729 RVA: 0x0046C568 File Offset: 0x0046A768
		public unsafe List<ShopDataPurchaseEntry> Purchases
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_get_Purchases_Public_get_List_1_ShopDataPurchaseEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ShopDataPurchaseEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x06011832 RID: 71730 RVA: 0x0046C5A8 File Offset: 0x0046A7A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351443, RefRangeEnd = 351444, XrefRangeStart = 351433, XrefRangeEnd = 351443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataPurchaseSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011833 RID: 71731 RVA: 0x0046C5E4 File Offset: 0x0046A7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351444, XrefRangeEnd = 351458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataPurchaseSet([In] ref ShopDataCategoryInfo category) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(category));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr__ctor_Public_Void_byref_ShopDataCategoryInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011834 RID: 71732 RVA: 0x0046C638 File Offset: 0x0046A838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351482, RefRangeEnd = 351483, XrefRangeStart = 351458, XrefRangeEnd = 351482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPurchase([In] ref ShopDataItemInfo itemInfo, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(itemInfo));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_AddPurchase_Public_Void_byref_ShopDataItemInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011835 RID: 71733 RVA: 0x0046C690 File Offset: 0x0046A890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351483, XrefRangeEnd = 351485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearPurchases(int newSeed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newSeed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_ClearPurchases_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011836 RID: 71734 RVA: 0x0046C6D0 File Offset: 0x0046A8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351485, XrefRangeEnd = 351499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCountPurchased([In] ref ShopDataItemInfo itemInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(itemInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_GetCountPurchased_Public_Int32_byref_ShopDataItemInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011837 RID: 71735 RVA: 0x0046C724 File Offset: 0x0046A924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351499, XrefRangeEnd = 351513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCountPurchasedByCategory()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_GetCountPurchasedByCategory_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011838 RID: 71736 RVA: 0x0046C760 File Offset: 0x0046A960
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351542, RefRangeEnd = 351543, XrefRangeStart = 351513, XrefRangeEnd = 351542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFrom(ShopPurchaseSetV01 source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_LoadFrom_Public_Void_ShopPurchaseSetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011839 RID: 71737 RVA: 0x0046C7A4 File Offset: 0x0046A9A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351571, RefRangeEnd = 351572, XrefRangeStart = 351543, XrefRangeEnd = 351571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTo(ShopPurchaseSetV01 dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.NativeMethodInfoPtr_SaveTo_Public_Void_ShopPurchaseSetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601183A RID: 71738 RVA: 0x00095E22 File Offset: 0x00094022
		public ShopDataPurchaseSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A5F RID: 23135
		// (get) Token: 0x0601183B RID: 71739 RVA: 0x0046C7E8 File Offset: 0x0046A9E8
		// (set) Token: 0x0601183C RID: 71740 RVA: 0x00095E2B File Offset: 0x0009402B
		public unsafe string _categoryIdentifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.NativeFieldInfoPtr__categoryIdentifier);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.NativeFieldInfoPtr__categoryIdentifier), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005A60 RID: 23136
		// (get) Token: 0x0601183D RID: 71741 RVA: 0x0046C810 File Offset: 0x0046AA10
		// (set) Token: 0x0601183E RID: 71742 RVA: 0x00095E4A File Offset: 0x0009404A
		public unsafe int _seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.NativeFieldInfoPtr__seed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.NativeFieldInfoPtr__seed)) = value;
			}
		}

		// Token: 0x17005A61 RID: 23137
		// (get) Token: 0x0601183F RID: 71743 RVA: 0x0046C838 File Offset: 0x0046AA38
		// (set) Token: 0x06011840 RID: 71744 RVA: 0x00095E65 File Offset: 0x00094065
		public unsafe List<ShopDataPurchaseEntry> _purchases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.NativeFieldInfoPtr__purchases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShopDataPurchaseEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.NativeFieldInfoPtr__purchases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B605 RID: 46597
		private static readonly IntPtr NativeFieldInfoPtr__categoryIdentifier;

		// Token: 0x0400B606 RID: 46598
		private static readonly IntPtr NativeFieldInfoPtr__seed;

		// Token: 0x0400B607 RID: 46599
		private static readonly IntPtr NativeFieldInfoPtr__purchases;

		// Token: 0x0400B608 RID: 46600
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryIdentifier_Public_get_String_0;

		// Token: 0x0400B609 RID: 46601
		private static readonly IntPtr NativeMethodInfoPtr_get_Seed_Public_get_Int32_0;

		// Token: 0x0400B60A RID: 46602
		private static readonly IntPtr NativeMethodInfoPtr_get_Purchases_Public_get_List_1_ShopDataPurchaseEntry_0;

		// Token: 0x0400B60B RID: 46603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B60C RID: 46604
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_byref_ShopDataCategoryInfo_0;

		// Token: 0x0400B60D RID: 46605
		private static readonly IntPtr NativeMethodInfoPtr_AddPurchase_Public_Void_byref_ShopDataItemInfo_Int32_0;

		// Token: 0x0400B60E RID: 46606
		private static readonly IntPtr NativeMethodInfoPtr_ClearPurchases_Public_Void_Int32_0;

		// Token: 0x0400B60F RID: 46607
		private static readonly IntPtr NativeMethodInfoPtr_GetCountPurchased_Public_Int32_byref_ShopDataItemInfo_0;

		// Token: 0x0400B610 RID: 46608
		private static readonly IntPtr NativeMethodInfoPtr_GetCountPurchasedByCategory_Public_Int32_0;

		// Token: 0x0400B611 RID: 46609
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_ShopPurchaseSetV01_0;

		// Token: 0x0400B612 RID: 46610
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_ShopPurchaseSetV01_0;

		// Token: 0x0200189F RID: 6303
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ShopDataPurchaseSet+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019CA5 RID: 105637 RVA: 0x005FED84 File Offset: 0x005FCF84
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr);
				ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr, "<>9");
				ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr, "<>9__15_0");
				ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr, "<>9__16_0");
				ShopDataPurchaseSet.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr, 100697798);
				ShopDataPurchaseSet.__c.NativeMethodInfoPtr__LoadFrom_b__15_0_Internal_ShopDataPurchaseEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr, 100697799);
				ShopDataPurchaseSet.__c.NativeMethodInfoPtr__SaveTo_b__16_0_Internal_ShopPurchaseEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr, 100697800);
			}

			// Token: 0x06019CA6 RID: 105638 RVA: 0x005FEE28 File Offset: 0x005FD028
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseSet.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CA7 RID: 105639 RVA: 0x005FEE64 File Offset: 0x005FD064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351424, XrefRangeEnd = 351428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShopDataPurchaseEntry _LoadFrom_b__15_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c.NativeMethodInfoPtr__LoadFrom_b__15_0_Internal_ShopDataPurchaseEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopDataPurchaseEntry>(intPtr3) : null;
			}

			// Token: 0x06019CA8 RID: 105640 RVA: 0x005FEEA4 File Offset: 0x005FD0A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351428, XrefRangeEnd = 351432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShopPurchaseEntryV01 _SaveTo_b__16_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c.NativeMethodInfoPtr__SaveTo_b__16_0_Internal_ShopPurchaseEntryV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopPurchaseEntryV01>(intPtr3) : null;
			}

			// Token: 0x06019CA9 RID: 105641 RVA: 0x000D7642 File Offset: 0x000D5842
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700833B RID: 33595
			// (get) Token: 0x06019CAA RID: 105642 RVA: 0x005FEEE4 File Offset: 0x005FD0E4
			// (set) Token: 0x06019CAB RID: 105643 RVA: 0x000D764B File Offset: 0x000D584B
			public unsafe static ShopDataPurchaseSet.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataPurchaseSet.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700833C RID: 33596
			// (get) Token: 0x06019CAC RID: 105644 RVA: 0x005FEF0C File Offset: 0x005FD10C
			// (set) Token: 0x06019CAD RID: 105645 RVA: 0x000D765D File Offset: 0x000D585D
			public unsafe static Func<ShopDataPurchaseEntry> __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ShopDataPurchaseEntry>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700833D RID: 33597
			// (get) Token: 0x06019CAE RID: 105646 RVA: 0x005FEF34 File Offset: 0x005FD134
			// (set) Token: 0x06019CAF RID: 105647 RVA: 0x000D766F File Offset: 0x000D586F
			public unsafe static Func<ShopPurchaseEntryV01> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ShopPurchaseEntryV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataPurchaseSet.__c.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A4D RID: 68173
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A4E RID: 68174
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x04010A4F RID: 68175
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x04010A50 RID: 68176
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A51 RID: 68177
			private static readonly IntPtr NativeMethodInfoPtr__LoadFrom_b__15_0_Internal_ShopDataPurchaseEntry_0;

			// Token: 0x04010A52 RID: 68178
			private static readonly IntPtr NativeMethodInfoPtr__SaveTo_b__16_0_Internal_ShopPurchaseEntryV01_0;
		}

		// Token: 0x020018A0 RID: 6304
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ShopDataPurchaseSet+<>c__DisplayClass11_0")]
		public sealed class __c__DisplayClass11_0 : Object
		{
			// Token: 0x06019CB0 RID: 105648 RVA: 0x005FEF5C File Offset: 0x005FD15C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass11_0()
			{
				Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr);
				ShopDataPurchaseSet.__c__DisplayClass11_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr, "id");
				ShopDataPurchaseSet.__c__DisplayClass11_0.NativeFieldInfoPtr_unlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr, "unlockType");
				ShopDataPurchaseSet.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr, 100697801);
				ShopDataPurchaseSet.__c__DisplayClass11_0.NativeMethodInfoPtr__AddPurchase_b__0_Internal_Boolean_ShopDataPurchaseEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr, 100697802);
			}

			// Token: 0x06019CB1 RID: 105649 RVA: 0x005FEFD8 File Offset: 0x005FD1D8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass11_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass11_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CB2 RID: 105650 RVA: 0x005FF014 File Offset: 0x005FD214
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351432, XrefRangeEnd = 351433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AddPurchase_b__0(ShopDataPurchaseEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c__DisplayClass11_0.NativeMethodInfoPtr__AddPurchase_b__0_Internal_Boolean_ShopDataPurchaseEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019CB3 RID: 105651 RVA: 0x000D7681 File Offset: 0x000D5881
			public __c__DisplayClass11_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700833E RID: 33598
			// (get) Token: 0x06019CB4 RID: 105652 RVA: 0x005FF064 File Offset: 0x005FD264
			// (set) Token: 0x06019CB5 RID: 105653 RVA: 0x000D768A File Offset: 0x000D588A
			public ShopItemId id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass11_0.NativeFieldInfoPtr_id);
					return new ShopItemId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass11_0.NativeFieldInfoPtr_id), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700833F RID: 33599
			// (get) Token: 0x06019CB6 RID: 105654 RVA: 0x005FF094 File Offset: 0x005FD294
			// (set) Token: 0x06019CB7 RID: 105655 RVA: 0x000D76B8 File Offset: 0x000D58B8
			public unsafe AcquireGadgetType unlockType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass11_0.NativeFieldInfoPtr_unlockType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass11_0.NativeFieldInfoPtr_unlockType)) = value;
				}
			}

			// Token: 0x04010A53 RID: 68179
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010A54 RID: 68180
			private static readonly IntPtr NativeFieldInfoPtr_unlockType;

			// Token: 0x04010A55 RID: 68181
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A56 RID: 68182
			private static readonly IntPtr NativeMethodInfoPtr__AddPurchase_b__0_Internal_Boolean_ShopDataPurchaseEntry_0;
		}

		// Token: 0x020018A1 RID: 6305
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ShopDataPurchaseSet+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Object
		{
			// Token: 0x06019CB8 RID: 105656 RVA: 0x005FF0BC File Offset: 0x005FD2BC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataPurchaseSet>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr);
				ShopDataPurchaseSet.__c__DisplayClass13_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr, "id");
				ShopDataPurchaseSet.__c__DisplayClass13_0.NativeFieldInfoPtr_unlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr, "unlockType");
				ShopDataPurchaseSet.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr, 100697803);
				ShopDataPurchaseSet.__c__DisplayClass13_0.NativeMethodInfoPtr__GetCountPurchased_b__0_Internal_Boolean_ShopDataPurchaseEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr, 100697804);
			}

			// Token: 0x06019CB9 RID: 105657 RVA: 0x005FF138 File Offset: 0x005FD338
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseSet.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CBA RID: 105658 RVA: 0x005FF174 File Offset: 0x005FD374
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetCountPurchased_b__0(ShopDataPurchaseEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseSet.__c__DisplayClass13_0.NativeMethodInfoPtr__GetCountPurchased_b__0_Internal_Boolean_ShopDataPurchaseEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019CBB RID: 105659 RVA: 0x000D76D3 File Offset: 0x000D58D3
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008340 RID: 33600
			// (get) Token: 0x06019CBC RID: 105660 RVA: 0x005FF1C4 File Offset: 0x005FD3C4
			// (set) Token: 0x06019CBD RID: 105661 RVA: 0x000D76DC File Offset: 0x000D58DC
			public ShopItemId id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass13_0.NativeFieldInfoPtr_id);
					return new ShopItemId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass13_0.NativeFieldInfoPtr_id), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17008341 RID: 33601
			// (get) Token: 0x06019CBE RID: 105662 RVA: 0x005FF1F4 File Offset: 0x005FD3F4
			// (set) Token: 0x06019CBF RID: 105663 RVA: 0x000D770A File Offset: 0x000D590A
			public unsafe AcquireGadgetType unlockType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass13_0.NativeFieldInfoPtr_unlockType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseSet.__c__DisplayClass13_0.NativeFieldInfoPtr_unlockType)) = value;
				}
			}

			// Token: 0x04010A57 RID: 68183
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010A58 RID: 68184
			private static readonly IntPtr NativeFieldInfoPtr_unlockType;

			// Token: 0x04010A59 RID: 68185
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A5A RID: 68186
			private static readonly IntPtr NativeMethodInfoPtr__GetCountPurchased_b__0_Internal_Boolean_ShopDataPurchaseEntry_0;
		}
	}
}
