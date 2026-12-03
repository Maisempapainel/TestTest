using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D3D RID: 3389
	public sealed class ShopDataCategoryInfo : ValueType
	{
		// Token: 0x0601181D RID: 71709 RVA: 0x0046C0FC File Offset: 0x0046A2FC
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataCategoryInfo()
		{
			Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ShopDataCategoryInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr);
			ShopDataCategoryInfo.NativeFieldInfoPtr_Category = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr, "Category");
			ShopDataCategoryInfo.NativeFieldInfoPtr_Seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr, "Seed");
			ShopDataCategoryInfo.NativeMethodInfoPtr__ctor_Public_Void_IShopCategoryDescription_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr, 100697783);
		}

		// Token: 0x0601181E RID: 71710 RVA: 0x0046C168 File Offset: 0x0046A368
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 127810, RefRangeEnd = 127842, XrefRangeStart = 127810, XrefRangeEnd = 127842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataCategoryInfo(IShopCategoryDescription category, int seed) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(category);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataCategoryInfo.NativeMethodInfoPtr__ctor_Public_Void_IShopCategoryDescription_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601181F RID: 71711 RVA: 0x00095D69 File Offset: 0x00093F69
		public ShopDataCategoryInfo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06011820 RID: 71712 RVA: 0x00095D72 File Offset: 0x00093F72
		public ShopDataCategoryInfo() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataCategoryInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17005A5B RID: 23131
		// (get) Token: 0x06011821 RID: 71713 RVA: 0x0046C1C8 File Offset: 0x0046A3C8
		// (set) Token: 0x06011822 RID: 71714 RVA: 0x00095D84 File Offset: 0x00093F84
		public unsafe IShopCategoryDescription Category
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataCategoryInfo.NativeFieldInfoPtr_Category);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IShopCategoryDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataCategoryInfo.NativeFieldInfoPtr_Category), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A5C RID: 23132
		// (get) Token: 0x06011823 RID: 71715 RVA: 0x0046C1F8 File Offset: 0x0046A3F8
		// (set) Token: 0x06011824 RID: 71716 RVA: 0x00095DA3 File Offset: 0x00093FA3
		public unsafe int Seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataCategoryInfo.NativeFieldInfoPtr_Seed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataCategoryInfo.NativeFieldInfoPtr_Seed)) = value;
			}
		}

		// Token: 0x0400B5FE RID: 46590
		private static readonly IntPtr NativeFieldInfoPtr_Category;

		// Token: 0x0400B5FF RID: 46591
		private static readonly IntPtr NativeFieldInfoPtr_Seed;

		// Token: 0x0400B600 RID: 46592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IShopCategoryDescription_Int32_0;
	}
}
