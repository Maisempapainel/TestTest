using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF3 RID: 2803
	public class UpgradeComponentsV02 : VersionedPersistedDataSet<UpgradeComponentsV01>
	{
		// Token: 0x0600E669 RID: 58985 RVA: 0x003C6148 File Offset: 0x003C4348
		// Note: this type is marked as 'beforefieldinit'.
		static UpgradeComponentsV02()
		{
			Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "UpgradeComponentsV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr);
			UpgradeComponentsV02.NativeFieldInfoPtr_Components = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, "Components");
			UpgradeComponentsV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691009);
			UpgradeComponentsV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691010);
			UpgradeComponentsV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691011);
			UpgradeComponentsV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691012);
			UpgradeComponentsV02.NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentsV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691013);
			UpgradeComponentsV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UpgradeComponentsV02_UpgradeComponentsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691014);
			UpgradeComponentsV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_UpgradeComponentsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691015);
			UpgradeComponentsV02.NativeMethodInfoPtr_FixComponentQuantities_Public_Void_UpgradeComponentIndexTableV01_Dictionary_2_String_TreasurePodV01_UpgradesV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691016);
			UpgradeComponentsV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, 100691017);
		}

		// Token: 0x170049C3 RID: 18883
		// (get) Token: 0x0600E66A RID: 58986 RVA: 0x003C6240 File Offset: 0x003C4440
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288574, XrefRangeEnd = 288576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049C4 RID: 18884
		// (get) Token: 0x0600E66B RID: 58987 RVA: 0x003C6284 File Offset: 0x003C4484
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E66C RID: 58988 RVA: 0x003C62CC File Offset: 0x003C44CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288576, XrefRangeEnd = 288609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E66D RID: 58989 RVA: 0x003C631C File Offset: 0x003C451C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288609, XrefRangeEnd = 288640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E66E RID: 58990 RVA: 0x003C636C File Offset: 0x003C456C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288640, XrefRangeEnd = 288654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UpgradeComponentsV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentsV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02>(intPtr3) : null;
		}

		// Token: 0x0600E66F RID: 58991 RVA: 0x003C63B0 File Offset: 0x003C45B0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 288674, RefRangeEnd = 288686, XrefRangeStart = 288654, XrefRangeEnd = 288674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(UpgradeComponentsV02 expected, UpgradeComponentsV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UpgradeComponentsV02_UpgradeComponentsV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E670 RID: 58992 RVA: 0x003C63F8 File Offset: 0x003C45F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288686, XrefRangeEnd = 288719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(UpgradeComponentsV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_UpgradeComponentsV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E671 RID: 58993 RVA: 0x003C6448 File Offset: 0x003C4648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288946, RefRangeEnd = 288947, XrefRangeStart = 288719, XrefRangeEnd = 288946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixComponentQuantities(UpgradeComponentIndexTableV01 componentIndexTable, Dictionary<string, TreasurePodV01> treasurePods, UpgradesV01 legacyDataUpgrades)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentIndexTable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(treasurePods);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(legacyDataUpgrades);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.NativeMethodInfoPtr_FixComponentQuantities_Public_Void_UpgradeComponentIndexTableV01_Dictionary_2_String_TreasurePodV01_UpgradesV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E672 RID: 58994 RVA: 0x003C64B0 File Offset: 0x003C46B0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 288957, RefRangeEnd = 288985, XrefRangeStart = 288947, XrefRangeEnd = 288957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpgradeComponentsV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E673 RID: 58995 RVA: 0x0007BC9A File Offset: 0x00079E9A
		public UpgradeComponentsV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049C2 RID: 18882
		// (get) Token: 0x0600E674 RID: 58996 RVA: 0x003C64EC File Offset: 0x003C46EC
		// (set) Token: 0x0600E675 RID: 58997 RVA: 0x0007BCA3 File Offset: 0x00079EA3
		public unsafe Dictionary<int, int> Components
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.NativeFieldInfoPtr_Components);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.NativeFieldInfoPtr_Components), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040095B8 RID: 38328
		private static readonly IntPtr NativeFieldInfoPtr_Components;

		// Token: 0x040095B9 RID: 38329
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095BA RID: 38330
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095BB RID: 38331
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095BC RID: 38332
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095BD RID: 38333
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentsV02_BinaryReader_0;

		// Token: 0x040095BE RID: 38334
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UpgradeComponentsV02_UpgradeComponentsV02_0;

		// Token: 0x040095BF RID: 38335
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_UpgradeComponentsV01_0;

		// Token: 0x040095C0 RID: 38336
		private static readonly IntPtr NativeMethodInfoPtr_FixComponentQuantities_Public_Void_UpgradeComponentIndexTableV01_Dictionary_2_String_TreasurePodV01_UpgradesV01_0;

		// Token: 0x040095C1 RID: 38337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001700 RID: 5888
		public sealed class UpgradeMigrationData : ValueType
		{
			// Token: 0x06018537 RID: 99639 RVA: 0x005B6E08 File Offset: 0x005B5008
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeMigrationData()
			{
				Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, "UpgradeMigrationData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr);
				UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr, "UpgradeComponentReferenceID");
				UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_TreasurePodIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr, "TreasurePodIDs");
				UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr, "UpgradeDefinitionID");
				UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeLevelsCostingComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr, "UpgradeLevelsCostingComponent");
			}

			// Token: 0x06018538 RID: 99640 RVA: 0x000CCEFE File Offset: 0x000CB0FE
			public UpgradeMigrationData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06018539 RID: 99641 RVA: 0x000CCF07 File Offset: 0x000CB107
			public UpgradeMigrationData() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeComponentsV02.UpgradeMigrationData>.NativeClassPtr))
			{
			}

			// Token: 0x17007C8D RID: 31885
			// (get) Token: 0x0601853A RID: 99642 RVA: 0x005B6E84 File Offset: 0x005B5084
			// (set) Token: 0x0601853B RID: 99643 RVA: 0x000CCF19 File Offset: 0x000CB119
			public unsafe string UpgradeComponentReferenceID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeComponentReferenceID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007C8E RID: 31886
			// (get) Token: 0x0601853C RID: 99644 RVA: 0x005B6EAC File Offset: 0x005B50AC
			// (set) Token: 0x0601853D RID: 99645 RVA: 0x000CCF38 File Offset: 0x000CB138
			public unsafe List<string> TreasurePodIDs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_TreasurePodIDs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_TreasurePodIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C8F RID: 31887
			// (get) Token: 0x0601853E RID: 99646 RVA: 0x005B6EDC File Offset: 0x005B50DC
			// (set) Token: 0x0601853F RID: 99647 RVA: 0x000CCF57 File Offset: 0x000CB157
			public unsafe int UpgradeDefinitionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeDefinitionID)) = value;
				}
			}

			// Token: 0x17007C90 RID: 31888
			// (get) Token: 0x06018540 RID: 99648 RVA: 0x005B6F04 File Offset: 0x005B5104
			// (set) Token: 0x06018541 RID: 99649 RVA: 0x000CCF72 File Offset: 0x000CB172
			public unsafe List<int> UpgradeLevelsCostingComponent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeLevelsCostingComponent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV02.UpgradeMigrationData.NativeFieldInfoPtr_UpgradeLevelsCostingComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FBA7 RID: 64423
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponentReferenceID;

			// Token: 0x0400FBA8 RID: 64424
			private static readonly IntPtr NativeFieldInfoPtr_TreasurePodIDs;

			// Token: 0x0400FBA9 RID: 64425
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeDefinitionID;

			// Token: 0x0400FBAA RID: 64426
			private static readonly IntPtr NativeFieldInfoPtr_UpgradeLevelsCostingComponent;
		}

		// Token: 0x02001701 RID: 5889
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.UpgradeComponentsV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018542 RID: 99650 RVA: 0x005B6F34 File Offset: 0x005B5134
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradeComponentsV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr);
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__5_0");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__5_1");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__6_0");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__6_1");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__8_0");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__10_0");
				UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, "<>9__10_1");
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691019);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691020);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__LoadData_b__5_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691021);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691022);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__WriteData_b__6_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691023);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__8_0_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691024);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__10_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691025);
				UpgradeComponentsV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__10_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr, 100691026);
			}

			// Token: 0x06018543 RID: 99651 RVA: 0x005B70A0 File Offset: 0x005B52A0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeComponentsV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018544 RID: 99652 RVA: 0x005B70DC File Offset: 0x005B52DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__5_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018545 RID: 99653 RVA: 0x005B712C File Offset: 0x005B532C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__5_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__LoadData_b__5_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018546 RID: 99654 RVA: 0x005B717C File Offset: 0x005B537C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__6_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018547 RID: 99655 RVA: 0x005B71CC File Offset: 0x005B53CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__6_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__WriteData_b__6_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018548 RID: 99656 RVA: 0x005B721C File Offset: 0x005B541C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__8_0(int expectedValue, int actualValue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref expectedValue;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__8_0_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018549 RID: 99657 RVA: 0x005B7268 File Offset: 0x005B5468
			[CallerCount(0)]
			public unsafe int _UpgradeFrom_b__10_0(int e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__10_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601854A RID: 99658 RVA: 0x005B72B4 File Offset: 0x005B54B4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _UpgradeFrom_b__10_1(int e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__10_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601854B RID: 99659 RVA: 0x000CCF91 File Offset: 0x000CB191
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C91 RID: 31889
			// (get) Token: 0x0601854C RID: 99660 RVA: 0x005B7300 File Offset: 0x005B5500
			// (set) Token: 0x0601854D RID: 99661 RVA: 0x000CCF9A File Offset: 0x000CB19A
			public unsafe static UpgradeComponentsV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C92 RID: 31890
			// (get) Token: 0x0601854E RID: 99662 RVA: 0x005B7328 File Offset: 0x005B5528
			// (set) Token: 0x0601854F RID: 99663 RVA: 0x000CCFAC File Offset: 0x000CB1AC
			public unsafe static Func<BinaryReader, int> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C93 RID: 31891
			// (get) Token: 0x06018550 RID: 99664 RVA: 0x005B7350 File Offset: 0x005B5550
			// (set) Token: 0x06018551 RID: 99665 RVA: 0x000CCFBE File Offset: 0x000CB1BE
			public unsafe static Func<BinaryReader, int> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C94 RID: 31892
			// (get) Token: 0x06018552 RID: 99666 RVA: 0x005B7378 File Offset: 0x005B5578
			// (set) Token: 0x06018553 RID: 99667 RVA: 0x000CCFD0 File Offset: 0x000CB1D0
			public unsafe static Action<BinaryWriter, int> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C95 RID: 31893
			// (get) Token: 0x06018554 RID: 99668 RVA: 0x005B73A0 File Offset: 0x005B55A0
			// (set) Token: 0x06018555 RID: 99669 RVA: 0x000CCFE2 File Offset: 0x000CB1E2
			public unsafe static Action<BinaryWriter, int> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C96 RID: 31894
			// (get) Token: 0x06018556 RID: 99670 RVA: 0x005B73C8 File Offset: 0x005B55C8
			// (set) Token: 0x06018557 RID: 99671 RVA: 0x000CCFF4 File Offset: 0x000CB1F4
			public unsafe static Action<int, int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C97 RID: 31895
			// (get) Token: 0x06018558 RID: 99672 RVA: 0x005B73F0 File Offset: 0x005B55F0
			// (set) Token: 0x06018559 RID: 99673 RVA: 0x000CD006 File Offset: 0x000CB206
			public unsafe static Func<int, int> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C98 RID: 31896
			// (get) Token: 0x0601855A RID: 99674 RVA: 0x005B7418 File Offset: 0x005B5618
			// (set) Token: 0x0601855B RID: 99675 RVA: 0x000CD018 File Offset: 0x000CB218
			public unsafe static Func<int, int> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV02.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FBAB RID: 64427
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FBAC RID: 64428
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400FBAD RID: 64429
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x0400FBAE RID: 64430
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400FBAF RID: 64431
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x0400FBB0 RID: 64432
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400FBB1 RID: 64433
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400FBB2 RID: 64434
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0400FBB3 RID: 64435
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FBB4 RID: 64436
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FBB5 RID: 64437
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FBB6 RID: 64438
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__6_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FBB7 RID: 64439
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__6_1_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FBB8 RID: 64440
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__8_0_Internal_Void_Int32_Int32_0;

			// Token: 0x0400FBB9 RID: 64441
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__10_0_Internal_Int32_Int32_0;

			// Token: 0x0400FBBA RID: 64442
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__10_1_Internal_Int32_Int32_0;
		}
	}
}
