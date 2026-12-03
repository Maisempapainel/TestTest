using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE4 RID: 2788
	public class ShopDataV02 : VersionedPersistedDataSet<ShopDataV01>
	{
		// Token: 0x0600E576 RID: 58742 RVA: 0x003C2A54 File Offset: 0x003C0C54
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataV02()
		{
			Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ShopDataV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr);
			ShopDataV02.NativeFieldInfoPtr_PurchaseSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, "PurchaseSets");
			ShopDataV02.NativeFieldInfoPtr_PendingItemsSpawnData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, "PendingItemsSpawnData");
			ShopDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690873);
			ShopDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690874);
			ShopDataV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690875);
			ShopDataV02.NativeMethodInfoPtr__ctor_Public_Void_ShopDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690876);
			ShopDataV02.NativeMethodInfoPtr_RemoveMissingReferenceIds_Public_Void_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690877);
			ShopDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690878);
			ShopDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690879);
			ShopDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopDataV02_ShopDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690880);
			ShopDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ShopDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, 100690881);
		}

		// Token: 0x17004972 RID: 18802
		// (get) Token: 0x0600E577 RID: 58743 RVA: 0x003C2B60 File Offset: 0x003C0D60
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287599, XrefRangeEnd = 287601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004973 RID: 18803
		// (get) Token: 0x0600E578 RID: 58744 RVA: 0x003C2BA4 File Offset: 0x003C0DA4
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E579 RID: 58745 RVA: 0x003C2BEC File Offset: 0x003C0DEC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 287616, RefRangeEnd = 287630, XrefRangeStart = 287601, XrefRangeEnd = 287616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E57A RID: 58746 RVA: 0x003C2C28 File Offset: 0x003C0E28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287645, RefRangeEnd = 287646, XrefRangeStart = 287630, XrefRangeEnd = 287645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataV02(ShopDataV01 legacy) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV02.NativeMethodInfoPtr__ctor_Public_Void_ShopDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E57B RID: 58747 RVA: 0x003C2C74 File Offset: 0x003C0E74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287648, RefRangeEnd = 287649, XrefRangeStart = 287646, XrefRangeEnd = 287648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveMissingReferenceIds(ILoadReferenceTranslation loadTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(loadTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV02.NativeMethodInfoPtr_RemoveMissingReferenceIds_Public_Void_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E57C RID: 58748 RVA: 0x003C2CB8 File Offset: 0x003C0EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287649, XrefRangeEnd = 287655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E57D RID: 58749 RVA: 0x003C2D08 File Offset: 0x003C0F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287655, XrefRangeEnd = 287660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E57E RID: 58750 RVA: 0x003C2D58 File Offset: 0x003C0F58
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 287680, RefRangeEnd = 287687, XrefRangeStart = 287660, XrefRangeEnd = 287680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ShopDataV02 expected, ShopDataV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopDataV02_ShopDataV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E57F RID: 58751 RVA: 0x003C2DA0 File Offset: 0x003C0FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287687, XrefRangeEnd = 287723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ShopDataV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ShopDataV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E580 RID: 58752 RVA: 0x0007B631 File Offset: 0x00079831
		public ShopDataV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004970 RID: 18800
		// (get) Token: 0x0600E581 RID: 58753 RVA: 0x003C2DF0 File Offset: 0x003C0FF0
		// (set) Token: 0x0600E582 RID: 58754 RVA: 0x0007B63A File Offset: 0x0007983A
		public unsafe List<ShopPurchaseSetV01> PurchaseSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV02.NativeFieldInfoPtr_PurchaseSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShopPurchaseSetV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV02.NativeFieldInfoPtr_PurchaseSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004971 RID: 18801
		// (get) Token: 0x0600E583 RID: 58755 RVA: 0x003C2E20 File Offset: 0x003C1020
		// (set) Token: 0x0600E584 RID: 58756 RVA: 0x0007B659 File Offset: 0x00079859
		public unsafe PendingItemsSpawnDataV01 PendingItemsSpawnData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV02.NativeFieldInfoPtr_PendingItemsSpawnData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PendingItemsSpawnDataV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV02.NativeFieldInfoPtr_PendingItemsSpawnData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009517 RID: 38167
		private static readonly IntPtr NativeFieldInfoPtr_PurchaseSets;

		// Token: 0x04009518 RID: 38168
		private static readonly IntPtr NativeFieldInfoPtr_PendingItemsSpawnData;

		// Token: 0x04009519 RID: 38169
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400951A RID: 38170
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400951B RID: 38171
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400951C RID: 38172
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ShopDataV01_0;

		// Token: 0x0400951D RID: 38173
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMissingReferenceIds_Public_Void_ILoadReferenceTranslation_0;

		// Token: 0x0400951E RID: 38174
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400951F RID: 38175
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009520 RID: 38176
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopDataV02_ShopDataV02_0;

		// Token: 0x04009521 RID: 38177
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ShopDataV01_0;

		// Token: 0x020016F8 RID: 5880
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ShopDataV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060184ED RID: 99565 RVA: 0x005B60E8 File Offset: 0x005B42E8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr);
				ShopDataV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr, "<>9");
				ShopDataV02.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr, "<>9__11_0");
				ShopDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr, 100690883);
				ShopDataV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__11_0_Internal_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr, 100690884);
			}

			// Token: 0x060184EE RID: 99566 RVA: 0x005B6164 File Offset: 0x005B4364
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184EF RID: 99567 RVA: 0x005B61A0 File Offset: 0x005B43A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__11_0(ShopPurchaseSetV01 a, ShopPurchaseSetV01 b, string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__11_0_Internal_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184F0 RID: 99568 RVA: 0x000CCD2E File Offset: 0x000CAF2E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C7A RID: 31866
			// (get) Token: 0x060184F1 RID: 99569 RVA: 0x005B6208 File Offset: 0x005B4408
			// (set) Token: 0x060184F2 RID: 99570 RVA: 0x000CCD37 File Offset: 0x000CAF37
			public unsafe static ShopDataV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C7B RID: 31867
			// (get) Token: 0x060184F3 RID: 99571 RVA: 0x005B6230 File Offset: 0x005B4430
			// (set) Token: 0x060184F4 RID: 99572 RVA: 0x000CCD49 File Offset: 0x000CAF49
			public unsafe static Action<ShopPurchaseSetV01, ShopPurchaseSetV01, string> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataV02.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ShopPurchaseSetV01, ShopPurchaseSetV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataV02.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB80 RID: 64384
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB81 RID: 64385
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400FB82 RID: 64386
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB83 RID: 64387
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__11_0_Internal_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_String_0;
		}
	}
}
