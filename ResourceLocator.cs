using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Rendering.Pass;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Il2Cpp
{
	// Token: 0x02000088 RID: 136
	public class ResourceLocator : SRBehaviour
	{
		// Token: 0x06000BF7 RID: 3063 RVA: 0x00104A9C File Offset: 0x00102C9C
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceLocator()
		{
			Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceLocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr);
			ResourceLocator.NativeFieldInfoPtr_EMISSION_TINT_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "EMISSION_TINT_ID");
			ResourceLocator.NativeFieldInfoPtr_FILL_METER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "FILL_METER");
			ResourceLocator.NativeFieldInfoPtr_TARGET_TEXTURE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "TARGET_TEXTURE");
			ResourceLocator.NativeFieldInfoPtr_FADE_AMOUNT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "FADE_AMOUNT");
			ResourceLocator.NativeFieldInfoPtr_LOCK_ON_FLASH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "LOCK_ON_FLASH");
			ResourceLocator.NativeFieldInfoPtr_COLOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "COLOR");
			ResourceLocator.NativeFieldInfoPtr_EMISSION_FLASH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "EMISSION_FLASH");
			ResourceLocator.NativeFieldInfoPtr_OBJECT_ANGLE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "OBJECT_ANGLE");
			ResourceLocator.NativeFieldInfoPtr_IS_STICKIED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "IS_STICKIED");
			ResourceLocator.NativeFieldInfoPtr__directionFeedbackLines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_directionFeedbackLines");
			ResourceLocator.NativeFieldInfoPtr__particleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_particleSystems");
			ResourceLocator.NativeFieldInfoPtr__antennaRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_antennaRenderer");
			ResourceLocator.NativeFieldInfoPtr__noTargetColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_noTargetColor");
			ResourceLocator.NativeFieldInfoPtr__distanceFeedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_distanceFeedback");
			ResourceLocator.NativeFieldInfoPtr__lookDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lookDirection");
			ResourceLocator.NativeFieldInfoPtr__timeBetweenTargetRefresh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_timeBetweenTargetRefresh");
			ResourceLocator.NativeFieldInfoPtr__maxTargetDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_maxTargetDistance");
			ResourceLocator.NativeFieldInfoPtr__maxAngleOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_maxAngleOffset");
			ResourceLocator.NativeFieldInfoPtr__timeUntilSticky = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_timeUntilSticky");
			ResourceLocator.NativeFieldInfoPtr__timeToUnstick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_timeToUnstick");
			ResourceLocator.NativeFieldInfoPtr__lockOnMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lockOnMesh");
			ResourceLocator.NativeFieldInfoPtr__fallbackImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fallbackImage");
			ResourceLocator.NativeFieldInfoPtr__fallbackSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fallbackSprite");
			ResourceLocator.NativeFieldInfoPtr__flashDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_flashDuration");
			ResourceLocator.NativeFieldInfoPtr__fadeDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fadeDuration");
			ResourceLocator.NativeFieldInfoPtr__fadeInCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fadeInCurve");
			ResourceLocator.NativeFieldInfoPtr__fadeOutCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fadeOutCurve");
			ResourceLocator.NativeFieldInfoPtr__lightCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lightCurve");
			ResourceLocator.NativeFieldInfoPtr__lockOnFlashCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lockOnFlashCurve");
			ResourceLocator.NativeFieldInfoPtr__onTargetStickiedVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_onTargetStickiedVFX");
			ResourceLocator.NativeFieldInfoPtr__customPassVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_customPassVolume");
			ResourceLocator.NativeFieldInfoPtr__onTargetStickiedSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_onTargetStickiedSFX");
			ResourceLocator.NativeFieldInfoPtr__onTargetChangedSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_onTargetChangedSFX");
			ResourceLocator.NativeFieldInfoPtr__vacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_vacuumable");
			ResourceLocator.NativeFieldInfoPtr__lockOnMeshFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lockOnMeshFilter");
			ResourceLocator.NativeFieldInfoPtr__lockOnMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lockOnMaterial");
			ResourceLocator.NativeFieldInfoPtr__antennaMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_antennaMaterial");
			ResourceLocator.NativeFieldInfoPtr__feedbackLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_feedbackLight");
			ResourceLocator.NativeFieldInfoPtr__locatorCustomPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_locatorCustomPass");
			ResourceLocator.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_target");
			ResourceLocator.NativeFieldInfoPtr__mainModules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_mainModules");
			ResourceLocator.NativeFieldInfoPtr__customDataModule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_customDataModule");
			ResourceLocator.NativeFieldInfoPtr__cacheTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_cacheTransform");
			ResourceLocator.NativeFieldInfoPtr__targetFeedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_targetFeedback");
			ResourceLocator.NativeFieldInfoPtr__targetSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_targetSprite");
			ResourceLocator.NativeFieldInfoPtr__internalTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_internalTimer");
			ResourceLocator.NativeFieldInfoPtr__lightTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lightTimer");
			ResourceLocator.NativeFieldInfoPtr__lockOnTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lockOnTimer");
			ResourceLocator.NativeFieldInfoPtr__flashTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_flashTimer");
			ResourceLocator.NativeFieldInfoPtr__fadeOutTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fadeOutTimer");
			ResourceLocator.NativeFieldInfoPtr__fadeInTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fadeInTimer");
			ResourceLocator.NativeFieldInfoPtr__antennaFlashTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_antennaFlashTimer");
			ResourceLocator.NativeFieldInfoPtr__closestAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_closestAngle");
			ResourceLocator.NativeFieldInfoPtr__fadeDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_fadeDirection");
			ResourceLocator.NativeFieldInfoPtr__refreshImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_refreshImage");
			ResourceLocator.NativeFieldInfoPtr__targetResourceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_targetResourceId");
			ResourceLocator.NativeFieldInfoPtr__distanceThresholdIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_distanceThresholdIndex");
			ResourceLocator.NativeFieldInfoPtr__nextUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_nextUpdateTime");
			ResourceLocator.NativeFieldInfoPtr__lastSetTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lastSetTime");
			ResourceLocator.NativeFieldInfoPtr__isTransformValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_isTransformValid");
			ResourceLocator.NativeFieldInfoPtr__lockOnLocking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_lockOnLocking");
			ResourceLocator.NativeFieldInfoPtr__isStickied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_isStickied");
			ResourceLocator.NativeFieldInfoPtr__isHolding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_isHolding");
			ResourceLocator.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664706);
			ResourceLocator.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664707);
			ResourceLocator.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664708);
			ResourceLocator.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664709);
			ResourceLocator.NativeMethodInfoPtr_ClearTarget_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664710);
			ResourceLocator.NativeMethodInfoPtr_HasValidTargetTarget_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664711);
			ResourceLocator.NativeMethodInfoPtr_SetTarget_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664712);
			ResourceLocator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100664713);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00105058 File Offset: 0x00103258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44938, XrefRangeEnd = 44989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0010508C File Offset: 0x0010328C
		[CallerCount(0)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x001050C0 File Offset: 0x001032C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44989, XrefRangeEnd = 45148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x001050F4 File Offset: 0x001032F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 45148, XrefRangeEnd = 45193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00105128 File Offset: 0x00103328
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 45207, RefRangeEnd = 45210, XrefRangeStart = 45193, XrefRangeEnd = 45207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_ClearTarget_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0010515C File Offset: 0x0010335C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 45220, RefRangeEnd = 45223, XrefRangeStart = 45210, XrefRangeEnd = 45220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasValidTargetTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_HasValidTargetTarget_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00105198 File Offset: 0x00103398
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 45300, RefRangeEnd = 45301, XrefRangeStart = 45223, XrefRangeEnd = 45300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_SetTarget_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x001051CC File Offset: 0x001033CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 45301, XrefRangeEnd = 45302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceLocator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00007F21 File Offset: 0x00006121
		public ResourceLocator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00105208 File Offset: 0x00103408
		// (set) Token: 0x06000C02 RID: 3074 RVA: 0x00007F2A File Offset: 0x0000612A
		public unsafe static int EMISSION_TINT_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_EMISSION_TINT_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_EMISSION_TINT_ID, (void*)(&value));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00105224 File Offset: 0x00103424
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00007F38 File Offset: 0x00006138
		public unsafe static int FILL_METER
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_FILL_METER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_FILL_METER, (void*)(&value));
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x00105240 File Offset: 0x00103440
		// (set) Token: 0x06000C06 RID: 3078 RVA: 0x00007F46 File Offset: 0x00006146
		public unsafe static int TARGET_TEXTURE
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_TARGET_TEXTURE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_TARGET_TEXTURE, (void*)(&value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x0010525C File Offset: 0x0010345C
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x00007F54 File Offset: 0x00006154
		public unsafe static int FADE_AMOUNT
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_FADE_AMOUNT, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_FADE_AMOUNT, (void*)(&value));
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00105278 File Offset: 0x00103478
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x00007F62 File Offset: 0x00006162
		public unsafe static int LOCK_ON_FLASH
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_LOCK_ON_FLASH, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_LOCK_ON_FLASH, (void*)(&value));
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x00105294 File Offset: 0x00103494
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x00007F70 File Offset: 0x00006170
		public unsafe static int COLOR
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_COLOR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_COLOR, (void*)(&value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x001052B0 File Offset: 0x001034B0
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x00007F7E File Offset: 0x0000617E
		public unsafe static int EMISSION_FLASH
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_EMISSION_FLASH, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_EMISSION_FLASH, (void*)(&value));
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x001052CC File Offset: 0x001034CC
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x00007F8C File Offset: 0x0000618C
		public unsafe static int OBJECT_ANGLE
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_OBJECT_ANGLE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_OBJECT_ANGLE, (void*)(&value));
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x001052E8 File Offset: 0x001034E8
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x00007F9A File Offset: 0x0000619A
		public unsafe static int IS_STICKIED
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResourceLocator.NativeFieldInfoPtr_IS_STICKIED, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceLocator.NativeFieldInfoPtr_IS_STICKIED, (void*)(&value));
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x00105304 File Offset: 0x00103504
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x00007FA8 File Offset: 0x000061A8
		public unsafe Il2CppReferenceArray<ResourceDetectorLineRenderer> _directionFeedbackLines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__directionFeedbackLines);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceDetectorLineRenderer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__directionFeedbackLines), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x00105334 File Offset: 0x00103534
		// (set) Token: 0x06000C16 RID: 3094 RVA: 0x00007FC7 File Offset: 0x000061C7
		public unsafe Il2CppReferenceArray<ParticleSystem> _particleSystems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__particleSystems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__particleSystems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x00105364 File Offset: 0x00103564
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x00007FE6 File Offset: 0x000061E6
		public unsafe Renderer _antennaRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__antennaRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__antennaRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00105394 File Offset: 0x00103594
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00008005 File Offset: 0x00006205
		public unsafe Color _noTargetColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__noTargetColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__noTargetColor)) = value;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x001053BC File Offset: 0x001035BC
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00008020 File Offset: 0x00006220
		public unsafe Il2CppReferenceArray<ResourceLocator.DistanceFeedback> _distanceFeedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__distanceFeedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceLocator.DistanceFeedback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__distanceFeedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x001053EC File Offset: 0x001035EC
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x0000803F File Offset: 0x0000623F
		public unsafe Transform _lookDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lookDirection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lookDirection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0010541C File Offset: 0x0010361C
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0000805E File Offset: 0x0000625E
		public unsafe float _timeBetweenTargetRefresh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__timeBetweenTargetRefresh);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__timeBetweenTargetRefresh)) = value;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00105444 File Offset: 0x00103644
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x00008079 File Offset: 0x00006279
		public unsafe float _maxTargetDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__maxTargetDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__maxTargetDistance)) = value;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0010546C File Offset: 0x0010366C
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x00008094 File Offset: 0x00006294
		public unsafe float _maxAngleOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__maxAngleOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__maxAngleOffset)) = value;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00105494 File Offset: 0x00103694
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x000080AF File Offset: 0x000062AF
		public unsafe float _timeUntilSticky
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__timeUntilSticky);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__timeUntilSticky)) = value;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x001054BC File Offset: 0x001036BC
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x000080CA File Offset: 0x000062CA
		public unsafe float _timeToUnstick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__timeToUnstick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__timeToUnstick)) = value;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x001054E4 File Offset: 0x001036E4
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x000080E5 File Offset: 0x000062E5
		public unsafe MeshRenderer _lockOnMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00105514 File Offset: 0x00103714
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x00008104 File Offset: 0x00006304
		public unsafe Texture _fallbackImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fallbackImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fallbackImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00105544 File Offset: 0x00103744
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x00008123 File Offset: 0x00006323
		public unsafe Sprite _fallbackSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fallbackSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fallbackSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x00105574 File Offset: 0x00103774
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x00008142 File Offset: 0x00006342
		public unsafe float _flashDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__flashDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__flashDuration)) = value;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x0010559C File Offset: 0x0010379C
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x0000815D File Offset: 0x0000635D
		public unsafe float _fadeDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeDuration)) = value;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x001055C4 File Offset: 0x001037C4
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x00008178 File Offset: 0x00006378
		public unsafe AnimationCurve _fadeInCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeInCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeInCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x001055F4 File Offset: 0x001037F4
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x00008197 File Offset: 0x00006397
		public unsafe AnimationCurve _fadeOutCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeOutCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeOutCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00105624 File Offset: 0x00103824
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x000081B6 File Offset: 0x000063B6
		public unsafe AnimationCurve _lightCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lightCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lightCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00105654 File Offset: 0x00103854
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x000081D5 File Offset: 0x000063D5
		public unsafe AnimationCurve _lockOnFlashCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnFlashCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnFlashCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00105684 File Offset: 0x00103884
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x000081F4 File Offset: 0x000063F4
		public unsafe GameObject _onTargetStickiedVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__onTargetStickiedVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__onTargetStickiedVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x001056B4 File Offset: 0x001038B4
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x00008213 File Offset: 0x00006413
		public unsafe CustomPassVolume _customPassVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__customPassVolume);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomPassVolume>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__customPassVolume), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x001056E4 File Offset: 0x001038E4
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00008232 File Offset: 0x00006432
		public unsafe SECTR_AudioCue _onTargetStickiedSFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__onTargetStickiedSFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__onTargetStickiedSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00105714 File Offset: 0x00103914
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00008251 File Offset: 0x00006451
		public unsafe SECTR_AudioCue _onTargetChangedSFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__onTargetChangedSFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__onTargetChangedSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00105744 File Offset: 0x00103944
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00008270 File Offset: 0x00006470
		public unsafe Vacuumable _vacuumable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__vacuumable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vacuumable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__vacuumable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x00105774 File Offset: 0x00103974
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x0000828F File Offset: 0x0000648F
		public unsafe MeshFilter _lockOnMeshFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnMeshFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnMeshFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x001057A4 File Offset: 0x001039A4
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x000082AE File Offset: 0x000064AE
		public unsafe Material _lockOnMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x001057D4 File Offset: 0x001039D4
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x000082CD File Offset: 0x000064CD
		public unsafe Material _antennaMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__antennaMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__antennaMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00105804 File Offset: 0x00103A04
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x000082EC File Offset: 0x000064EC
		public unsafe Light _feedbackLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__feedbackLight);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__feedbackLight), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00105834 File Offset: 0x00103A34
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x0000830B File Offset: 0x0000650B
		public unsafe ResourceLocatorCustomPass _locatorCustomPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__locatorCustomPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceLocatorCustomPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__locatorCustomPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00105864 File Offset: 0x00103A64
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x0000832A File Offset: 0x0000652A
		public unsafe ResourceNodeSpawner _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeSpawner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00105894 File Offset: 0x00103A94
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x00008349 File Offset: 0x00006549
		public unsafe Il2CppReferenceArray<ParticleSystem.MainModule> _mainModules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__mainModules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParticleSystem.MainModule>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__mainModules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x001058C4 File Offset: 0x00103AC4
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x00008368 File Offset: 0x00006568
		public ParticleSystem.CustomDataModule _customDataModule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__customDataModule);
				return new ParticleSystem.CustomDataModule(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParticleSystem.CustomDataModule>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__customDataModule), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ParticleSystem.CustomDataModule>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x001058F4 File Offset: 0x00103AF4
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x00008396 File Offset: 0x00006596
		public unsafe Transform _cacheTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__cacheTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__cacheTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x00105924 File Offset: 0x00103B24
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x000083B5 File Offset: 0x000065B5
		public unsafe SECTR_AudioCue _targetFeedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__targetFeedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__targetFeedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00105954 File Offset: 0x00103B54
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x000083D4 File Offset: 0x000065D4
		public unsafe Sprite _targetSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__targetSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__targetSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00105984 File Offset: 0x00103B84
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x000083F3 File Offset: 0x000065F3
		public unsafe float _internalTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__internalTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__internalTimer)) = value;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x001059AC File Offset: 0x00103BAC
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x0000840E File Offset: 0x0000660E
		public unsafe float _lightTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lightTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lightTimer)) = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x001059D4 File Offset: 0x00103BD4
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00008429 File Offset: 0x00006629
		public unsafe float _lockOnTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnTimer)) = value;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x001059FC File Offset: 0x00103BFC
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00008444 File Offset: 0x00006644
		public unsafe float _flashTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__flashTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__flashTimer)) = value;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00105A24 File Offset: 0x00103C24
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x0000845F File Offset: 0x0000665F
		public unsafe float _fadeOutTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeOutTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeOutTimer)) = value;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00105A4C File Offset: 0x00103C4C
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0000847A File Offset: 0x0000667A
		public unsafe float _fadeInTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeInTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeInTimer)) = value;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00105A74 File Offset: 0x00103C74
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00008495 File Offset: 0x00006695
		public unsafe float _antennaFlashTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__antennaFlashTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__antennaFlashTimer)) = value;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00105A9C File Offset: 0x00103C9C
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x000084B0 File Offset: 0x000066B0
		public unsafe float _closestAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__closestAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__closestAngle)) = value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00105AC4 File Offset: 0x00103CC4
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x000084CB File Offset: 0x000066CB
		public unsafe int _fadeDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__fadeDirection)) = value;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00105AEC File Offset: 0x00103CEC
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x000084E6 File Offset: 0x000066E6
		public unsafe bool _refreshImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__refreshImage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__refreshImage)) = value;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00105B14 File Offset: 0x00103D14
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00008501 File Offset: 0x00006701
		public unsafe int _targetResourceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__targetResourceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__targetResourceId)) = value;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00105B3C File Offset: 0x00103D3C
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x0000851C File Offset: 0x0000671C
		public unsafe int _distanceThresholdIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__distanceThresholdIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__distanceThresholdIndex)) = value;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00105B64 File Offset: 0x00103D64
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00008537 File Offset: 0x00006737
		public unsafe double _nextUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__nextUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__nextUpdateTime)) = value;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00105B8C File Offset: 0x00103D8C
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x00008552 File Offset: 0x00006752
		public unsafe double _lastSetTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lastSetTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lastSetTime)) = value;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00105BB4 File Offset: 0x00103DB4
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x0000856D File Offset: 0x0000676D
		public unsafe bool _isTransformValid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__isTransformValid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__isTransformValid)) = value;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00105BDC File Offset: 0x00103DDC
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00008588 File Offset: 0x00006788
		public unsafe bool _lockOnLocking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnLocking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__lockOnLocking)) = value;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00105C04 File Offset: 0x00103E04
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x000085A3 File Offset: 0x000067A3
		public unsafe bool _isStickied
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__isStickied);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__isStickied)) = value;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00105C2C File Offset: 0x00103E2C
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x000085BE File Offset: 0x000067BE
		public unsafe bool _isHolding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__isHolding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__isHolding)) = value;
			}
		}

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeFieldInfoPtr_EMISSION_TINT_ID;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeFieldInfoPtr_FILL_METER;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeFieldInfoPtr_TARGET_TEXTURE;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeFieldInfoPtr_FADE_AMOUNT;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeFieldInfoPtr_LOCK_ON_FLASH;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeFieldInfoPtr_COLOR;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeFieldInfoPtr_EMISSION_FLASH;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeFieldInfoPtr_OBJECT_ANGLE;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeFieldInfoPtr_IS_STICKIED;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeFieldInfoPtr__directionFeedbackLines;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeFieldInfoPtr__particleSystems;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeFieldInfoPtr__antennaRenderer;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeFieldInfoPtr__noTargetColor;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeFieldInfoPtr__distanceFeedback;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeFieldInfoPtr__lookDirection;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeFieldInfoPtr__timeBetweenTargetRefresh;

		// Token: 0x040007AB RID: 1963
		private static readonly IntPtr NativeFieldInfoPtr__maxTargetDistance;

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeFieldInfoPtr__maxAngleOffset;

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeFieldInfoPtr__timeUntilSticky;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeFieldInfoPtr__timeToUnstick;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeFieldInfoPtr__lockOnMesh;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeFieldInfoPtr__fallbackImage;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeFieldInfoPtr__fallbackSprite;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeFieldInfoPtr__flashDuration;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeFieldInfoPtr__fadeDuration;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeFieldInfoPtr__fadeInCurve;

		// Token: 0x040007B5 RID: 1973
		private static readonly IntPtr NativeFieldInfoPtr__fadeOutCurve;

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeFieldInfoPtr__lightCurve;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeFieldInfoPtr__lockOnFlashCurve;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeFieldInfoPtr__onTargetStickiedVFX;

		// Token: 0x040007B9 RID: 1977
		private static readonly IntPtr NativeFieldInfoPtr__customPassVolume;

		// Token: 0x040007BA RID: 1978
		private static readonly IntPtr NativeFieldInfoPtr__onTargetStickiedSFX;

		// Token: 0x040007BB RID: 1979
		private static readonly IntPtr NativeFieldInfoPtr__onTargetChangedSFX;

		// Token: 0x040007BC RID: 1980
		private static readonly IntPtr NativeFieldInfoPtr__vacuumable;

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeFieldInfoPtr__lockOnMeshFilter;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeFieldInfoPtr__lockOnMaterial;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeFieldInfoPtr__antennaMaterial;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeFieldInfoPtr__feedbackLight;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeFieldInfoPtr__locatorCustomPass;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeFieldInfoPtr__mainModules;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeFieldInfoPtr__customDataModule;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeFieldInfoPtr__cacheTransform;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeFieldInfoPtr__targetFeedback;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeFieldInfoPtr__targetSprite;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeFieldInfoPtr__internalTimer;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeFieldInfoPtr__lightTimer;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeFieldInfoPtr__lockOnTimer;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeFieldInfoPtr__flashTimer;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeFieldInfoPtr__fadeOutTimer;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeFieldInfoPtr__fadeInTimer;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeFieldInfoPtr__antennaFlashTimer;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeFieldInfoPtr__closestAngle;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeFieldInfoPtr__fadeDirection;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeFieldInfoPtr__refreshImage;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeFieldInfoPtr__targetResourceId;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeFieldInfoPtr__distanceThresholdIndex;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeFieldInfoPtr__nextUpdateTime;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeFieldInfoPtr__lastSetTime;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeFieldInfoPtr__isTransformValid;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeFieldInfoPtr__lockOnLocking;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeFieldInfoPtr__isStickied;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeFieldInfoPtr__isHolding;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_ClearTarget_Private_Void_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_HasValidTargetTarget_Private_Boolean_0;

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_SetTarget_Private_Void_0;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F48 RID: 3912
		[Serializable]
		public sealed class DistanceFeedback : ValueType
		{
			// Token: 0x06013F93 RID: 81811 RVA: 0x004E320C File Offset: 0x004E140C
			// Note: this type is marked as 'beforefieldinit'.
			static DistanceFeedback()
			{
				Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "DistanceFeedback");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr);
				ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_DistanceThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr, "DistanceThreshold");
				ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_DistanceColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr, "DistanceColor");
				ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_FeedbackInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr, "FeedbackInterval");
				ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_FeedbackSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr, "FeedbackSFX");
			}

			// Token: 0x06013F94 RID: 81812 RVA: 0x000ABFD8 File Offset: 0x000AA1D8
			public DistanceFeedback(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06013F95 RID: 81813 RVA: 0x000ABFE1 File Offset: 0x000AA1E1
			public DistanceFeedback() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceLocator.DistanceFeedback>.NativeClassPtr))
			{
			}

			// Token: 0x17006756 RID: 26454
			// (get) Token: 0x06013F96 RID: 81814 RVA: 0x004E3288 File Offset: 0x004E1488
			// (set) Token: 0x06013F97 RID: 81815 RVA: 0x000ABFF3 File Offset: 0x000AA1F3
			public unsafe float DistanceThreshold
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_DistanceThreshold);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_DistanceThreshold)) = value;
				}
			}

			// Token: 0x17006757 RID: 26455
			// (get) Token: 0x06013F98 RID: 81816 RVA: 0x004E32B0 File Offset: 0x004E14B0
			// (set) Token: 0x06013F99 RID: 81817 RVA: 0x000AC00E File Offset: 0x000AA20E
			public unsafe Color DistanceColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_DistanceColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_DistanceColor)) = value;
				}
			}

			// Token: 0x17006758 RID: 26456
			// (get) Token: 0x06013F9A RID: 81818 RVA: 0x004E32D8 File Offset: 0x004E14D8
			// (set) Token: 0x06013F9B RID: 81819 RVA: 0x000AC029 File Offset: 0x000AA229
			public unsafe float FeedbackInterval
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_FeedbackInterval);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_FeedbackInterval)) = value;
				}
			}

			// Token: 0x17006759 RID: 26457
			// (get) Token: 0x06013F9C RID: 81820 RVA: 0x004E3300 File Offset: 0x004E1500
			// (set) Token: 0x06013F9D RID: 81821 RVA: 0x000AC044 File Offset: 0x000AA244
			public unsafe SECTR_AudioCue FeedbackSFX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_FeedbackSFX);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.DistanceFeedback.NativeFieldInfoPtr_FeedbackSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE6E RID: 52846
			private static readonly IntPtr NativeFieldInfoPtr_DistanceThreshold;

			// Token: 0x0400CE6F RID: 52847
			private static readonly IntPtr NativeFieldInfoPtr_DistanceColor;

			// Token: 0x0400CE70 RID: 52848
			private static readonly IntPtr NativeFieldInfoPtr_FeedbackInterval;

			// Token: 0x0400CE71 RID: 52849
			private static readonly IntPtr NativeFieldInfoPtr_FeedbackSFX;
		}
	}
}
