using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF2 RID: 3058
	public class DroneStationCloudExtractionController : SRBehaviour
	{
		// Token: 0x0600F946 RID: 63814 RVA: 0x00402F08 File Offset: 0x00401108
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationCloudExtractionController()
		{
			Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationCloudExtractionController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr);
			DroneStationCloudExtractionController.NativeFieldInfoPtr__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_droneStation");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__spawnFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_spawnFX");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__droneStationAudioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_droneStationAudioMetadata");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__ejectInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_ejectInterval");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__ejectSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_ejectSpeed");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__isExtracting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_isExtracting");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__nextEjectTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_nextEjectTime");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__currentTransitionValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_currentTransitionValue");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__droneDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_droneDirector");
			DroneStationCloudExtractionController.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, "_model");
			DroneStationCloudExtractionController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693932);
			DroneStationCloudExtractionController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693933);
			DroneStationCloudExtractionController.NativeMethodInfoPtr_OnDroneExtractionStateChanged_Private_Void_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693934);
			DroneStationCloudExtractionController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693935);
			DroneStationCloudExtractionController.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693936);
			DroneStationCloudExtractionController.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693937);
			DroneStationCloudExtractionController.NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693938);
			DroneStationCloudExtractionController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr, 100693939);
		}

		// Token: 0x0600F947 RID: 63815 RVA: 0x004030A0 File Offset: 0x004012A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317623, XrefRangeEnd = 317635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F948 RID: 63816 RVA: 0x004030D4 File Offset: 0x004012D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317635, XrefRangeEnd = 317643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F949 RID: 63817 RVA: 0x00403108 File Offset: 0x00401308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317643, XrefRangeEnd = 317647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDroneExtractionStateChanged(bool extracting, IdentifiableType type, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref extracting;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_OnDroneExtractionStateChanged_Private_Void_Boolean_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F94A RID: 63818 RVA: 0x00403168 File Offset: 0x00401368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317647, XrefRangeEnd = 317686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F94B RID: 63819 RVA: 0x0040319C File Offset: 0x0040139C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F94C RID: 63820 RVA: 0x004031E0 File Offset: 0x004013E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317686, XrefRangeEnd = 317692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F94D RID: 63821 RVA: 0x00403224 File Offset: 0x00401424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317692, XrefRangeEnd = 317704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnUserDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F94E RID: 63822 RVA: 0x00403258 File Offset: 0x00401458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317704, XrefRangeEnd = 317705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationCloudExtractionController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationCloudExtractionController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationCloudExtractionController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F94F RID: 63823 RVA: 0x00085D83 File Offset: 0x00083F83
		public DroneStationCloudExtractionController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005046 RID: 20550
		// (get) Token: 0x0600F950 RID: 63824 RVA: 0x00403294 File Offset: 0x00401494
		// (set) Token: 0x0600F951 RID: 63825 RVA: 0x00085D8C File Offset: 0x00083F8C
		public unsafe DroneStation _droneStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__droneStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005047 RID: 20551
		// (get) Token: 0x0600F952 RID: 63826 RVA: 0x004032C4 File Offset: 0x004014C4
		// (set) Token: 0x0600F953 RID: 63827 RVA: 0x00085DAB File Offset: 0x00083FAB
		public unsafe GameObject _spawnFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__spawnFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__spawnFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005048 RID: 20552
		// (get) Token: 0x0600F954 RID: 63828 RVA: 0x004032F4 File Offset: 0x004014F4
		// (set) Token: 0x0600F955 RID: 63829 RVA: 0x00085DCA File Offset: 0x00083FCA
		public unsafe DroneStationAudioMetadata _droneStationAudioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__droneStationAudioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__droneStationAudioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005049 RID: 20553
		// (get) Token: 0x0600F956 RID: 63830 RVA: 0x00403324 File Offset: 0x00401524
		// (set) Token: 0x0600F957 RID: 63831 RVA: 0x00085DE9 File Offset: 0x00083FE9
		public unsafe double _ejectInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__ejectInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__ejectInterval)) = value;
			}
		}

		// Token: 0x1700504A RID: 20554
		// (get) Token: 0x0600F958 RID: 63832 RVA: 0x0040334C File Offset: 0x0040154C
		// (set) Token: 0x0600F959 RID: 63833 RVA: 0x00085E04 File Offset: 0x00084004
		public unsafe float _ejectSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__ejectSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__ejectSpeed)) = value;
			}
		}

		// Token: 0x1700504B RID: 20555
		// (get) Token: 0x0600F95A RID: 63834 RVA: 0x00403374 File Offset: 0x00401574
		// (set) Token: 0x0600F95B RID: 63835 RVA: 0x00085E1F File Offset: 0x0008401F
		public unsafe bool _isExtracting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__isExtracting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__isExtracting)) = value;
			}
		}

		// Token: 0x1700504C RID: 20556
		// (get) Token: 0x0600F95C RID: 63836 RVA: 0x0040339C File Offset: 0x0040159C
		// (set) Token: 0x0600F95D RID: 63837 RVA: 0x00085E3A File Offset: 0x0008403A
		public unsafe double _nextEjectTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__nextEjectTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__nextEjectTime)) = value;
			}
		}

		// Token: 0x1700504D RID: 20557
		// (get) Token: 0x0600F95E RID: 63838 RVA: 0x004033C4 File Offset: 0x004015C4
		// (set) Token: 0x0600F95F RID: 63839 RVA: 0x00085E55 File Offset: 0x00084055
		public unsafe float _currentTransitionValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__currentTransitionValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__currentTransitionValue)) = value;
			}
		}

		// Token: 0x1700504E RID: 20558
		// (get) Token: 0x0600F960 RID: 63840 RVA: 0x004033EC File Offset: 0x004015EC
		// (set) Token: 0x0600F961 RID: 63841 RVA: 0x00085E70 File Offset: 0x00084070
		public unsafe DroneDirector _droneDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__droneDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__droneDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700504F RID: 20559
		// (get) Token: 0x0600F962 RID: 63842 RVA: 0x0040341C File Offset: 0x0040161C
		// (set) Token: 0x0600F963 RID: 63843 RVA: 0x00085E8F File Offset: 0x0008408F
		public unsafe DroneStationGadgetModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationCloudExtractionController.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A1CD RID: 41421
		private static readonly IntPtr NativeFieldInfoPtr__droneStation;

		// Token: 0x0400A1CE RID: 41422
		private static readonly IntPtr NativeFieldInfoPtr__spawnFX;

		// Token: 0x0400A1CF RID: 41423
		private static readonly IntPtr NativeFieldInfoPtr__droneStationAudioMetadata;

		// Token: 0x0400A1D0 RID: 41424
		private static readonly IntPtr NativeFieldInfoPtr__ejectInterval;

		// Token: 0x0400A1D1 RID: 41425
		private static readonly IntPtr NativeFieldInfoPtr__ejectSpeed;

		// Token: 0x0400A1D2 RID: 41426
		private static readonly IntPtr NativeFieldInfoPtr__isExtracting;

		// Token: 0x0400A1D3 RID: 41427
		private static readonly IntPtr NativeFieldInfoPtr__nextEjectTime;

		// Token: 0x0400A1D4 RID: 41428
		private static readonly IntPtr NativeFieldInfoPtr__currentTransitionValue;

		// Token: 0x0400A1D5 RID: 41429
		private static readonly IntPtr NativeFieldInfoPtr__droneDirector;

		// Token: 0x0400A1D6 RID: 41430
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A1D7 RID: 41431
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A1D8 RID: 41432
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A1D9 RID: 41433
		private static readonly IntPtr NativeMethodInfoPtr_OnDroneExtractionStateChanged_Private_Void_Boolean_IdentifiableType_Int32_0;

		// Token: 0x0400A1DA RID: 41434
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A1DB RID: 41435
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x0400A1DC RID: 41436
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x0400A1DD RID: 41437
		private static readonly IntPtr NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A1DE RID: 41438
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
