using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Util;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C00 RID: 3072
	public class ExplorerDroneConfig : ScriptableObject
	{
		// Token: 0x0600FA82 RID: 64130 RVA: 0x00406954 File Offset: 0x00404B54
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneConfig()
		{
			Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDroneConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr);
			ExplorerDroneConfig.NativeFieldInfoPtr__serviceRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, "_serviceRadius");
			ExplorerDroneConfig.NativeFieldInfoPtr__energyEfficiencyThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, "_energyEfficiencyThreshold");
			ExplorerDroneConfig.NativeFieldInfoPtr__defaultLootConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, "_defaultLootConfig");
			ExplorerDroneConfig.NativeFieldInfoPtr__lootTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, "_lootTable");
			ExplorerDroneConfig.NativeMethodInfoPtr_get_ServiceRadius_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, 100694028);
			ExplorerDroneConfig.NativeMethodInfoPtr_get_EnergyEfficiencyThreshold_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, 100694029);
			ExplorerDroneConfig.NativeMethodInfoPtr_get_DefaultLootConfig_Public_get_LootTableEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, 100694030);
			ExplorerDroneConfig.NativeMethodInfoPtr_get_LootTable_Public_get_IEnumerable_1_LootTableEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, 100694031);
			ExplorerDroneConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, 100694032);
		}

		// Token: 0x170050C7 RID: 20679
		// (get) Token: 0x0600FA83 RID: 64131 RVA: 0x00406A38 File Offset: 0x00404C38
		public unsafe float ServiceRadius
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneConfig.NativeMethodInfoPtr_get_ServiceRadius_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050C8 RID: 20680
		// (get) Token: 0x0600FA84 RID: 64132 RVA: 0x00406A74 File Offset: 0x00404C74
		public unsafe int EnergyEfficiencyThreshold
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneConfig.NativeMethodInfoPtr_get_EnergyEfficiencyThreshold_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050C9 RID: 20681
		// (get) Token: 0x0600FA85 RID: 64133 RVA: 0x00406AB0 File Offset: 0x00404CB0
		public unsafe ExplorerDroneConfig.LootTableEntry DefaultLootConfig
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneConfig.NativeMethodInfoPtr_get_DefaultLootConfig_Public_get_LootTableEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ExplorerDroneConfig.LootTableEntry(pointer);
			}
		}

		// Token: 0x170050CA RID: 20682
		// (get) Token: 0x0600FA86 RID: 64134 RVA: 0x00406AE8 File Offset: 0x00404CE8
		public unsafe IEnumerable<ExplorerDroneConfig.LootTableEntry> LootTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneConfig.NativeMethodInfoPtr_get_LootTable_Public_get_IEnumerable_1_LootTableEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ExplorerDroneConfig.LootTableEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x0600FA87 RID: 64135 RVA: 0x00406B28 File Offset: 0x00404D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318331, XrefRangeEnd = 318332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA88 RID: 64136 RVA: 0x000869BC File Offset: 0x00084BBC
		public ExplorerDroneConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170050C3 RID: 20675
		// (get) Token: 0x0600FA89 RID: 64137 RVA: 0x00406B64 File Offset: 0x00404D64
		// (set) Token: 0x0600FA8A RID: 64138 RVA: 0x000869C5 File Offset: 0x00084BC5
		public unsafe float _serviceRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__serviceRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__serviceRadius)) = value;
			}
		}

		// Token: 0x170050C4 RID: 20676
		// (get) Token: 0x0600FA8B RID: 64139 RVA: 0x00406B8C File Offset: 0x00404D8C
		// (set) Token: 0x0600FA8C RID: 64140 RVA: 0x000869E0 File Offset: 0x00084BE0
		public unsafe int _energyEfficiencyThreshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__energyEfficiencyThreshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__energyEfficiencyThreshold)) = value;
			}
		}

		// Token: 0x170050C5 RID: 20677
		// (get) Token: 0x0600FA8D RID: 64141 RVA: 0x00406BB4 File Offset: 0x00404DB4
		// (set) Token: 0x0600FA8E RID: 64142 RVA: 0x000869FB File Offset: 0x00084BFB
		public ExplorerDroneConfig.LootTableEntry _defaultLootConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__defaultLootConfig);
				return new ExplorerDroneConfig.LootTableEntry(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__defaultLootConfig), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170050C6 RID: 20678
		// (get) Token: 0x0600FA8F RID: 64143 RVA: 0x00406BE4 File Offset: 0x00404DE4
		// (set) Token: 0x0600FA90 RID: 64144 RVA: 0x00086A29 File Offset: 0x00084C29
		public unsafe List<ExplorerDroneConfig.LootTableEntry> _lootTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__lootTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ExplorerDroneConfig.LootTableEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.NativeFieldInfoPtr__lootTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A2AB RID: 41643
		private static readonly IntPtr NativeFieldInfoPtr__serviceRadius;

		// Token: 0x0400A2AC RID: 41644
		private static readonly IntPtr NativeFieldInfoPtr__energyEfficiencyThreshold;

		// Token: 0x0400A2AD RID: 41645
		private static readonly IntPtr NativeFieldInfoPtr__defaultLootConfig;

		// Token: 0x0400A2AE RID: 41646
		private static readonly IntPtr NativeFieldInfoPtr__lootTable;

		// Token: 0x0400A2AF RID: 41647
		private static readonly IntPtr NativeMethodInfoPtr_get_ServiceRadius_Public_get_Single_0;

		// Token: 0x0400A2B0 RID: 41648
		private static readonly IntPtr NativeMethodInfoPtr_get_EnergyEfficiencyThreshold_Public_get_Int32_0;

		// Token: 0x0400A2B1 RID: 41649
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultLootConfig_Public_get_LootTableEntry_0;

		// Token: 0x0400A2B2 RID: 41650
		private static readonly IntPtr NativeMethodInfoPtr_get_LootTable_Public_get_IEnumerable_1_LootTableEntry_0;

		// Token: 0x0400A2B3 RID: 41651
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001789 RID: 6025
		[Serializable]
		public sealed class LootTableEntry : ValueType
		{
			// Token: 0x0601934B RID: 103243 RVA: 0x005E32DC File Offset: 0x005E14DC
			// Note: this type is marked as 'beforefieldinit'.
			static LootTableEntry()
			{
				Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneConfig>.NativeClassPtr, "LootTableEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr);
				ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_Item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, "Item");
				ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, "Weight");
				ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_MaxSourcesConsidered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, "MaxSourcesConsidered");
				ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_GenerationIntervalHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, "GenerationIntervalHours");
				ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_OutputQuantity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, "OutputQuantity");
				ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_MinimumTimeFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr, "MinimumTimeFactor");
			}

			// Token: 0x0601934C RID: 103244 RVA: 0x000D2C78 File Offset: 0x000D0E78
			public LootTableEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601934D RID: 103245 RVA: 0x000D2C81 File Offset: 0x000D0E81
			public LootTableEntry() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneConfig.LootTableEntry>.NativeClassPtr))
			{
			}

			// Token: 0x170080F0 RID: 33008
			// (get) Token: 0x0601934E RID: 103246 RVA: 0x005E3380 File Offset: 0x005E1580
			// (set) Token: 0x0601934F RID: 103247 RVA: 0x000D2C93 File Offset: 0x000D0E93
			public unsafe IdentifiableType Item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_Item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_Item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080F1 RID: 33009
			// (get) Token: 0x06019350 RID: 103248 RVA: 0x005E33B0 File Offset: 0x005E15B0
			// (set) Token: 0x06019351 RID: 103249 RVA: 0x000D2CB2 File Offset: 0x000D0EB2
			public unsafe int Weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_Weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_Weight)) = value;
				}
			}

			// Token: 0x170080F2 RID: 33010
			// (get) Token: 0x06019352 RID: 103250 RVA: 0x005E33D8 File Offset: 0x005E15D8
			// (set) Token: 0x06019353 RID: 103251 RVA: 0x000D2CCD File Offset: 0x000D0ECD
			public unsafe int MaxSourcesConsidered
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_MaxSourcesConsidered);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_MaxSourcesConsidered)) = value;
				}
			}

			// Token: 0x170080F3 RID: 33011
			// (get) Token: 0x06019354 RID: 103252 RVA: 0x005E3400 File Offset: 0x005E1600
			// (set) Token: 0x06019355 RID: 103253 RVA: 0x000D2CE8 File Offset: 0x000D0EE8
			public unsafe Range GenerationIntervalHours
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_GenerationIntervalHours);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Range>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_GenerationIntervalHours), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080F4 RID: 33012
			// (get) Token: 0x06019356 RID: 103254 RVA: 0x005E3430 File Offset: 0x005E1630
			// (set) Token: 0x06019357 RID: 103255 RVA: 0x000D2D07 File Offset: 0x000D0F07
			public unsafe Il2CppMonomiPark.SlimeRancher.Util.RangeInt OutputQuantity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_OutputQuantity);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppMonomiPark.SlimeRancher.Util.RangeInt>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_OutputQuantity), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080F5 RID: 33013
			// (get) Token: 0x06019358 RID: 103256 RVA: 0x005E3460 File Offset: 0x005E1660
			// (set) Token: 0x06019359 RID: 103257 RVA: 0x000D2D26 File Offset: 0x000D0F26
			public unsafe float MinimumTimeFactor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_MinimumTimeFactor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneConfig.LootTableEntry.NativeFieldInfoPtr_MinimumTimeFactor)) = value;
				}
			}

			// Token: 0x0401048A RID: 66698
			private static readonly IntPtr NativeFieldInfoPtr_Item;

			// Token: 0x0401048B RID: 66699
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x0401048C RID: 66700
			private static readonly IntPtr NativeFieldInfoPtr_MaxSourcesConsidered;

			// Token: 0x0401048D RID: 66701
			private static readonly IntPtr NativeFieldInfoPtr_GenerationIntervalHours;

			// Token: 0x0401048E RID: 66702
			private static readonly IntPtr NativeFieldInfoPtr_OutputQuantity;

			// Token: 0x0401048F RID: 66703
			private static readonly IntPtr NativeFieldInfoPtr_MinimumTimeFactor;
		}
	}
}
