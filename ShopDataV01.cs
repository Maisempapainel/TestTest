using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE3 RID: 2787
	public class ShopDataV01 : PersistedDataSet
	{
		// Token: 0x0600E56A RID: 58730 RVA: 0x003C2774 File Offset: 0x003C0974
		// Note: this type is marked as 'beforefieldinit'.
		static ShopDataV01()
		{
			Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ShopDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr);
			ShopDataV01.NativeFieldInfoPtr_PurchaseSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, "PurchaseSets");
			ShopDataV01.NativeFieldInfoPtr_ItemsPendingSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, "ItemsPendingSpawn");
			ShopDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, 100690861);
			ShopDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, 100690862);
			ShopDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, 100690863);
			ShopDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, 100690864);
			ShopDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopDataV01_ShopDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, 100690865);
			ShopDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, 100690866);
		}

		// Token: 0x1700496E RID: 18798
		// (get) Token: 0x0600E56B RID: 58731 RVA: 0x003C2844 File Offset: 0x003C0A44
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287512, XrefRangeEnd = 287514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700496F RID: 18799
		// (get) Token: 0x0600E56C RID: 58732 RVA: 0x003C2888 File Offset: 0x003C0A88
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E56D RID: 58733 RVA: 0x003C28D0 File Offset: 0x003C0AD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287514, XrefRangeEnd = 287537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E56E RID: 58734 RVA: 0x003C2920 File Offset: 0x003C0B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287537, XrefRangeEnd = 287555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E56F RID: 58735 RVA: 0x003C2970 File Offset: 0x003C0B70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 287575, RefRangeEnd = 287577, XrefRangeStart = 287555, XrefRangeEnd = 287575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ShopDataV01 expected, ShopDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopDataV01_ShopDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E570 RID: 58736 RVA: 0x003C29B8 File Offset: 0x003C0BB8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 287592, RefRangeEnd = 287599, XrefRangeStart = 287577, XrefRangeEnd = 287592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E571 RID: 58737 RVA: 0x0007B5EA File Offset: 0x000797EA
		public ShopDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700496C RID: 18796
		// (get) Token: 0x0600E572 RID: 58738 RVA: 0x003C29F4 File Offset: 0x003C0BF4
		// (set) Token: 0x0600E573 RID: 58739 RVA: 0x0007B5F3 File Offset: 0x000797F3
		public unsafe List<ShopPurchaseSetV01> PurchaseSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.NativeFieldInfoPtr_PurchaseSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShopPurchaseSetV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.NativeFieldInfoPtr_PurchaseSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700496D RID: 18797
		// (get) Token: 0x0600E574 RID: 58740 RVA: 0x003C2A24 File Offset: 0x003C0C24
		// (set) Token: 0x0600E575 RID: 58741 RVA: 0x0007B612 File Offset: 0x00079812
		public unsafe List<ShopDataV01.PendingSpawnItem> ItemsPendingSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.NativeFieldInfoPtr_ItemsPendingSpawn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShopDataV01.PendingSpawnItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.NativeFieldInfoPtr_ItemsPendingSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400950F RID: 38159
		private static readonly IntPtr NativeFieldInfoPtr_PurchaseSets;

		// Token: 0x04009510 RID: 38160
		private static readonly IntPtr NativeFieldInfoPtr_ItemsPendingSpawn;

		// Token: 0x04009511 RID: 38161
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009512 RID: 38162
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009513 RID: 38163
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009514 RID: 38164
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009515 RID: 38165
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopDataV01_ShopDataV01_0;

		// Token: 0x04009516 RID: 38166
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016F5 RID: 5877
		public sealed class PendingSpawnItem : ValueType
		{
			// Token: 0x060184D5 RID: 99541 RVA: 0x005B5D20 File Offset: 0x005B3F20
			// Note: this type is marked as 'beforefieldinit'.
			static PendingSpawnItem()
			{
				Il2CppClassPointerStore<ShopDataV01.PendingSpawnItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, "PendingSpawnItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataV01.PendingSpawnItem>.NativeClassPtr);
				ShopDataV01.PendingSpawnItem.NativeFieldInfoPtr_ReferenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01.PendingSpawnItem>.NativeClassPtr, "ReferenceId");
				ShopDataV01.PendingSpawnItem.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01.PendingSpawnItem>.NativeClassPtr, "Count");
			}

			// Token: 0x060184D6 RID: 99542 RVA: 0x000CCC72 File Offset: 0x000CAE72
			public PendingSpawnItem(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060184D7 RID: 99543 RVA: 0x000CCC7B File Offset: 0x000CAE7B
			public PendingSpawnItem() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV01.PendingSpawnItem>.NativeClassPtr))
			{
			}

			// Token: 0x17007C74 RID: 31860
			// (get) Token: 0x060184D8 RID: 99544 RVA: 0x005B5D74 File Offset: 0x005B3F74
			// (set) Token: 0x060184D9 RID: 99545 RVA: 0x000CCC8D File Offset: 0x000CAE8D
			public unsafe string ReferenceId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.PendingSpawnItem.NativeFieldInfoPtr_ReferenceId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.PendingSpawnItem.NativeFieldInfoPtr_ReferenceId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007C75 RID: 31861
			// (get) Token: 0x060184DA RID: 99546 RVA: 0x005B5D9C File Offset: 0x005B3F9C
			// (set) Token: 0x060184DB RID: 99547 RVA: 0x000CCCAC File Offset: 0x000CAEAC
			public unsafe int Count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.PendingSpawnItem.NativeFieldInfoPtr_Count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.PendingSpawnItem.NativeFieldInfoPtr_Count)) = value;
				}
			}

			// Token: 0x0400FB75 RID: 64373
			private static readonly IntPtr NativeFieldInfoPtr_ReferenceId;

			// Token: 0x0400FB76 RID: 64374
			private static readonly IntPtr NativeFieldInfoPtr_Count;
		}

		// Token: 0x020016F6 RID: 5878
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ShopDataV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060184DC RID: 99548 RVA: 0x005B5DC4 File Offset: 0x005B3FC4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr);
				ShopDataV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr, "<>9");
				ShopDataV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr, "<>9__7_0");
				ShopDataV01.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr, "<>9__9_0");
				ShopDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr, 100690868);
				ShopDataV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_PendingSpawnItem_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr, 100690869);
				ShopDataV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr, 100690870);
			}

			// Token: 0x060184DD RID: 99549 RVA: 0x005B5E68 File Offset: 0x005B4068
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184DE RID: 99550 RVA: 0x005B5EA4 File Offset: 0x005B40A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287411, XrefRangeEnd = 287412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShopDataV01.PendingSpawnItem _LoadData_b__7_0(BinaryReader innerReader)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerReader);
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_PendingSpawnItem_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ShopDataV01.PendingSpawnItem(pointer);
			}

			// Token: 0x060184DF RID: 99551 RVA: 0x005B5EEC File Offset: 0x005B40EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287412, XrefRangeEnd = 287413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__9_0(ShopPurchaseSetV01 a, ShopPurchaseSetV01 b, string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184E0 RID: 99552 RVA: 0x000CCCC7 File Offset: 0x000CAEC7
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C76 RID: 31862
			// (get) Token: 0x060184E1 RID: 99553 RVA: 0x005B5F54 File Offset: 0x005B4154
			// (set) Token: 0x060184E2 RID: 99554 RVA: 0x000CCCD0 File Offset: 0x000CAED0
			public unsafe static ShopDataV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopDataV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C77 RID: 31863
			// (get) Token: 0x060184E3 RID: 99555 RVA: 0x005B5F7C File Offset: 0x005B417C
			// (set) Token: 0x060184E4 RID: 99556 RVA: 0x000CCCE2 File Offset: 0x000CAEE2
			public unsafe static Func<BinaryReader, ShopDataV01.PendingSpawnItem> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ShopDataV01.PendingSpawnItem>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C78 RID: 31864
			// (get) Token: 0x060184E5 RID: 99557 RVA: 0x005B5FA4 File Offset: 0x005B41A4
			// (set) Token: 0x060184E6 RID: 99558 RVA: 0x000CCCF4 File Offset: 0x000CAEF4
			public unsafe static Action<ShopPurchaseSetV01, ShopPurchaseSetV01, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopDataV01.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ShopPurchaseSetV01, ShopPurchaseSetV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopDataV01.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB77 RID: 64375
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB78 RID: 64376
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400FB79 RID: 64377
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400FB7A RID: 64378
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB7B RID: 64379
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_PendingSpawnItem_BinaryReader_0;

			// Token: 0x0400FB7C RID: 64380
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_String_0;
		}

		// Token: 0x020016F7 RID: 5879
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ShopDataV01+<>c__DisplayClass8_0")]
		public sealed class __c__DisplayClass8_0 : Object
		{
			// Token: 0x060184E7 RID: 99559 RVA: 0x005B5FCC File Offset: 0x005B41CC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<ShopDataV01.__c__DisplayClass8_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopDataV01>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopDataV01.__c__DisplayClass8_0>.NativeClassPtr);
				ShopDataV01.__c__DisplayClass8_0.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopDataV01.__c__DisplayClass8_0>.NativeClassPtr, "writer");
				ShopDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01.__c__DisplayClass8_0>.NativeClassPtr, 100690871);
				ShopDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__WriteData_b__0_Internal_Void_PendingSpawnItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopDataV01.__c__DisplayClass8_0>.NativeClassPtr, 100690872);
			}

			// Token: 0x060184E8 RID: 99560 RVA: 0x005B6034 File Offset: 0x005B4234
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopDataV01.__c__DisplayClass8_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184E9 RID: 99561 RVA: 0x005B6070 File Offset: 0x005B4270
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287413, XrefRangeEnd = 287512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__0(ShopDataV01.PendingSpawnItem item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__WriteData_b__0_Internal_Void_PendingSpawnItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184EA RID: 99562 RVA: 0x000CCD06 File Offset: 0x000CAF06
			public __c__DisplayClass8_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C79 RID: 31865
			// (get) Token: 0x060184EB RID: 99563 RVA: 0x005B60B8 File Offset: 0x005B42B8
			// (set) Token: 0x060184EC RID: 99564 RVA: 0x000CCD0F File Offset: 0x000CAF0F
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.__c__DisplayClass8_0.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopDataV01.__c__DisplayClass8_0.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB7D RID: 64381
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400FB7E RID: 64382
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB7F RID: 64383
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__0_Internal_Void_PendingSpawnItem_0;
		}
	}
}
