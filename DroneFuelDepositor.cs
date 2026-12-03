using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE6 RID: 3046
	public class DroneFuelDepositor : MonoBehaviour
	{
		// Token: 0x0600F85B RID: 63579 RVA: 0x003FFDB8 File Offset: 0x003FDFB8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneFuelDepositor()
		{
			Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneFuelDepositor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr);
			DroneFuelDepositor.NativeFieldInfoPtr__depositFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_depositFX");
			DroneFuelDepositor.NativeFieldInfoPtr__fuelEnergyMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_fuelEnergyMap");
			DroneFuelDepositor.NativeFieldInfoPtr__droneFueledEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_droneFueledEvent");
			DroneFuelDepositor.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_animator");
			DroneFuelDepositor.NativeFieldInfoPtr_EXCHANGE_TRIGGER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "EXCHANGE_TRIGGER");
			DroneFuelDepositor.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_stationModel");
			DroneFuelDepositor.NativeFieldInfoPtr__audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_audioSource");
			DroneFuelDepositor.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_timeDir");
			DroneFuelDepositor.NativeFieldInfoPtr__droneDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_droneDirector");
			DroneFuelDepositor.NativeFieldInfoPtr__gameModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_gameModel");
			DroneFuelDepositor.NativeFieldInfoPtr__accelerationInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, "_accelerationInput");
			DroneFuelDepositor.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, 100693824);
			DroneFuelDepositor.NativeMethodInfoPtr_Init_Public_Void_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, 100693825);
			DroneFuelDepositor.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, 100693826);
			DroneFuelDepositor.NativeMethodInfoPtr_GetVacShootSpeedFactor_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, 100693827);
			DroneFuelDepositor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr, 100693828);
		}

		// Token: 0x0600F85C RID: 63580 RVA: 0x003FFF28 File Offset: 0x003FE128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316638, XrefRangeEnd = 316649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelDepositor.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F85D RID: 63581 RVA: 0x003FFF5C File Offset: 0x003FE15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(DroneStationGadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelDepositor.NativeMethodInfoPtr_Init_Public_Void_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F85E RID: 63582 RVA: 0x003FFFA0 File Offset: 0x003FE1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316649, XrefRangeEnd = 316737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider otherCollider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherCollider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelDepositor.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F85F RID: 63583 RVA: 0x003FFFE4 File Offset: 0x003FE1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316737, XrefRangeEnd = 316739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual float GetVacShootSpeedFactor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelDepositor.NativeMethodInfoPtr_GetVacShootSpeedFactor_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F860 RID: 63584 RVA: 0x00400020 File Offset: 0x003FE220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316739, XrefRangeEnd = 316742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneFuelDepositor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelDepositor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelDepositor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F861 RID: 63585 RVA: 0x000855D6 File Offset: 0x000837D6
		public DroneFuelDepositor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005000 RID: 20480
		// (get) Token: 0x0600F862 RID: 63586 RVA: 0x0040005C File Offset: 0x003FE25C
		// (set) Token: 0x0600F863 RID: 63587 RVA: 0x000855DF File Offset: 0x000837DF
		public unsafe GameObject _depositFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__depositFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__depositFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005001 RID: 20481
		// (get) Token: 0x0600F864 RID: 63588 RVA: 0x0040008C File Offset: 0x003FE28C
		// (set) Token: 0x0600F865 RID: 63589 RVA: 0x000855FE File Offset: 0x000837FE
		public unsafe DroneFuelEnergyMap _fuelEnergyMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__fuelEnergyMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFuelEnergyMap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__fuelEnergyMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005002 RID: 20482
		// (get) Token: 0x0600F866 RID: 63590 RVA: 0x004000BC File Offset: 0x003FE2BC
		// (set) Token: 0x0600F867 RID: 63591 RVA: 0x0008561D File Offset: 0x0008381D
		public unsafe StaticGameEvent _droneFueledEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__droneFueledEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StaticGameEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__droneFueledEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005003 RID: 20483
		// (get) Token: 0x0600F868 RID: 63592 RVA: 0x004000EC File Offset: 0x003FE2EC
		// (set) Token: 0x0600F869 RID: 63593 RVA: 0x0008563C File Offset: 0x0008383C
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005004 RID: 20484
		// (get) Token: 0x0600F86A RID: 63594 RVA: 0x0040011C File Offset: 0x003FE31C
		// (set) Token: 0x0600F86B RID: 63595 RVA: 0x0008565B File Offset: 0x0008385B
		public unsafe static int EXCHANGE_TRIGGER
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DroneFuelDepositor.NativeFieldInfoPtr_EXCHANGE_TRIGGER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneFuelDepositor.NativeFieldInfoPtr_EXCHANGE_TRIGGER, (void*)(&value));
			}
		}

		// Token: 0x17005005 RID: 20485
		// (get) Token: 0x0600F86C RID: 63596 RVA: 0x00400138 File Offset: 0x003FE338
		// (set) Token: 0x0600F86D RID: 63597 RVA: 0x00085669 File Offset: 0x00083869
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005006 RID: 20486
		// (get) Token: 0x0600F86E RID: 63598 RVA: 0x00400168 File Offset: 0x003FE368
		// (set) Token: 0x0600F86F RID: 63599 RVA: 0x00085688 File Offset: 0x00083888
		public unsafe SECTR_AudioSource _audioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__audioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005007 RID: 20487
		// (get) Token: 0x0600F870 RID: 63600 RVA: 0x00400198 File Offset: 0x003FE398
		// (set) Token: 0x0600F871 RID: 63601 RVA: 0x000856A7 File Offset: 0x000838A7
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005008 RID: 20488
		// (get) Token: 0x0600F872 RID: 63602 RVA: 0x004001C8 File Offset: 0x003FE3C8
		// (set) Token: 0x0600F873 RID: 63603 RVA: 0x000856C6 File Offset: 0x000838C6
		public unsafe DroneDirector _droneDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__droneDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__droneDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005009 RID: 20489
		// (get) Token: 0x0600F874 RID: 63604 RVA: 0x004001F8 File Offset: 0x003FE3F8
		// (set) Token: 0x0600F875 RID: 63605 RVA: 0x000856E5 File Offset: 0x000838E5
		public unsafe GameModel _gameModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__gameModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__gameModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700500A RID: 20490
		// (get) Token: 0x0600F876 RID: 63606 RVA: 0x00400228 File Offset: 0x003FE428
		// (set) Token: 0x0600F877 RID: 63607 RVA: 0x00085704 File Offset: 0x00083904
		public unsafe VacAccelerationHelper _accelerationInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__accelerationInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacAccelerationHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelDepositor.NativeFieldInfoPtr__accelerationInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A133 RID: 41267
		private static readonly IntPtr NativeFieldInfoPtr__depositFX;

		// Token: 0x0400A134 RID: 41268
		private static readonly IntPtr NativeFieldInfoPtr__fuelEnergyMap;

		// Token: 0x0400A135 RID: 41269
		private static readonly IntPtr NativeFieldInfoPtr__droneFueledEvent;

		// Token: 0x0400A136 RID: 41270
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x0400A137 RID: 41271
		private static readonly IntPtr NativeFieldInfoPtr_EXCHANGE_TRIGGER;

		// Token: 0x0400A138 RID: 41272
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A139 RID: 41273
		private static readonly IntPtr NativeFieldInfoPtr__audioSource;

		// Token: 0x0400A13A RID: 41274
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A13B RID: 41275
		private static readonly IntPtr NativeFieldInfoPtr__droneDirector;

		// Token: 0x0400A13C RID: 41276
		private static readonly IntPtr NativeFieldInfoPtr__gameModel;

		// Token: 0x0400A13D RID: 41277
		private static readonly IntPtr NativeFieldInfoPtr__accelerationInput;

		// Token: 0x0400A13E RID: 41278
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A13F RID: 41279
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_DroneStationGadgetModel_0;

		// Token: 0x0400A140 RID: 41280
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x0400A141 RID: 41281
		private static readonly IntPtr NativeMethodInfoPtr_GetVacShootSpeedFactor_Public_Virtual_Final_New_Single_0;

		// Token: 0x0400A142 RID: 41282
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
