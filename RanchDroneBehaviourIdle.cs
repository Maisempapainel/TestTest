using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Unity.Profiling;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C20 RID: 3104
	public class RanchDroneBehaviourIdle : Object
	{
		// Token: 0x0600FE9D RID: 65181 RVA: 0x00413A10 File Offset: 0x00411C10
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneBehaviourIdle()
		{
			Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneBehaviourIdle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr);
			RanchDroneBehaviourIdle.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "TICK_BEHAVIOR_MARKER");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__ranchDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_ranchDrone");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_stationModel");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__timeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_timeDirector");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_moveController");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__nextFlourishTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_nextFlourishTime");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__waitToCheckIfFlourishIsDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_waitToCheckIfFlourishIsDone");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__currFlourish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_currFlourish");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__currFlourishAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_currFlourishAnimHash");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__idleAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_idleAnimHash");
			RanchDroneBehaviourIdle.NativeFieldInfoPtr__flourishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, "_flourishes");
			RanchDroneBehaviourIdle.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_DroneStationGadgetModel_TimeDirector_RanchDroneMove_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694475);
			RanchDroneBehaviourIdle.NativeMethodInfoPtr_OnEnergyModeChanged_Public_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694476);
			RanchDroneBehaviourIdle.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694477);
			RanchDroneBehaviourIdle.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694478);
			RanchDroneBehaviourIdle.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694479);
			RanchDroneBehaviourIdle.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694480);
			RanchDroneBehaviourIdle.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr, 100694481);
		}

		// Token: 0x0600FE9E RID: 65182 RVA: 0x00413BA8 File Offset: 0x00411DA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321801, RefRangeEnd = 321802, XrefRangeStart = 321759, XrefRangeEnd = 321801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneBehaviourIdle(RanchDrone ranchDrone, DroneStationGadgetModel stationModel, TimeDirector timeDirector, RanchDroneMove moveController) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneBehaviourIdle>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranchDrone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_DroneStationGadgetModel_TimeDirector_RanchDroneMove_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE9F RID: 65183 RVA: 0x00413C2C File Offset: 0x00411E2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321803, RefRangeEnd = 321804, XrefRangeStart = 321802, XrefRangeEnd = 321803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnergyModeChanged(EnergyMode newVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newVal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr_OnEnergyModeChanged_Public_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEA0 RID: 65184 RVA: 0x00413C6C File Offset: 0x00411E6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321812, RefRangeEnd = 321813, XrefRangeStart = 321804, XrefRangeEnd = 321812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Relevancy(bool readOnly = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEA1 RID: 65185 RVA: 0x00413CB8 File Offset: 0x00411EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321813, XrefRangeEnd = 321824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEA2 RID: 65186 RVA: 0x00413CEC File Offset: 0x00411EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321803, RefRangeEnd = 321804, XrefRangeStart = 321803, XrefRangeEnd = 321804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEA3 RID: 65187 RVA: 0x00413D20 File Offset: 0x00411F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321824, XrefRangeEnd = 321838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEA4 RID: 65188 RVA: 0x00413D6C File Offset: 0x00411F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321838, XrefRangeEnd = 321840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourIdle.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FEA5 RID: 65189 RVA: 0x00088E24 File Offset: 0x00087024
		public RanchDroneBehaviourIdle(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005265 RID: 21093
		// (get) Token: 0x0600FEA6 RID: 65190 RVA: 0x00413DA4 File Offset: 0x00411FA4
		// (set) Token: 0x0600FEA7 RID: 65191 RVA: 0x00088E2D File Offset: 0x0008702D
		public unsafe static ProfilerMarker TICK_BEHAVIOR_MARKER
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneBehaviourIdle.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneBehaviourIdle.NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER, (void*)(&value));
			}
		}

		// Token: 0x17005266 RID: 21094
		// (get) Token: 0x0600FEA8 RID: 65192 RVA: 0x00413DC0 File Offset: 0x00411FC0
		// (set) Token: 0x0600FEA9 RID: 65193 RVA: 0x00088E3B File Offset: 0x0008703B
		public unsafe RanchDrone _ranchDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__ranchDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__ranchDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005267 RID: 21095
		// (get) Token: 0x0600FEAA RID: 65194 RVA: 0x00413DF0 File Offset: 0x00411FF0
		// (set) Token: 0x0600FEAB RID: 65195 RVA: 0x00088E5A File Offset: 0x0008705A
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005268 RID: 21096
		// (get) Token: 0x0600FEAC RID: 65196 RVA: 0x00413E20 File Offset: 0x00412020
		// (set) Token: 0x0600FEAD RID: 65197 RVA: 0x00088E79 File Offset: 0x00087079
		public unsafe TimeDirector _timeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__timeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__timeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005269 RID: 21097
		// (get) Token: 0x0600FEAE RID: 65198 RVA: 0x00413E50 File Offset: 0x00412050
		// (set) Token: 0x0600FEAF RID: 65199 RVA: 0x00088E98 File Offset: 0x00087098
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700526A RID: 21098
		// (get) Token: 0x0600FEB0 RID: 65200 RVA: 0x00413E80 File Offset: 0x00412080
		// (set) Token: 0x0600FEB1 RID: 65201 RVA: 0x00088EB7 File Offset: 0x000870B7
		public unsafe double _nextFlourishTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__nextFlourishTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__nextFlourishTime)) = value;
			}
		}

		// Token: 0x1700526B RID: 21099
		// (get) Token: 0x0600FEB2 RID: 65202 RVA: 0x00413EA8 File Offset: 0x004120A8
		// (set) Token: 0x0600FEB3 RID: 65203 RVA: 0x00088ED2 File Offset: 0x000870D2
		public unsafe bool _waitToCheckIfFlourishIsDone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__waitToCheckIfFlourishIsDone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__waitToCheckIfFlourishIsDone)) = value;
			}
		}

		// Token: 0x1700526C RID: 21100
		// (get) Token: 0x0600FEB4 RID: 65204 RVA: 0x00413ED0 File Offset: 0x004120D0
		// (set) Token: 0x0600FEB5 RID: 65205 RVA: 0x00088EED File Offset: 0x000870ED
		public unsafe QuantumDroneAnimator.TriggerParameter _currFlourish
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__currFlourish);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__currFlourish)) = value;
			}
		}

		// Token: 0x1700526D RID: 21101
		// (get) Token: 0x0600FEB6 RID: 65206 RVA: 0x00413EF8 File Offset: 0x004120F8
		// (set) Token: 0x0600FEB7 RID: 65207 RVA: 0x00088F08 File Offset: 0x00087108
		public unsafe int _currFlourishAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__currFlourishAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__currFlourishAnimHash)) = value;
			}
		}

		// Token: 0x1700526E RID: 21102
		// (get) Token: 0x0600FEB8 RID: 65208 RVA: 0x00413F20 File Offset: 0x00412120
		// (set) Token: 0x0600FEB9 RID: 65209 RVA: 0x00088F23 File Offset: 0x00087123
		public unsafe int _idleAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__idleAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__idleAnimHash)) = value;
			}
		}

		// Token: 0x1700526F RID: 21103
		// (get) Token: 0x0600FEBA RID: 65210 RVA: 0x00413F48 File Offset: 0x00412148
		// (set) Token: 0x0600FEBB RID: 65211 RVA: 0x00088F3E File Offset: 0x0008713E
		public unsafe Il2CppReferenceArray<Tuple<QuantumDroneAnimator.TriggerParameter, int>> _flourishes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__flourishes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Tuple<QuantumDroneAnimator.TriggerParameter, int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourIdle.NativeFieldInfoPtr__flourishes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A54D RID: 42317
		private static readonly IntPtr NativeFieldInfoPtr_TICK_BEHAVIOR_MARKER;

		// Token: 0x0400A54E RID: 42318
		private static readonly IntPtr NativeFieldInfoPtr__ranchDrone;

		// Token: 0x0400A54F RID: 42319
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A550 RID: 42320
		private static readonly IntPtr NativeFieldInfoPtr__timeDirector;

		// Token: 0x0400A551 RID: 42321
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A552 RID: 42322
		private static readonly IntPtr NativeFieldInfoPtr__nextFlourishTime;

		// Token: 0x0400A553 RID: 42323
		private static readonly IntPtr NativeFieldInfoPtr__waitToCheckIfFlourishIsDone;

		// Token: 0x0400A554 RID: 42324
		private static readonly IntPtr NativeFieldInfoPtr__currFlourish;

		// Token: 0x0400A555 RID: 42325
		private static readonly IntPtr NativeFieldInfoPtr__currFlourishAnimHash;

		// Token: 0x0400A556 RID: 42326
		private static readonly IntPtr NativeFieldInfoPtr__idleAnimHash;

		// Token: 0x0400A557 RID: 42327
		private static readonly IntPtr NativeFieldInfoPtr__flourishes;

		// Token: 0x0400A558 RID: 42328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_DroneStationGadgetModel_TimeDirector_RanchDroneMove_0;

		// Token: 0x0400A559 RID: 42329
		private static readonly IntPtr NativeMethodInfoPtr_OnEnergyModeChanged_Public_Void_EnergyMode_0;

		// Token: 0x0400A55A RID: 42330
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0;

		// Token: 0x0400A55B RID: 42331
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A55C RID: 42332
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A55D RID: 42333
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0;

		// Token: 0x0400A55E RID: 42334
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0;
	}
}
