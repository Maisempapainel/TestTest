using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C27 RID: 3111
	public class RanchDroneMoveMetadata : ScriptableObject
	{
		// Token: 0x0600FFDB RID: 65499 RVA: 0x00416EB4 File Offset: 0x004150B4
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneMoveMetadata()
		{
			Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneMoveMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr);
			RanchDroneMoveMetadata.NativeFieldInfoPtr__maxDistanceToNodeSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_maxDistanceToNodeSqr");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__movementForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_movementForce");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_rotationFacingForce");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingStability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_rotationFacingStability");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__spinStabilizationFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_spinStabilizationFactor");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__nodeArriveRadiusSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_nodeArriveRadiusSqr");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__pathingMaxSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_pathingMaxSpeed");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__avoidanceMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_avoidanceMask");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__avoidanceWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_avoidanceWeight");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_AvoidanceWhiskerDistanceScalar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "AvoidanceWhiskerDistanceScalar");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_AvoidanceWhiskerDistanceMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "AvoidanceWhiskerDistanceMax");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__targetArriveRadiusSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_targetArriveRadiusSqr");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSlowdownToSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSlowdownToSpeed");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSlowdownTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSlowdownTime");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineStartHandleLengthRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineStartHandleLengthRatio");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineEndHandleLengthRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineEndHandleLengthRatio");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineEvaluationCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineEvaluationCurve");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineDurScalar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineDurScalar");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineDurMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineDurMin");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineSpeedMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineSpeedMin");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineSpeedMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineSpeedMax");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineMaxPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineMaxPitch");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedRampDur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineRotateSpeedRampDur");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineRotateSpeedMax");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalSplineRotateSpeedCurve");
			RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalInPlaceRotateSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "ArrivalInPlaceRotateSpeed");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__flourishChance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_flourishChance");
			RanchDroneMoveMetadata.NativeFieldInfoPtr__flourishCooldownSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, "_flourishCooldownSec");
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_MovementForce_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694540);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingForce_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694541);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingStability_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694542);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_SpinStabilizationFactor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694543);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_AvoidanceMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694544);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_NodeArriveRadiusSqr_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694545);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_TargetArriveRadiusSqr_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694546);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_MaxDistanceToNodeSqr_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694547);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_AvoidanceWeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694548);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_PathingMaxSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694549);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_FlourishChance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694550);
			RanchDroneMoveMetadata.NativeMethodInfoPtr_get_FlourishCooldownSec_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694551);
			RanchDroneMoveMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr, 100694552);
		}

		// Token: 0x170052FE RID: 21246
		// (get) Token: 0x0600FFDC RID: 65500 RVA: 0x00417218 File Offset: 0x00415418
		public unsafe float MovementForce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_MovementForce_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170052FF RID: 21247
		// (get) Token: 0x0600FFDD RID: 65501 RVA: 0x00417254 File Offset: 0x00415454
		public unsafe float RotationFacingForce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingForce_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005300 RID: 21248
		// (get) Token: 0x0600FFDE RID: 65502 RVA: 0x00417290 File Offset: 0x00415490
		public unsafe float RotationFacingStability
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_RotationFacingStability_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005301 RID: 21249
		// (get) Token: 0x0600FFDF RID: 65503 RVA: 0x004172CC File Offset: 0x004154CC
		public unsafe float SpinStabilizationFactor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29080, RefRangeEnd = 29081, XrefRangeStart = 29080, XrefRangeEnd = 29081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_SpinStabilizationFactor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005302 RID: 21250
		// (get) Token: 0x0600FFE0 RID: 65504 RVA: 0x00417308 File Offset: 0x00415508
		public unsafe LayerMask AvoidanceMask
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 99565, RefRangeEnd = 99566, XrefRangeStart = 99565, XrefRangeEnd = 99566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_AvoidanceMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005303 RID: 21251
		// (get) Token: 0x0600FFE1 RID: 65505 RVA: 0x00417344 File Offset: 0x00415544
		public unsafe float NodeArriveRadiusSqr
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_NodeArriveRadiusSqr_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005304 RID: 21252
		// (get) Token: 0x0600FFE2 RID: 65506 RVA: 0x00417380 File Offset: 0x00415580
		public unsafe float TargetArriveRadiusSqr
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 94959, RefRangeEnd = 94960, XrefRangeStart = 94959, XrefRangeEnd = 94960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_TargetArriveRadiusSqr_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005305 RID: 21253
		// (get) Token: 0x0600FFE3 RID: 65507 RVA: 0x004173BC File Offset: 0x004155BC
		public unsafe float MaxDistanceToNodeSqr
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_MaxDistanceToNodeSqr_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005306 RID: 21254
		// (get) Token: 0x0600FFE4 RID: 65508 RVA: 0x004173F8 File Offset: 0x004155F8
		public unsafe float AvoidanceWeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_AvoidanceWeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005307 RID: 21255
		// (get) Token: 0x0600FFE5 RID: 65509 RVA: 0x00417434 File Offset: 0x00415634
		public unsafe float PathingMaxSpeed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_PathingMaxSpeed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005308 RID: 21256
		// (get) Token: 0x0600FFE6 RID: 65510 RVA: 0x00417470 File Offset: 0x00415670
		public unsafe float FlourishChance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_FlourishChance_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005309 RID: 21257
		// (get) Token: 0x0600FFE7 RID: 65511 RVA: 0x004174AC File Offset: 0x004156AC
		public unsafe float FlourishCooldownSec
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr_get_FlourishCooldownSec_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FFE8 RID: 65512 RVA: 0x004174E8 File Offset: 0x004156E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322258, XrefRangeEnd = 322260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneMoveMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneMoveMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMoveMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FFE9 RID: 65513 RVA: 0x00089BC9 File Offset: 0x00087DC9
		public RanchDroneMoveMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170052E2 RID: 21218
		// (get) Token: 0x0600FFEA RID: 65514 RVA: 0x00417524 File Offset: 0x00415724
		// (set) Token: 0x0600FFEB RID: 65515 RVA: 0x00089BD2 File Offset: 0x00087DD2
		public unsafe float _maxDistanceToNodeSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__maxDistanceToNodeSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__maxDistanceToNodeSqr)) = value;
			}
		}

		// Token: 0x170052E3 RID: 21219
		// (get) Token: 0x0600FFEC RID: 65516 RVA: 0x0041754C File Offset: 0x0041574C
		// (set) Token: 0x0600FFED RID: 65517 RVA: 0x00089BED File Offset: 0x00087DED
		public unsafe float _movementForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__movementForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__movementForce)) = value;
			}
		}

		// Token: 0x170052E4 RID: 21220
		// (get) Token: 0x0600FFEE RID: 65518 RVA: 0x00417574 File Offset: 0x00415774
		// (set) Token: 0x0600FFEF RID: 65519 RVA: 0x00089C08 File Offset: 0x00087E08
		public unsafe float _rotationFacingForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingForce)) = value;
			}
		}

		// Token: 0x170052E5 RID: 21221
		// (get) Token: 0x0600FFF0 RID: 65520 RVA: 0x0041759C File Offset: 0x0041579C
		// (set) Token: 0x0600FFF1 RID: 65521 RVA: 0x00089C23 File Offset: 0x00087E23
		public unsafe float _rotationFacingStability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingStability);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__rotationFacingStability)) = value;
			}
		}

		// Token: 0x170052E6 RID: 21222
		// (get) Token: 0x0600FFF2 RID: 65522 RVA: 0x004175C4 File Offset: 0x004157C4
		// (set) Token: 0x0600FFF3 RID: 65523 RVA: 0x00089C3E File Offset: 0x00087E3E
		public unsafe float _spinStabilizationFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__spinStabilizationFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__spinStabilizationFactor)) = value;
			}
		}

		// Token: 0x170052E7 RID: 21223
		// (get) Token: 0x0600FFF4 RID: 65524 RVA: 0x004175EC File Offset: 0x004157EC
		// (set) Token: 0x0600FFF5 RID: 65525 RVA: 0x00089C59 File Offset: 0x00087E59
		public unsafe float _nodeArriveRadiusSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__nodeArriveRadiusSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__nodeArriveRadiusSqr)) = value;
			}
		}

		// Token: 0x170052E8 RID: 21224
		// (get) Token: 0x0600FFF6 RID: 65526 RVA: 0x00417614 File Offset: 0x00415814
		// (set) Token: 0x0600FFF7 RID: 65527 RVA: 0x00089C74 File Offset: 0x00087E74
		public unsafe float _pathingMaxSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__pathingMaxSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__pathingMaxSpeed)) = value;
			}
		}

		// Token: 0x170052E9 RID: 21225
		// (get) Token: 0x0600FFF8 RID: 65528 RVA: 0x0041763C File Offset: 0x0041583C
		// (set) Token: 0x0600FFF9 RID: 65529 RVA: 0x00089C8F File Offset: 0x00087E8F
		public unsafe LayerMask _avoidanceMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__avoidanceMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__avoidanceMask)) = value;
			}
		}

		// Token: 0x170052EA RID: 21226
		// (get) Token: 0x0600FFFA RID: 65530 RVA: 0x00417664 File Offset: 0x00415864
		// (set) Token: 0x0600FFFB RID: 65531 RVA: 0x00089CAA File Offset: 0x00087EAA
		public unsafe float _avoidanceWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__avoidanceWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__avoidanceWeight)) = value;
			}
		}

		// Token: 0x170052EB RID: 21227
		// (get) Token: 0x0600FFFC RID: 65532 RVA: 0x0041768C File Offset: 0x0041588C
		// (set) Token: 0x0600FFFD RID: 65533 RVA: 0x00089CC5 File Offset: 0x00087EC5
		public unsafe float AvoidanceWhiskerDistanceScalar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_AvoidanceWhiskerDistanceScalar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_AvoidanceWhiskerDistanceScalar)) = value;
			}
		}

		// Token: 0x170052EC RID: 21228
		// (get) Token: 0x0600FFFE RID: 65534 RVA: 0x004176B4 File Offset: 0x004158B4
		// (set) Token: 0x0600FFFF RID: 65535 RVA: 0x00089CE0 File Offset: 0x00087EE0
		public unsafe float AvoidanceWhiskerDistanceMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_AvoidanceWhiskerDistanceMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_AvoidanceWhiskerDistanceMax)) = value;
			}
		}

		// Token: 0x170052ED RID: 21229
		// (get) Token: 0x06010000 RID: 65536 RVA: 0x004176DC File Offset: 0x004158DC
		// (set) Token: 0x06010001 RID: 65537 RVA: 0x00089CFB File Offset: 0x00087EFB
		public unsafe float _targetArriveRadiusSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__targetArriveRadiusSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__targetArriveRadiusSqr)) = value;
			}
		}

		// Token: 0x170052EE RID: 21230
		// (get) Token: 0x06010002 RID: 65538 RVA: 0x00417704 File Offset: 0x00415904
		// (set) Token: 0x06010003 RID: 65539 RVA: 0x00089D16 File Offset: 0x00087F16
		public unsafe float ArrivalSlowdownToSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSlowdownToSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSlowdownToSpeed)) = value;
			}
		}

		// Token: 0x170052EF RID: 21231
		// (get) Token: 0x06010004 RID: 65540 RVA: 0x0041772C File Offset: 0x0041592C
		// (set) Token: 0x06010005 RID: 65541 RVA: 0x00089D31 File Offset: 0x00087F31
		public unsafe float ArrivalSlowdownTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSlowdownTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSlowdownTime)) = value;
			}
		}

		// Token: 0x170052F0 RID: 21232
		// (get) Token: 0x06010006 RID: 65542 RVA: 0x00417754 File Offset: 0x00415954
		// (set) Token: 0x06010007 RID: 65543 RVA: 0x00089D4C File Offset: 0x00087F4C
		public unsafe float ArrivalSplineStartHandleLengthRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineStartHandleLengthRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineStartHandleLengthRatio)) = value;
			}
		}

		// Token: 0x170052F1 RID: 21233
		// (get) Token: 0x06010008 RID: 65544 RVA: 0x0041777C File Offset: 0x0041597C
		// (set) Token: 0x06010009 RID: 65545 RVA: 0x00089D67 File Offset: 0x00087F67
		public unsafe float ArrivalSplineEndHandleLengthRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineEndHandleLengthRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineEndHandleLengthRatio)) = value;
			}
		}

		// Token: 0x170052F2 RID: 21234
		// (get) Token: 0x0601000A RID: 65546 RVA: 0x004177A4 File Offset: 0x004159A4
		// (set) Token: 0x0601000B RID: 65547 RVA: 0x00089D82 File Offset: 0x00087F82
		public unsafe AnimationCurve ArrivalSplineEvaluationCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineEvaluationCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineEvaluationCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052F3 RID: 21235
		// (get) Token: 0x0601000C RID: 65548 RVA: 0x004177D4 File Offset: 0x004159D4
		// (set) Token: 0x0601000D RID: 65549 RVA: 0x00089DA1 File Offset: 0x00087FA1
		public unsafe float ArrivalSplineDurScalar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineDurScalar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineDurScalar)) = value;
			}
		}

		// Token: 0x170052F4 RID: 21236
		// (get) Token: 0x0601000E RID: 65550 RVA: 0x004177FC File Offset: 0x004159FC
		// (set) Token: 0x0601000F RID: 65551 RVA: 0x00089DBC File Offset: 0x00087FBC
		public unsafe float ArrivalSplineDurMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineDurMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineDurMin)) = value;
			}
		}

		// Token: 0x170052F5 RID: 21237
		// (get) Token: 0x06010010 RID: 65552 RVA: 0x00417824 File Offset: 0x00415A24
		// (set) Token: 0x06010011 RID: 65553 RVA: 0x00089DD7 File Offset: 0x00087FD7
		public unsafe float ArrivalSplineSpeedMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineSpeedMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineSpeedMin)) = value;
			}
		}

		// Token: 0x170052F6 RID: 21238
		// (get) Token: 0x06010012 RID: 65554 RVA: 0x0041784C File Offset: 0x00415A4C
		// (set) Token: 0x06010013 RID: 65555 RVA: 0x00089DF2 File Offset: 0x00087FF2
		public unsafe float ArrivalSplineSpeedMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineSpeedMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineSpeedMax)) = value;
			}
		}

		// Token: 0x170052F7 RID: 21239
		// (get) Token: 0x06010014 RID: 65556 RVA: 0x00417874 File Offset: 0x00415A74
		// (set) Token: 0x06010015 RID: 65557 RVA: 0x00089E0D File Offset: 0x0008800D
		public unsafe float ArrivalSplineMaxPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineMaxPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineMaxPitch)) = value;
			}
		}

		// Token: 0x170052F8 RID: 21240
		// (get) Token: 0x06010016 RID: 65558 RVA: 0x0041789C File Offset: 0x00415A9C
		// (set) Token: 0x06010017 RID: 65559 RVA: 0x00089E28 File Offset: 0x00088028
		public unsafe float ArrivalSplineRotateSpeedRampDur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedRampDur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedRampDur)) = value;
			}
		}

		// Token: 0x170052F9 RID: 21241
		// (get) Token: 0x06010018 RID: 65560 RVA: 0x004178C4 File Offset: 0x00415AC4
		// (set) Token: 0x06010019 RID: 65561 RVA: 0x00089E43 File Offset: 0x00088043
		public unsafe float ArrivalSplineRotateSpeedMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedMax)) = value;
			}
		}

		// Token: 0x170052FA RID: 21242
		// (get) Token: 0x0601001A RID: 65562 RVA: 0x004178EC File Offset: 0x00415AEC
		// (set) Token: 0x0601001B RID: 65563 RVA: 0x00089E5E File Offset: 0x0008805E
		public unsafe AnimationCurve ArrivalSplineRotateSpeedCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalSplineRotateSpeedCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052FB RID: 21243
		// (get) Token: 0x0601001C RID: 65564 RVA: 0x0041791C File Offset: 0x00415B1C
		// (set) Token: 0x0601001D RID: 65565 RVA: 0x00089E7D File Offset: 0x0008807D
		public unsafe float ArrivalInPlaceRotateSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalInPlaceRotateSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr_ArrivalInPlaceRotateSpeed)) = value;
			}
		}

		// Token: 0x170052FC RID: 21244
		// (get) Token: 0x0601001E RID: 65566 RVA: 0x00417944 File Offset: 0x00415B44
		// (set) Token: 0x0601001F RID: 65567 RVA: 0x00089E98 File Offset: 0x00088098
		public unsafe float _flourishChance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__flourishChance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__flourishChance)) = value;
			}
		}

		// Token: 0x170052FD RID: 21245
		// (get) Token: 0x06010020 RID: 65568 RVA: 0x0041796C File Offset: 0x00415B6C
		// (set) Token: 0x06010021 RID: 65569 RVA: 0x00089EB3 File Offset: 0x000880B3
		public unsafe float _flourishCooldownSec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__flourishCooldownSec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMoveMetadata.NativeFieldInfoPtr__flourishCooldownSec)) = value;
			}
		}

		// Token: 0x0400A603 RID: 42499
		private static readonly IntPtr NativeFieldInfoPtr__maxDistanceToNodeSqr;

		// Token: 0x0400A604 RID: 42500
		private static readonly IntPtr NativeFieldInfoPtr__movementForce;

		// Token: 0x0400A605 RID: 42501
		private static readonly IntPtr NativeFieldInfoPtr__rotationFacingForce;

		// Token: 0x0400A606 RID: 42502
		private static readonly IntPtr NativeFieldInfoPtr__rotationFacingStability;

		// Token: 0x0400A607 RID: 42503
		private static readonly IntPtr NativeFieldInfoPtr__spinStabilizationFactor;

		// Token: 0x0400A608 RID: 42504
		private static readonly IntPtr NativeFieldInfoPtr__nodeArriveRadiusSqr;

		// Token: 0x0400A609 RID: 42505
		private static readonly IntPtr NativeFieldInfoPtr__pathingMaxSpeed;

		// Token: 0x0400A60A RID: 42506
		private static readonly IntPtr NativeFieldInfoPtr__avoidanceMask;

		// Token: 0x0400A60B RID: 42507
		private static readonly IntPtr NativeFieldInfoPtr__avoidanceWeight;

		// Token: 0x0400A60C RID: 42508
		private static readonly IntPtr NativeFieldInfoPtr_AvoidanceWhiskerDistanceScalar;

		// Token: 0x0400A60D RID: 42509
		private static readonly IntPtr NativeFieldInfoPtr_AvoidanceWhiskerDistanceMax;

		// Token: 0x0400A60E RID: 42510
		private static readonly IntPtr NativeFieldInfoPtr__targetArriveRadiusSqr;

		// Token: 0x0400A60F RID: 42511
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSlowdownToSpeed;

		// Token: 0x0400A610 RID: 42512
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSlowdownTime;

		// Token: 0x0400A611 RID: 42513
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineStartHandleLengthRatio;

		// Token: 0x0400A612 RID: 42514
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineEndHandleLengthRatio;

		// Token: 0x0400A613 RID: 42515
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineEvaluationCurve;

		// Token: 0x0400A614 RID: 42516
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineDurScalar;

		// Token: 0x0400A615 RID: 42517
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineDurMin;

		// Token: 0x0400A616 RID: 42518
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineSpeedMin;

		// Token: 0x0400A617 RID: 42519
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineSpeedMax;

		// Token: 0x0400A618 RID: 42520
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineMaxPitch;

		// Token: 0x0400A619 RID: 42521
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineRotateSpeedRampDur;

		// Token: 0x0400A61A RID: 42522
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineRotateSpeedMax;

		// Token: 0x0400A61B RID: 42523
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalSplineRotateSpeedCurve;

		// Token: 0x0400A61C RID: 42524
		private static readonly IntPtr NativeFieldInfoPtr_ArrivalInPlaceRotateSpeed;

		// Token: 0x0400A61D RID: 42525
		private static readonly IntPtr NativeFieldInfoPtr__flourishChance;

		// Token: 0x0400A61E RID: 42526
		private static readonly IntPtr NativeFieldInfoPtr__flourishCooldownSec;

		// Token: 0x0400A61F RID: 42527
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementForce_Public_get_Single_0;

		// Token: 0x0400A620 RID: 42528
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFacingForce_Public_get_Single_0;

		// Token: 0x0400A621 RID: 42529
		private static readonly IntPtr NativeMethodInfoPtr_get_RotationFacingStability_Public_get_Single_0;

		// Token: 0x0400A622 RID: 42530
		private static readonly IntPtr NativeMethodInfoPtr_get_SpinStabilizationFactor_Public_get_Single_0;

		// Token: 0x0400A623 RID: 42531
		private static readonly IntPtr NativeMethodInfoPtr_get_AvoidanceMask_Public_get_LayerMask_0;

		// Token: 0x0400A624 RID: 42532
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeArriveRadiusSqr_Public_get_Single_0;

		// Token: 0x0400A625 RID: 42533
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetArriveRadiusSqr_Public_get_Single_0;

		// Token: 0x0400A626 RID: 42534
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxDistanceToNodeSqr_Public_get_Single_0;

		// Token: 0x0400A627 RID: 42535
		private static readonly IntPtr NativeMethodInfoPtr_get_AvoidanceWeight_Public_get_Single_0;

		// Token: 0x0400A628 RID: 42536
		private static readonly IntPtr NativeMethodInfoPtr_get_PathingMaxSpeed_Public_get_Single_0;

		// Token: 0x0400A629 RID: 42537
		private static readonly IntPtr NativeMethodInfoPtr_get_FlourishChance_Public_get_Single_0;

		// Token: 0x0400A62A RID: 42538
		private static readonly IntPtr NativeMethodInfoPtr_get_FlourishCooldownSec_Public_get_Single_0;

		// Token: 0x0400A62B RID: 42539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
