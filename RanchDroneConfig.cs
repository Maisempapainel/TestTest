using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C23 RID: 3107
	public class RanchDroneConfig : ScriptableObject
	{
		// Token: 0x0600FF08 RID: 65288 RVA: 0x00414CF8 File Offset: 0x00412EF8
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneConfig()
		{
			Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr);
			RanchDroneConfig.NativeFieldInfoPtr__energyModeToMoveMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "_energyModeToMoveMetadata");
			RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoHorOffsetRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "DumpAmmoHorOffsetRange");
			RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoVerOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "DumpAmmoVerOffset");
			RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoEffectDur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "DumpAmmoEffectDur");
			RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoSpawnTValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "DumpAmmoSpawnTValue");
			RanchDroneConfig.NativeFieldInfoPtr_AvoidanceMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "AvoidanceMask");
			RanchDroneConfig.NativeFieldInfoPtr_GatherTimePerItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "GatherTimePerItem");
			RanchDroneConfig.NativeFieldInfoPtr_DepositTimePerItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "DepositTimePerItem");
			RanchDroneConfig.NativeFieldInfoPtr_PauseBeforeStartCollectSequence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "PauseBeforeStartCollectSequence");
			RanchDroneConfig.NativeFieldInfoPtr_PauseBetweenCollectDur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "PauseBetweenCollectDur");
			RanchDroneConfig.NativeFieldInfoPtr_LightMoteEffectDur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "LightMoteEffectDur");
			RanchDroneConfig.NativeFieldInfoPtr_PauseAfterLightMoteDur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "PauseAfterLightMoteDur");
			RanchDroneConfig.NativeFieldInfoPtr_CollectZapDur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "CollectZapDur");
			RanchDroneConfig.NativeFieldInfoPtr_ScanOrientAttempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanOrientAttempts");
			RanchDroneConfig.NativeFieldInfoPtr_ScanSphereCastMaxDist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanSphereCastMaxDist");
			RanchDroneConfig.NativeFieldInfoPtr_ScanSphereCastRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanSphereCastRadius");
			RanchDroneConfig.NativeFieldInfoPtr_ScanConeAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanConeAngle");
			RanchDroneConfig.NativeFieldInfoPtr_OffsetWhereZapEnds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OffsetWhereZapEnds");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistHor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistHor");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistVer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistVer");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadius");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistHorFree");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistVerFree");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusFree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadiusFree");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorPlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistHorPlot");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerPlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistVerPlot");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusPlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadiusPlot");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorInc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistHorInc");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerInc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistVerInc");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusInc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadiusInc");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorPond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistHorPond");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerPond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistVerPond");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusPond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadiusPond");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorGarden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistHorGarden");
			RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerGarden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanDistVerGarden");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusGarden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadiusGarden");
			RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusGardenTree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "OrientationClearRadiusGardenTree");
			RanchDroneConfig.NativeFieldInfoPtr_ScanMarkerVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanMarkerVFX");
			RanchDroneConfig.NativeFieldInfoPtr_ScanMarkerDelayOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "ScanMarkerDelayOffset");
			RanchDroneConfig.NativeFieldInfoPtr_QuantumDroneResourceVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "QuantumDroneResourceVFX");
			RanchDroneConfig.NativeFieldInfoPtr_FailsafeTeleportBackSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "FailsafeTeleportBackSpeed");
			RanchDroneConfig.NativeFieldInfoPtr_DespawnPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "DespawnPrefab");
			RanchDroneConfig.NativeMethodInfoPtr_get_EnergyModeToMoveMetadata_Public_get_List_1_MoveMetadataEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, 100694501);
			RanchDroneConfig.NativeMethodInfoPtr_GetMoveMetadata_Public_RanchDroneMoveMetadata_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, 100694502);
			RanchDroneConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, 100694503);
		}

		// Token: 0x170052B6 RID: 21174
		// (get) Token: 0x0600FF09 RID: 65289 RVA: 0x004150AC File Offset: 0x004132AC
		public unsafe List<RanchDroneConfig.MoveMetadataEntry> EnergyModeToMoveMetadata
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneConfig.NativeMethodInfoPtr_get_EnergyModeToMoveMetadata_Public_get_List_1_MoveMetadataEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<RanchDroneConfig.MoveMetadataEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x0600FF0A RID: 65290 RVA: 0x004150EC File Offset: 0x004132EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 321986, RefRangeEnd = 321988, XrefRangeStart = 321973, XrefRangeEnd = 321986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneMoveMetadata GetMoveMetadata(EnergyMode energyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneConfig.NativeMethodInfoPtr_GetMoveMetadata_Public_RanchDroneMoveMetadata_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneMoveMetadata>(intPtr3) : null;
		}

		// Token: 0x0600FF0B RID: 65291 RVA: 0x00415138 File Offset: 0x00413338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321988, XrefRangeEnd = 321997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF0C RID: 65292 RVA: 0x00089274 File Offset: 0x00087474
		public RanchDroneConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700528C RID: 21132
		// (get) Token: 0x0600FF0D RID: 65293 RVA: 0x00415174 File Offset: 0x00413374
		// (set) Token: 0x0600FF0E RID: 65294 RVA: 0x0008927D File Offset: 0x0008747D
		public unsafe List<RanchDroneConfig.MoveMetadataEntry> _energyModeToMoveMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr__energyModeToMoveMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RanchDroneConfig.MoveMetadataEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr__energyModeToMoveMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700528D RID: 21133
		// (get) Token: 0x0600FF0F RID: 65295 RVA: 0x004151A4 File Offset: 0x004133A4
		// (set) Token: 0x0600FF10 RID: 65296 RVA: 0x0008929C File Offset: 0x0008749C
		public unsafe Range DumpAmmoHorOffsetRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoHorOffsetRange);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Range>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoHorOffsetRange), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700528E RID: 21134
		// (get) Token: 0x0600FF11 RID: 65297 RVA: 0x004151D4 File Offset: 0x004133D4
		// (set) Token: 0x0600FF12 RID: 65298 RVA: 0x000892BB File Offset: 0x000874BB
		public unsafe float DumpAmmoVerOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoVerOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoVerOffset)) = value;
			}
		}

		// Token: 0x1700528F RID: 21135
		// (get) Token: 0x0600FF13 RID: 65299 RVA: 0x004151FC File Offset: 0x004133FC
		// (set) Token: 0x0600FF14 RID: 65300 RVA: 0x000892D6 File Offset: 0x000874D6
		public unsafe float DumpAmmoEffectDur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoEffectDur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoEffectDur)) = value;
			}
		}

		// Token: 0x17005290 RID: 21136
		// (get) Token: 0x0600FF15 RID: 65301 RVA: 0x00415224 File Offset: 0x00413424
		// (set) Token: 0x0600FF16 RID: 65302 RVA: 0x000892F1 File Offset: 0x000874F1
		public unsafe float DumpAmmoSpawnTValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoSpawnTValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DumpAmmoSpawnTValue)) = value;
			}
		}

		// Token: 0x17005291 RID: 21137
		// (get) Token: 0x0600FF17 RID: 65303 RVA: 0x0041524C File Offset: 0x0041344C
		// (set) Token: 0x0600FF18 RID: 65304 RVA: 0x0008930C File Offset: 0x0008750C
		public unsafe LayerMask AvoidanceMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_AvoidanceMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_AvoidanceMask)) = value;
			}
		}

		// Token: 0x17005292 RID: 21138
		// (get) Token: 0x0600FF19 RID: 65305 RVA: 0x00415274 File Offset: 0x00413474
		// (set) Token: 0x0600FF1A RID: 65306 RVA: 0x00089327 File Offset: 0x00087527
		public unsafe float GatherTimePerItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_GatherTimePerItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_GatherTimePerItem)) = value;
			}
		}

		// Token: 0x17005293 RID: 21139
		// (get) Token: 0x0600FF1B RID: 65307 RVA: 0x0041529C File Offset: 0x0041349C
		// (set) Token: 0x0600FF1C RID: 65308 RVA: 0x00089342 File Offset: 0x00087542
		public unsafe float DepositTimePerItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DepositTimePerItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DepositTimePerItem)) = value;
			}
		}

		// Token: 0x17005294 RID: 21140
		// (get) Token: 0x0600FF1D RID: 65309 RVA: 0x004152C4 File Offset: 0x004134C4
		// (set) Token: 0x0600FF1E RID: 65310 RVA: 0x0008935D File Offset: 0x0008755D
		public unsafe float PauseBeforeStartCollectSequence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_PauseBeforeStartCollectSequence);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_PauseBeforeStartCollectSequence)) = value;
			}
		}

		// Token: 0x17005295 RID: 21141
		// (get) Token: 0x0600FF1F RID: 65311 RVA: 0x004152EC File Offset: 0x004134EC
		// (set) Token: 0x0600FF20 RID: 65312 RVA: 0x00089378 File Offset: 0x00087578
		public unsafe float PauseBetweenCollectDur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_PauseBetweenCollectDur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_PauseBetweenCollectDur)) = value;
			}
		}

		// Token: 0x17005296 RID: 21142
		// (get) Token: 0x0600FF21 RID: 65313 RVA: 0x00415314 File Offset: 0x00413514
		// (set) Token: 0x0600FF22 RID: 65314 RVA: 0x00089393 File Offset: 0x00087593
		public unsafe float LightMoteEffectDur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_LightMoteEffectDur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_LightMoteEffectDur)) = value;
			}
		}

		// Token: 0x17005297 RID: 21143
		// (get) Token: 0x0600FF23 RID: 65315 RVA: 0x0041533C File Offset: 0x0041353C
		// (set) Token: 0x0600FF24 RID: 65316 RVA: 0x000893AE File Offset: 0x000875AE
		public unsafe float PauseAfterLightMoteDur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_PauseAfterLightMoteDur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_PauseAfterLightMoteDur)) = value;
			}
		}

		// Token: 0x17005298 RID: 21144
		// (get) Token: 0x0600FF25 RID: 65317 RVA: 0x00415364 File Offset: 0x00413564
		// (set) Token: 0x0600FF26 RID: 65318 RVA: 0x000893C9 File Offset: 0x000875C9
		public unsafe float CollectZapDur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_CollectZapDur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_CollectZapDur)) = value;
			}
		}

		// Token: 0x17005299 RID: 21145
		// (get) Token: 0x0600FF27 RID: 65319 RVA: 0x0041538C File Offset: 0x0041358C
		// (set) Token: 0x0600FF28 RID: 65320 RVA: 0x000893E4 File Offset: 0x000875E4
		public unsafe int ScanOrientAttempts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanOrientAttempts);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanOrientAttempts)) = value;
			}
		}

		// Token: 0x1700529A RID: 21146
		// (get) Token: 0x0600FF29 RID: 65321 RVA: 0x004153B4 File Offset: 0x004135B4
		// (set) Token: 0x0600FF2A RID: 65322 RVA: 0x000893FF File Offset: 0x000875FF
		public unsafe float ScanSphereCastMaxDist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanSphereCastMaxDist);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanSphereCastMaxDist)) = value;
			}
		}

		// Token: 0x1700529B RID: 21147
		// (get) Token: 0x0600FF2B RID: 65323 RVA: 0x004153DC File Offset: 0x004135DC
		// (set) Token: 0x0600FF2C RID: 65324 RVA: 0x0008941A File Offset: 0x0008761A
		public unsafe float ScanSphereCastRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanSphereCastRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanSphereCastRadius)) = value;
			}
		}

		// Token: 0x1700529C RID: 21148
		// (get) Token: 0x0600FF2D RID: 65325 RVA: 0x00415404 File Offset: 0x00413604
		// (set) Token: 0x0600FF2E RID: 65326 RVA: 0x00089435 File Offset: 0x00087635
		public unsafe float ScanConeAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanConeAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanConeAngle)) = value;
			}
		}

		// Token: 0x1700529D RID: 21149
		// (get) Token: 0x0600FF2F RID: 65327 RVA: 0x0041542C File Offset: 0x0041362C
		// (set) Token: 0x0600FF30 RID: 65328 RVA: 0x00089450 File Offset: 0x00087650
		public unsafe float OffsetWhereZapEnds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OffsetWhereZapEnds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OffsetWhereZapEnds)) = value;
			}
		}

		// Token: 0x1700529E RID: 21150
		// (get) Token: 0x0600FF31 RID: 65329 RVA: 0x00415454 File Offset: 0x00413654
		// (set) Token: 0x0600FF32 RID: 65330 RVA: 0x0008946B File Offset: 0x0008766B
		public unsafe float ScanDistHor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHor)) = value;
			}
		}

		// Token: 0x1700529F RID: 21151
		// (get) Token: 0x0600FF33 RID: 65331 RVA: 0x0041547C File Offset: 0x0041367C
		// (set) Token: 0x0600FF34 RID: 65332 RVA: 0x00089486 File Offset: 0x00087686
		public unsafe float ScanDistVer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVer)) = value;
			}
		}

		// Token: 0x170052A0 RID: 21152
		// (get) Token: 0x0600FF35 RID: 65333 RVA: 0x004154A4 File Offset: 0x004136A4
		// (set) Token: 0x0600FF36 RID: 65334 RVA: 0x000894A1 File Offset: 0x000876A1
		public unsafe float OrientationClearRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadius)) = value;
			}
		}

		// Token: 0x170052A1 RID: 21153
		// (get) Token: 0x0600FF37 RID: 65335 RVA: 0x004154CC File Offset: 0x004136CC
		// (set) Token: 0x0600FF38 RID: 65336 RVA: 0x000894BC File Offset: 0x000876BC
		public unsafe float ScanDistHorFree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorFree);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorFree)) = value;
			}
		}

		// Token: 0x170052A2 RID: 21154
		// (get) Token: 0x0600FF39 RID: 65337 RVA: 0x004154F4 File Offset: 0x004136F4
		// (set) Token: 0x0600FF3A RID: 65338 RVA: 0x000894D7 File Offset: 0x000876D7
		public unsafe float ScanDistVerFree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerFree);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerFree)) = value;
			}
		}

		// Token: 0x170052A3 RID: 21155
		// (get) Token: 0x0600FF3B RID: 65339 RVA: 0x0041551C File Offset: 0x0041371C
		// (set) Token: 0x0600FF3C RID: 65340 RVA: 0x000894F2 File Offset: 0x000876F2
		public unsafe float OrientationClearRadiusFree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusFree);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusFree)) = value;
			}
		}

		// Token: 0x170052A4 RID: 21156
		// (get) Token: 0x0600FF3D RID: 65341 RVA: 0x00415544 File Offset: 0x00413744
		// (set) Token: 0x0600FF3E RID: 65342 RVA: 0x0008950D File Offset: 0x0008770D
		public unsafe float ScanDistHorPlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorPlot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorPlot)) = value;
			}
		}

		// Token: 0x170052A5 RID: 21157
		// (get) Token: 0x0600FF3F RID: 65343 RVA: 0x0041556C File Offset: 0x0041376C
		// (set) Token: 0x0600FF40 RID: 65344 RVA: 0x00089528 File Offset: 0x00087728
		public unsafe float ScanDistVerPlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerPlot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerPlot)) = value;
			}
		}

		// Token: 0x170052A6 RID: 21158
		// (get) Token: 0x0600FF41 RID: 65345 RVA: 0x00415594 File Offset: 0x00413794
		// (set) Token: 0x0600FF42 RID: 65346 RVA: 0x00089543 File Offset: 0x00087743
		public unsafe float OrientationClearRadiusPlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusPlot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusPlot)) = value;
			}
		}

		// Token: 0x170052A7 RID: 21159
		// (get) Token: 0x0600FF43 RID: 65347 RVA: 0x004155BC File Offset: 0x004137BC
		// (set) Token: 0x0600FF44 RID: 65348 RVA: 0x0008955E File Offset: 0x0008775E
		public unsafe float ScanDistHorInc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorInc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorInc)) = value;
			}
		}

		// Token: 0x170052A8 RID: 21160
		// (get) Token: 0x0600FF45 RID: 65349 RVA: 0x004155E4 File Offset: 0x004137E4
		// (set) Token: 0x0600FF46 RID: 65350 RVA: 0x00089579 File Offset: 0x00087779
		public unsafe float ScanDistVerInc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerInc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerInc)) = value;
			}
		}

		// Token: 0x170052A9 RID: 21161
		// (get) Token: 0x0600FF47 RID: 65351 RVA: 0x0041560C File Offset: 0x0041380C
		// (set) Token: 0x0600FF48 RID: 65352 RVA: 0x00089594 File Offset: 0x00087794
		public unsafe float OrientationClearRadiusInc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusInc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusInc)) = value;
			}
		}

		// Token: 0x170052AA RID: 21162
		// (get) Token: 0x0600FF49 RID: 65353 RVA: 0x00415634 File Offset: 0x00413834
		// (set) Token: 0x0600FF4A RID: 65354 RVA: 0x000895AF File Offset: 0x000877AF
		public unsafe float ScanDistHorPond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorPond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorPond)) = value;
			}
		}

		// Token: 0x170052AB RID: 21163
		// (get) Token: 0x0600FF4B RID: 65355 RVA: 0x0041565C File Offset: 0x0041385C
		// (set) Token: 0x0600FF4C RID: 65356 RVA: 0x000895CA File Offset: 0x000877CA
		public unsafe float ScanDistVerPond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerPond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerPond)) = value;
			}
		}

		// Token: 0x170052AC RID: 21164
		// (get) Token: 0x0600FF4D RID: 65357 RVA: 0x00415684 File Offset: 0x00413884
		// (set) Token: 0x0600FF4E RID: 65358 RVA: 0x000895E5 File Offset: 0x000877E5
		public unsafe float OrientationClearRadiusPond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusPond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusPond)) = value;
			}
		}

		// Token: 0x170052AD RID: 21165
		// (get) Token: 0x0600FF4F RID: 65359 RVA: 0x004156AC File Offset: 0x004138AC
		// (set) Token: 0x0600FF50 RID: 65360 RVA: 0x00089600 File Offset: 0x00087800
		public unsafe float ScanDistHorGarden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorGarden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistHorGarden)) = value;
			}
		}

		// Token: 0x170052AE RID: 21166
		// (get) Token: 0x0600FF51 RID: 65361 RVA: 0x004156D4 File Offset: 0x004138D4
		// (set) Token: 0x0600FF52 RID: 65362 RVA: 0x0008961B File Offset: 0x0008781B
		public unsafe float ScanDistVerGarden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerGarden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanDistVerGarden)) = value;
			}
		}

		// Token: 0x170052AF RID: 21167
		// (get) Token: 0x0600FF53 RID: 65363 RVA: 0x004156FC File Offset: 0x004138FC
		// (set) Token: 0x0600FF54 RID: 65364 RVA: 0x00089636 File Offset: 0x00087836
		public unsafe float OrientationClearRadiusGarden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusGarden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusGarden)) = value;
			}
		}

		// Token: 0x170052B0 RID: 21168
		// (get) Token: 0x0600FF55 RID: 65365 RVA: 0x00415724 File Offset: 0x00413924
		// (set) Token: 0x0600FF56 RID: 65366 RVA: 0x00089651 File Offset: 0x00087851
		public unsafe float OrientationClearRadiusGardenTree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusGardenTree);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_OrientationClearRadiusGardenTree)) = value;
			}
		}

		// Token: 0x170052B1 RID: 21169
		// (get) Token: 0x0600FF57 RID: 65367 RVA: 0x0041574C File Offset: 0x0041394C
		// (set) Token: 0x0600FF58 RID: 65368 RVA: 0x0008966C File Offset: 0x0008786C
		public unsafe GameObject ScanMarkerVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanMarkerVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanMarkerVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052B2 RID: 21170
		// (get) Token: 0x0600FF59 RID: 65369 RVA: 0x0041577C File Offset: 0x0041397C
		// (set) Token: 0x0600FF5A RID: 65370 RVA: 0x0008968B File Offset: 0x0008788B
		public unsafe float ScanMarkerDelayOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanMarkerDelayOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_ScanMarkerDelayOffset)) = value;
			}
		}

		// Token: 0x170052B3 RID: 21171
		// (get) Token: 0x0600FF5B RID: 65371 RVA: 0x004157A4 File Offset: 0x004139A4
		// (set) Token: 0x0600FF5C RID: 65372 RVA: 0x000896A6 File Offset: 0x000878A6
		public unsafe GameObject QuantumDroneResourceVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_QuantumDroneResourceVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_QuantumDroneResourceVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052B4 RID: 21172
		// (get) Token: 0x0600FF5D RID: 65373 RVA: 0x004157D4 File Offset: 0x004139D4
		// (set) Token: 0x0600FF5E RID: 65374 RVA: 0x000896C5 File Offset: 0x000878C5
		public unsafe float FailsafeTeleportBackSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_FailsafeTeleportBackSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_FailsafeTeleportBackSpeed)) = value;
			}
		}

		// Token: 0x170052B5 RID: 21173
		// (get) Token: 0x0600FF5F RID: 65375 RVA: 0x004157FC File Offset: 0x004139FC
		// (set) Token: 0x0600FF60 RID: 65376 RVA: 0x000896E0 File Offset: 0x000878E0
		public unsafe GameObject DespawnPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DespawnPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.NativeFieldInfoPtr_DespawnPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A58C RID: 42380
		private static readonly IntPtr NativeFieldInfoPtr__energyModeToMoveMetadata;

		// Token: 0x0400A58D RID: 42381
		private static readonly IntPtr NativeFieldInfoPtr_DumpAmmoHorOffsetRange;

		// Token: 0x0400A58E RID: 42382
		private static readonly IntPtr NativeFieldInfoPtr_DumpAmmoVerOffset;

		// Token: 0x0400A58F RID: 42383
		private static readonly IntPtr NativeFieldInfoPtr_DumpAmmoEffectDur;

		// Token: 0x0400A590 RID: 42384
		private static readonly IntPtr NativeFieldInfoPtr_DumpAmmoSpawnTValue;

		// Token: 0x0400A591 RID: 42385
		private static readonly IntPtr NativeFieldInfoPtr_AvoidanceMask;

		// Token: 0x0400A592 RID: 42386
		private static readonly IntPtr NativeFieldInfoPtr_GatherTimePerItem;

		// Token: 0x0400A593 RID: 42387
		private static readonly IntPtr NativeFieldInfoPtr_DepositTimePerItem;

		// Token: 0x0400A594 RID: 42388
		private static readonly IntPtr NativeFieldInfoPtr_PauseBeforeStartCollectSequence;

		// Token: 0x0400A595 RID: 42389
		private static readonly IntPtr NativeFieldInfoPtr_PauseBetweenCollectDur;

		// Token: 0x0400A596 RID: 42390
		private static readonly IntPtr NativeFieldInfoPtr_LightMoteEffectDur;

		// Token: 0x0400A597 RID: 42391
		private static readonly IntPtr NativeFieldInfoPtr_PauseAfterLightMoteDur;

		// Token: 0x0400A598 RID: 42392
		private static readonly IntPtr NativeFieldInfoPtr_CollectZapDur;

		// Token: 0x0400A599 RID: 42393
		private static readonly IntPtr NativeFieldInfoPtr_ScanOrientAttempts;

		// Token: 0x0400A59A RID: 42394
		private static readonly IntPtr NativeFieldInfoPtr_ScanSphereCastMaxDist;

		// Token: 0x0400A59B RID: 42395
		private static readonly IntPtr NativeFieldInfoPtr_ScanSphereCastRadius;

		// Token: 0x0400A59C RID: 42396
		private static readonly IntPtr NativeFieldInfoPtr_ScanConeAngle;

		// Token: 0x0400A59D RID: 42397
		private static readonly IntPtr NativeFieldInfoPtr_OffsetWhereZapEnds;

		// Token: 0x0400A59E RID: 42398
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistHor;

		// Token: 0x0400A59F RID: 42399
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistVer;

		// Token: 0x0400A5A0 RID: 42400
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadius;

		// Token: 0x0400A5A1 RID: 42401
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistHorFree;

		// Token: 0x0400A5A2 RID: 42402
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistVerFree;

		// Token: 0x0400A5A3 RID: 42403
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadiusFree;

		// Token: 0x0400A5A4 RID: 42404
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistHorPlot;

		// Token: 0x0400A5A5 RID: 42405
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistVerPlot;

		// Token: 0x0400A5A6 RID: 42406
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadiusPlot;

		// Token: 0x0400A5A7 RID: 42407
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistHorInc;

		// Token: 0x0400A5A8 RID: 42408
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistVerInc;

		// Token: 0x0400A5A9 RID: 42409
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadiusInc;

		// Token: 0x0400A5AA RID: 42410
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistHorPond;

		// Token: 0x0400A5AB RID: 42411
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistVerPond;

		// Token: 0x0400A5AC RID: 42412
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadiusPond;

		// Token: 0x0400A5AD RID: 42413
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistHorGarden;

		// Token: 0x0400A5AE RID: 42414
		private static readonly IntPtr NativeFieldInfoPtr_ScanDistVerGarden;

		// Token: 0x0400A5AF RID: 42415
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadiusGarden;

		// Token: 0x0400A5B0 RID: 42416
		private static readonly IntPtr NativeFieldInfoPtr_OrientationClearRadiusGardenTree;

		// Token: 0x0400A5B1 RID: 42417
		private static readonly IntPtr NativeFieldInfoPtr_ScanMarkerVFX;

		// Token: 0x0400A5B2 RID: 42418
		private static readonly IntPtr NativeFieldInfoPtr_ScanMarkerDelayOffset;

		// Token: 0x0400A5B3 RID: 42419
		private static readonly IntPtr NativeFieldInfoPtr_QuantumDroneResourceVFX;

		// Token: 0x0400A5B4 RID: 42420
		private static readonly IntPtr NativeFieldInfoPtr_FailsafeTeleportBackSpeed;

		// Token: 0x0400A5B5 RID: 42421
		private static readonly IntPtr NativeFieldInfoPtr_DespawnPrefab;

		// Token: 0x0400A5B6 RID: 42422
		private static readonly IntPtr NativeMethodInfoPtr_get_EnergyModeToMoveMetadata_Public_get_List_1_MoveMetadataEntry_0;

		// Token: 0x0400A5B7 RID: 42423
		private static readonly IntPtr NativeMethodInfoPtr_GetMoveMetadata_Public_RanchDroneMoveMetadata_EnergyMode_0;

		// Token: 0x0400A5B8 RID: 42424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020017AB RID: 6059
		[Serializable]
		public class MoveMetadataEntry : Il2CppSystem.Object
		{
			// Token: 0x06019450 RID: 103504 RVA: 0x005E6138 File Offset: 0x005E4338
			// Note: this type is marked as 'beforefieldinit'.
			static MoveMetadataEntry()
			{
				Il2CppClassPointerStore<RanchDroneConfig.MoveMetadataEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "MoveMetadataEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneConfig.MoveMetadataEntry>.NativeClassPtr);
				RanchDroneConfig.MoveMetadataEntry.NativeFieldInfoPtr_EnergyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig.MoveMetadataEntry>.NativeClassPtr, "EnergyMode");
				RanchDroneConfig.MoveMetadataEntry.NativeFieldInfoPtr_MoveMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig.MoveMetadataEntry>.NativeClassPtr, "MoveMetadata");
				RanchDroneConfig.MoveMetadataEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneConfig.MoveMetadataEntry>.NativeClassPtr, 100694504);
			}

			// Token: 0x06019451 RID: 103505 RVA: 0x005E61A0 File Offset: 0x005E43A0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MoveMetadataEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneConfig.MoveMetadataEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneConfig.MoveMetadataEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019452 RID: 103506 RVA: 0x000D3499 File Offset: 0x000D1699
			public MoveMetadataEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008130 RID: 33072
			// (get) Token: 0x06019453 RID: 103507 RVA: 0x005E61DC File Offset: 0x005E43DC
			// (set) Token: 0x06019454 RID: 103508 RVA: 0x000D34A2 File Offset: 0x000D16A2
			public unsafe EnergyMode EnergyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.MoveMetadataEntry.NativeFieldInfoPtr_EnergyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.MoveMetadataEntry.NativeFieldInfoPtr_EnergyMode)) = value;
				}
			}

			// Token: 0x17008131 RID: 33073
			// (get) Token: 0x06019455 RID: 103509 RVA: 0x005E6204 File Offset: 0x005E4404
			// (set) Token: 0x06019456 RID: 103510 RVA: 0x000D34BD File Offset: 0x000D16BD
			public unsafe RanchDroneMoveMetadata MoveMetadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.MoveMetadataEntry.NativeFieldInfoPtr_MoveMetadata);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMoveMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.MoveMetadataEntry.NativeFieldInfoPtr_MoveMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010554 RID: 66900
			private static readonly IntPtr NativeFieldInfoPtr_EnergyMode;

			// Token: 0x04010555 RID: 66901
			private static readonly IntPtr NativeFieldInfoPtr_MoveMetadata;

			// Token: 0x04010556 RID: 66902
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020017AC RID: 6060
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneConfig+<>c__DisplayClass4_0")]
		public sealed class __c__DisplayClass4_0 : Il2CppSystem.Object
		{
			// Token: 0x06019457 RID: 103511 RVA: 0x005E6234 File Offset: 0x005E4434
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<RanchDroneConfig.__c__DisplayClass4_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneConfig>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneConfig.__c__DisplayClass4_0>.NativeClassPtr);
				RanchDroneConfig.__c__DisplayClass4_0.NativeFieldInfoPtr_energyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneConfig.__c__DisplayClass4_0>.NativeClassPtr, "energyMode");
				RanchDroneConfig.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneConfig.__c__DisplayClass4_0>.NativeClassPtr, 100694505);
				RanchDroneConfig.__c__DisplayClass4_0.NativeMethodInfoPtr__GetMoveMetadata_b__0_Internal_Boolean_MoveMetadataEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneConfig.__c__DisplayClass4_0>.NativeClassPtr, 100694506);
			}

			// Token: 0x06019458 RID: 103512 RVA: 0x005E629C File Offset: 0x005E449C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneConfig.__c__DisplayClass4_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneConfig.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019459 RID: 103513 RVA: 0x005E62D8 File Offset: 0x005E44D8
			[CallerCount(0)]
			public unsafe bool _GetMoveMetadata_b__0(RanchDroneConfig.MoveMetadataEntry e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneConfig.__c__DisplayClass4_0.NativeMethodInfoPtr__GetMoveMetadata_b__0_Internal_Boolean_MoveMetadataEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601945A RID: 103514 RVA: 0x000D34DC File Offset: 0x000D16DC
			public __c__DisplayClass4_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008132 RID: 33074
			// (get) Token: 0x0601945B RID: 103515 RVA: 0x005E6328 File Offset: 0x005E4528
			// (set) Token: 0x0601945C RID: 103516 RVA: 0x000D34E5 File Offset: 0x000D16E5
			public unsafe EnergyMode energyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.__c__DisplayClass4_0.NativeFieldInfoPtr_energyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneConfig.__c__DisplayClass4_0.NativeFieldInfoPtr_energyMode)) = value;
				}
			}

			// Token: 0x04010557 RID: 66903
			private static readonly IntPtr NativeFieldInfoPtr_energyMode;

			// Token: 0x04010558 RID: 66904
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010559 RID: 66905
			private static readonly IntPtr NativeMethodInfoPtr__GetMoveMetadata_b__0_Internal_Boolean_MoveMetadataEntry_0;
		}
	}
}
