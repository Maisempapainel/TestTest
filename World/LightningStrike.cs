using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Damage;
using Il2CppMonomiPark.SlimeRancher.VFX.Weather;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200043C RID: 1084
	public class LightningStrike : SRBehaviour
	{
		// Token: 0x06005E0A RID: 24074 RVA: 0x00209AE0 File Offset: 0x00207CE0
		// Note: this type is marked as 'beforefieldinit'.
		static LightningStrike()
		{
			Il2CppClassPointerStore<LightningStrike>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "LightningStrike");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr);
			LightningStrike.NativeFieldInfoPtr_WarningVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "WarningVFX");
			LightningStrike.NativeFieldInfoPtr_WarningTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "WarningTime");
			LightningStrike.NativeFieldInfoPtr_StrikeVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "StrikeVFX");
			LightningStrike.NativeFieldInfoPtr_LightningBolt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "LightningBolt");
			LightningStrike.NativeFieldInfoPtr_SpawnOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "SpawnOptions");
			LightningStrike.NativeFieldInfoPtr_BlastRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "BlastRadius");
			LightningStrike.NativeFieldInfoPtr_BlastPower = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "BlastPower");
			LightningStrike.NativeFieldInfoPtr_BlastPlayerDamage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "BlastPlayerDamage");
			LightningStrike.NativeFieldInfoPtr_BlastDamageSourceDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "BlastDamageSourceDefinition");
			LightningStrike.NativeFieldInfoPtr_BlastPlayerStatusEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "BlastPlayerStatusEffect");
			LightningStrike.NativeFieldInfoPtr_BlastPlayerStatusDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "BlastPlayerStatusDuration");
			LightningStrike.NativeFieldInfoPtr_DespawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "DespawnTime");
			LightningStrike.NativeFieldInfoPtr__spawnLightningTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_spawnLightningTime");
			LightningStrike.NativeFieldInfoPtr__strikeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_strikeTime");
			LightningStrike.NativeFieldInfoPtr__cleanupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_cleanupTime");
			LightningStrike.NativeFieldInfoPtr__struck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_struck");
			LightningStrike.NativeFieldInfoPtr__spawnedLightning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_spawnedLightning");
			LightningStrike.NativeFieldInfoPtr__stormGlassSpawnCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_stormGlassSpawnCue");
			LightningStrike.NativeFieldInfoPtr__lightningMoteSpawnCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_lightningMoteSpawnCue");
			LightningStrike.NativeFieldInfoPtr__spawnCueInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "_spawnCueInstance");
			LightningStrike.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, 100675485);
			LightningStrike.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, 100675486);
			LightningStrike.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, 100675487);
			LightningStrike.NativeMethodInfoPtr_GetWarningTime_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, 100675488);
			LightningStrike.NativeMethodInfoPtr_GetBlastRadius_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, 100675489);
			LightningStrike.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, 100675490);
		}

		// Token: 0x06005E0B RID: 24075 RVA: 0x00209D18 File Offset: 0x00207F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140592, XrefRangeEnd = 140597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E0C RID: 24076 RVA: 0x00209D4C File Offset: 0x00207F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140597, XrefRangeEnd = 140601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E0D RID: 24077 RVA: 0x00209D80 File Offset: 0x00207F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140601, XrefRangeEnd = 140675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E0E RID: 24078 RVA: 0x00209DB4 File Offset: 0x00207FB4
		[CallerCount(0)]
		public unsafe float GetWarningTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.NativeMethodInfoPtr_GetWarningTime_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005E0F RID: 24079 RVA: 0x00209DF0 File Offset: 0x00207FF0
		[CallerCount(0)]
		public unsafe float GetBlastRadius()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.NativeMethodInfoPtr_GetBlastRadius_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005E10 RID: 24080 RVA: 0x00209E2C File Offset: 0x0020802C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140675, XrefRangeEnd = 140682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightningStrike() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005E11 RID: 24081 RVA: 0x00033209 File Offset: 0x00031409
		public LightningStrike(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E26 RID: 7718
		// (get) Token: 0x06005E12 RID: 24082 RVA: 0x00209E68 File Offset: 0x00208068
		// (set) Token: 0x06005E13 RID: 24083 RVA: 0x00033212 File Offset: 0x00031412
		public unsafe Transform WarningVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_WarningVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_WarningVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E27 RID: 7719
		// (get) Token: 0x06005E14 RID: 24084 RVA: 0x00209E98 File Offset: 0x00208098
		// (set) Token: 0x06005E15 RID: 24085 RVA: 0x00033231 File Offset: 0x00031431
		public unsafe float WarningTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_WarningTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_WarningTime)) = value;
			}
		}

		// Token: 0x17001E28 RID: 7720
		// (get) Token: 0x06005E16 RID: 24086 RVA: 0x00209EC0 File Offset: 0x002080C0
		// (set) Token: 0x06005E17 RID: 24087 RVA: 0x0003324C File Offset: 0x0003144C
		public unsafe Transform StrikeVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_StrikeVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_StrikeVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E29 RID: 7721
		// (get) Token: 0x06005E18 RID: 24088 RVA: 0x00209EF0 File Offset: 0x002080F0
		// (set) Token: 0x06005E19 RID: 24089 RVA: 0x0003326B File Offset: 0x0003146B
		public unsafe LightningBolt LightningBolt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_LightningBolt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightningBolt>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_LightningBolt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E2A RID: 7722
		// (get) Token: 0x06005E1A RID: 24090 RVA: 0x00209F20 File Offset: 0x00208120
		// (set) Token: 0x06005E1B RID: 24091 RVA: 0x0003328A File Offset: 0x0003148A
		public unsafe List<LightningStrike.ResourceChance> SpawnOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_SpawnOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LightningStrike.ResourceChance>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_SpawnOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E2B RID: 7723
		// (get) Token: 0x06005E1C RID: 24092 RVA: 0x00209F50 File Offset: 0x00208150
		// (set) Token: 0x06005E1D RID: 24093 RVA: 0x000332A9 File Offset: 0x000314A9
		public unsafe float BlastRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastRadius)) = value;
			}
		}

		// Token: 0x17001E2C RID: 7724
		// (get) Token: 0x06005E1E RID: 24094 RVA: 0x00209F78 File Offset: 0x00208178
		// (set) Token: 0x06005E1F RID: 24095 RVA: 0x000332C4 File Offset: 0x000314C4
		public unsafe float BlastPower
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPower);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPower)) = value;
			}
		}

		// Token: 0x17001E2D RID: 7725
		// (get) Token: 0x06005E20 RID: 24096 RVA: 0x00209FA0 File Offset: 0x002081A0
		// (set) Token: 0x06005E21 RID: 24097 RVA: 0x000332DF File Offset: 0x000314DF
		public unsafe Range BlastPlayerDamage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPlayerDamage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Range>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPlayerDamage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E2E RID: 7726
		// (get) Token: 0x06005E22 RID: 24098 RVA: 0x00209FD0 File Offset: 0x002081D0
		// (set) Token: 0x06005E23 RID: 24099 RVA: 0x000332FE File Offset: 0x000314FE
		public unsafe DamageSourceDefinition BlastDamageSourceDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastDamageSourceDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DamageSourceDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastDamageSourceDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E2F RID: 7727
		// (get) Token: 0x06005E24 RID: 24100 RVA: 0x0020A000 File Offset: 0x00208200
		// (set) Token: 0x06005E25 RID: 24101 RVA: 0x0003331D File Offset: 0x0003151D
		public unsafe StatusEffectDefinition BlastPlayerStatusEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPlayerStatusEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StatusEffectDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPlayerStatusEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E30 RID: 7728
		// (get) Token: 0x06005E26 RID: 24102 RVA: 0x0020A030 File Offset: 0x00208230
		// (set) Token: 0x06005E27 RID: 24103 RVA: 0x0003333C File Offset: 0x0003153C
		public unsafe float BlastPlayerStatusDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPlayerStatusDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_BlastPlayerStatusDuration)) = value;
			}
		}

		// Token: 0x17001E31 RID: 7729
		// (get) Token: 0x06005E28 RID: 24104 RVA: 0x0020A058 File Offset: 0x00208258
		// (set) Token: 0x06005E29 RID: 24105 RVA: 0x00033357 File Offset: 0x00031557
		public unsafe float DespawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_DespawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr_DespawnTime)) = value;
			}
		}

		// Token: 0x17001E32 RID: 7730
		// (get) Token: 0x06005E2A RID: 24106 RVA: 0x0020A080 File Offset: 0x00208280
		// (set) Token: 0x06005E2B RID: 24107 RVA: 0x00033372 File Offset: 0x00031572
		public unsafe double _spawnLightningTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__spawnLightningTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__spawnLightningTime)) = value;
			}
		}

		// Token: 0x17001E33 RID: 7731
		// (get) Token: 0x06005E2C RID: 24108 RVA: 0x0020A0A8 File Offset: 0x002082A8
		// (set) Token: 0x06005E2D RID: 24109 RVA: 0x0003338D File Offset: 0x0003158D
		public unsafe double _strikeTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__strikeTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__strikeTime)) = value;
			}
		}

		// Token: 0x17001E34 RID: 7732
		// (get) Token: 0x06005E2E RID: 24110 RVA: 0x0020A0D0 File Offset: 0x002082D0
		// (set) Token: 0x06005E2F RID: 24111 RVA: 0x000333A8 File Offset: 0x000315A8
		public unsafe double _cleanupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__cleanupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__cleanupTime)) = value;
			}
		}

		// Token: 0x17001E35 RID: 7733
		// (get) Token: 0x06005E30 RID: 24112 RVA: 0x0020A0F8 File Offset: 0x002082F8
		// (set) Token: 0x06005E31 RID: 24113 RVA: 0x000333C3 File Offset: 0x000315C3
		public unsafe bool _struck
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__struck);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__struck)) = value;
			}
		}

		// Token: 0x17001E36 RID: 7734
		// (get) Token: 0x06005E32 RID: 24114 RVA: 0x0020A120 File Offset: 0x00208320
		// (set) Token: 0x06005E33 RID: 24115 RVA: 0x000333DE File Offset: 0x000315DE
		public unsafe bool _spawnedLightning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__spawnedLightning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__spawnedLightning)) = value;
			}
		}

		// Token: 0x17001E37 RID: 7735
		// (get) Token: 0x06005E34 RID: 24116 RVA: 0x0020A148 File Offset: 0x00208348
		// (set) Token: 0x06005E35 RID: 24117 RVA: 0x000333F9 File Offset: 0x000315F9
		public unsafe SECTR_AudioCue _stormGlassSpawnCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__stormGlassSpawnCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__stormGlassSpawnCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E38 RID: 7736
		// (get) Token: 0x06005E36 RID: 24118 RVA: 0x0020A178 File Offset: 0x00208378
		// (set) Token: 0x06005E37 RID: 24119 RVA: 0x00033418 File Offset: 0x00031618
		public unsafe SECTR_AudioCue _lightningMoteSpawnCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__lightningMoteSpawnCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__lightningMoteSpawnCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E39 RID: 7737
		// (get) Token: 0x06005E38 RID: 24120 RVA: 0x0020A1A8 File Offset: 0x002083A8
		// (set) Token: 0x06005E39 RID: 24121 RVA: 0x00033437 File Offset: 0x00031637
		public SECTR_AudioCueInstance _spawnCueInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__spawnCueInstance);
				return new SECTR_AudioCueInstance(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SECTR_AudioCueInstance>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.NativeFieldInfoPtr__spawnCueInstance), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<SECTR_AudioCueInstance>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04003D8B RID: 15755
		private static readonly IntPtr NativeFieldInfoPtr_WarningVFX;

		// Token: 0x04003D8C RID: 15756
		private static readonly IntPtr NativeFieldInfoPtr_WarningTime;

		// Token: 0x04003D8D RID: 15757
		private static readonly IntPtr NativeFieldInfoPtr_StrikeVFX;

		// Token: 0x04003D8E RID: 15758
		private static readonly IntPtr NativeFieldInfoPtr_LightningBolt;

		// Token: 0x04003D8F RID: 15759
		private static readonly IntPtr NativeFieldInfoPtr_SpawnOptions;

		// Token: 0x04003D90 RID: 15760
		private static readonly IntPtr NativeFieldInfoPtr_BlastRadius;

		// Token: 0x04003D91 RID: 15761
		private static readonly IntPtr NativeFieldInfoPtr_BlastPower;

		// Token: 0x04003D92 RID: 15762
		private static readonly IntPtr NativeFieldInfoPtr_BlastPlayerDamage;

		// Token: 0x04003D93 RID: 15763
		private static readonly IntPtr NativeFieldInfoPtr_BlastDamageSourceDefinition;

		// Token: 0x04003D94 RID: 15764
		private static readonly IntPtr NativeFieldInfoPtr_BlastPlayerStatusEffect;

		// Token: 0x04003D95 RID: 15765
		private static readonly IntPtr NativeFieldInfoPtr_BlastPlayerStatusDuration;

		// Token: 0x04003D96 RID: 15766
		private static readonly IntPtr NativeFieldInfoPtr_DespawnTime;

		// Token: 0x04003D97 RID: 15767
		private static readonly IntPtr NativeFieldInfoPtr__spawnLightningTime;

		// Token: 0x04003D98 RID: 15768
		private static readonly IntPtr NativeFieldInfoPtr__strikeTime;

		// Token: 0x04003D99 RID: 15769
		private static readonly IntPtr NativeFieldInfoPtr__cleanupTime;

		// Token: 0x04003D9A RID: 15770
		private static readonly IntPtr NativeFieldInfoPtr__struck;

		// Token: 0x04003D9B RID: 15771
		private static readonly IntPtr NativeFieldInfoPtr__spawnedLightning;

		// Token: 0x04003D9C RID: 15772
		private static readonly IntPtr NativeFieldInfoPtr__stormGlassSpawnCue;

		// Token: 0x04003D9D RID: 15773
		private static readonly IntPtr NativeFieldInfoPtr__lightningMoteSpawnCue;

		// Token: 0x04003D9E RID: 15774
		private static readonly IntPtr NativeFieldInfoPtr__spawnCueInstance;

		// Token: 0x04003D9F RID: 15775
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003DA0 RID: 15776
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04003DA1 RID: 15777
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003DA2 RID: 15778
		private static readonly IntPtr NativeMethodInfoPtr_GetWarningTime_Public_Single_0;

		// Token: 0x04003DA3 RID: 15779
		private static readonly IntPtr NativeMethodInfoPtr_GetBlastRadius_Public_Single_0;

		// Token: 0x04003DA4 RID: 15780
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200135E RID: 4958
		[Serializable]
		public class ResourceChance : Il2CppSystem.Object
		{
			// Token: 0x0601649B RID: 91291 RVA: 0x00555B30 File Offset: 0x00553D30
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceChance()
			{
				Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "ResourceChance");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr);
				LightningStrike.ResourceChance.NativeFieldInfoPtr_Resource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr, "Resource");
				LightningStrike.ResourceChance.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr, "Weight");
				LightningStrike.ResourceChance.NativeFieldInfoPtr_MinQuantity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr, "MinQuantity");
				LightningStrike.ResourceChance.NativeFieldInfoPtr_MaxQuantity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr, "MaxQuantity");
				LightningStrike.ResourceChance.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr, 100675491);
			}

			// Token: 0x0601649C RID: 91292 RVA: 0x00555BC0 File Offset: 0x00553DC0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceChance() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightningStrike.ResourceChance>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.ResourceChance.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601649D RID: 91293 RVA: 0x000BD615 File Offset: 0x000BB815
			public ResourceChance(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007392 RID: 29586
			// (get) Token: 0x0601649E RID: 91294 RVA: 0x00555BFC File Offset: 0x00553DFC
			// (set) Token: 0x0601649F RID: 91295 RVA: 0x000BD61E File Offset: 0x000BB81E
			public unsafe IdentifiableType Resource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_Resource);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_Resource), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007393 RID: 29587
			// (get) Token: 0x060164A0 RID: 91296 RVA: 0x00555C2C File Offset: 0x00553E2C
			// (set) Token: 0x060164A1 RID: 91297 RVA: 0x000BD63D File Offset: 0x000BB83D
			public unsafe float Weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_Weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_Weight)) = value;
				}
			}

			// Token: 0x17007394 RID: 29588
			// (get) Token: 0x060164A2 RID: 91298 RVA: 0x00555C54 File Offset: 0x00553E54
			// (set) Token: 0x060164A3 RID: 91299 RVA: 0x000BD658 File Offset: 0x000BB858
			public unsafe int MinQuantity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_MinQuantity);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_MinQuantity)) = value;
				}
			}

			// Token: 0x17007395 RID: 29589
			// (get) Token: 0x060164A4 RID: 91300 RVA: 0x00555C7C File Offset: 0x00553E7C
			// (set) Token: 0x060164A5 RID: 91301 RVA: 0x000BD673 File Offset: 0x000BB873
			public unsafe int MaxQuantity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_MaxQuantity);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightningStrike.ResourceChance.NativeFieldInfoPtr_MaxQuantity)) = value;
				}
			}

			// Token: 0x0400E818 RID: 59416
			private static readonly IntPtr NativeFieldInfoPtr_Resource;

			// Token: 0x0400E819 RID: 59417
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x0400E81A RID: 59418
			private static readonly IntPtr NativeFieldInfoPtr_MinQuantity;

			// Token: 0x0400E81B RID: 59419
			private static readonly IntPtr NativeFieldInfoPtr_MaxQuantity;

			// Token: 0x0400E81C RID: 59420
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200135F RID: 4959
		[ObfuscatedName("MonomiPark.SlimeRancher.World.LightningStrike+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060164A6 RID: 91302 RVA: 0x00555CA4 File Offset: 0x00553EA4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightningStrike>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr);
				LightningStrike.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr, "<>9");
				LightningStrike.__c.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr, "<>9__22_0");
				LightningStrike.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr, 100675493);
				LightningStrike.__c.NativeMethodInfoPtr__Update_b__22_0_Internal_Single_ResourceChance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr, 100675494);
			}

			// Token: 0x060164A7 RID: 91303 RVA: 0x00555D20 File Offset: 0x00553F20
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightningStrike.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060164A8 RID: 91304 RVA: 0x00555D5C File Offset: 0x00553F5C
			[CallerCount(0)]
			public unsafe float _Update_b__22_0(LightningStrike.ResourceChance chance)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightningStrike.__c.NativeMethodInfoPtr__Update_b__22_0_Internal_Single_ResourceChance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060164A9 RID: 91305 RVA: 0x000BD68E File Offset: 0x000BB88E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007396 RID: 29590
			// (get) Token: 0x060164AA RID: 91306 RVA: 0x00555DAC File Offset: 0x00553FAC
			// (set) Token: 0x060164AB RID: 91307 RVA: 0x000BD697 File Offset: 0x000BB897
			public unsafe static LightningStrike.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightningStrike.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightningStrike.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightningStrike.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007397 RID: 29591
			// (get) Token: 0x060164AC RID: 91308 RVA: 0x00555DD4 File Offset: 0x00553FD4
			// (set) Token: 0x060164AD RID: 91309 RVA: 0x000BD6A9 File Offset: 0x000BB8A9
			public unsafe static Func<LightningStrike.ResourceChance, float> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightningStrike.__c.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LightningStrike.ResourceChance, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightningStrike.__c.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E81D RID: 59421
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E81E RID: 59422
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x0400E81F RID: 59423
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E820 RID: 59424
			private static readonly IntPtr NativeMethodInfoPtr__Update_b__22_0_Internal_Single_ResourceChance_0;
		}
	}
}
