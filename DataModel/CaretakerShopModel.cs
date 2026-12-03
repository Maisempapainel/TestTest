using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D09 RID: 3337
	public class CaretakerShopModel : Object
	{
		// Token: 0x060112AA RID: 70314 RVA: 0x004563C0 File Offset: 0x004545C0
		// Note: this type is marked as 'beforefieldinit'.
		static CaretakerShopModel()
		{
			Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "CaretakerShopModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr);
			CaretakerShopModel.NativeFieldInfoPtr__SeenItemsInStock_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr, "<SeenItemsInStock>k__BackingField");
			CaretakerShopModel.NativeMethodInfoPtr_get_SeenItemsInStock_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr, 100696865);
			CaretakerShopModel.NativeMethodInfoPtr_set_SeenItemsInStock_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr, 100696866);
			CaretakerShopModel.NativeMethodInfoPtr_LoadFrom_Public_Void_CaretakerShopV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr, 100696867);
			CaretakerShopModel.NativeMethodInfoPtr_SaveTo_Public_Void_CaretakerShopV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr, 100696868);
			CaretakerShopModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr, 100696869);
		}

		// Token: 0x170058FF RID: 22783
		// (get) Token: 0x060112AB RID: 70315 RVA: 0x00456468 File Offset: 0x00454668
		// (set) Token: 0x060112AC RID: 70316 RVA: 0x004564A4 File Offset: 0x004546A4
		public unsafe int SeenItemsInStock
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopModel.NativeMethodInfoPtr_get_SeenItemsInStock_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 80669, RefRangeEnd = 80677, XrefRangeStart = 80669, XrefRangeEnd = 80677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopModel.NativeMethodInfoPtr_set_SeenItemsInStock_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060112AD RID: 70317 RVA: 0x004564E4 File Offset: 0x004546E4
		[CallerCount(0)]
		public unsafe void LoadFrom(CaretakerShopV01 caretakerShop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(caretakerShop);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopModel.NativeMethodInfoPtr_LoadFrom_Public_Void_CaretakerShopV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112AE RID: 70318 RVA: 0x00456528 File Offset: 0x00454728
		[CallerCount(0)]
		public unsafe void SaveTo(CaretakerShopV01 caretakerShopData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(caretakerShopData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopModel.NativeMethodInfoPtr_SaveTo_Public_Void_CaretakerShopV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112AF RID: 70319 RVA: 0x0045656C File Offset: 0x0045476C
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretakerShopModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerShopModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112B0 RID: 70320 RVA: 0x000938B2 File Offset: 0x00091AB2
		public CaretakerShopModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058FE RID: 22782
		// (get) Token: 0x060112B1 RID: 70321 RVA: 0x004565A8 File Offset: 0x004547A8
		// (set) Token: 0x060112B2 RID: 70322 RVA: 0x000938BB File Offset: 0x00091ABB
		public unsafe int _SeenItemsInStock_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerShopModel.NativeFieldInfoPtr__SeenItemsInStock_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerShopModel.NativeFieldInfoPtr__SeenItemsInStock_k__BackingField)) = value;
			}
		}

		// Token: 0x0400B222 RID: 45602
		private static readonly IntPtr NativeFieldInfoPtr__SeenItemsInStock_k__BackingField;

		// Token: 0x0400B223 RID: 45603
		private static readonly IntPtr NativeMethodInfoPtr_get_SeenItemsInStock_Public_get_Int32_0;

		// Token: 0x0400B224 RID: 45604
		private static readonly IntPtr NativeMethodInfoPtr_set_SeenItemsInStock_Public_set_Void_Int32_0;

		// Token: 0x0400B225 RID: 45605
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_CaretakerShopV01_0;

		// Token: 0x0400B226 RID: 45606
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_CaretakerShopV01_0;

		// Token: 0x0400B227 RID: 45607
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
