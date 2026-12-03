using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Shop;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE6 RID: 2790
	public class ShopPurchaseSetV01 : PersistedDataSet
	{
		// Token: 0x0600E594 RID: 58772 RVA: 0x003C31BC File Offset: 0x003C13BC
		// Note: this type is marked as 'beforefieldinit'.
		static ShopPurchaseSetV01()
		{
			Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ShopPurchaseSetV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr);
			ShopPurchaseSetV01.NativeFieldInfoPtr_CategoryIdentifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, "CategoryIdentifier");
			ShopPurchaseSetV01.NativeFieldInfoPtr_Seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, "Seed");
			ShopPurchaseSetV01.NativeFieldInfoPtr_Purchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, "Purchases");
			ShopPurchaseSetV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690892);
			ShopPurchaseSetV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690893);
			ShopPurchaseSetV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690894);
			ShopPurchaseSetV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690895);
			ShopPurchaseSetV01.NativeMethodInfoPtr_Reset_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690896);
			ShopPurchaseSetV01.NativeMethodInfoPtr_FindEntry_Public_ShopPurchaseEntryV01_ShopItemId_AcquireGadgetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690897);
			ShopPurchaseSetV01.NativeMethodInfoPtr_Load_Public_Static_ShopPurchaseSetV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690898);
			ShopPurchaseSetV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690899);
			ShopPurchaseSetV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, 100690900);
		}

		// Token: 0x1700497C RID: 18812
		// (get) Token: 0x0600E595 RID: 58773 RVA: 0x003C32DC File Offset: 0x003C14DC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287760, XrefRangeEnd = 287762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseSetV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700497D RID: 18813
		// (get) Token: 0x0600E596 RID: 58774 RVA: 0x003C3320 File Offset: 0x003C1520
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseSetV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E597 RID: 58775 RVA: 0x003C3368 File Offset: 0x003C1568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287762, XrefRangeEnd = 287768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseSetV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E598 RID: 58776 RVA: 0x003C33B8 File Offset: 0x003C15B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287768, XrefRangeEnd = 287772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShopPurchaseSetV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E599 RID: 58777 RVA: 0x003C3408 File Offset: 0x003C1608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287772, XrefRangeEnd = 287774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset(int newSeed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newSeed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.NativeMethodInfoPtr_Reset_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E59A RID: 58778 RVA: 0x003C3448 File Offset: 0x003C1648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287774, XrefRangeEnd = 287789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopPurchaseEntryV01 FindEntry(ShopItemId itemId, AcquireGadgetType unlockType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(itemId));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unlockType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.NativeMethodInfoPtr_FindEntry_Public_ShopPurchaseEntryV01_ShopItemId_AcquireGadgetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopPurchaseEntryV01>(intPtr3) : null;
		}

		// Token: 0x0600E59B RID: 58779 RVA: 0x003C34AC File Offset: 0x003C16AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287789, XrefRangeEnd = 287803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ShopPurchaseSetV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.NativeMethodInfoPtr_Load_Public_Static_ShopPurchaseSetV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ShopPurchaseSetV01>(intPtr3) : null;
		}

		// Token: 0x0600E59C RID: 58780 RVA: 0x003C34F0 File Offset: 0x003C16F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 287823, RefRangeEnd = 287825, XrefRangeStart = 287803, XrefRangeEnd = 287823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ShopPurchaseSetV01 expected, ShopPurchaseSetV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E59D RID: 58781 RVA: 0x003C3538 File Offset: 0x003C1738
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287835, RefRangeEnd = 287836, XrefRangeStart = 287825, XrefRangeEnd = 287835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShopPurchaseSetV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E59E RID: 58782 RVA: 0x0007B6E5 File Offset: 0x000798E5
		public ShopPurchaseSetV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004979 RID: 18809
		// (get) Token: 0x0600E59F RID: 58783 RVA: 0x003C3574 File Offset: 0x003C1774
		// (set) Token: 0x0600E5A0 RID: 58784 RVA: 0x0007B6EE File Offset: 0x000798EE
		public unsafe string CategoryIdentifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.NativeFieldInfoPtr_CategoryIdentifier);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.NativeFieldInfoPtr_CategoryIdentifier), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700497A RID: 18810
		// (get) Token: 0x0600E5A1 RID: 58785 RVA: 0x003C359C File Offset: 0x003C179C
		// (set) Token: 0x0600E5A2 RID: 58786 RVA: 0x0007B70D File Offset: 0x0007990D
		public unsafe int Seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.NativeFieldInfoPtr_Seed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.NativeFieldInfoPtr_Seed)) = value;
			}
		}

		// Token: 0x1700497B RID: 18811
		// (get) Token: 0x0600E5A3 RID: 58787 RVA: 0x003C35C4 File Offset: 0x003C17C4
		// (set) Token: 0x0600E5A4 RID: 58788 RVA: 0x0007B728 File Offset: 0x00079928
		public unsafe List<ShopPurchaseEntryV01> Purchases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.NativeFieldInfoPtr_Purchases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShopPurchaseEntryV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.NativeFieldInfoPtr_Purchases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400952C RID: 38188
		private static readonly IntPtr NativeFieldInfoPtr_CategoryIdentifier;

		// Token: 0x0400952D RID: 38189
		private static readonly IntPtr NativeFieldInfoPtr_Seed;

		// Token: 0x0400952E RID: 38190
		private static readonly IntPtr NativeFieldInfoPtr_Purchases;

		// Token: 0x0400952F RID: 38191
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009530 RID: 38192
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009531 RID: 38193
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009532 RID: 38194
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009533 RID: 38195
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_Int32_0;

		// Token: 0x04009534 RID: 38196
		private static readonly IntPtr NativeMethodInfoPtr_FindEntry_Public_ShopPurchaseEntryV01_ShopItemId_AcquireGadgetType_0;

		// Token: 0x04009535 RID: 38197
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ShopPurchaseSetV01_BinaryReader_0;

		// Token: 0x04009536 RID: 38198
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ShopPurchaseSetV01_ShopPurchaseSetV01_0;

		// Token: 0x04009537 RID: 38199
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016F9 RID: 5881
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ShopPurchaseSetV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060184F5 RID: 99573 RVA: 0x005B6258 File Offset: 0x005B4458
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr);
				ShopPurchaseSetV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr, "<>9");
				ShopPurchaseSetV01.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr, "<>9__12_0");
				ShopPurchaseSetV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr, 100690902);
				ShopPurchaseSetV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_ShopPurchaseEntryV01_ShopPurchaseEntryV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr, 100690903);
			}

			// Token: 0x060184F6 RID: 99574 RVA: 0x005B62D4 File Offset: 0x005B44D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopPurchaseSetV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184F7 RID: 99575 RVA: 0x005B6310 File Offset: 0x005B4510
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_0(ShopPurchaseEntryV01 a, ShopPurchaseEntryV01 b, string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_ShopPurchaseEntryV01_ShopPurchaseEntryV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184F8 RID: 99576 RVA: 0x000CCD5B File Offset: 0x000CAF5B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C7C RID: 31868
			// (get) Token: 0x060184F9 RID: 99577 RVA: 0x005B6378 File Offset: 0x005B4578
			// (set) Token: 0x060184FA RID: 99578 RVA: 0x000CCD64 File Offset: 0x000CAF64
			public unsafe static ShopPurchaseSetV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopPurchaseSetV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShopPurchaseSetV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopPurchaseSetV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C7D RID: 31869
			// (get) Token: 0x060184FB RID: 99579 RVA: 0x005B63A0 File Offset: 0x005B45A0
			// (set) Token: 0x060184FC RID: 99580 RVA: 0x000CCD76 File Offset: 0x000CAF76
			public unsafe static Action<ShopPurchaseEntryV01, ShopPurchaseEntryV01, string> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShopPurchaseSetV01.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ShopPurchaseEntryV01, ShopPurchaseEntryV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShopPurchaseSetV01.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB84 RID: 64388
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB85 RID: 64389
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FB86 RID: 64390
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB87 RID: 64391
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_ShopPurchaseEntryV01_ShopPurchaseEntryV01_String_0;
		}

		// Token: 0x020016FA RID: 5882
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.ShopPurchaseSetV01+<>c__DisplayClass10_0")]
		public sealed class __c__DisplayClass10_0 : Object
		{
			// Token: 0x060184FD RID: 99581 RVA: 0x005B63C8 File Offset: 0x005B45C8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShopPurchaseSetV01>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr);
				ShopPurchaseSetV01.__c__DisplayClass10_0.NativeFieldInfoPtr_unlockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr, "unlockType");
				ShopPurchaseSetV01.__c__DisplayClass10_0.NativeFieldInfoPtr_itemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr, "itemId");
				ShopPurchaseSetV01.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr, 100690904);
				ShopPurchaseSetV01.__c__DisplayClass10_0.NativeMethodInfoPtr__FindEntry_b__0_Internal_Boolean_ShopPurchaseEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr, 100690905);
			}

			// Token: 0x060184FE RID: 99582 RVA: 0x005B6444 File Offset: 0x005B4644
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShopPurchaseSetV01.__c__DisplayClass10_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060184FF RID: 99583 RVA: 0x005B6480 File Offset: 0x005B4680
			[CallerCount(0)]
			public unsafe bool _FindEntry_b__0(ShopPurchaseEntryV01 entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShopPurchaseSetV01.__c__DisplayClass10_0.NativeMethodInfoPtr__FindEntry_b__0_Internal_Boolean_ShopPurchaseEntryV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018500 RID: 99584 RVA: 0x000CCD88 File Offset: 0x000CAF88
			public __c__DisplayClass10_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C7E RID: 31870
			// (get) Token: 0x06018501 RID: 99585 RVA: 0x005B64D0 File Offset: 0x005B46D0
			// (set) Token: 0x06018502 RID: 99586 RVA: 0x000CCD91 File Offset: 0x000CAF91
			public unsafe AcquireGadgetType unlockType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.__c__DisplayClass10_0.NativeFieldInfoPtr_unlockType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.__c__DisplayClass10_0.NativeFieldInfoPtr_unlockType)) = value;
				}
			}

			// Token: 0x17007C7F RID: 31871
			// (get) Token: 0x06018503 RID: 99587 RVA: 0x005B64F8 File Offset: 0x005B46F8
			// (set) Token: 0x06018504 RID: 99588 RVA: 0x000CCDAC File Offset: 0x000CAFAC
			public ShopItemId itemId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.__c__DisplayClass10_0.NativeFieldInfoPtr_itemId);
					return new ShopItemId(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShopPurchaseSetV01.__c__DisplayClass10_0.NativeFieldInfoPtr_itemId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShopItemId>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400FB88 RID: 64392
			private static readonly IntPtr NativeFieldInfoPtr_unlockType;

			// Token: 0x0400FB89 RID: 64393
			private static readonly IntPtr NativeFieldInfoPtr_itemId;

			// Token: 0x0400FB8A RID: 64394
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB8B RID: 64395
			private static readonly IntPtr NativeMethodInfoPtr__FindEntry_b__0_Internal_Boolean_ShopPurchaseEntryV01_0;
		}
	}
}
