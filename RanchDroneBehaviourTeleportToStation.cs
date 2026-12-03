using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C22 RID: 3106
	public class RanchDroneBehaviourTeleportToStation : Il2CppSystem.Object
	{
		// Token: 0x0600FEE6 RID: 65254 RVA: 0x00414760 File Offset: 0x00412960
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneBehaviourTeleportToStation()
		{
			Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneBehaviourTeleportToStation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr);
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_state");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_drone");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_moveController");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_droneStation");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_timeDir");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_body");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_duration");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__splineLerpStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_splineLerpStartTime");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__splineLerpEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_splineLerpEndTime");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__startPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_startPos");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__endPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_endPos");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__idleAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_idleAnimHash");
			RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__teleportAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, "_teleportAnimHash");
			RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_DroneStation_TimeDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, 100694495);
			RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, 100694496);
			RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, 100694497);
			RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, 100694498);
			RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, 100694499);
			RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr, 100694500);
		}

		// Token: 0x0600FEE7 RID: 65255 RVA: 0x0041490C File Offset: 0x00412B0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321955, RefRangeEnd = 321956, XrefRangeStart = 321939, XrefRangeEnd = 321955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneBehaviourTeleportToStation(RanchDrone drone, RanchDroneMove moveController, DroneStation droneStation, TimeDirector timeDir) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneBehaviourTeleportToStation>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneStation);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_DroneStation_TimeDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEE8 RID: 65256 RVA: 0x00414990 File Offset: 0x00412B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321956, XrefRangeEnd = 321966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEE9 RID: 65257 RVA: 0x004149C4 File Offset: 0x00412BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321966, XrefRangeEnd = 321970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEEA RID: 65258 RVA: 0x004149F8 File Offset: 0x00412BF8
		[CallerCount(228)]
		[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Relevancy(bool readOnly = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEEB RID: 65259 RVA: 0x00414A44 File Offset: 0x00412C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321970, XrefRangeEnd = 321971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEEC RID: 65260 RVA: 0x00414A90 File Offset: 0x00412C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321971, XrefRangeEnd = 321973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourTeleportToStation.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FEED RID: 65261 RVA: 0x000890F8 File Offset: 0x000872F8
		public RanchDroneBehaviourTeleportToStation(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700527F RID: 21119
		// (get) Token: 0x0600FEEE RID: 65262 RVA: 0x00414AC8 File Offset: 0x00412CC8
		// (set) Token: 0x0600FEEF RID: 65263 RVA: 0x00089101 File Offset: 0x00087301
		public unsafe RanchDroneBehaviourTeleportToStation.State _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17005280 RID: 21120
		// (get) Token: 0x0600FEF0 RID: 65264 RVA: 0x00414AF0 File Offset: 0x00412CF0
		// (set) Token: 0x0600FEF1 RID: 65265 RVA: 0x0008911C File Offset: 0x0008731C
		public unsafe RanchDrone _drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005281 RID: 21121
		// (get) Token: 0x0600FEF2 RID: 65266 RVA: 0x00414B20 File Offset: 0x00412D20
		// (set) Token: 0x0600FEF3 RID: 65267 RVA: 0x0008913B File Offset: 0x0008733B
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005282 RID: 21122
		// (get) Token: 0x0600FEF4 RID: 65268 RVA: 0x00414B50 File Offset: 0x00412D50
		// (set) Token: 0x0600FEF5 RID: 65269 RVA: 0x0008915A File Offset: 0x0008735A
		public unsafe DroneStation _droneStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__droneStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005283 RID: 21123
		// (get) Token: 0x0600FEF6 RID: 65270 RVA: 0x00414B80 File Offset: 0x00412D80
		// (set) Token: 0x0600FEF7 RID: 65271 RVA: 0x00089179 File Offset: 0x00087379
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005284 RID: 21124
		// (get) Token: 0x0600FEF8 RID: 65272 RVA: 0x00414BB0 File Offset: 0x00412DB0
		// (set) Token: 0x0600FEF9 RID: 65273 RVA: 0x00089198 File Offset: 0x00087398
		public unsafe Rigidbody _body
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__body);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__body), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005285 RID: 21125
		// (get) Token: 0x0600FEFA RID: 65274 RVA: 0x00414BE0 File Offset: 0x00412DE0
		// (set) Token: 0x0600FEFB RID: 65275 RVA: 0x000891B7 File Offset: 0x000873B7
		public unsafe float _duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__duration)) = value;
			}
		}

		// Token: 0x17005286 RID: 21126
		// (get) Token: 0x0600FEFC RID: 65276 RVA: 0x00414C08 File Offset: 0x00412E08
		// (set) Token: 0x0600FEFD RID: 65277 RVA: 0x000891D2 File Offset: 0x000873D2
		public unsafe double _splineLerpStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__splineLerpStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__splineLerpStartTime)) = value;
			}
		}

		// Token: 0x17005287 RID: 21127
		// (get) Token: 0x0600FEFE RID: 65278 RVA: 0x00414C30 File Offset: 0x00412E30
		// (set) Token: 0x0600FEFF RID: 65279 RVA: 0x000891ED File Offset: 0x000873ED
		public unsafe double _splineLerpEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__splineLerpEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__splineLerpEndTime)) = value;
			}
		}

		// Token: 0x17005288 RID: 21128
		// (get) Token: 0x0600FF00 RID: 65280 RVA: 0x00414C58 File Offset: 0x00412E58
		// (set) Token: 0x0600FF01 RID: 65281 RVA: 0x00089208 File Offset: 0x00087408
		public unsafe Vector3 _startPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__startPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__startPos)) = value;
			}
		}

		// Token: 0x17005289 RID: 21129
		// (get) Token: 0x0600FF02 RID: 65282 RVA: 0x00414C80 File Offset: 0x00412E80
		// (set) Token: 0x0600FF03 RID: 65283 RVA: 0x00089223 File Offset: 0x00087423
		public unsafe Vector3 _endPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__endPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__endPos)) = value;
			}
		}

		// Token: 0x1700528A RID: 21130
		// (get) Token: 0x0600FF04 RID: 65284 RVA: 0x00414CA8 File Offset: 0x00412EA8
		// (set) Token: 0x0600FF05 RID: 65285 RVA: 0x0008923E File Offset: 0x0008743E
		public unsafe int _idleAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__idleAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__idleAnimHash)) = value;
			}
		}

		// Token: 0x1700528B RID: 21131
		// (get) Token: 0x0600FF06 RID: 65286 RVA: 0x00414CD0 File Offset: 0x00412ED0
		// (set) Token: 0x0600FF07 RID: 65287 RVA: 0x00089259 File Offset: 0x00087459
		public unsafe int _teleportAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__teleportAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourTeleportToStation.NativeFieldInfoPtr__teleportAnimHash)) = value;
			}
		}

		// Token: 0x0400A579 RID: 42361
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400A57A RID: 42362
		private static readonly IntPtr NativeFieldInfoPtr__drone;

		// Token: 0x0400A57B RID: 42363
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A57C RID: 42364
		private static readonly IntPtr NativeFieldInfoPtr__droneStation;

		// Token: 0x0400A57D RID: 42365
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A57E RID: 42366
		private static readonly IntPtr NativeFieldInfoPtr__body;

		// Token: 0x0400A57F RID: 42367
		private static readonly IntPtr NativeFieldInfoPtr__duration;

		// Token: 0x0400A580 RID: 42368
		private static readonly IntPtr NativeFieldInfoPtr__splineLerpStartTime;

		// Token: 0x0400A581 RID: 42369
		private static readonly IntPtr NativeFieldInfoPtr__splineLerpEndTime;

		// Token: 0x0400A582 RID: 42370
		private static readonly IntPtr NativeFieldInfoPtr__startPos;

		// Token: 0x0400A583 RID: 42371
		private static readonly IntPtr NativeFieldInfoPtr__endPos;

		// Token: 0x0400A584 RID: 42372
		private static readonly IntPtr NativeFieldInfoPtr__idleAnimHash;

		// Token: 0x0400A585 RID: 42373
		private static readonly IntPtr NativeFieldInfoPtr__teleportAnimHash;

		// Token: 0x0400A586 RID: 42374
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_DroneStation_TimeDirector_0;

		// Token: 0x0400A587 RID: 42375
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A588 RID: 42376
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A589 RID: 42377
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0;

		// Token: 0x0400A58A RID: 42378
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0;

		// Token: 0x0400A58B RID: 42379
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0;

		// Token: 0x020017AA RID: 6058
		[OriginalName("Assembly-CSharp.dll", "", "State")]
		public enum State
		{
			// Token: 0x04010551 RID: 66897
			START,
			// Token: 0x04010552 RID: 66898
			MOVE,
			// Token: 0x04010553 RID: 66899
			END
		}
	}
}
