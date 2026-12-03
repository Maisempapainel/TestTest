using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000447 RID: 1095
	public class SpawnOptionConfig : ScriptableObject
	{
		// Token: 0x06005EF5 RID: 24309 RVA: 0x0020C43C File Offset: 0x0020A63C
		// Note: this type is marked as 'beforefieldinit'.
		static SpawnOptionConfig()
		{
			Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "SpawnOptionConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr);
			SpawnOptionConfig.NativeFieldInfoPtr__minActorSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "_minActorSpawns");
			SpawnOptionConfig.NativeFieldInfoPtr__maxActorSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "_maxActorSpawns");
			SpawnOptionConfig.NativeFieldInfoPtr__spawnOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "_spawnOptions");
			SpawnOptionConfig.NativeFieldInfoPtr__newbuckRewardOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "_newbuckRewardOptions");
			SpawnOptionConfig.NativeFieldInfoPtr__noNewbuckRewardSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "_noNewbuckRewardSpawn");
			SpawnOptionConfig.NativeFieldInfoPtr__eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "_eventDirector");
			SpawnOptionConfig.NativeMethodInfoPtr_GetActorRewards_Public_IEnumerable_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, 100675555);
			SpawnOptionConfig.NativeMethodInfoPtr_GetNewbuckReward_Public_NewbuckRewardSpawn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, 100675556);
			SpawnOptionConfig.NativeMethodInfoPtr_GetWeightedPicks_Private_IEnumerable_1_T_Dictionary_2_T_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, 100675557);
			SpawnOptionConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, 100675558);
			SpawnOptionConfig.NativeMethodInfoPtr__GetActorRewards_b__8_0_Private_Boolean_SpawnOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, 100675559);
		}

		// Token: 0x06005EF6 RID: 24310 RVA: 0x0020C548 File Offset: 0x0020A748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141252, XrefRangeEnd = 141258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IdentifiableType> GetActorRewards()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NativeMethodInfoPtr_GetActorRewards_Public_IEnumerable_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06005EF7 RID: 24311 RVA: 0x0020C588 File Offset: 0x0020A788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141295, RefRangeEnd = 141296, XrefRangeStart = 141258, XrefRangeEnd = 141295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NewbuckRewardSpawn GetNewbuckReward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NativeMethodInfoPtr_GetNewbuckReward_Public_NewbuckRewardSpawn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewbuckRewardSpawn>(intPtr3) : null;
		}

		// Token: 0x06005EF8 RID: 24312 RVA: 0x0020C5C8 File Offset: 0x0020A7C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 84743, RefRangeEnd = 84746, XrefRangeStart = 84743, XrefRangeEnd = 84746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<T> GetWeightedPicks<T>(Dictionary<T, float> weightedValues, int numSpawns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(weightedValues);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numSpawns;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.MethodInfoStoreGeneric_GetWeightedPicks_Private_IEnumerable_1_T_Dictionary_2_T_Single_Int32_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x06005EF9 RID: 24313 RVA: 0x0020C628 File Offset: 0x0020A828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141296, XrefRangeEnd = 141311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpawnOptionConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EFA RID: 24314 RVA: 0x0020C664 File Offset: 0x0020A864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141311, XrefRangeEnd = 141312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _GetActorRewards_b__8_0(SpawnOptionConfig.SpawnOption o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NativeMethodInfoPtr__GetActorRewards_b__8_0_Private_Boolean_SpawnOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x00033B0D File Offset: 0x00031D0D
		public SpawnOptionConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E76 RID: 7798
		// (get) Token: 0x06005EFC RID: 24316 RVA: 0x0020C6B4 File Offset: 0x0020A8B4
		// (set) Token: 0x06005EFD RID: 24317 RVA: 0x00033B16 File Offset: 0x00031D16
		public unsafe int _minActorSpawns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__minActorSpawns);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__minActorSpawns)) = value;
			}
		}

		// Token: 0x17001E77 RID: 7799
		// (get) Token: 0x06005EFE RID: 24318 RVA: 0x0020C6DC File Offset: 0x0020A8DC
		// (set) Token: 0x06005EFF RID: 24319 RVA: 0x00033B31 File Offset: 0x00031D31
		public unsafe int _maxActorSpawns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__maxActorSpawns);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__maxActorSpawns)) = value;
			}
		}

		// Token: 0x17001E78 RID: 7800
		// (get) Token: 0x06005F00 RID: 24320 RVA: 0x0020C704 File Offset: 0x0020A904
		// (set) Token: 0x06005F01 RID: 24321 RVA: 0x00033B4C File Offset: 0x00031D4C
		public unsafe List<SpawnOptionConfig.SpawnOption> _spawnOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__spawnOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SpawnOptionConfig.SpawnOption>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__spawnOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E79 RID: 7801
		// (get) Token: 0x06005F02 RID: 24322 RVA: 0x0020C734 File Offset: 0x0020A934
		// (set) Token: 0x06005F03 RID: 24323 RVA: 0x00033B6B File Offset: 0x00031D6B
		public unsafe List<SpawnOptionConfig.NewbuckRewardOption> _newbuckRewardOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__newbuckRewardOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SpawnOptionConfig.NewbuckRewardOption>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__newbuckRewardOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E7A RID: 7802
		// (get) Token: 0x06005F04 RID: 24324 RVA: 0x0020C764 File Offset: 0x0020A964
		// (set) Token: 0x06005F05 RID: 24325 RVA: 0x00033B8A File Offset: 0x00031D8A
		public unsafe NewbuckRewardSpawn _noNewbuckRewardSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__noNewbuckRewardSpawn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NewbuckRewardSpawn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__noNewbuckRewardSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E7B RID: 7803
		// (get) Token: 0x06005F06 RID: 24326 RVA: 0x0020C794 File Offset: 0x0020A994
		// (set) Token: 0x06005F07 RID: 24327 RVA: 0x00033BA9 File Offset: 0x00031DA9
		public unsafe EventDirector _eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NativeFieldInfoPtr__eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E14 RID: 15892
		private static readonly IntPtr NativeFieldInfoPtr__minActorSpawns;

		// Token: 0x04003E15 RID: 15893
		private static readonly IntPtr NativeFieldInfoPtr__maxActorSpawns;

		// Token: 0x04003E16 RID: 15894
		private static readonly IntPtr NativeFieldInfoPtr__spawnOptions;

		// Token: 0x04003E17 RID: 15895
		private static readonly IntPtr NativeFieldInfoPtr__newbuckRewardOptions;

		// Token: 0x04003E18 RID: 15896
		private static readonly IntPtr NativeFieldInfoPtr__noNewbuckRewardSpawn;

		// Token: 0x04003E19 RID: 15897
		private static readonly IntPtr NativeFieldInfoPtr__eventDirector;

		// Token: 0x04003E1A RID: 15898
		private static readonly IntPtr NativeMethodInfoPtr_GetActorRewards_Public_IEnumerable_1_IdentifiableType_0;

		// Token: 0x04003E1B RID: 15899
		private static readonly IntPtr NativeMethodInfoPtr_GetNewbuckReward_Public_NewbuckRewardSpawn_0;

		// Token: 0x04003E1C RID: 15900
		private static readonly IntPtr NativeMethodInfoPtr_GetWeightedPicks_Private_IEnumerable_1_T_Dictionary_2_T_Single_Int32_0;

		// Token: 0x04003E1D RID: 15901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003E1E RID: 15902
		private static readonly IntPtr NativeMethodInfoPtr__GetActorRewards_b__8_0_Private_Boolean_SpawnOption_0;

		// Token: 0x02001363 RID: 4963
		[Serializable]
		public class SpawnOption : Il2CppSystem.Object
		{
			// Token: 0x060164D1 RID: 91345 RVA: 0x005562E0 File Offset: 0x005544E0
			// Note: this type is marked as 'beforefieldinit'.
			static SpawnOption()
			{
				Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "SpawnOption");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr);
				SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, "_weight");
				SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__identifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, "_identifiableType");
				SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__conditions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, "_conditions");
				SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr_get_Weight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, 100675560);
				SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr_get_IdentifiableType_Public_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, 100675561);
				SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr_IsAvailable_Public_Boolean_EventDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, 100675562);
				SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr, 100675563);
			}

			// Token: 0x170073A7 RID: 29607
			// (get) Token: 0x060164D2 RID: 91346 RVA: 0x00556398 File Offset: 0x00554598
			public unsafe float Weight
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr_get_Weight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170073A8 RID: 29608
			// (get) Token: 0x060164D3 RID: 91347 RVA: 0x005563D4 File Offset: 0x005545D4
			public unsafe IdentifiableType IdentifiableType
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr_get_IdentifiableType_Public_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
				}
			}

			// Token: 0x060164D4 RID: 91348 RVA: 0x00556414 File Offset: 0x00554614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141151, XrefRangeEnd = 141152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsAvailable(EventDirector director)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr_IsAvailable_Public_Boolean_EventDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060164D5 RID: 91349 RVA: 0x00556464 File Offset: 0x00554664
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141152, XrefRangeEnd = 141158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpawnOption() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOptionConfig.SpawnOption>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.SpawnOption.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164D6 RID: 91350 RVA: 0x000BD83C File Offset: 0x000BBA3C
			public SpawnOption(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073A4 RID: 29604
			// (get) Token: 0x060164D7 RID: 91351 RVA: 0x005564A0 File Offset: 0x005546A0
			// (set) Token: 0x060164D8 RID: 91352 RVA: 0x000BD845 File Offset: 0x000BBA45
			public unsafe float _weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__weight)) = value;
				}
			}

			// Token: 0x170073A5 RID: 29605
			// (get) Token: 0x060164D9 RID: 91353 RVA: 0x005564C8 File Offset: 0x005546C8
			// (set) Token: 0x060164DA RID: 91354 RVA: 0x000BD860 File Offset: 0x000BBA60
			public unsafe IdentifiableType _identifiableType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__identifiableType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__identifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073A6 RID: 29606
			// (get) Token: 0x060164DB RID: 91355 RVA: 0x005564F8 File Offset: 0x005546F8
			// (set) Token: 0x060164DC RID: 91356 RVA: 0x000BD87F File Offset: 0x000BBA7F
			public unsafe CompositeQueryComponent _conditions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__conditions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompositeQueryComponent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.SpawnOption.NativeFieldInfoPtr__conditions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E830 RID: 59440
			private static readonly IntPtr NativeFieldInfoPtr__weight;

			// Token: 0x0400E831 RID: 59441
			private static readonly IntPtr NativeFieldInfoPtr__identifiableType;

			// Token: 0x0400E832 RID: 59442
			private static readonly IntPtr NativeFieldInfoPtr__conditions;

			// Token: 0x0400E833 RID: 59443
			private static readonly IntPtr NativeMethodInfoPtr_get_Weight_Public_get_Single_0;

			// Token: 0x0400E834 RID: 59444
			private static readonly IntPtr NativeMethodInfoPtr_get_IdentifiableType_Public_get_IdentifiableType_0;

			// Token: 0x0400E835 RID: 59445
			private static readonly IntPtr NativeMethodInfoPtr_IsAvailable_Public_Boolean_EventDirector_0;

			// Token: 0x0400E836 RID: 59446
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001364 RID: 4964
		[Serializable]
		public class NewbuckRewardOption : Il2CppSystem.Object
		{
			// Token: 0x060164DD RID: 91357 RVA: 0x00556528 File Offset: 0x00554728
			// Note: this type is marked as 'beforefieldinit'.
			static NewbuckRewardOption()
			{
				Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "NewbuckRewardOption");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr);
				SpawnOptionConfig.NewbuckRewardOption.NativeFieldInfoPtr__weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr, "_weight");
				SpawnOptionConfig.NewbuckRewardOption.NativeFieldInfoPtr__rewardSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr, "_rewardSpawn");
				SpawnOptionConfig.NewbuckRewardOption.NativeMethodInfoPtr_get_Weight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr, 100675564);
				SpawnOptionConfig.NewbuckRewardOption.NativeMethodInfoPtr_get_RewardSpawn_Public_get_NewbuckRewardSpawn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr, 100675565);
				SpawnOptionConfig.NewbuckRewardOption.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr, 100675566);
			}

			// Token: 0x170073AB RID: 29611
			// (get) Token: 0x060164DE RID: 91358 RVA: 0x005565B8 File Offset: 0x005547B8
			public unsafe float Weight
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NewbuckRewardOption.NativeMethodInfoPtr_get_Weight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170073AC RID: 29612
			// (get) Token: 0x060164DF RID: 91359 RVA: 0x005565F4 File Offset: 0x005547F4
			public unsafe NewbuckRewardSpawn RewardSpawn
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NewbuckRewardOption.NativeMethodInfoPtr_get_RewardSpawn_Public_get_NewbuckRewardSpawn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewbuckRewardSpawn>(intPtr3) : null;
				}
			}

			// Token: 0x060164E0 RID: 91360 RVA: 0x00556634 File Offset: 0x00554834
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NewbuckRewardOption() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOptionConfig.NewbuckRewardOption>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.NewbuckRewardOption.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164E1 RID: 91361 RVA: 0x000BD89E File Offset: 0x000BBA9E
			public NewbuckRewardOption(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073A9 RID: 29609
			// (get) Token: 0x060164E2 RID: 91362 RVA: 0x00556670 File Offset: 0x00554870
			// (set) Token: 0x060164E3 RID: 91363 RVA: 0x000BD8A7 File Offset: 0x000BBAA7
			public unsafe float _weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NewbuckRewardOption.NativeFieldInfoPtr__weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NewbuckRewardOption.NativeFieldInfoPtr__weight)) = value;
				}
			}

			// Token: 0x170073AA RID: 29610
			// (get) Token: 0x060164E4 RID: 91364 RVA: 0x00556698 File Offset: 0x00554898
			// (set) Token: 0x060164E5 RID: 91365 RVA: 0x000BD8C2 File Offset: 0x000BBAC2
			public unsafe NewbuckRewardSpawn _rewardSpawn
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NewbuckRewardOption.NativeFieldInfoPtr__rewardSpawn);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NewbuckRewardSpawn>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig.NewbuckRewardOption.NativeFieldInfoPtr__rewardSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E837 RID: 59447
			private static readonly IntPtr NativeFieldInfoPtr__weight;

			// Token: 0x0400E838 RID: 59448
			private static readonly IntPtr NativeFieldInfoPtr__rewardSpawn;

			// Token: 0x0400E839 RID: 59449
			private static readonly IntPtr NativeMethodInfoPtr_get_Weight_Public_get_Single_0;

			// Token: 0x0400E83A RID: 59450
			private static readonly IntPtr NativeMethodInfoPtr_get_RewardSpawn_Public_get_NewbuckRewardSpawn_0;

			// Token: 0x0400E83B RID: 59451
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001365 RID: 4965
		[ObfuscatedName("MonomiPark.SlimeRancher.World.SpawnOptionConfig+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060164E6 RID: 91366 RVA: 0x005566C8 File Offset: 0x005548C8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr);
				SpawnOptionConfig.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, "<>9");
				SpawnOptionConfig.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, "<>9__8_1");
				SpawnOptionConfig.__c.NativeFieldInfoPtr___9__8_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, "<>9__8_2");
				SpawnOptionConfig.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, "<>9__9_0");
				SpawnOptionConfig.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, "<>9__9_1");
				SpawnOptionConfig.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, 100675568);
				SpawnOptionConfig.__c.NativeMethodInfoPtr__GetActorRewards_b__8_1_Internal_SpawnOption_SpawnOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, 100675569);
				SpawnOptionConfig.__c.NativeMethodInfoPtr__GetActorRewards_b__8_2_Internal_Single_SpawnOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, 100675570);
				SpawnOptionConfig.__c.NativeMethodInfoPtr__GetNewbuckReward_b__9_0_Internal_NewbuckRewardOption_NewbuckRewardOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, 100675571);
				SpawnOptionConfig.__c.NativeMethodInfoPtr__GetNewbuckReward_b__9_1_Internal_Single_NewbuckRewardOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr, 100675572);
			}

			// Token: 0x060164E7 RID: 91367 RVA: 0x005567BC File Offset: 0x005549BC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOptionConfig.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164E8 RID: 91368 RVA: 0x005567F8 File Offset: 0x005549F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpawnOptionConfig.SpawnOption _GetActorRewards_b__8_1(SpawnOptionConfig.SpawnOption o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.__c.NativeMethodInfoPtr__GetActorRewards_b__8_1_Internal_SpawnOption_SpawnOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpawnOptionConfig.SpawnOption>(intPtr3) : null;
			}

			// Token: 0x060164E9 RID: 91369 RVA: 0x00556848 File Offset: 0x00554A48
			[CallerCount(0)]
			public unsafe float _GetActorRewards_b__8_2(SpawnOptionConfig.SpawnOption o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.__c.NativeMethodInfoPtr__GetActorRewards_b__8_2_Internal_Single_SpawnOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060164EA RID: 91370 RVA: 0x00556898 File Offset: 0x00554A98
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpawnOptionConfig.NewbuckRewardOption _GetNewbuckReward_b__9_0(SpawnOptionConfig.NewbuckRewardOption o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.__c.NativeMethodInfoPtr__GetNewbuckReward_b__9_0_Internal_NewbuckRewardOption_NewbuckRewardOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpawnOptionConfig.NewbuckRewardOption>(intPtr3) : null;
			}

			// Token: 0x060164EB RID: 91371 RVA: 0x005568E8 File Offset: 0x00554AE8
			[CallerCount(0)]
			public unsafe float _GetNewbuckReward_b__9_1(SpawnOptionConfig.NewbuckRewardOption o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig.__c.NativeMethodInfoPtr__GetNewbuckReward_b__9_1_Internal_Single_NewbuckRewardOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060164EC RID: 91372 RVA: 0x000BD8E1 File Offset: 0x000BBAE1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073AD RID: 29613
			// (get) Token: 0x060164ED RID: 91373 RVA: 0x00556938 File Offset: 0x00554B38
			// (set) Token: 0x060164EE RID: 91374 RVA: 0x000BD8EA File Offset: 0x000BBAEA
			public unsafe static SpawnOptionConfig.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpawnOptionConfig.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073AE RID: 29614
			// (get) Token: 0x060164EF RID: 91375 RVA: 0x00556960 File Offset: 0x00554B60
			// (set) Token: 0x060164F0 RID: 91376 RVA: 0x000BD8FC File Offset: 0x000BBAFC
			public unsafe static Func<SpawnOptionConfig.SpawnOption, SpawnOptionConfig.SpawnOption> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SpawnOptionConfig.SpawnOption, SpawnOptionConfig.SpawnOption>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073AF RID: 29615
			// (get) Token: 0x060164F1 RID: 91377 RVA: 0x00556988 File Offset: 0x00554B88
			// (set) Token: 0x060164F2 RID: 91378 RVA: 0x000BD90E File Offset: 0x000BBB0E
			public unsafe static Func<SpawnOptionConfig.SpawnOption, float> __9__8_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__8_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SpawnOptionConfig.SpawnOption, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__8_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073B0 RID: 29616
			// (get) Token: 0x060164F3 RID: 91379 RVA: 0x005569B0 File Offset: 0x00554BB0
			// (set) Token: 0x060164F4 RID: 91380 RVA: 0x000BD920 File Offset: 0x000BBB20
			public unsafe static Func<SpawnOptionConfig.NewbuckRewardOption, SpawnOptionConfig.NewbuckRewardOption> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SpawnOptionConfig.NewbuckRewardOption, SpawnOptionConfig.NewbuckRewardOption>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073B1 RID: 29617
			// (get) Token: 0x060164F5 RID: 91381 RVA: 0x005569D8 File Offset: 0x00554BD8
			// (set) Token: 0x060164F6 RID: 91382 RVA: 0x000BD932 File Offset: 0x000BBB32
			public unsafe static Func<SpawnOptionConfig.NewbuckRewardOption, float> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SpawnOptionConfig.NewbuckRewardOption, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SpawnOptionConfig.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E83C RID: 59452
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E83D RID: 59453
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x0400E83E RID: 59454
			private static readonly IntPtr NativeFieldInfoPtr___9__8_2;

			// Token: 0x0400E83F RID: 59455
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400E840 RID: 59456
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x0400E841 RID: 59457
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E842 RID: 59458
			private static readonly IntPtr NativeMethodInfoPtr__GetActorRewards_b__8_1_Internal_SpawnOption_SpawnOption_0;

			// Token: 0x0400E843 RID: 59459
			private static readonly IntPtr NativeMethodInfoPtr__GetActorRewards_b__8_2_Internal_Single_SpawnOption_0;

			// Token: 0x0400E844 RID: 59460
			private static readonly IntPtr NativeMethodInfoPtr__GetNewbuckReward_b__9_0_Internal_NewbuckRewardOption_NewbuckRewardOption_0;

			// Token: 0x0400E845 RID: 59461
			private static readonly IntPtr NativeMethodInfoPtr__GetNewbuckReward_b__9_1_Internal_Single_NewbuckRewardOption_0;
		}

		// Token: 0x02001366 RID: 4966
		[ObfuscatedName("MonomiPark.SlimeRancher.World.SpawnOptionConfig+<GetActorRewards>d__8")]
		public sealed class _GetActorRewards_d__8 : Il2CppSystem.Object
		{
			// Token: 0x060164F7 RID: 91383 RVA: 0x00556A00 File Offset: 0x00554C00
			// Note: this type is marked as 'beforefieldinit'.
			static _GetActorRewards_d__8()
			{
				Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "<GetActorRewards>d__8");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr);
				SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, "<>1__state");
				SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, "<>2__current");
				SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, "<>l__initialThreadId");
				SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, "<>4__this");
				SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, "<>7__wrap1");
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675573);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675574);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675575);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675576);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_IdentifiableType__get_Current_Private_Virtual_Final_New_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675577);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675578);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675579);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675580);
				SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr, 100675581);
			}

			// Token: 0x060164F8 RID: 91384 RVA: 0x00556B44 File Offset: 0x00554D44
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetActorRewards_d__8(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOptionConfig._GetActorRewards_d__8>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164F9 RID: 91385 RVA: 0x00556B8C File Offset: 0x00554D8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141158, XrefRangeEnd = 141163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164FA RID: 91386 RVA: 0x00556BC0 File Offset: 0x00554DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141163, XrefRangeEnd = 141235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060164FB RID: 91387 RVA: 0x00556BFC File Offset: 0x00554DFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141235, XrefRangeEnd = 141238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170073B7 RID: 29623
			// (get) Token: 0x060164FC RID: 91388 RVA: 0x00556C30 File Offset: 0x00554E30
			public unsafe IdentifiableType Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_IdentifiableType__get_Current_Private_Virtual_Final_New_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
				}
			}

			// Token: 0x060164FD RID: 91389 RVA: 0x00556C70 File Offset: 0x00554E70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141238, XrefRangeEnd = 141243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170073B8 RID: 29624
			// (get) Token: 0x060164FE RID: 91390 RVA: 0x00556CA4 File Offset: 0x00554EA4
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060164FF RID: 91391 RVA: 0x00556CE4 File Offset: 0x00554EE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141243, XrefRangeEnd = 141245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<IdentifiableType> System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<IdentifiableType>>(intPtr3) : null;
			}

			// Token: 0x06016500 RID: 91392 RVA: 0x00556D24 File Offset: 0x00554F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetActorRewards_d__8.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06016501 RID: 91393 RVA: 0x000BD944 File Offset: 0x000BBB44
			public _GetActorRewards_d__8(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073B2 RID: 29618
			// (get) Token: 0x06016502 RID: 91394 RVA: 0x00556D64 File Offset: 0x00554F64
			// (set) Token: 0x06016503 RID: 91395 RVA: 0x000BD94D File Offset: 0x000BBB4D
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170073B3 RID: 29619
			// (get) Token: 0x06016504 RID: 91396 RVA: 0x00556D8C File Offset: 0x00554F8C
			// (set) Token: 0x06016505 RID: 91397 RVA: 0x000BD968 File Offset: 0x000BBB68
			public unsafe IdentifiableType __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073B4 RID: 29620
			// (get) Token: 0x06016506 RID: 91398 RVA: 0x00556DBC File Offset: 0x00554FBC
			// (set) Token: 0x06016507 RID: 91399 RVA: 0x000BD987 File Offset: 0x000BBB87
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170073B5 RID: 29621
			// (get) Token: 0x06016508 RID: 91400 RVA: 0x00556DE4 File Offset: 0x00554FE4
			// (set) Token: 0x06016509 RID: 91401 RVA: 0x000BD9A2 File Offset: 0x000BBBA2
			public unsafe SpawnOptionConfig __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpawnOptionConfig>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073B6 RID: 29622
			// (get) Token: 0x0601650A RID: 91402 RVA: 0x00556E14 File Offset: 0x00555014
			// (set) Token: 0x0601650B RID: 91403 RVA: 0x000BD9C1 File Offset: 0x000BBBC1
			public unsafe IEnumerator<SpawnOptionConfig.SpawnOption> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<SpawnOptionConfig.SpawnOption>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetActorRewards_d__8.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E846 RID: 59462
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E847 RID: 59463
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E848 RID: 59464
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0400E849 RID: 59465
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400E84A RID: 59466
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400E84B RID: 59467
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E84C RID: 59468
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E84D RID: 59469
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E84E RID: 59470
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400E84F RID: 59471
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_IdentifiableType__get_Current_Private_Virtual_Final_New_get_IdentifiableType_0;

			// Token: 0x0400E850 RID: 59472
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E851 RID: 59473
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E852 RID: 59474
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_IdentifiableType__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_IdentifiableType_0;

			// Token: 0x0400E853 RID: 59475
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02001367 RID: 4967
		[ObfuscatedName("MonomiPark.SlimeRancher.World.SpawnOptionConfig+<GetWeightedPicks>d__10`1")]
		public sealed class _GetWeightedPicks_d__10<T> : Il2CppSystem.Object
		{
			// Token: 0x0601650C RID: 91404 RVA: 0x00556E44 File Offset: 0x00555044
			// Note: this type is marked as 'beforefieldinit'.
			static _GetWeightedPicks_d__10()
			{
				Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr, "<GetWeightedPicks>d__10`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "<>1__state");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "<>2__current");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "<>l__initialThreadId");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr_weightedValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "weightedValues");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___3__weightedValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "<>3__weightedValues");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr_numSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "numSpawns");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___3__numSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "<>3__numSpawns");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr__ii_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, "<ii>5__2");
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675582);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675583);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675584);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675585);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675586);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675587);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675588);
				SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr, 100675589);
			}

			// Token: 0x0601650D RID: 91405 RVA: 0x00556FEC File Offset: 0x005551EC
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetWeightedPicks_d__10(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnOptionConfig._GetWeightedPicks_d__10<T>>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601650E RID: 91406 RVA: 0x00557034 File Offset: 0x00555234
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601650F RID: 91407 RVA: 0x00557068 File Offset: 0x00555268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141245, XrefRangeEnd = 141252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170073C1 RID: 29633
			// (get) Token: 0x06016510 RID: 91408 RVA: 0x005570A4 File Offset: 0x005552A4
			public unsafe T Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06016511 RID: 91409 RVA: 0x005570E0 File Offset: 0x005552E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170073C2 RID: 29634
			// (get) Token: 0x06016512 RID: 91410 RVA: 0x00557114 File Offset: 0x00555314
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06016513 RID: 91411 RVA: 0x00557154 File Offset: 0x00555354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
			}

			// Token: 0x06016514 RID: 91412 RVA: 0x00557194 File Offset: 0x00555394
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06016515 RID: 91413 RVA: 0x000BD9E0 File Offset: 0x000BBBE0
			public _GetWeightedPicks_d__10(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073B9 RID: 29625
			// (get) Token: 0x06016516 RID: 91414 RVA: 0x005571D4 File Offset: 0x005553D4
			// (set) Token: 0x06016517 RID: 91415 RVA: 0x000BD9E9 File Offset: 0x000BBBE9
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170073BA RID: 29626
			// (get) Token: 0x06016518 RID: 91416 RVA: 0x005571FC File Offset: 0x005553FC
			// (set) Token: 0x06016519 RID: 91417 RVA: 0x00557224 File Offset: 0x00555424
			public unsafe T __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___2__current);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___2__current);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x170073BB RID: 29627
			// (get) Token: 0x0601651A RID: 91418 RVA: 0x005572CC File Offset: 0x005554CC
			// (set) Token: 0x0601651B RID: 91419 RVA: 0x000BDA04 File Offset: 0x000BBC04
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170073BC RID: 29628
			// (get) Token: 0x0601651C RID: 91420 RVA: 0x005572F4 File Offset: 0x005554F4
			// (set) Token: 0x0601651D RID: 91421 RVA: 0x000BDA1F File Offset: 0x000BBC1F
			public unsafe Dictionary<T, float> weightedValues
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr_weightedValues);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<T, float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr_weightedValues), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073BD RID: 29629
			// (get) Token: 0x0601651E RID: 91422 RVA: 0x00557324 File Offset: 0x00555524
			// (set) Token: 0x0601651F RID: 91423 RVA: 0x000BDA3E File Offset: 0x000BBC3E
			public unsafe Dictionary<T, float> __3__weightedValues
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___3__weightedValues);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<T, float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___3__weightedValues), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073BE RID: 29630
			// (get) Token: 0x06016520 RID: 91424 RVA: 0x00557354 File Offset: 0x00555554
			// (set) Token: 0x06016521 RID: 91425 RVA: 0x000BDA5D File Offset: 0x000BBC5D
			public unsafe int numSpawns
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr_numSpawns);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr_numSpawns)) = value;
				}
			}

			// Token: 0x170073BF RID: 29631
			// (get) Token: 0x06016522 RID: 91426 RVA: 0x0055737C File Offset: 0x0055557C
			// (set) Token: 0x06016523 RID: 91427 RVA: 0x000BDA78 File Offset: 0x000BBC78
			public unsafe int __3__numSpawns
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___3__numSpawns);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr___3__numSpawns)) = value;
				}
			}

			// Token: 0x170073C0 RID: 29632
			// (get) Token: 0x06016524 RID: 91428 RVA: 0x005573A4 File Offset: 0x005555A4
			// (set) Token: 0x06016525 RID: 91429 RVA: 0x000BDA93 File Offset: 0x000BBC93
			public unsafe int _ii_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr__ii_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnOptionConfig._GetWeightedPicks_d__10<T>.NativeFieldInfoPtr__ii_5__2)) = value;
				}
			}

			// Token: 0x0400E854 RID: 59476
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E855 RID: 59477
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E856 RID: 59478
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0400E857 RID: 59479
			private static readonly IntPtr NativeFieldInfoPtr_weightedValues;

			// Token: 0x0400E858 RID: 59480
			private static readonly IntPtr NativeFieldInfoPtr___3__weightedValues;

			// Token: 0x0400E859 RID: 59481
			private static readonly IntPtr NativeFieldInfoPtr_numSpawns;

			// Token: 0x0400E85A RID: 59482
			private static readonly IntPtr NativeFieldInfoPtr___3__numSpawns;

			// Token: 0x0400E85B RID: 59483
			private static readonly IntPtr NativeFieldInfoPtr__ii_5__2;

			// Token: 0x0400E85C RID: 59484
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E85D RID: 59485
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E85E RID: 59486
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E85F RID: 59487
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0;

			// Token: 0x0400E860 RID: 59488
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E861 RID: 59489
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E862 RID: 59490
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

			// Token: 0x0400E863 RID: 59491
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02001368 RID: 4968
		private sealed class MethodInfoStoreGeneric_GetWeightedPicks_Private_IEnumerable_1_T_Dictionary_2_T_Single_Int32_0<T>
		{
			// Token: 0x0400E864 RID: 59492
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SpawnOptionConfig.NativeMethodInfoPtr_GetWeightedPicks_Private_IEnumerable_1_T_Dictionary_2_T_Single_Int32_0, Il2CppClassPointerStore<SpawnOptionConfig>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}
	}
}
