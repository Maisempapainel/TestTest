using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000440 RID: 1088
	public class PeriodicActorSpawner : SRBehaviour
	{
		// Token: 0x06005E64 RID: 24164 RVA: 0x0020A9B0 File Offset: 0x00208BB0
		// Note: this type is marked as 'beforefieldinit'.
		static PeriodicActorSpawner()
		{
			Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "PeriodicActorSpawner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr);
			PeriodicActorSpawner.NativeFieldInfoPtr__spawnLoc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_spawnLoc");
			PeriodicActorSpawner.NativeFieldInfoPtr__spawnOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_spawnOptions");
			PeriodicActorSpawner.NativeFieldInfoPtr__spawnFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_spawnFX");
			PeriodicActorSpawner.NativeFieldInfoPtr__minSpawnDelayGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_minSpawnDelayGameHours");
			PeriodicActorSpawner.NativeFieldInfoPtr__maxSpawnDelayGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_maxSpawnDelayGameHours");
			PeriodicActorSpawner.NativeFieldInfoPtr__nextSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_nextSpawnTime");
			PeriodicActorSpawner.NativeFieldInfoPtr__pendingSpawnsInBurst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_pendingSpawnsInBurst");
			PeriodicActorSpawner.NativeFieldInfoPtr__currentOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_currentOption");
			PeriodicActorSpawner.NativeFieldInfoPtr__nextBurstTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "_nextBurstTime");
			PeriodicActorSpawner.NativeFieldInfoPtr_POP_FORCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "POP_FORCE");
			PeriodicActorSpawner.NativeFieldInfoPtr_POP_ROTATE_MAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "POP_ROTATE_MAX");
			PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_BURST_DELAY_GAME_HOURS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "SPAWN_BURST_DELAY_GAME_HOURS");
			PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_BLOCKED_DELAY_GAME_HOURS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "SPAWN_BLOCKED_DELAY_GAME_HOURS");
			PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_CHECK_RADIUS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "SPAWN_CHECK_RADIUS");
			PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_CHECK_LAYERMASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "SPAWN_CHECK_LAYERMASK");
			PeriodicActorSpawner.NativeMethodInfoPtr_Init_Public_Void_List_1_SpawnOption_GameObject_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675509);
			PeriodicActorSpawner.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675510);
			PeriodicActorSpawner.NativeMethodInfoPtr_IsBlockedFromSpawning_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675511);
			PeriodicActorSpawner.NativeMethodInfoPtr_UpdateNextSpawnTime_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675512);
			PeriodicActorSpawner.NativeMethodInfoPtr_QueueSpawn_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675513);
			PeriodicActorSpawner.NativeMethodInfoPtr_DoSpawn_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675514);
			PeriodicActorSpawner.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, 100675515);
		}

		// Token: 0x06005E65 RID: 24165 RVA: 0x0020AB98 File Offset: 0x00208D98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 140828, RefRangeEnd = 140830, XrefRangeStart = 140825, XrefRangeEnd = 140828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(List<PeriodicActorSpawner.SpawnOption> spawnOptions, GameObject spawnFX, float minSpawnDelayGameHours, float maxSpawnDelayGameHours)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawnOptions);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnFX);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSpawnDelayGameHours;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSpawnDelayGameHours;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr_Init_Public_Void_List_1_SpawnOption_GameObject_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E66 RID: 24166 RVA: 0x0020AC08 File Offset: 0x00208E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140830, XrefRangeEnd = 140850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E67 RID: 24167 RVA: 0x0020AC3C File Offset: 0x00208E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140850, XrefRangeEnd = 140856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBlockedFromSpawning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr_IsBlockedFromSpawning_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005E68 RID: 24168 RVA: 0x0020AC78 File Offset: 0x00208E78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 140865, RefRangeEnd = 140867, XrefRangeStart = 140856, XrefRangeEnd = 140865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateNextSpawnTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr_UpdateNextSpawnTime_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E69 RID: 24169 RVA: 0x0020ACAC File Offset: 0x00208EAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140900, RefRangeEnd = 140901, XrefRangeStart = 140867, XrefRangeEnd = 140900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueSpawn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr_QueueSpawn_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E6A RID: 24170 RVA: 0x0020ACE0 File Offset: 0x00208EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140961, RefRangeEnd = 140962, XrefRangeStart = 140901, XrefRangeEnd = 140961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoSpawn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr_DoSpawn_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E6B RID: 24171 RVA: 0x0020AD14 File Offset: 0x00208F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140962, XrefRangeEnd = 140964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PeriodicActorSpawner() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E6C RID: 24172 RVA: 0x000335D8 File Offset: 0x000317D8
		public PeriodicActorSpawner(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E45 RID: 7749
		// (get) Token: 0x06005E6D RID: 24173 RVA: 0x0020AD50 File Offset: 0x00208F50
		// (set) Token: 0x06005E6E RID: 24174 RVA: 0x000335E1 File Offset: 0x000317E1
		public unsafe Transform _spawnLoc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__spawnLoc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__spawnLoc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E46 RID: 7750
		// (get) Token: 0x06005E6F RID: 24175 RVA: 0x0020AD80 File Offset: 0x00208F80
		// (set) Token: 0x06005E70 RID: 24176 RVA: 0x00033600 File Offset: 0x00031800
		public unsafe List<PeriodicActorSpawner.SpawnOption> _spawnOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__spawnOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PeriodicActorSpawner.SpawnOption>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__spawnOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E47 RID: 7751
		// (get) Token: 0x06005E71 RID: 24177 RVA: 0x0020ADB0 File Offset: 0x00208FB0
		// (set) Token: 0x06005E72 RID: 24178 RVA: 0x0003361F File Offset: 0x0003181F
		public unsafe GameObject _spawnFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__spawnFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__spawnFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E48 RID: 7752
		// (get) Token: 0x06005E73 RID: 24179 RVA: 0x0020ADE0 File Offset: 0x00208FE0
		// (set) Token: 0x06005E74 RID: 24180 RVA: 0x0003363E File Offset: 0x0003183E
		public unsafe float _minSpawnDelayGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__minSpawnDelayGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__minSpawnDelayGameHours)) = value;
			}
		}

		// Token: 0x17001E49 RID: 7753
		// (get) Token: 0x06005E75 RID: 24181 RVA: 0x0020AE08 File Offset: 0x00209008
		// (set) Token: 0x06005E76 RID: 24182 RVA: 0x00033659 File Offset: 0x00031859
		public unsafe float _maxSpawnDelayGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__maxSpawnDelayGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__maxSpawnDelayGameHours)) = value;
			}
		}

		// Token: 0x17001E4A RID: 7754
		// (get) Token: 0x06005E77 RID: 24183 RVA: 0x0020AE30 File Offset: 0x00209030
		// (set) Token: 0x06005E78 RID: 24184 RVA: 0x00033674 File Offset: 0x00031874
		public unsafe double _nextSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__nextSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__nextSpawnTime)) = value;
			}
		}

		// Token: 0x17001E4B RID: 7755
		// (get) Token: 0x06005E79 RID: 24185 RVA: 0x0020AE58 File Offset: 0x00209058
		// (set) Token: 0x06005E7A RID: 24186 RVA: 0x0003368F File Offset: 0x0003188F
		public unsafe int _pendingSpawnsInBurst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__pendingSpawnsInBurst);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__pendingSpawnsInBurst)) = value;
			}
		}

		// Token: 0x17001E4C RID: 7756
		// (get) Token: 0x06005E7B RID: 24187 RVA: 0x0020AE80 File Offset: 0x00209080
		// (set) Token: 0x06005E7C RID: 24188 RVA: 0x000336AA File Offset: 0x000318AA
		public PeriodicActorSpawner.SpawnOption _currentOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__currentOption);
				return new PeriodicActorSpawner.SpawnOption(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__currentOption), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001E4D RID: 7757
		// (get) Token: 0x06005E7D RID: 24189 RVA: 0x0020AEB0 File Offset: 0x002090B0
		// (set) Token: 0x06005E7E RID: 24190 RVA: 0x000336D8 File Offset: 0x000318D8
		public unsafe double _nextBurstTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__nextBurstTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr__nextBurstTime)) = value;
			}
		}

		// Token: 0x17001E4E RID: 7758
		// (get) Token: 0x06005E7F RID: 24191 RVA: 0x0020AED8 File Offset: 0x002090D8
		// (set) Token: 0x06005E80 RID: 24192 RVA: 0x000336F3 File Offset: 0x000318F3
		public unsafe static float POP_FORCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.NativeFieldInfoPtr_POP_FORCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.NativeFieldInfoPtr_POP_FORCE, (void*)(&value));
			}
		}

		// Token: 0x17001E4F RID: 7759
		// (get) Token: 0x06005E81 RID: 24193 RVA: 0x0020AEF4 File Offset: 0x002090F4
		// (set) Token: 0x06005E82 RID: 24194 RVA: 0x00033701 File Offset: 0x00031901
		public unsafe static float POP_ROTATE_MAX
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.NativeFieldInfoPtr_POP_ROTATE_MAX, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.NativeFieldInfoPtr_POP_ROTATE_MAX, (void*)(&value));
			}
		}

		// Token: 0x17001E50 RID: 7760
		// (get) Token: 0x06005E83 RID: 24195 RVA: 0x0020AF10 File Offset: 0x00209110
		// (set) Token: 0x06005E84 RID: 24196 RVA: 0x0003370F File Offset: 0x0003190F
		public unsafe static float SPAWN_BURST_DELAY_GAME_HOURS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_BURST_DELAY_GAME_HOURS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_BURST_DELAY_GAME_HOURS, (void*)(&value));
			}
		}

		// Token: 0x17001E51 RID: 7761
		// (get) Token: 0x06005E85 RID: 24197 RVA: 0x0020AF2C File Offset: 0x0020912C
		// (set) Token: 0x06005E86 RID: 24198 RVA: 0x0003371D File Offset: 0x0003191D
		public unsafe static float SPAWN_BLOCKED_DELAY_GAME_HOURS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_BLOCKED_DELAY_GAME_HOURS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_BLOCKED_DELAY_GAME_HOURS, (void*)(&value));
			}
		}

		// Token: 0x17001E52 RID: 7762
		// (get) Token: 0x06005E87 RID: 24199 RVA: 0x0020AF48 File Offset: 0x00209148
		// (set) Token: 0x06005E88 RID: 24200 RVA: 0x0003372B File Offset: 0x0003192B
		public unsafe static float SPAWN_CHECK_RADIUS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_CHECK_RADIUS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_CHECK_RADIUS, (void*)(&value));
			}
		}

		// Token: 0x17001E53 RID: 7763
		// (get) Token: 0x06005E89 RID: 24201 RVA: 0x0020AF64 File Offset: 0x00209164
		// (set) Token: 0x06005E8A RID: 24202 RVA: 0x00033739 File Offset: 0x00031939
		public unsafe LayerMask SPAWN_CHECK_LAYERMASK
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_CHECK_LAYERMASK);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.NativeFieldInfoPtr_SPAWN_CHECK_LAYERMASK)) = value;
			}
		}

		// Token: 0x04003DBE RID: 15806
		private static readonly IntPtr NativeFieldInfoPtr__spawnLoc;

		// Token: 0x04003DBF RID: 15807
		private static readonly IntPtr NativeFieldInfoPtr__spawnOptions;

		// Token: 0x04003DC0 RID: 15808
		private static readonly IntPtr NativeFieldInfoPtr__spawnFX;

		// Token: 0x04003DC1 RID: 15809
		private static readonly IntPtr NativeFieldInfoPtr__minSpawnDelayGameHours;

		// Token: 0x04003DC2 RID: 15810
		private static readonly IntPtr NativeFieldInfoPtr__maxSpawnDelayGameHours;

		// Token: 0x04003DC3 RID: 15811
		private static readonly IntPtr NativeFieldInfoPtr__nextSpawnTime;

		// Token: 0x04003DC4 RID: 15812
		private static readonly IntPtr NativeFieldInfoPtr__pendingSpawnsInBurst;

		// Token: 0x04003DC5 RID: 15813
		private static readonly IntPtr NativeFieldInfoPtr__currentOption;

		// Token: 0x04003DC6 RID: 15814
		private static readonly IntPtr NativeFieldInfoPtr__nextBurstTime;

		// Token: 0x04003DC7 RID: 15815
		private static readonly IntPtr NativeFieldInfoPtr_POP_FORCE;

		// Token: 0x04003DC8 RID: 15816
		private static readonly IntPtr NativeFieldInfoPtr_POP_ROTATE_MAX;

		// Token: 0x04003DC9 RID: 15817
		private static readonly IntPtr NativeFieldInfoPtr_SPAWN_BURST_DELAY_GAME_HOURS;

		// Token: 0x04003DCA RID: 15818
		private static readonly IntPtr NativeFieldInfoPtr_SPAWN_BLOCKED_DELAY_GAME_HOURS;

		// Token: 0x04003DCB RID: 15819
		private static readonly IntPtr NativeFieldInfoPtr_SPAWN_CHECK_RADIUS;

		// Token: 0x04003DCC RID: 15820
		private static readonly IntPtr NativeFieldInfoPtr_SPAWN_CHECK_LAYERMASK;

		// Token: 0x04003DCD RID: 15821
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_List_1_SpawnOption_GameObject_Single_Single_0;

		// Token: 0x04003DCE RID: 15822
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x04003DCF RID: 15823
		private static readonly IntPtr NativeMethodInfoPtr_IsBlockedFromSpawning_Private_Boolean_0;

		// Token: 0x04003DD0 RID: 15824
		private static readonly IntPtr NativeMethodInfoPtr_UpdateNextSpawnTime_Private_Void_0;

		// Token: 0x04003DD1 RID: 15825
		private static readonly IntPtr NativeMethodInfoPtr_QueueSpawn_Private_Void_0;

		// Token: 0x04003DD2 RID: 15826
		private static readonly IntPtr NativeMethodInfoPtr_DoSpawn_Private_Void_0;

		// Token: 0x04003DD3 RID: 15827
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001360 RID: 4960
		[Serializable]
		public sealed class SpawnOption : ValueType
		{
			// Token: 0x060164AE RID: 91310 RVA: 0x00555DFC File Offset: 0x00553FFC
			// Note: this type is marked as 'beforefieldinit'.
			static SpawnOption()
			{
				Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "SpawnOption");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr);
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_ActorType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "ActorType");
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "Weight");
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_MinCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "MinCount");
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_MaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "MaxCount");
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_VerticalForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "VerticalForce");
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_LateralForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "LateralForce");
				PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_RandomSleepRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, "RandomSleepRange");
				PeriodicActorSpawner.SpawnOption.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_Int32_Int32_Int32_Single_Single_Range_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr, 100675516);
			}

			// Token: 0x060164AF RID: 91311 RVA: 0x00555EC8 File Offset: 0x005540C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140823, XrefRangeEnd = 140825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpawnOption(IdentifiableType actorType, int weight, int minCount, int maxCount, float verticalForce = 10f, float lateralForce = 0f, Range randomSleepRange = null) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorType);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weight;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxCount;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref verticalForce;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lateralForce;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(randomSleepRange);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.SpawnOption.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_Int32_Int32_Int32_Single_Single_Range_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164B0 RID: 91312 RVA: 0x000BD6BB File Offset: 0x000BB8BB
			public SpawnOption(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060164B1 RID: 91313 RVA: 0x000BD6C4 File Offset: 0x000BB8C4
			public SpawnOption() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PeriodicActorSpawner.SpawnOption>.NativeClassPtr))
			{
			}

			// Token: 0x17007398 RID: 29592
			// (get) Token: 0x060164B2 RID: 91314 RVA: 0x00555F74 File Offset: 0x00554174
			// (set) Token: 0x060164B3 RID: 91315 RVA: 0x000BD6D6 File Offset: 0x000BB8D6
			public unsafe IdentifiableType ActorType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_ActorType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_ActorType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007399 RID: 29593
			// (get) Token: 0x060164B4 RID: 91316 RVA: 0x00555FA4 File Offset: 0x005541A4
			// (set) Token: 0x060164B5 RID: 91317 RVA: 0x000BD6F5 File Offset: 0x000BB8F5
			public unsafe int Weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_Weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_Weight)) = value;
				}
			}

			// Token: 0x1700739A RID: 29594
			// (get) Token: 0x060164B6 RID: 91318 RVA: 0x00555FCC File Offset: 0x005541CC
			// (set) Token: 0x060164B7 RID: 91319 RVA: 0x000BD710 File Offset: 0x000BB910
			public unsafe int MinCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_MinCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_MinCount)) = value;
				}
			}

			// Token: 0x1700739B RID: 29595
			// (get) Token: 0x060164B8 RID: 91320 RVA: 0x00555FF4 File Offset: 0x005541F4
			// (set) Token: 0x060164B9 RID: 91321 RVA: 0x000BD72B File Offset: 0x000BB92B
			public unsafe int MaxCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_MaxCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_MaxCount)) = value;
				}
			}

			// Token: 0x1700739C RID: 29596
			// (get) Token: 0x060164BA RID: 91322 RVA: 0x0055601C File Offset: 0x0055421C
			// (set) Token: 0x060164BB RID: 91323 RVA: 0x000BD746 File Offset: 0x000BB946
			public unsafe float VerticalForce
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_VerticalForce);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_VerticalForce)) = value;
				}
			}

			// Token: 0x1700739D RID: 29597
			// (get) Token: 0x060164BC RID: 91324 RVA: 0x00556044 File Offset: 0x00554244
			// (set) Token: 0x060164BD RID: 91325 RVA: 0x000BD761 File Offset: 0x000BB961
			public unsafe float LateralForce
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_LateralForce);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_LateralForce)) = value;
				}
			}

			// Token: 0x1700739E RID: 29598
			// (get) Token: 0x060164BE RID: 91326 RVA: 0x0055606C File Offset: 0x0055426C
			// (set) Token: 0x060164BF RID: 91327 RVA: 0x000BD77C File Offset: 0x000BB97C
			public unsafe Range RandomSleepRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_RandomSleepRange);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Range>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PeriodicActorSpawner.SpawnOption.NativeFieldInfoPtr_RandomSleepRange), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E821 RID: 59425
			private static readonly IntPtr NativeFieldInfoPtr_ActorType;

			// Token: 0x0400E822 RID: 59426
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x0400E823 RID: 59427
			private static readonly IntPtr NativeFieldInfoPtr_MinCount;

			// Token: 0x0400E824 RID: 59428
			private static readonly IntPtr NativeFieldInfoPtr_MaxCount;

			// Token: 0x0400E825 RID: 59429
			private static readonly IntPtr NativeFieldInfoPtr_VerticalForce;

			// Token: 0x0400E826 RID: 59430
			private static readonly IntPtr NativeFieldInfoPtr_LateralForce;

			// Token: 0x0400E827 RID: 59431
			private static readonly IntPtr NativeFieldInfoPtr_RandomSleepRange;

			// Token: 0x0400E828 RID: 59432
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_Int32_Int32_Int32_Single_Single_Range_0;
		}

		// Token: 0x02001361 RID: 4961
		[ObfuscatedName("MonomiPark.SlimeRancher.World.PeriodicActorSpawner+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060164C0 RID: 91328 RVA: 0x0055609C File Offset: 0x0055429C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PeriodicActorSpawner>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr);
				PeriodicActorSpawner.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr, "<>9");
				PeriodicActorSpawner.__c.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr, "<>9__20_0");
				PeriodicActorSpawner.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr, 100675518);
				PeriodicActorSpawner.__c.NativeMethodInfoPtr__QueueSpawn_b__20_0_Internal_Single_SpawnOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr, 100675519);
			}

			// Token: 0x060164C1 RID: 91329 RVA: 0x00556118 File Offset: 0x00554318
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PeriodicActorSpawner.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164C2 RID: 91330 RVA: 0x00556154 File Offset: 0x00554354
			[CallerCount(0)]
			public unsafe float _QueueSpawn_b__20_0(PeriodicActorSpawner.SpawnOption option)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(option));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PeriodicActorSpawner.__c.NativeMethodInfoPtr__QueueSpawn_b__20_0_Internal_Single_SpawnOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060164C3 RID: 91331 RVA: 0x000BD79B File Offset: 0x000BB99B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700739F RID: 29599
			// (get) Token: 0x060164C4 RID: 91332 RVA: 0x005561A8 File Offset: 0x005543A8
			// (set) Token: 0x060164C5 RID: 91333 RVA: 0x000BD7A4 File Offset: 0x000BB9A4
			public unsafe static PeriodicActorSpawner.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PeriodicActorSpawner.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073A0 RID: 29600
			// (get) Token: 0x060164C6 RID: 91334 RVA: 0x005561D0 File Offset: 0x005543D0
			// (set) Token: 0x060164C7 RID: 91335 RVA: 0x000BD7B6 File Offset: 0x000BB9B6
			public unsafe static Func<PeriodicActorSpawner.SpawnOption, float> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PeriodicActorSpawner.__c.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PeriodicActorSpawner.SpawnOption, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PeriodicActorSpawner.__c.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E829 RID: 59433
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E82A RID: 59434
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x0400E82B RID: 59435
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E82C RID: 59436
			private static readonly IntPtr NativeMethodInfoPtr__QueueSpawn_b__20_0_Internal_Single_SpawnOption_0;
		}
	}
}
