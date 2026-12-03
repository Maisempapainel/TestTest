using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C21 RID: 3105
	public class RanchDroneBehaviourRest : Object
	{
		// Token: 0x0600FEBC RID: 65212 RVA: 0x00413F78 File Offset: 0x00412178
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneBehaviourRest()
		{
			Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneBehaviourRest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr);
			RanchDroneBehaviourRest.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_state");
			RanchDroneBehaviourRest.NativeFieldInfoPtr_THROTTLE_SEC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "THROTTLE_SEC");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__zeroEnergyIdleAnimId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_zeroEnergyIdleAnimId");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__noProgramIdleAnimId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_noProgramIdleAnimId");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__noWorkIdleId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_noWorkIdleId");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__spawnId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_spawnId");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__ranchDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_ranchDrone");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_moveController");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_timeDir");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__station = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_station");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__droneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_droneModel");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__stationModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_stationModel");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__rethinkTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_rethinkTime");
			RanchDroneBehaviourRest.NativeFieldInfoPtr__shouldTeleportBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, "_shouldTeleportBack");
			RanchDroneBehaviourRest.NativeMethodInfoPtr_get_ProgramState_Public_get_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694483);
			RanchDroneBehaviourRest.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_TimeDirector_DroneStation_RanchDroneModel_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694484);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694485);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694486);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_OnEnergyEmptyChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694487);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_OnTaskChanged_Private_Void_DroneTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694488);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_UpdateStationAnimState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694489);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694490);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_ShouldRethink_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694491);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694492);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_SwitchToAtStation_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694493);
			RanchDroneBehaviourRest.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr, 100694494);
		}

		// Token: 0x1700527E RID: 21118
		// (get) Token: 0x0600FEBD RID: 65213 RVA: 0x004141B0 File Offset: 0x004123B0
		public unsafe RanchDroneBehaviourRest.State ProgramState
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_get_ProgramState_Public_get_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FEBE RID: 65214 RVA: 0x004141EC File Offset: 0x004123EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321859, RefRangeEnd = 321860, XrefRangeStart = 321840, XrefRangeEnd = 321859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneBehaviourRest(RanchDrone ranchDrone, RanchDroneMove ranchDroneMove, TimeDirector timeDir, DroneStation station, RanchDroneModel droneModel, DroneStationGadgetModel stationModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneBehaviourRest>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranchDrone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchDroneMove);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(station);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_TimeDirector_DroneStation_RanchDroneModel_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEBF RID: 65215 RVA: 0x00414294 File Offset: 0x00412494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321860, XrefRangeEnd = 321891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEC0 RID: 65216 RVA: 0x004142C8 File Offset: 0x004124C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321891, XrefRangeEnd = 321910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEC1 RID: 65217 RVA: 0x004142FC File Offset: 0x004124FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321910, XrefRangeEnd = 321911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnergyEmptyChanged(bool isEmpty)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isEmpty;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_OnEnergyEmptyChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEC2 RID: 65218 RVA: 0x0041433C File Offset: 0x0041253C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321911, XrefRangeEnd = 321912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTaskChanged(DroneTask task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_OnTaskChanged_Private_Void_DroneTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEC3 RID: 65219 RVA: 0x00414380 File Offset: 0x00412580
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 321924, RefRangeEnd = 321927, XrefRangeStart = 321912, XrefRangeEnd = 321924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateStationAnimState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_UpdateStationAnimState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEC4 RID: 65220 RVA: 0x004143B4 File Offset: 0x004125B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321927, XrefRangeEnd = 321928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEC5 RID: 65221 RVA: 0x00414400 File Offset: 0x00412600
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321930, RefRangeEnd = 321931, XrefRangeStart = 321928, XrefRangeEnd = 321930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldRethink()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_ShouldRethink_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEC6 RID: 65222 RVA: 0x0041443C File Offset: 0x0041263C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321931, XrefRangeEnd = 321934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FEC7 RID: 65223 RVA: 0x00414474 File Offset: 0x00412674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321934, XrefRangeEnd = 321939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToAtStation(bool triggerLandAnim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref triggerLandAnim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_SwitchToAtStation_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FEC8 RID: 65224 RVA: 0x004144B4 File Offset: 0x004126B4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Relevancy(bool readOnly = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourRest.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FEC9 RID: 65225 RVA: 0x00088F5D File Offset: 0x0008715D
		public RanchDroneBehaviourRest(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005270 RID: 21104
		// (get) Token: 0x0600FECA RID: 65226 RVA: 0x00414500 File Offset: 0x00412700
		// (set) Token: 0x0600FECB RID: 65227 RVA: 0x00088F66 File Offset: 0x00087166
		public unsafe RanchDroneBehaviourRest.State _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17005271 RID: 21105
		// (get) Token: 0x0600FECC RID: 65228 RVA: 0x00414528 File Offset: 0x00412728
		// (set) Token: 0x0600FECD RID: 65229 RVA: 0x00088F81 File Offset: 0x00087181
		public unsafe float THROTTLE_SEC
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr_THROTTLE_SEC);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr_THROTTLE_SEC)) = value;
			}
		}

		// Token: 0x17005272 RID: 21106
		// (get) Token: 0x0600FECE RID: 65230 RVA: 0x00414550 File Offset: 0x00412750
		// (set) Token: 0x0600FECF RID: 65231 RVA: 0x00088F9C File Offset: 0x0008719C
		public unsafe int _zeroEnergyIdleAnimId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__zeroEnergyIdleAnimId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__zeroEnergyIdleAnimId)) = value;
			}
		}

		// Token: 0x17005273 RID: 21107
		// (get) Token: 0x0600FED0 RID: 65232 RVA: 0x00414578 File Offset: 0x00412778
		// (set) Token: 0x0600FED1 RID: 65233 RVA: 0x00088FB7 File Offset: 0x000871B7
		public unsafe int _noProgramIdleAnimId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__noProgramIdleAnimId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__noProgramIdleAnimId)) = value;
			}
		}

		// Token: 0x17005274 RID: 21108
		// (get) Token: 0x0600FED2 RID: 65234 RVA: 0x004145A0 File Offset: 0x004127A0
		// (set) Token: 0x0600FED3 RID: 65235 RVA: 0x00088FD2 File Offset: 0x000871D2
		public unsafe int _noWorkIdleId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__noWorkIdleId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__noWorkIdleId)) = value;
			}
		}

		// Token: 0x17005275 RID: 21109
		// (get) Token: 0x0600FED4 RID: 65236 RVA: 0x004145C8 File Offset: 0x004127C8
		// (set) Token: 0x0600FED5 RID: 65237 RVA: 0x00088FED File Offset: 0x000871ED
		public unsafe int _spawnId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__spawnId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__spawnId)) = value;
			}
		}

		// Token: 0x17005276 RID: 21110
		// (get) Token: 0x0600FED6 RID: 65238 RVA: 0x004145F0 File Offset: 0x004127F0
		// (set) Token: 0x0600FED7 RID: 65239 RVA: 0x00089008 File Offset: 0x00087208
		public unsafe RanchDrone _ranchDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__ranchDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__ranchDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005277 RID: 21111
		// (get) Token: 0x0600FED8 RID: 65240 RVA: 0x00414620 File Offset: 0x00412820
		// (set) Token: 0x0600FED9 RID: 65241 RVA: 0x00089027 File Offset: 0x00087227
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005278 RID: 21112
		// (get) Token: 0x0600FEDA RID: 65242 RVA: 0x00414650 File Offset: 0x00412850
		// (set) Token: 0x0600FEDB RID: 65243 RVA: 0x00089046 File Offset: 0x00087246
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005279 RID: 21113
		// (get) Token: 0x0600FEDC RID: 65244 RVA: 0x00414680 File Offset: 0x00412880
		// (set) Token: 0x0600FEDD RID: 65245 RVA: 0x00089065 File Offset: 0x00087265
		public unsafe DroneStation _station
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__station);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__station), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700527A RID: 21114
		// (get) Token: 0x0600FEDE RID: 65246 RVA: 0x004146B0 File Offset: 0x004128B0
		// (set) Token: 0x0600FEDF RID: 65247 RVA: 0x00089084 File Offset: 0x00087284
		public unsafe RanchDroneModel _droneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__droneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__droneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700527B RID: 21115
		// (get) Token: 0x0600FEE0 RID: 65248 RVA: 0x004146E0 File Offset: 0x004128E0
		// (set) Token: 0x0600FEE1 RID: 65249 RVA: 0x000890A3 File Offset: 0x000872A3
		public unsafe DroneStationGadgetModel _stationModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__stationModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationGadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__stationModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700527C RID: 21116
		// (get) Token: 0x0600FEE2 RID: 65250 RVA: 0x00414710 File Offset: 0x00412910
		// (set) Token: 0x0600FEE3 RID: 65251 RVA: 0x000890C2 File Offset: 0x000872C2
		public unsafe double _rethinkTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__rethinkTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__rethinkTime)) = value;
			}
		}

		// Token: 0x1700527D RID: 21117
		// (get) Token: 0x0600FEE4 RID: 65252 RVA: 0x00414738 File Offset: 0x00412938
		// (set) Token: 0x0600FEE5 RID: 65253 RVA: 0x000890DD File Offset: 0x000872DD
		public unsafe bool _shouldTeleportBack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__shouldTeleportBack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourRest.NativeFieldInfoPtr__shouldTeleportBack)) = value;
			}
		}

		// Token: 0x0400A55F RID: 42335
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400A560 RID: 42336
		private static readonly IntPtr NativeFieldInfoPtr_THROTTLE_SEC;

		// Token: 0x0400A561 RID: 42337
		private static readonly IntPtr NativeFieldInfoPtr__zeroEnergyIdleAnimId;

		// Token: 0x0400A562 RID: 42338
		private static readonly IntPtr NativeFieldInfoPtr__noProgramIdleAnimId;

		// Token: 0x0400A563 RID: 42339
		private static readonly IntPtr NativeFieldInfoPtr__noWorkIdleId;

		// Token: 0x0400A564 RID: 42340
		private static readonly IntPtr NativeFieldInfoPtr__spawnId;

		// Token: 0x0400A565 RID: 42341
		private static readonly IntPtr NativeFieldInfoPtr__ranchDrone;

		// Token: 0x0400A566 RID: 42342
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A567 RID: 42343
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A568 RID: 42344
		private static readonly IntPtr NativeFieldInfoPtr__station;

		// Token: 0x0400A569 RID: 42345
		private static readonly IntPtr NativeFieldInfoPtr__droneModel;

		// Token: 0x0400A56A RID: 42346
		private static readonly IntPtr NativeFieldInfoPtr__stationModel;

		// Token: 0x0400A56B RID: 42347
		private static readonly IntPtr NativeFieldInfoPtr__rethinkTime;

		// Token: 0x0400A56C RID: 42348
		private static readonly IntPtr NativeFieldInfoPtr__shouldTeleportBack;

		// Token: 0x0400A56D RID: 42349
		private static readonly IntPtr NativeMethodInfoPtr_get_ProgramState_Public_get_State_0;

		// Token: 0x0400A56E RID: 42350
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneMove_TimeDirector_DroneStation_RanchDroneModel_DroneStationGadgetModel_0;

		// Token: 0x0400A56F RID: 42351
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A570 RID: 42352
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A571 RID: 42353
		private static readonly IntPtr NativeMethodInfoPtr_OnEnergyEmptyChanged_Private_Void_Boolean_0;

		// Token: 0x0400A572 RID: 42354
		private static readonly IntPtr NativeMethodInfoPtr_OnTaskChanged_Private_Void_DroneTask_0;

		// Token: 0x0400A573 RID: 42355
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStationAnimState_Private_Void_0;

		// Token: 0x0400A574 RID: 42356
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0;

		// Token: 0x0400A575 RID: 42357
		private static readonly IntPtr NativeMethodInfoPtr_ShouldRethink_Private_Boolean_0;

		// Token: 0x0400A576 RID: 42358
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0;

		// Token: 0x0400A577 RID: 42359
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToAtStation_Private_Void_Boolean_0;

		// Token: 0x0400A578 RID: 42360
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0;

		// Token: 0x020017A9 RID: 6057
		[OriginalName("Assembly-CSharp.dll", "", "State")]
		public enum State
		{
			// Token: 0x0401054D RID: 66893
			SPAWNING,
			// Token: 0x0401054E RID: 66894
			RETURN_TO_STATION,
			// Token: 0x0401054F RID: 66895
			AT_STATION
		}
	}
}
