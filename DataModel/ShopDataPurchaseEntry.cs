using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D40 RID: 3392
	public class ShopDataPurchaseEntry : Object
	{
		// Token: 0x06011841 RID: 71745 RVA: 0x0046C868 File Offset: 0x0046AA68
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataPurchaseEntry()
		{
			Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ShopDataPurchaseEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr);
			ShopDataPurchaseEntry.NativeFieldInfoPtr__uniqueId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, "_uniqueId");
			ShopDataPurchaseEntry.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, "_count");
			ShopDataPurchaseEntry.NativeFieldInfoPtr__unlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, "_unlockType");
			ShopDataPurchaseEntry.NativeMethodInfoPtr_get_UniqueId_Public_get_ShopItemId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697805);
			ShopDataPurchaseEntry.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697806);
			ShopDataPurchaseEntry.NativeMethodInfoPtr_set_Count_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697807);
			ShopDataPurchaseEntry.NativeMethodInfoPtr_get_UnlockType_Public_get_AcquireGadgetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697808);
			ShopDataPurchaseEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697809);
			ShopDataPurchaseEntry.NativeMethodInfoPtr__ctor_Public_Void_byref_ShopDataItemInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697810);
			ShopDataPurchaseEntry.NativeMethodInfoPtr_LoadFrom_Public_Void_ShopPurchaseEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697811);
			ShopDataPurchaseEntry.NativeMethodInfoPtr_SaveTo_Public_Void_ShopPurchaseEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr, 100697812);
		}

		// Token: 0x17005A68 RID: 23144
		// (get) Token: 0x06011842 RID: 71746 RVA: 0x0046C974 File Offset: 0x0046AB74
		public unsafe ShopItemId UniqueId
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr_get_UniqueId_Public_get_ShopItemId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ShopItemId(pointer);
			}
		}

		// Token: 0x17005A69 RID: 23145
		// (get) Token: 0x06011843 RID: 71747 RVA: 0x0046C9AC File Offset: 0x0046ABAC
		// (set) Token: 0x06011844 RID: 71748 RVA: 0x0046C9E8 File Offset: 0x0046ABE8
		public unsafe int Count
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 269, RefRangeEnd = 276, XrefRangeStart = 269, XrefRangeEnd = 276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 68904, RefRangeEnd = 68910, XrefRangeStart = 68904, XrefRangeEnd = 68910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr_set_Count_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17005A6A RID: 23146
		// (get) Token: 0x06011845 RID: 71749 RVA: 0x0046CA28 File Offset: 0x0046AC28
		public unsafe AcquireGadgetType UnlockType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr_get_UnlockType_Public_get_AcquireGadgetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011846 RID: 71750 RVA: 0x0046CA64 File Offset: 0x0046AC64
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataPurchaseEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011847 RID: 71751 RVA: 0x0046CAA0 File Offset: 0x0046ACA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351572, XrefRangeEnd = 351574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataPurchaseEntry([In] ref ShopDataItemInfo itemInfo) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataPurchaseEntry>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(itemInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr__ctor_Public_Void_byref_ShopDataItemInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011848 RID: 71752 RVA: 0x0046CAF4 File Offset: 0x0046ACF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351574, XrefRangeEnd = 351576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFrom(ShopPurchaseEntryV01 source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr_LoadFrom_Public_Void_ShopPurchaseEntryV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011849 RID: 71753 RVA: 0x0046CB38 File Offset: 0x0046AD38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351576, XrefRangeEnd = 351578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTo(ShopPurchaseEntryV01 dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataPurchaseEntry.NativeMethodInfoPtr_SaveTo_Public_Void_ShopPurchaseEntryV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601184A RID: 71754 RVA: 0x00095E84 File Offset: 0x00094084
		public ShopDataPurchaseEntry(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A65 RID: 23141
		// (get) Token: 0x0601184B RID: 71755 RVA: 0x0046CB7C File Offset: 0x0046AD7C
		// (set) Token: 0x0601184C RID: 71756 RVA: 0x00095E8D File Offset: 0x0009408D
		public ShopItemId _uniqueId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseEntry.NativeFieldInfoPtr__uniqueId);
				return new ShopItemId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseEntry.NativeFieldInfoPtr__uniqueId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005A66 RID: 23142
		// (get) Token: 0x0601184D RID: 71757 RVA: 0x0046CBAC File Offset: 0x0046ADAC
		// (set) Token: 0x0601184E RID: 71758 RVA: 0x00095EBB File Offset: 0x000940BB
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseEntry.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseEntry.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x17005A67 RID: 23143
		// (get) Token: 0x0601184F RID: 71759 RVA: 0x0046CBD4 File Offset: 0x0046ADD4
		// (set) Token: 0x06011850 RID: 71760 RVA: 0x00095ED6 File Offset: 0x000940D6
		public unsafe AcquireGadgetType _unlockType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseEntry.NativeFieldInfoPtr__unlockType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataPurchaseEntry.NativeFieldInfoPtr__unlockType)) = value;
			}
		}

		// Token: 0x0400B613 RID: 46611
		private static readonly IntPtr NativeFieldInfoPtr__uniqueId;

		// Token: 0x0400B614 RID: 46612
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400B615 RID: 46613
		private static readonly IntPtr NativeFieldInfoPtr__unlockType;

		// Token: 0x0400B616 RID: 46614
		private static readonly IntPtr NativeMethodInfoPtr_get_UniqueId_Public_get_ShopItemId_0;

		// Token: 0x0400B617 RID: 46615
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x0400B618 RID: 46616
		private static readonly IntPtr NativeMethodInfoPtr_set_Count_Public_set_Void_Int32_0;

		// Token: 0x0400B619 RID: 46617
		private static readonly IntPtr NativeMethodInfoPtr_get_UnlockType_Public_get_AcquireGadgetType_0;

		// Token: 0x0400B61A RID: 46618
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B61B RID: 46619
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_byref_ShopDataItemInfo_0;

		// Token: 0x0400B61C RID: 46620
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_ShopPurchaseEntryV01_0;

		// Token: 0x0400B61D RID: 46621
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_ShopPurchaseEntryV01_0;
	}
}
