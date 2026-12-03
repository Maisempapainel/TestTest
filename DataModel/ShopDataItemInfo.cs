using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D3E RID: 3390
	public sealed class ShopDataItemInfo : ValueType
	{
		// Token: 0x06011825 RID: 71717 RVA: 0x0046C220 File Offset: 0x0046A420
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataItemInfo()
		{
			Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ShopDataItemInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr);
			ShopDataItemInfo.NativeFieldInfoPtr_UniqueId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr, "UniqueId");
			ShopDataItemInfo.NativeFieldInfoPtr_UnlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr, "UnlockType");
			ShopDataItemInfo.NativeMethodInfoPtr__ctor_Private_Void_byref_ShopItemId_AcquireGadgetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr, 100697784);
			ShopDataItemInfo.NativeMethodInfoPtr_FromUniqueIdExplicit_Public_Static_ShopDataItemInfo_byref_ShopItemId_AcquireGadgetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr, 100697785);
		}

		// Token: 0x06011826 RID: 71718 RVA: 0x0046C2A0 File Offset: 0x0046A4A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351421, XrefRangeEnd = 351422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataItemInfo([In] ref ShopItemId uniqueId, AcquireGadgetType unlockType) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(uniqueId));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unlockType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataItemInfo.NativeMethodInfoPtr__ctor_Private_Void_byref_ShopItemId_AcquireGadgetType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011827 RID: 71719 RVA: 0x0046C304 File Offset: 0x0046A504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351423, RefRangeEnd = 351424, XrefRangeStart = 351422, XrefRangeEnd = 351423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ShopDataItemInfo FromUniqueIdExplicit([In] ref ShopItemId uniqueId, AcquireGadgetType unlockType)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(uniqueId));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unlockType;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ShopDataItemInfo.NativeMethodInfoPtr_FromUniqueIdExplicit_Public_Static_ShopDataItemInfo_byref_ShopItemId_AcquireGadgetType_0, 0, (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new ShopDataItemInfo(pointer);
		}

		// Token: 0x06011828 RID: 71720 RVA: 0x00095DBE File Offset: 0x00093FBE
		public ShopDataItemInfo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06011829 RID: 71721 RVA: 0x00095DC7 File Offset: 0x00093FC7
		public ShopDataItemInfo() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataItemInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17005A5D RID: 23133
		// (get) Token: 0x0601182A RID: 71722 RVA: 0x0046C354 File Offset: 0x0046A554
		// (set) Token: 0x0601182B RID: 71723 RVA: 0x00095DD9 File Offset: 0x00093FD9
		public ShopItemId UniqueId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataItemInfo.NativeFieldInfoPtr_UniqueId);
				return new ShopItemId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataItemInfo.NativeFieldInfoPtr_UniqueId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005A5E RID: 23134
		// (get) Token: 0x0601182C RID: 71724 RVA: 0x0046C384 File Offset: 0x0046A584
		// (set) Token: 0x0601182D RID: 71725 RVA: 0x00095E07 File Offset: 0x00094007
		public unsafe AcquireGadgetType UnlockType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataItemInfo.NativeFieldInfoPtr_UnlockType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataItemInfo.NativeFieldInfoPtr_UnlockType)) = value;
			}
		}

		// Token: 0x0400B601 RID: 46593
		private static readonly IntPtr NativeFieldInfoPtr_UniqueId;

		// Token: 0x0400B602 RID: 46594
		private static readonly IntPtr NativeFieldInfoPtr_UnlockType;

		// Token: 0x0400B603 RID: 46595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_byref_ShopItemId_AcquireGadgetType_0;

		// Token: 0x0400B604 RID: 46596
		private static readonly IntPtr NativeMethodInfoPtr_FromUniqueIdExplicit_Public_Static_ShopDataItemInfo_byref_ShopItemId_AcquireGadgetType_0;
	}
}
