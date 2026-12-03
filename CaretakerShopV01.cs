using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A74 RID: 2676
	public class CaretakerShopV01 : PersistedDataSet
	{
		// Token: 0x0600D9CC RID: 55756 RVA: 0x0039E20C File Offset: 0x0039C40C
		// Note: this type is marked as 'beforefieldinit'.
		static CaretakerShopV01()
		{
			Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "CaretakerShopV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr);
			CaretakerShopV01.NativeFieldInfoPtr_ItemsInStock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, "ItemsInStock");
			CaretakerShopV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, 100689486);
			CaretakerShopV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, 100689487);
			CaretakerShopV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, 100689488);
			CaretakerShopV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, 100689489);
			CaretakerShopV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerShopV01_CaretakerShopV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, 100689490);
			CaretakerShopV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr, 100689491);
		}

		// Token: 0x17004504 RID: 17668
		// (get) Token: 0x0600D9CD RID: 55757 RVA: 0x0039E2C8 File Offset: 0x0039C4C8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262213, XrefRangeEnd = 262215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerShopV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004505 RID: 17669
		// (get) Token: 0x0600D9CE RID: 55758 RVA: 0x0039E30C File Offset: 0x0039C50C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerShopV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D9CF RID: 55759 RVA: 0x0039E354 File Offset: 0x0039C554
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerShopV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9D0 RID: 55760 RVA: 0x0039E3A4 File Offset: 0x0039C5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262215, XrefRangeEnd = 262216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerShopV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9D1 RID: 55761 RVA: 0x0039E3F4 File Offset: 0x0039C5F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 262218, RefRangeEnd = 262220, XrefRangeStart = 262216, XrefRangeEnd = 262218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(CaretakerShopV01 expected, CaretakerShopV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerShopV01_CaretakerShopV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9D2 RID: 55762 RVA: 0x0039E43C File Offset: 0x0039C63C
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretakerShopV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerShopV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerShopV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9D3 RID: 55763 RVA: 0x000744FD File Offset: 0x000726FD
		public CaretakerShopV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004503 RID: 17667
		// (get) Token: 0x0600D9D4 RID: 55764 RVA: 0x0039E478 File Offset: 0x0039C678
		// (set) Token: 0x0600D9D5 RID: 55765 RVA: 0x00074506 File Offset: 0x00072706
		public unsafe int ItemsInStock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerShopV01.NativeFieldInfoPtr_ItemsInStock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerShopV01.NativeFieldInfoPtr_ItemsInStock)) = value;
			}
		}

		// Token: 0x04008DF3 RID: 36339
		private static readonly IntPtr NativeFieldInfoPtr_ItemsInStock;

		// Token: 0x04008DF4 RID: 36340
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DF5 RID: 36341
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DF6 RID: 36342
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DF7 RID: 36343
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DF8 RID: 36344
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerShopV01_CaretakerShopV01_0;

		// Token: 0x04008DF9 RID: 36345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
