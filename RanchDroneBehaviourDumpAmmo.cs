using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C1F RID: 3103
	public class RanchDroneBehaviourDumpAmmo : Il2CppSystem.Object
	{
		// Token: 0x0600FE7B RID: 65147 RVA: 0x00413414 File Offset: 0x00411614
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneBehaviourDumpAmmo()
		{
			Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneBehaviourDumpAmmo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr);
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_state");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__nextDumpTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_nextDumpTime");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__drone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_drone");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__droneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_droneModel");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_timeDir");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__moveController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_moveController");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_body");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_transform");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__shouldPerformBadProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_shouldPerformBadProgram");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__idleAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_idleAnimHash");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__badProgramAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "_badProgramAnimHash");
			RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr_DestroySelfWhenDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, "DestroySelfWhenDone");
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneModel_TimeDirector_RanchDroneMove_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694467);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_get_ProgramState_Public_get_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694468);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694469);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694470);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694471);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_SwitchToAngryEyes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694472);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694473);
			RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr, 100694474);
		}

		// Token: 0x0600FE7C RID: 65148 RVA: 0x004135D4 File Offset: 0x004117D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321719, RefRangeEnd = 321720, XrefRangeStart = 321701, XrefRangeEnd = 321719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneBehaviourDumpAmmo(RanchDrone drone, RanchDroneModel droneModel, TimeDirector timeDir, RanchDroneMove moveController) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneBehaviourDumpAmmo>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneModel_TimeDirector_RanchDroneMove_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005264 RID: 21092
		// (get) Token: 0x0600FE7D RID: 65149 RVA: 0x00413658 File Offset: 0x00411858
		public unsafe RanchDroneBehaviourDumpAmmo.State ProgramState
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_get_ProgramState_Public_get_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FE7E RID: 65150 RVA: 0x00413694 File Offset: 0x00411894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321720, XrefRangeEnd = 321730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE7F RID: 65151 RVA: 0x004136C8 File Offset: 0x004118C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321730, XrefRangeEnd = 321734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE80 RID: 65152 RVA: 0x004136FC File Offset: 0x004118FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 321735, RefRangeEnd = 321736, XrefRangeStart = 321734, XrefRangeEnd = 321735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Relevancy(bool readOnly = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FE81 RID: 65153 RVA: 0x00413748 File Offset: 0x00411948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321736, XrefRangeEnd = 321737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchToAngryEyes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_SwitchToAngryEyes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FE82 RID: 65154 RVA: 0x0041377C File Offset: 0x0041197C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321737, XrefRangeEnd = 321756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool FixedTick(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FE83 RID: 65155 RVA: 0x004137C8 File Offset: 0x004119C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321756, XrefRangeEnd = 321759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetProgramStateStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneBehaviourDumpAmmo.NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FE84 RID: 65156 RVA: 0x00088CBF File Offset: 0x00086EBF
		public RanchDroneBehaviourDumpAmmo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005258 RID: 21080
		// (get) Token: 0x0600FE85 RID: 65157 RVA: 0x00413800 File Offset: 0x00411A00
		// (set) Token: 0x0600FE86 RID: 65158 RVA: 0x00088CC8 File Offset: 0x00086EC8
		public unsafe RanchDroneBehaviourDumpAmmo.State _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17005259 RID: 21081
		// (get) Token: 0x0600FE87 RID: 65159 RVA: 0x00413828 File Offset: 0x00411A28
		// (set) Token: 0x0600FE88 RID: 65160 RVA: 0x00088CE3 File Offset: 0x00086EE3
		public unsafe double _nextDumpTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__nextDumpTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__nextDumpTime)) = value;
			}
		}

		// Token: 0x1700525A RID: 21082
		// (get) Token: 0x0600FE89 RID: 65161 RVA: 0x00413850 File Offset: 0x00411A50
		// (set) Token: 0x0600FE8A RID: 65162 RVA: 0x00088CFE File Offset: 0x00086EFE
		public unsafe RanchDrone _drone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__drone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__drone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700525B RID: 21083
		// (get) Token: 0x0600FE8B RID: 65163 RVA: 0x00413880 File Offset: 0x00411A80
		// (set) Token: 0x0600FE8C RID: 65164 RVA: 0x00088D1D File Offset: 0x00086F1D
		public unsafe RanchDroneModel _droneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__droneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__droneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700525C RID: 21084
		// (get) Token: 0x0600FE8D RID: 65165 RVA: 0x004138B0 File Offset: 0x00411AB0
		// (set) Token: 0x0600FE8E RID: 65166 RVA: 0x00088D3C File Offset: 0x00086F3C
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700525D RID: 21085
		// (get) Token: 0x0600FE8F RID: 65167 RVA: 0x004138E0 File Offset: 0x00411AE0
		// (set) Token: 0x0600FE90 RID: 65168 RVA: 0x00088D5B File Offset: 0x00086F5B
		public unsafe RanchDroneMove _moveController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__moveController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneMove>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__moveController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700525E RID: 21086
		// (get) Token: 0x0600FE91 RID: 65169 RVA: 0x00413910 File Offset: 0x00411B10
		// (set) Token: 0x0600FE92 RID: 65170 RVA: 0x00088D7A File Offset: 0x00086F7A
		public unsafe Rigidbody _body
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__body);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__body), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700525F RID: 21087
		// (get) Token: 0x0600FE93 RID: 65171 RVA: 0x00413940 File Offset: 0x00411B40
		// (set) Token: 0x0600FE94 RID: 65172 RVA: 0x00088D99 File Offset: 0x00086F99
		public unsafe Transform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005260 RID: 21088
		// (get) Token: 0x0600FE95 RID: 65173 RVA: 0x00413970 File Offset: 0x00411B70
		// (set) Token: 0x0600FE96 RID: 65174 RVA: 0x00088DB8 File Offset: 0x00086FB8
		public unsafe bool _shouldPerformBadProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__shouldPerformBadProgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__shouldPerformBadProgram)) = value;
			}
		}

		// Token: 0x17005261 RID: 21089
		// (get) Token: 0x0600FE97 RID: 65175 RVA: 0x00413998 File Offset: 0x00411B98
		// (set) Token: 0x0600FE98 RID: 65176 RVA: 0x00088DD3 File Offset: 0x00086FD3
		public unsafe int _idleAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__idleAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__idleAnimHash)) = value;
			}
		}

		// Token: 0x17005262 RID: 21090
		// (get) Token: 0x0600FE99 RID: 65177 RVA: 0x004139C0 File Offset: 0x00411BC0
		// (set) Token: 0x0600FE9A RID: 65178 RVA: 0x00088DEE File Offset: 0x00086FEE
		public unsafe int _badProgramAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__badProgramAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr__badProgramAnimHash)) = value;
			}
		}

		// Token: 0x17005263 RID: 21091
		// (get) Token: 0x0600FE9B RID: 65179 RVA: 0x004139E8 File Offset: 0x00411BE8
		// (set) Token: 0x0600FE9C RID: 65180 RVA: 0x00088E09 File Offset: 0x00087009
		public unsafe bool DestroySelfWhenDone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr_DestroySelfWhenDone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneBehaviourDumpAmmo.NativeFieldInfoPtr_DestroySelfWhenDone)) = value;
			}
		}

		// Token: 0x0400A539 RID: 42297
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400A53A RID: 42298
		private static readonly IntPtr NativeFieldInfoPtr__nextDumpTime;

		// Token: 0x0400A53B RID: 42299
		private static readonly IntPtr NativeFieldInfoPtr__drone;

		// Token: 0x0400A53C RID: 42300
		private static readonly IntPtr NativeFieldInfoPtr__droneModel;

		// Token: 0x0400A53D RID: 42301
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400A53E RID: 42302
		private static readonly IntPtr NativeFieldInfoPtr__moveController;

		// Token: 0x0400A53F RID: 42303
		private static readonly IntPtr NativeFieldInfoPtr__body;

		// Token: 0x0400A540 RID: 42304
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x0400A541 RID: 42305
		private static readonly IntPtr NativeFieldInfoPtr__shouldPerformBadProgram;

		// Token: 0x0400A542 RID: 42306
		private static readonly IntPtr NativeFieldInfoPtr__idleAnimHash;

		// Token: 0x0400A543 RID: 42307
		private static readonly IntPtr NativeFieldInfoPtr__badProgramAnimHash;

		// Token: 0x0400A544 RID: 42308
		private static readonly IntPtr NativeFieldInfoPtr_DestroySelfWhenDone;

		// Token: 0x0400A545 RID: 42309
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_RanchDroneModel_TimeDirector_RanchDroneMove_0;

		// Token: 0x0400A546 RID: 42310
		private static readonly IntPtr NativeMethodInfoPtr_get_ProgramState_Public_get_State_0;

		// Token: 0x0400A547 RID: 42311
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A548 RID: 42312
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400A549 RID: 42313
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_Final_New_Boolean_Boolean_0;

		// Token: 0x0400A54A RID: 42314
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToAngryEyes_Private_Void_0;

		// Token: 0x0400A54B RID: 42315
		private static readonly IntPtr NativeMethodInfoPtr_FixedTick_Public_Virtual_Final_New_Boolean_Single_0;

		// Token: 0x0400A54C RID: 42316
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramStateStr_Public_Virtual_Final_New_String_0;

		// Token: 0x020017A8 RID: 6056
		[OriginalName("Assembly-CSharp.dll", "", "State")]
		public enum State
		{
			// Token: 0x04010547 RID: 66887
			BAD_PROGRAM,
			// Token: 0x04010548 RID: 66888
			ELEVATE,
			// Token: 0x04010549 RID: 66889
			STOP,
			// Token: 0x0401054A RID: 66890
			DUMP,
			// Token: 0x0401054B RID: 66891
			DESTROYING
		}
	}
}
