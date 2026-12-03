using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200042C RID: 1068
	[Serializable]
	public sealed class BossFightPhase : ValueType
	{
		// Token: 0x06005BE9 RID: 23529 RVA: 0x00203C84 File Offset: 0x00201E84
		// Note: this type is marked as 'beforefieldinit'.
		static BossFightPhase()
		{
			Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "BossFightPhase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr);
			BossFightPhase.NativeFieldInfoPtr_PhaseDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "PhaseDisplayName");
			BossFightPhase.NativeFieldInfoPtr_PointsToClearPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "PointsToClearPhase");
			BossFightPhase.NativeFieldInfoPtr_MaxGrowthCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "MaxGrowthCount");
			BossFightPhase.NativeFieldInfoPtr_GrowthSpawnInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "GrowthSpawnInterval");
			BossFightPhase.NativeFieldInfoPtr_SlimeSpawnInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "SlimeSpawnInterval");
			BossFightPhase.NativeFieldInfoPtr_SpawnWeather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "SpawnWeather");
			BossFightPhase.NativeFieldInfoPtr_WeatherSpawnInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "WeatherSpawnInterval");
			BossFightPhase.NativeFieldInfoPtr_SlimeSpawnerGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "SlimeSpawnerGroups");
			BossFightPhase.NativeFieldInfoPtr_RequiredObjectsToDestroy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "RequiredObjectsToDestroy");
			BossFightPhase.NativeFieldInfoPtr_PhaseStartEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr, "PhaseStartEvent");
		}

		// Token: 0x06005BEA RID: 23530 RVA: 0x00031DA9 File Offset: 0x0002FFA9
		public BossFightPhase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06005BEB RID: 23531 RVA: 0x00031DB2 File Offset: 0x0002FFB2
		public BossFightPhase() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossFightPhase>.NativeClassPtr))
		{
		}

		// Token: 0x17001D63 RID: 7523
		// (get) Token: 0x06005BEC RID: 23532 RVA: 0x00203D7C File Offset: 0x00201F7C
		// (set) Token: 0x06005BED RID: 23533 RVA: 0x00031DC4 File Offset: 0x0002FFC4
		public unsafe LocalizedString PhaseDisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_PhaseDisplayName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_PhaseDisplayName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D64 RID: 7524
		// (get) Token: 0x06005BEE RID: 23534 RVA: 0x00203DAC File Offset: 0x00201FAC
		// (set) Token: 0x06005BEF RID: 23535 RVA: 0x00031DE3 File Offset: 0x0002FFE3
		public unsafe int PointsToClearPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_PointsToClearPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_PointsToClearPhase)) = value;
			}
		}

		// Token: 0x17001D65 RID: 7525
		// (get) Token: 0x06005BF0 RID: 23536 RVA: 0x00203DD4 File Offset: 0x00201FD4
		// (set) Token: 0x06005BF1 RID: 23537 RVA: 0x00031DFE File Offset: 0x0002FFFE
		public unsafe int MaxGrowthCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_MaxGrowthCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_MaxGrowthCount)) = value;
			}
		}

		// Token: 0x17001D66 RID: 7526
		// (get) Token: 0x06005BF2 RID: 23538 RVA: 0x00203DFC File Offset: 0x00201FFC
		// (set) Token: 0x06005BF3 RID: 23539 RVA: 0x00031E19 File Offset: 0x00030019
		public unsafe float GrowthSpawnInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_GrowthSpawnInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_GrowthSpawnInterval)) = value;
			}
		}

		// Token: 0x17001D67 RID: 7527
		// (get) Token: 0x06005BF4 RID: 23540 RVA: 0x00203E24 File Offset: 0x00202024
		// (set) Token: 0x06005BF5 RID: 23541 RVA: 0x00031E34 File Offset: 0x00030034
		public unsafe float SlimeSpawnInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_SlimeSpawnInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_SlimeSpawnInterval)) = value;
			}
		}

		// Token: 0x17001D68 RID: 7528
		// (get) Token: 0x06005BF6 RID: 23542 RVA: 0x00203E4C File Offset: 0x0020204C
		// (set) Token: 0x06005BF7 RID: 23543 RVA: 0x00031E4F File Offset: 0x0003004F
		public unsafe bool SpawnWeather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_SpawnWeather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_SpawnWeather)) = value;
			}
		}

		// Token: 0x17001D69 RID: 7529
		// (get) Token: 0x06005BF8 RID: 23544 RVA: 0x00203E74 File Offset: 0x00202074
		// (set) Token: 0x06005BF9 RID: 23545 RVA: 0x00031E6A File Offset: 0x0003006A
		public unsafe double WeatherSpawnInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_WeatherSpawnInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_WeatherSpawnInterval)) = value;
			}
		}

		// Token: 0x17001D6A RID: 7530
		// (get) Token: 0x06005BFA RID: 23546 RVA: 0x00203E9C File Offset: 0x0020209C
		// (set) Token: 0x06005BFB RID: 23547 RVA: 0x00031E85 File Offset: 0x00030085
		public unsafe List<Transform> SlimeSpawnerGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_SlimeSpawnerGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Transform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_SlimeSpawnerGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D6B RID: 7531
		// (get) Token: 0x06005BFC RID: 23548 RVA: 0x00203ECC File Offset: 0x002020CC
		// (set) Token: 0x06005BFD RID: 23549 RVA: 0x00031EA4 File Offset: 0x000300A4
		public unsafe List<GameObject> RequiredObjectsToDestroy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_RequiredObjectsToDestroy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_RequiredObjectsToDestroy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D6C RID: 7532
		// (get) Token: 0x06005BFE RID: 23550 RVA: 0x00203EFC File Offset: 0x002020FC
		// (set) Token: 0x06005BFF RID: 23551 RVA: 0x00031EC3 File Offset: 0x000300C3
		public unsafe UnityEvent PhaseStartEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_PhaseStartEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightPhase.NativeFieldInfoPtr_PhaseStartEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003C4A RID: 15434
		private static readonly IntPtr NativeFieldInfoPtr_PhaseDisplayName;

		// Token: 0x04003C4B RID: 15435
		private static readonly IntPtr NativeFieldInfoPtr_PointsToClearPhase;

		// Token: 0x04003C4C RID: 15436
		private static readonly IntPtr NativeFieldInfoPtr_MaxGrowthCount;

		// Token: 0x04003C4D RID: 15437
		private static readonly IntPtr NativeFieldInfoPtr_GrowthSpawnInterval;

		// Token: 0x04003C4E RID: 15438
		private static readonly IntPtr NativeFieldInfoPtr_SlimeSpawnInterval;

		// Token: 0x04003C4F RID: 15439
		private static readonly IntPtr NativeFieldInfoPtr_SpawnWeather;

		// Token: 0x04003C50 RID: 15440
		private static readonly IntPtr NativeFieldInfoPtr_WeatherSpawnInterval;

		// Token: 0x04003C51 RID: 15441
		private static readonly IntPtr NativeFieldInfoPtr_SlimeSpawnerGroups;

		// Token: 0x04003C52 RID: 15442
		private static readonly IntPtr NativeFieldInfoPtr_RequiredObjectsToDestroy;

		// Token: 0x04003C53 RID: 15443
		private static readonly IntPtr NativeFieldInfoPtr_PhaseStartEvent;
	}
}
