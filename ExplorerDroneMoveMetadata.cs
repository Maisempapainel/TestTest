using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C02 RID: 3074
	public class ExplorerDroneMoveMetadata : ScriptableObject
	{
		// Token: 0x0600FA9B RID: 64155 RVA: 0x00406D9C File Offset: 0x00404F9C
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneMoveMetadata()
		{
			Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDroneMoveMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr);
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__movementForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_movementForce");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_rotationFacingForce");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingStability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_rotationFacingStability");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__spinStabilizationFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_spinStabilizationFactor");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__targetArriveRadiusSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_targetArriveRadiusSqr");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__droneForceMagnitudeOverSplineCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_droneForceMagnitudeOverSplineCurve");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__distanceBetweenForces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_distanceBetweenForces");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__landingSlowdownPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_landingSlowdownPercentage");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__landingVelocityMagnitudeSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_landingVelocityMagnitudeSqr");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationChance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_teleportationChance");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_teleportationSpeed");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationPercentageMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_teleportationPercentageMin");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationPercentageMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_teleportationPercentageMax");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__minTeleportationDistanceSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_minTeleportationDistanceSqr");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__minTeleportationDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_minTeleportationDuration");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__maxTeleportationDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_maxTeleportationDuration");
			ExplorerDroneMoveMetadata.NativeFieldInfoPtr__compAcqDronePathingMaxSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, "_compAcqDronePathingMaxSpeed");
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MovementForce_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694035);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingForce_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694036);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingStability_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694037);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_SpinStabilizationFactor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694038);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TargetArriveRadiusSqr_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694039);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_DroneForceMagnitudeOverSplineCurve_Public_get_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694040);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_DistanceBetweenForces_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694041);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_LandingSlowdownPercentage_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694042);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_LandingVelocityMagnitudeSqr_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694043);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationChance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694044);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694045);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationPercentageMin_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694046);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationPercentageMax_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694047);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MinTeleportationDistanceSqr_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694048);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MinTeleportationDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694049);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MaxTeleportationDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694050);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_CompAcqDronePathingMaxSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694051);
			ExplorerDroneMoveMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr, 100694052);
		}

		// Token: 0x170050DF RID: 20703
		// (get) Token: 0x0600FA9C RID: 64156 RVA: 0x00407088 File Offset: 0x00405288
		public unsafe float MovementForce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MovementForce_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E0 RID: 20704
		// (get) Token: 0x0600FA9D RID: 64157 RVA: 0x004070C4 File Offset: 0x004052C4
		public unsafe float RotationFacingForce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingForce_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E1 RID: 20705
		// (get) Token: 0x0600FA9E RID: 64158 RVA: 0x00407100 File Offset: 0x00405300
		public unsafe float RotationFacingStability
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingStability_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E2 RID: 20706
		// (get) Token: 0x0600FA9F RID: 64159 RVA: 0x0040713C File Offset: 0x0040533C
		public unsafe float SpinStabilizationFactor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_SpinStabilizationFactor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E3 RID: 20707
		// (get) Token: 0x0600FAA0 RID: 64160 RVA: 0x00407178 File Offset: 0x00405378
		public unsafe float TargetArriveRadiusSqr
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29080, RefRangeEnd = 29081, XrefRangeStart = 29080, XrefRangeEnd = 29081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TargetArriveRadiusSqr_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E4 RID: 20708
		// (get) Token: 0x0600FAA1 RID: 64161 RVA: 0x004071B4 File Offset: 0x004053B4
		public unsafe AnimationCurve DroneForceMagnitudeOverSplineCurve
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_DroneForceMagnitudeOverSplineCurve_Public_get_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
			}
		}

		// Token: 0x170050E5 RID: 20709
		// (get) Token: 0x0600FAA2 RID: 64162 RVA: 0x004071F4 File Offset: 0x004053F4
		public unsafe float DistanceBetweenForces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_DistanceBetweenForces_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E6 RID: 20710
		// (get) Token: 0x0600FAA3 RID: 64163 RVA: 0x00407230 File Offset: 0x00405430
		public unsafe float LandingSlowdownPercentage
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_LandingSlowdownPercentage_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E7 RID: 20711
		// (get) Token: 0x0600FAA4 RID: 64164 RVA: 0x0040726C File Offset: 0x0040546C
		public unsafe float LandingVelocityMagnitudeSqr
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29050, RefRangeEnd = 29051, XrefRangeStart = 29050, XrefRangeEnd = 29051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_LandingVelocityMagnitudeSqr_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E8 RID: 20712
		// (get) Token: 0x0600FAA5 RID: 64165 RVA: 0x004072A8 File Offset: 0x004054A8
		public unsafe float TeleportationChance
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 94959, RefRangeEnd = 94960, XrefRangeStart = 94959, XrefRangeEnd = 94960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationChance_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050E9 RID: 20713
		// (get) Token: 0x0600FAA6 RID: 64166 RVA: 0x004072E4 File Offset: 0x004054E4
		public unsafe float TeleportationSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050EA RID: 20714
		// (get) Token: 0x0600FAA7 RID: 64167 RVA: 0x00407320 File Offset: 0x00405520
		public unsafe float TeleportationPercentageMin
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationPercentageMin_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050EB RID: 20715
		// (get) Token: 0x0600FAA8 RID: 64168 RVA: 0x0040735C File Offset: 0x0040555C
		public unsafe float TeleportationPercentageMax
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_TeleportationPercentageMax_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050EC RID: 20716
		// (get) Token: 0x0600FAA9 RID: 64169 RVA: 0x00407398 File Offset: 0x00405598
		public unsafe float MinTeleportationDistanceSqr
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MinTeleportationDistanceSqr_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050ED RID: 20717
		// (get) Token: 0x0600FAAA RID: 64170 RVA: 0x004073D4 File Offset: 0x004055D4
		public unsafe float MinTeleportationDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MinTeleportationDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050EE RID: 20718
		// (get) Token: 0x0600FAAB RID: 64171 RVA: 0x00407410 File Offset: 0x00405610
		public unsafe float MaxTeleportationDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_MaxTeleportationDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170050EF RID: 20719
		// (get) Token: 0x0600FAAC RID: 64172 RVA: 0x0040744C File Offset: 0x0040564C
		public unsafe float CompAcqDronePathingMaxSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr_get_CompAcqDronePathingMaxSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FAAD RID: 64173 RVA: 0x00407488 File Offset: 0x00405688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 318349, XrefRangeEnd = 318350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneMoveMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneMoveMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneMoveMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FAAE RID: 64174 RVA: 0x00086AAE File Offset: 0x00084CAE
		public ExplorerDroneMoveMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170050CE RID: 20686
		// (get) Token: 0x0600FAAF RID: 64175 RVA: 0x004074C4 File Offset: 0x004056C4
		// (set) Token: 0x0600FAB0 RID: 64176 RVA: 0x00086AB7 File Offset: 0x00084CB7
		public unsafe float _movementForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__movementForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__movementForce)) = value;
			}
		}

		// Token: 0x170050CF RID: 20687
		// (get) Token: 0x0600FAB1 RID: 64177 RVA: 0x004074EC File Offset: 0x004056EC
		// (set) Token: 0x0600FAB2 RID: 64178 RVA: 0x00086AD2 File Offset: 0x00084CD2
		public unsafe float _rotationFacingForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingForce)) = value;
			}
		}

		// Token: 0x170050D0 RID: 20688
		// (get) Token: 0x0600FAB3 RID: 64179 RVA: 0x00407514 File Offset: 0x00405714
		// (set) Token: 0x0600FAB4 RID: 64180 RVA: 0x00086AED File Offset: 0x00084CED
		public unsafe float _rotationFacingStability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingStability);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingStability)) = value;
			}
		}

		// Token: 0x170050D1 RID: 20689
		// (get) Token: 0x0600FAB5 RID: 64181 RVA: 0x0040753C File Offset: 0x0040573C
		// (set) Token: 0x0600FAB6 RID: 64182 RVA: 0x00086B08 File Offset: 0x00084D08
		public unsafe float _spinStabilizationFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__spinStabilizationFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__spinStabilizationFactor)) = value;
			}
		}

		// Token: 0x170050D2 RID: 20690
		// (get) Token: 0x0600FAB7 RID: 64183 RVA: 0x00407564 File Offset: 0x00405764
		// (set) Token: 0x0600FAB8 RID: 64184 RVA: 0x00086B23 File Offset: 0x00084D23
		public unsafe float _targetArriveRadiusSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__targetArriveRadiusSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__targetArriveRadiusSqr)) = value;
			}
		}

		// Token: 0x170050D3 RID: 20691
		// (get) Token: 0x0600FAB9 RID: 64185 RVA: 0x0040758C File Offset: 0x0040578C
		// (set) Token: 0x0600FABA RID: 64186 RVA: 0x00086B3E File Offset: 0x00084D3E
		public unsafe AnimationCurve _droneForceMagnitudeOverSplineCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__droneForceMagnitudeOverSplineCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__droneForceMagnitudeOverSplineCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050D4 RID: 20692
		// (get) Token: 0x0600FABB RID: 64187 RVA: 0x004075BC File Offset: 0x004057BC
		// (set) Token: 0x0600FABC RID: 64188 RVA: 0x00086B5D File Offset: 0x00084D5D
		public unsafe float _distanceBetweenForces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__distanceBetweenForces);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__distanceBetweenForces)) = value;
			}
		}

		// Token: 0x170050D5 RID: 20693
		// (get) Token: 0x0600FABD RID: 64189 RVA: 0x004075E4 File Offset: 0x004057E4
		// (set) Token: 0x0600FABE RID: 64190 RVA: 0x00086B78 File Offset: 0x00084D78
		public unsafe float _landingSlowdownPercentage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__landingSlowdownPercentage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__landingSlowdownPercentage)) = value;
			}
		}

		// Token: 0x170050D6 RID: 20694
		// (get) Token: 0x0600FABF RID: 64191 RVA: 0x0040760C File Offset: 0x0040580C
		// (set) Token: 0x0600FAC0 RID: 64192 RVA: 0x00086B93 File Offset: 0x00084D93
		public unsafe float _landingVelocityMagnitudeSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__landingVelocityMagnitudeSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__landingVelocityMagnitudeSqr)) = value;
			}
		}

		// Token: 0x170050D7 RID: 20695
		// (get) Token: 0x0600FAC1 RID: 64193 RVA: 0x00407634 File Offset: 0x00405834
		// (set) Token: 0x0600FAC2 RID: 64194 RVA: 0x00086BAE File Offset: 0x00084DAE
		public unsafe float _teleportationChance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationChance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationChance)) = value;
			}
		}

		// Token: 0x170050D8 RID: 20696
		// (get) Token: 0x0600FAC3 RID: 64195 RVA: 0x0040765C File Offset: 0x0040585C
		// (set) Token: 0x0600FAC4 RID: 64196 RVA: 0x00086BC9 File Offset: 0x00084DC9
		public unsafe float _teleportationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationSpeed)) = value;
			}
		}

		// Token: 0x170050D9 RID: 20697
		// (get) Token: 0x0600FAC5 RID: 64197 RVA: 0x00407684 File Offset: 0x00405884
		// (set) Token: 0x0600FAC6 RID: 64198 RVA: 0x00086BE4 File Offset: 0x00084DE4
		public unsafe float _teleportationPercentageMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationPercentageMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationPercentageMin)) = value;
			}
		}

		// Token: 0x170050DA RID: 20698
		// (get) Token: 0x0600FAC7 RID: 64199 RVA: 0x004076AC File Offset: 0x004058AC
		// (set) Token: 0x0600FAC8 RID: 64200 RVA: 0x00086BFF File Offset: 0x00084DFF
		public unsafe float _teleportationPercentageMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationPercentageMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__teleportationPercentageMax)) = value;
			}
		}

		// Token: 0x170050DB RID: 20699
		// (get) Token: 0x0600FAC9 RID: 64201 RVA: 0x004076D4 File Offset: 0x004058D4
		// (set) Token: 0x0600FACA RID: 64202 RVA: 0x00086C1A File Offset: 0x00084E1A
		public unsafe float _minTeleportationDistanceSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__minTeleportationDistanceSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__minTeleportationDistanceSqr)) = value;
			}
		}

		// Token: 0x170050DC RID: 20700
		// (get) Token: 0x0600FACB RID: 64203 RVA: 0x004076FC File Offset: 0x004058FC
		// (set) Token: 0x0600FACC RID: 64204 RVA: 0x00086C35 File Offset: 0x00084E35
		public unsafe float _minTeleportationDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__minTeleportationDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__minTeleportationDuration)) = value;
			}
		}

		// Token: 0x170050DD RID: 20701
		// (get) Token: 0x0600FACD RID: 64205 RVA: 0x00407724 File Offset: 0x00405924
		// (set) Token: 0x0600FACE RID: 64206 RVA: 0x00086C50 File Offset: 0x00084E50
		public unsafe float _maxTeleportationDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__maxTeleportationDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__maxTeleportationDuration)) = value;
			}
		}

		// Token: 0x170050DE RID: 20702
		// (get) Token: 0x0600FACF RID: 64207 RVA: 0x0040774C File Offset: 0x0040594C
		// (set) Token: 0x0600FAD0 RID: 64208 RVA: 0x00086C6B File Offset: 0x00084E6B
		public unsafe float _compAcqDronePathingMaxSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__compAcqDronePathingMaxSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneMoveMetadata.NativeFieldInfoPtr__compAcqDronePathingMaxSpeed)) = value;
			}
		}

		// Token: 0x0400A2B9 RID: 41657
		private static readonly IntPtr NativeFieldInfoPtr__movementForce;

		// Token: 0x0400A2BA RID: 41658
		private static readonly IntPtr NativeFieldInfoPtr__rotationFacingForce;

		// Token: 0x0400A2BB RID: 41659
		private static readonly IntPtr NativeFieldInfoPtr__rotationFacingStability;

		// Token: 0x0400A2BC RID: 41660
		private static readonly IntPtr NativeFieldInfoPtr__spinStabilizationFactor;

		// Token: 0x0400A2BD RID: 41661
		private static readonly IntPtr NativeFieldInfoPtr__targetArriveRadiusSqr;

		// Token: 0x0400A2BE RID: 41662
		private static readonly IntPtr NativeFieldInfoPtr__droneForceMagnitudeOverSplineCurve;

		// Token: 0x0400A2BF RID: 41663
		private static readonly IntPtr NativeFieldInfoPtr__distanceBetweenForces;

		// Token: 0x0400A2C0 RID: 41664
		private static readonly IntPtr NativeFieldInfoPtr__landingSlowdownPercentage;

		// Token: 0x0400A2C1 RID: 41665
		private static readonly IntPtr NativeFieldInfoPtr__landingVelocityMagnitudeSqr;

		// Token: 0x0400A2C2 RID: 41666
		private static readonly IntPtr NativeFieldInfoPtr__teleportationChance;

		// Token: 0x0400A2C3 RID: 41667
		private static readonly IntPtr NativeFieldInfoPtr__teleportationSpeed;

		// Token: 0x0400A2C4 RID: 41668
		private static readonly IntPtr NativeFieldInfoPtr__teleportationPercentageMin;

		// Token: 0x0400A2C5 RID: 41669
		private static readonly IntPtr NativeFieldInfoPtr__teleportationPercentageMax;

		// Token: 0x0400A2C6 RID: 41670
		private static readonly IntPtr NativeFieldInfoPtr__minTeleportationDistanceSqr;

		// Token: 0x0400A2C7 RID: 41671
		private static readonly IntPtr NativeFieldInfoPtr__minTeleportationDuration;

		// Token: 0x0400A2C8 RID: 41672
		private static readonly IntPtr NativeFieldInfoPtr__maxTeleportationDuration;

		// Token: 0x0400A2C9 RID: 41673
		private static readonly IntPtr NativeFieldInfoPtr__compAcqDronePathingMaxSpeed;

		// Token: 0x0400A2CA RID: 41674
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementForce_Public_get_Single_0;

		// Token: 0x0400A2CB RID: 41675
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFacingForce_Public_get_Single_0;

		// Token: 0x0400A2CC RID: 41676
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFacingStability_Public_get_Single_0;

		// Token: 0x0400A2CD RID: 41677
		private static readonly IntPtr NativeMethodInfoPtr_get_SpinStabilizationFactor_Public_get_Single_0;

		// Token: 0x0400A2CE RID: 41678
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetArriveRadiusSqr_Public_get_Single_0;

		// Token: 0x0400A2CF RID: 41679
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneForceMagnitudeOverSplineCurve_Public_get_AnimationCurve_0;

		// Token: 0x0400A2D0 RID: 41680
		private static readonly IntPtr NativeMethodInfoPtr_get_DistanceBetweenForces_Public_get_Single_0;

		// Token: 0x0400A2D1 RID: 41681
		private static readonly IntPtr NativeMethodInfoPtr_get_LandingSlowdownPercentage_Public_get_Single_0;

		// Token: 0x0400A2D2 RID: 41682
		private static readonly IntPtr NativeMethodInfoPtr_get_LandingVelocityMagnitudeSqr_Public_get_Single_0;

		// Token: 0x0400A2D3 RID: 41683
		private static readonly IntPtr NativeMethodInfoPtr_get_TeleportationChance_Public_get_Single_0;

		// Token: 0x0400A2D4 RID: 41684
		private static readonly IntPtr NativeMethodInfoPtr_get_TeleportationSpeed_Public_get_Single_0;

		// Token: 0x0400A2D5 RID: 41685
		private static readonly IntPtr NativeMethodInfoPtr_get_TeleportationPercentageMin_Public_get_Single_0;

		// Token: 0x0400A2D6 RID: 41686
		private static readonly IntPtr NativeMethodInfoPtr_get_TeleportationPercentageMax_Public_get_Single_0;

		// Token: 0x0400A2D7 RID: 41687
		private static readonly IntPtr NativeMethodInfoPtr_get_MinTeleportationDistanceSqr_Public_get_Single_0;

		// Token: 0x0400A2D8 RID: 41688
		private static readonly IntPtr NativeMethodInfoPtr_get_MinTeleportationDuration_Public_get_Single_0;

		// Token: 0x0400A2D9 RID: 41689
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxTeleportationDuration_Public_get_Single_0;

		// Token: 0x0400A2DA RID: 41690
		private static readonly IntPtr NativeMethodInfoPtr_get_CompAcqDronePathingMaxSpeed_Public_get_Single_0;

		// Token: 0x0400A2DB RID: 41691
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
