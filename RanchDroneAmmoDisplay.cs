using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Player;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C1D RID: 3101
	public class RanchDroneAmmoDisplay : SRBehaviour
	{
		// Token: 0x0600FE20 RID: 65056 RVA: 0x00412344 File Offset: 0x00410544
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneAmmoDisplay()
		{
			Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneAmmoDisplay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr);
			RanchDroneAmmoDisplay.NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "DRONE_ITEM_TEXTURE_ID");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__spriteRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_spriteRenderers");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__smoothingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_smoothingTime");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__smoothedTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_smoothedTransform");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__bubbleAnimationComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_bubbleAnimationComponent");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__introAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_introAnimation");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__outroAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_outroAnimation");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__ranchDroneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_ranchDroneModel");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__spriteMeshFilters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_spriteMeshFilters");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__delayedPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_delayedPosition");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__currentVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_currentVelocity");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__disableDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_disableDelay");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__localTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_localTimer");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__runDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_runDelay");
			RanchDroneAmmoDisplay.NativeFieldInfoPtr__currentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, "_currentType");
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694439);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_Hide_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694440);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694441);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694442);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694443);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_SetAmmo_Private_Void_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694444);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694445);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694446);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694447);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr_OnAmmoChanged_Private_Void_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694448);
			RanchDroneAmmoDisplay.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr, 100694449);
		}

		// Token: 0x0600FE21 RID: 65057 RVA: 0x0041257C File Offset: 0x0041077C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321612, XrefRangeEnd = 321629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE22 RID: 65058 RVA: 0x004125B0 File Offset: 0x004107B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321629, XrefRangeEnd = 321632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Hide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_Hide_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE23 RID: 65059 RVA: 0x004125E4 File Offset: 0x004107E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321632, XrefRangeEnd = 321634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE24 RID: 65060 RVA: 0x00412618 File Offset: 0x00410818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321634, XrefRangeEnd = 321638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE25 RID: 65061 RVA: 0x0041264C File Offset: 0x0041084C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321638, XrefRangeEnd = 321643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE26 RID: 65062 RVA: 0x00412680 File Offset: 0x00410880
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 321663, RefRangeEnd = 321665, XrefRangeStart = 321643, XrefRangeEnd = 321663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAmmo(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_SetAmmo_Private_Void_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE27 RID: 65063 RVA: 0x004126C4 File Offset: 0x004108C4
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(RanchDroneModel model, DroneTaskConfig taskConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneTaskConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE28 RID: 65064 RVA: 0x00412718 File Offset: 0x00410918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321665, XrefRangeEnd = 321682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(RanchDroneModel model, DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE29 RID: 65065 RVA: 0x0041276C File Offset: 0x0041096C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321682, XrefRangeEnd = 321691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE2A RID: 65066 RVA: 0x004127A0 File Offset: 0x004109A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321691, XrefRangeEnd = 321699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAmmoChanged(AmmoSlot slot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr_OnAmmoChanged_Private_Void_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE2B RID: 65067 RVA: 0x004127E4 File Offset: 0x004109E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321699, XrefRangeEnd = 321700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneAmmoDisplay() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneAmmoDisplay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneAmmoDisplay.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE2C RID: 65068 RVA: 0x00088934 File Offset: 0x00086B34
		public RanchDroneAmmoDisplay(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700522B RID: 21035
		// (get) Token: 0x0600FE2D RID: 65069 RVA: 0x00412820 File Offset: 0x00410A20
		// (set) Token: 0x0600FE2E RID: 65070 RVA: 0x0008893D File Offset: 0x00086B3D
		public unsafe static int DRONE_ITEM_TEXTURE_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneAmmoDisplay.NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneAmmoDisplay.NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID, (void*)(&value));
			}
		}

		// Token: 0x1700522C RID: 21036
		// (get) Token: 0x0600FE2F RID: 65071 RVA: 0x0041283C File Offset: 0x00410A3C
		// (set) Token: 0x0600FE30 RID: 65072 RVA: 0x0008894B File Offset: 0x00086B4B
		public unsafe Il2CppReferenceArray<MeshRenderer> _spriteRenderers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__spriteRenderers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MeshRenderer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__spriteRenderers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700522D RID: 21037
		// (get) Token: 0x0600FE31 RID: 65073 RVA: 0x0041286C File Offset: 0x00410A6C
		// (set) Token: 0x0600FE32 RID: 65074 RVA: 0x0008896A File Offset: 0x00086B6A
		public unsafe float _smoothingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__smoothingTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__smoothingTime)) = value;
			}
		}

		// Token: 0x1700522E RID: 21038
		// (get) Token: 0x0600FE33 RID: 65075 RVA: 0x00412894 File Offset: 0x00410A94
		// (set) Token: 0x0600FE34 RID: 65076 RVA: 0x00088985 File Offset: 0x00086B85
		public unsafe Transform _smoothedTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__smoothedTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__smoothedTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700522F RID: 21039
		// (get) Token: 0x0600FE35 RID: 65077 RVA: 0x004128C4 File Offset: 0x00410AC4
		// (set) Token: 0x0600FE36 RID: 65078 RVA: 0x000889A4 File Offset: 0x00086BA4
		public unsafe Animation _bubbleAnimationComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__bubbleAnimationComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__bubbleAnimationComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005230 RID: 21040
		// (get) Token: 0x0600FE37 RID: 65079 RVA: 0x004128F4 File Offset: 0x00410AF4
		// (set) Token: 0x0600FE38 RID: 65080 RVA: 0x000889C3 File Offset: 0x00086BC3
		public unsafe AnimationClip _introAnimation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__introAnimation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__introAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005231 RID: 21041
		// (get) Token: 0x0600FE39 RID: 65081 RVA: 0x00412924 File Offset: 0x00410B24
		// (set) Token: 0x0600FE3A RID: 65082 RVA: 0x000889E2 File Offset: 0x00086BE2
		public unsafe AnimationClip _outroAnimation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__outroAnimation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__outroAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005232 RID: 21042
		// (get) Token: 0x0600FE3B RID: 65083 RVA: 0x00412954 File Offset: 0x00410B54
		// (set) Token: 0x0600FE3C RID: 65084 RVA: 0x00088A01 File Offset: 0x00086C01
		public unsafe RanchDroneModel _ranchDroneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__ranchDroneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__ranchDroneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005233 RID: 21043
		// (get) Token: 0x0600FE3D RID: 65085 RVA: 0x00412984 File Offset: 0x00410B84
		// (set) Token: 0x0600FE3E RID: 65086 RVA: 0x00088A20 File Offset: 0x00086C20
		public unsafe Il2CppReferenceArray<MeshFilter> _spriteMeshFilters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__spriteMeshFilters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MeshFilter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__spriteMeshFilters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005234 RID: 21044
		// (get) Token: 0x0600FE3F RID: 65087 RVA: 0x004129B4 File Offset: 0x00410BB4
		// (set) Token: 0x0600FE40 RID: 65088 RVA: 0x00088A3F File Offset: 0x00086C3F
		public unsafe Vector3 _delayedPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__delayedPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__delayedPosition)) = value;
			}
		}

		// Token: 0x17005235 RID: 21045
		// (get) Token: 0x0600FE41 RID: 65089 RVA: 0x004129DC File Offset: 0x00410BDC
		// (set) Token: 0x0600FE42 RID: 65090 RVA: 0x00088A5A File Offset: 0x00086C5A
		public unsafe Vector3 _currentVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__currentVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__currentVelocity)) = value;
			}
		}

		// Token: 0x17005236 RID: 21046
		// (get) Token: 0x0600FE43 RID: 65091 RVA: 0x00412A04 File Offset: 0x00410C04
		// (set) Token: 0x0600FE44 RID: 65092 RVA: 0x00088A75 File Offset: 0x00086C75
		public unsafe float _disableDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__disableDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__disableDelay)) = value;
			}
		}

		// Token: 0x17005237 RID: 21047
		// (get) Token: 0x0600FE45 RID: 65093 RVA: 0x00412A2C File Offset: 0x00410C2C
		// (set) Token: 0x0600FE46 RID: 65094 RVA: 0x00088A90 File Offset: 0x00086C90
		public unsafe float _localTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__localTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__localTimer)) = value;
			}
		}

		// Token: 0x17005238 RID: 21048
		// (get) Token: 0x0600FE47 RID: 65095 RVA: 0x00412A54 File Offset: 0x00410C54
		// (set) Token: 0x0600FE48 RID: 65096 RVA: 0x00088AAB File Offset: 0x00086CAB
		public unsafe bool _runDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__runDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__runDelay)) = value;
			}
		}

		// Token: 0x17005239 RID: 21049
		// (get) Token: 0x0600FE49 RID: 65097 RVA: 0x00412A7C File Offset: 0x00410C7C
		// (set) Token: 0x0600FE4A RID: 65098 RVA: 0x00088AC6 File Offset: 0x00086CC6
		public unsafe IdentifiableType _currentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__currentType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneAmmoDisplay.NativeFieldInfoPtr__currentType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A500 RID: 42240
		private static readonly IntPtr NativeFieldInfoPtr_DRONE_ITEM_TEXTURE_ID;

		// Token: 0x0400A501 RID: 42241
		private static readonly IntPtr NativeFieldInfoPtr__spriteRenderers;

		// Token: 0x0400A502 RID: 42242
		private static readonly IntPtr NativeFieldInfoPtr__smoothingTime;

		// Token: 0x0400A503 RID: 42243
		private static readonly IntPtr NativeFieldInfoPtr__smoothedTransform;

		// Token: 0x0400A504 RID: 42244
		private static readonly IntPtr NativeFieldInfoPtr__bubbleAnimationComponent;

		// Token: 0x0400A505 RID: 42245
		private static readonly IntPtr NativeFieldInfoPtr__introAnimation;

		// Token: 0x0400A506 RID: 42246
		private static readonly IntPtr NativeFieldInfoPtr__outroAnimation;

		// Token: 0x0400A507 RID: 42247
		private static readonly IntPtr NativeFieldInfoPtr__ranchDroneModel;

		// Token: 0x0400A508 RID: 42248
		private static readonly IntPtr NativeFieldInfoPtr__spriteMeshFilters;

		// Token: 0x0400A509 RID: 42249
		private static readonly IntPtr NativeFieldInfoPtr__delayedPosition;

		// Token: 0x0400A50A RID: 42250
		private static readonly IntPtr NativeFieldInfoPtr__currentVelocity;

		// Token: 0x0400A50B RID: 42251
		private static readonly IntPtr NativeFieldInfoPtr__disableDelay;

		// Token: 0x0400A50C RID: 42252
		private static readonly IntPtr NativeFieldInfoPtr__localTimer;

		// Token: 0x0400A50D RID: 42253
		private static readonly IntPtr NativeFieldInfoPtr__runDelay;

		// Token: 0x0400A50E RID: 42254
		private static readonly IntPtr NativeFieldInfoPtr__currentType;

		// Token: 0x0400A50F RID: 42255
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A510 RID: 42256
		private static readonly IntPtr NativeMethodInfoPtr_Hide_Private_Void_0;

		// Token: 0x0400A511 RID: 42257
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400A512 RID: 42258
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A513 RID: 42259
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400A514 RID: 42260
		private static readonly IntPtr NativeMethodInfoPtr_SetAmmo_Private_Void_IdentifiableType_0;

		// Token: 0x0400A515 RID: 42261
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneTaskConfig_0;

		// Token: 0x0400A516 RID: 42262
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_RanchDroneModel_DroneStationGadgetModel_0;

		// Token: 0x0400A517 RID: 42263
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A518 RID: 42264
		private static readonly IntPtr NativeMethodInfoPtr_OnAmmoChanged_Private_Void_AmmoSlot_0;

		// Token: 0x0400A519 RID: 42265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
