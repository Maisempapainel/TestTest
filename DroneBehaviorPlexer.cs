using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Unity.Profiling;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE1 RID: 3041
	public class DroneBehaviorPlexer : Object
	{
		// Token: 0x0600F7C9 RID: 63433 RVA: 0x003FDD78 File Offset: 0x003FBF78
		// Note: this type is marked as 'beforefieldinit'.
		static DroneBehaviorPlexer()
		{
			Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneBehaviorPlexer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr);
			DroneBehaviorPlexer.NativeFieldInfoPtr_PICK_NEXT_BEHAVIOR_MARKER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "PICK_NEXT_BEHAVIOR_MARKER");
			DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourIdle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_behaviourIdle");
			DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourRest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_behaviourRest");
			DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourDumpAmmo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_behaviourDumpAmmo");
			DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourTeleportToStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_behaviourTeleportToStation");
			DroneBehaviorPlexer.NativeFieldInfoPtr__currBehaviour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_currBehaviour");
			DroneBehaviorPlexer.NativeFieldInfoPtr__nextBehaviour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_nextBehaviour");
			DroneBehaviorPlexer.NativeFieldInfoPtr__programPlexer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_programPlexer");
			DroneBehaviorPlexer.NativeFieldInfoPtr__drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, "_drone");
			DroneBehaviorPlexer.NativeMethodInfoPtr_get_ProgramPlexer_Public_get_RanchDroneProgramPlexer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693736);
			DroneBehaviorPlexer.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_DroneStation_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693737);
			DroneBehaviorPlexer.NativeMethodInfoPtr_OnTaskChanged_Public_Void_DroneTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693738);
			DroneBehaviorPlexer.NativeMethodInfoPtr_FixedTick_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693739);
			DroneBehaviorPlexer.NativeMethodInfoPtr_DeselectCurrentBehavior_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693740);
			DroneBehaviorPlexer.NativeMethodInfoPtr_PickNextBehavior_Public_IRanchDroneBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693741);
			DroneBehaviorPlexer.NativeMethodInfoPtr_PickNextProgramBehaviour_Private_IRanchDroneBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693742);
			DroneBehaviorPlexer.NativeMethodInfoPtr_MaybeHasNextGatherBehavior_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693743);
			DroneBehaviorPlexer.NativeMethodInfoPtr_get_CurrBehaviour_Public_get_IRanchDroneBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693744);
			DroneBehaviorPlexer.NativeMethodInfoPtr_AfterFastForwardChunk_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693745);
			DroneBehaviorPlexer.NativeMethodInfoPtr_ForceResting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693746);
			DroneBehaviorPlexer.NativeMethodInfoPtr_ForceDumpAmmoAndDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693747);
			DroneBehaviorPlexer.NativeMethodInfoPtr_ForceTeleportBack_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693748);
			DroneBehaviorPlexer.NativeMethodInfoPtr_SendFailsafeTeleAnalyticsEvent_Private_Void_IRanchDroneBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693749);
			DroneBehaviorPlexer.NativeMethodInfoPtr_OnEnergyModeChanged_Public_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr, 100693750);
		}

		// Token: 0x17004FDE RID: 20446
		// (get) Token: 0x0600F7CA RID: 63434 RVA: 0x003FDF88 File Offset: 0x003FC188
		public unsafe RanchDroneProgramPlexer ProgramPlexer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_get_ProgramPlexer_Public_get_RanchDroneProgramPlexer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneProgramPlexer>(intPtr3) : null;
			}
		}

		// Token: 0x0600F7CB RID: 63435 RVA: 0x003FDFC8 File Offset: 0x003FC1C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315565, RefRangeEnd = 315566, XrefRangeStart = 315539, XrefRangeEnd = 315565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneBehaviorPlexer(RanchDrone ranchDrone, RanchDroneMove moveController, DroneStation droneStation, DroneStationGadgetModel stationModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneBehaviorPlexer>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranchDrone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_DroneStation_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7CC RID: 63436 RVA: 0x003FE04C File Offset: 0x003FC24C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 315590, RefRangeEnd = 315592, XrefRangeStart = 315566, XrefRangeEnd = 315590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTaskChanged(DroneTask task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_OnTaskChanged_Public_Void_DroneTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7CD RID: 63437 RVA: 0x003FE090 File Offset: 0x003FC290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315604, RefRangeEnd = 315605, XrefRangeStart = 315592, XrefRangeEnd = 315604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_FixedTick_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7CE RID: 63438 RVA: 0x003FE0D0 File Offset: 0x003FC2D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315609, RefRangeEnd = 315610, XrefRangeStart = 315605, XrefRangeEnd = 315609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeselectCurrentBehavior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_DeselectCurrentBehavior_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7CF RID: 63439 RVA: 0x003FE104 File Offset: 0x003FC304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315631, RefRangeEnd = 315632, XrefRangeStart = 315610, XrefRangeEnd = 315631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRanchDroneBehaviour PickNextBehavior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_PickNextBehavior_Public_IRanchDroneBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneBehaviour>(intPtr3) : null;
		}

		// Token: 0x0600F7D0 RID: 63440 RVA: 0x003FE144 File Offset: 0x003FC344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315632, XrefRangeEnd = 315633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRanchDroneBehaviour PickNextProgramBehaviour()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_PickNextProgramBehaviour_Private_IRanchDroneBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneBehaviour>(intPtr3) : null;
		}

		// Token: 0x0600F7D1 RID: 63441 RVA: 0x003FE184 File Offset: 0x003FC384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315633, XrefRangeEnd = 315635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MaybeHasNextGatherBehavior()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_MaybeHasNextGatherBehavior_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17004FDF RID: 20447
		// (get) Token: 0x0600F7D2 RID: 63442 RVA: 0x003FE1C0 File Offset: 0x003FC3C0
		public unsafe IRanchDroneBehaviour CurrBehaviour
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_get_CurrBehaviour_Public_get_IRanchDroneBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneBehaviour>(intPtr3) : null;
			}
		}

		// Token: 0x0600F7D3 RID: 63443 RVA: 0x003FE200 File Offset: 0x003FC400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315640, RefRangeEnd = 315641, XrefRangeStart = 315635, XrefRangeEnd = 315640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AfterFastForwardChunk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_AfterFastForwardChunk_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7D4 RID: 63444 RVA: 0x003FE234 File Offset: 0x003FC434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315646, RefRangeEnd = 315647, XrefRangeStart = 315641, XrefRangeEnd = 315646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceResting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_ForceResting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7D5 RID: 63445 RVA: 0x003FE268 File Offset: 0x003FC468
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315653, RefRangeEnd = 315654, XrefRangeStart = 315647, XrefRangeEnd = 315653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceDumpAmmoAndDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_ForceDumpAmmoAndDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7D6 RID: 63446 RVA: 0x003FE29C File Offset: 0x003FC49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315654, XrefRangeEnd = 315661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceTeleportBack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_ForceTeleportBack_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7D7 RID: 63447 RVA: 0x003FE2D0 File Offset: 0x003FC4D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315687, RefRangeEnd = 315688, XrefRangeStart = 315661, XrefRangeEnd = 315687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendFailsafeTeleAnalyticsEvent(IRanchDroneBehaviour currBehaviour)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currBehaviour);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_SendFailsafeTeleAnalyticsEvent_Private_Void_IRanchDroneBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7D8 RID: 63448 RVA: 0x003FE314 File Offset: 0x003FC514
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 315690, RefRangeEnd = 315692, XrefRangeStart = 315688, XrefRangeEnd = 315690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnergyModeChanged(EnergyMode newVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneBehaviorPlexer.NativeMethodInfoPtr_OnEnergyModeChanged_Public_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7D9 RID: 63449 RVA: 0x00085135 File Offset: 0x00083335
		public DroneBehaviorPlexer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FD5 RID: 20437
		// (get) Token: 0x0600F7DA RID: 63450 RVA: 0x003FE354 File Offset: 0x003FC554
		// (set) Token: 0x0600F7DB RID: 63451 RVA: 0x0008513E File Offset: 0x0008333E
		public unsafe static ProfilerMarker PICK_NEXT_BEHAVIOR_MARKER
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(DroneBehaviorPlexer.NativeFieldInfoPtr_PICK_NEXT_BEHAVIOR_MARKER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneBehaviorPlexer.NativeFieldInfoPtr_PICK_NEXT_BEHAVIOR_MARKER, (void*)(&value));
			}
		}

		// Token: 0x17004FD6 RID: 20438
		// (get) Token: 0x0600F7DC RID: 63452 RVA: 0x003FE370 File Offset: 0x003FC570
		// (set) Token: 0x0600F7DD RID: 63453 RVA: 0x0008514C File Offset: 0x0008334C
		public unsafe RanchDroneBehaviourIdle _behaviourIdle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourIdle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneBehaviourIdle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourIdle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FD7 RID: 20439
		// (get) Token: 0x0600F7DE RID: 63454 RVA: 0x003FE3A0 File Offset: 0x003FC5A0
		// (set) Token: 0x0600F7DF RID: 63455 RVA: 0x0008516B File Offset: 0x0008336B
		public unsafe RanchDroneBehaviourRest _behaviourRest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourRest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneBehaviourRest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourRest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FD8 RID: 20440
		// (get) Token: 0x0600F7E0 RID: 63456 RVA: 0x003FE3D0 File Offset: 0x003FC5D0
		// (set) Token: 0x0600F7E1 RID: 63457 RVA: 0x0008518A File Offset: 0x0008338A
		public unsafe RanchDroneBehaviourDumpAmmo _behaviourDumpAmmo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourDumpAmmo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneBehaviourDumpAmmo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourDumpAmmo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FD9 RID: 20441
		// (get) Token: 0x0600F7E2 RID: 63458 RVA: 0x003FE400 File Offset: 0x003FC600
		// (set) Token: 0x0600F7E3 RID: 63459 RVA: 0x000851A9 File Offset: 0x000833A9
		public unsafe RanchDroneBehaviourTeleportToStation _behaviourTeleportToStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourTeleportToStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneBehaviourTeleportToStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__behaviourTeleportToStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FDA RID: 20442
		// (get) Token: 0x0600F7E4 RID: 63460 RVA: 0x003FE430 File Offset: 0x003FC630
		// (set) Token: 0x0600F7E5 RID: 63461 RVA: 0x000851C8 File Offset: 0x000833C8
		public unsafe IRanchDroneBehaviour _currBehaviour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__currBehaviour);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRanchDroneBehaviour>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__currBehaviour), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FDB RID: 20443
		// (get) Token: 0x0600F7E6 RID: 63462 RVA: 0x003FE460 File Offset: 0x003FC660
		// (set) Token: 0x0600F7E7 RID: 63463 RVA: 0x000851E7 File Offset: 0x000833E7
		public unsafe IRanchDroneBehaviour _nextBehaviour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__nextBehaviour);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRanchDroneBehaviour>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__nextBehaviour), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FDC RID: 20444
		// (get) Token: 0x0600F7E8 RID: 63464 RVA: 0x003FE490 File Offset: 0x003FC690
		// (set) Token: 0x0600F7E9 RID: 63465 RVA: 0x00085206 File Offset: 0x00083406
		public unsafe RanchDroneProgramPlexer _programPlexer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__programPlexer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneProgramPlexer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__programPlexer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FDD RID: 20445
		// (get) Token: 0x0600F7EA RID: 63466 RVA: 0x003FE4C0 File Offset: 0x003FC6C0
		// (set) Token: 0x0600F7EB RID: 63467 RVA: 0x00085225 File Offset: 0x00083425
		public unsafe RanchDrone _drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneBehaviorPlexer.NativeFieldInfoPtr__drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A0C9 RID: 41161
		private static readonly IntPtr NativeFieldInfoPtr_PICK_NEXT_BEHAVIOR_MARKER;

		// Token: 0x0400A0CA RID: 41162
		private static readonly IntPtr NativeFieldInfoPtr__behaviourIdle;

		// Token: 0x0400A0CB RID: 41163
		private static readonly IntPtr NativeFieldInfoPtr__behaviourRest;

		// Token: 0x0400A0CC RID: 41164
		private static readonly IntPtr NativeFieldInfoPtr__behaviourDumpAmmo;

		// Token: 0x0400A0CD RID: 41165
		private static readonly IntPtr NativeFieldInfoPtr__behaviourTeleportToStation;

		// Token: 0x0400A0CE RID: 41166
		private static readonly IntPtr NativeFieldInfoPtr__currBehaviour;

		// Token: 0x0400A0CF RID: 41167
		private static readonly IntPtr NativeFieldInfoPtr__nextBehaviour;

		// Token: 0x0400A0D0 RID: 41168
		private static readonly IntPtr NativeFieldInfoPtr__programPlexer;

		// Token: 0x0400A0D1 RID: 41169
		private static readonly IntPtr NativeFieldInfoPtr__drone;

		// Token: 0x0400A0D2 RID: 41170
		private static readonly IntPtr NativeMethodInfoPtr_get_ProgramPlexer_Public_get_RanchDroneProgramPlexer_0;

		// Token: 0x0400A0D3 RID: 41171
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_DroneStation_DroneStationGadgetModel_0;

		// Token: 0x0400A0D4 RID: 41172
		private static readonly IntPtr NativeMethodInfoPtr_OnTaskChanged_Public_Void_DroneTask_0;

		// Token: 0x0400A0D5 RID: 41173
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Void_Single_0;

		// Token: 0x0400A0D6 RID: 41174
		private static readonly IntPtr NativeMethodInfoPtr_DeselectCurrentBehavior_Public_Void_0;

		// Token: 0x0400A0D7 RID: 41175
		private static readonly IntPtr NativeMethodInfoPtr_PickNextBehavior_Public_IRanchDroneBehaviour_0;

		// Token: 0x0400A0D8 RID: 41176
		private static readonly IntPtr NativeMethodInfoPtr_PickNextProgramBehaviour_Private_IRanchDroneBehaviour_0;

		// Token: 0x0400A0D9 RID: 41177
		private static readonly IntPtr NativeMethodInfoPtr_MaybeHasNextGatherBehavior_Public_Boolean_0;

		// Token: 0x0400A0DA RID: 41178
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrBehaviour_Public_get_IRanchDroneBehaviour_0;

		// Token: 0x0400A0DB RID: 41179
		private static readonly IntPtr NativeMethodInfoPtr_AfterFastForwardChunk_Public_Void_0;

		// Token: 0x0400A0DC RID: 41180
		private static readonly IntPtr NativeMethodInfoPtr_ForceResting_Public_Void_0;

		// Token: 0x0400A0DD RID: 41181
		private static readonly IntPtr NativeMethodInfoPtr_ForceDumpAmmoAndDestroy_Public_Void_0;

		// Token: 0x0400A0DE RID: 41182
		private static readonly IntPtr NativeMethodInfoPtr_ForceTeleportBack_Public_Void_0;

		// Token: 0x0400A0DF RID: 41183
		private static readonly IntPtr NativeMethodInfoPtr_SendFailsafeTeleAnalyticsEvent_Private_Void_IRanchDroneBehaviour_0;

		// Token: 0x0400A0E0 RID: 41184
		private static readonly IntPtr NativeMethodInfoPtr_OnEnergyModeChanged_Public_Void_EnergyMode_0;
	}
}
