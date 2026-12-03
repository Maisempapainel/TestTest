using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C09 RID: 3081
	public class IExplorerDroneInterface : Il2CppObjectBase
	{
		// Token: 0x0600FBDF RID: 64479 RVA: 0x0040ADD0 File Offset: 0x00408FD0
		// Note: this type is marked as 'beforefieldinit'.
		static IExplorerDroneInterface()
		{
			Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "IExplorerDroneInterface");
			IExplorerDroneInterface.NativeMethodInfoPtr_get_CurrentExplorerDroneState_Public_Abstract_Virtual_New_get_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694183);
			IExplorerDroneInterface.NativeMethodInfoPtr_set_CurrentExplorerDroneState_Public_Abstract_Virtual_New_set_Void_ExplorerDroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694184);
			IExplorerDroneInterface.NativeMethodInfoPtr_add_OnExplorerDroneStateChanged_Public_Abstract_Virtual_New_add_Void_ExplorerDroneStateChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694185);
			IExplorerDroneInterface.NativeMethodInfoPtr_remove_OnExplorerDroneStateChanged_Public_Abstract_Virtual_New_rem_Void_ExplorerDroneStateChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694186);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_CurrentExplorerDroneEnergyMode_Public_Abstract_Virtual_New_get_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694187);
			IExplorerDroneInterface.NativeMethodInfoPtr_set_CurrentExplorerDroneEnergyMode_Public_Abstract_Virtual_New_set_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694188);
			IExplorerDroneInterface.NativeMethodInfoPtr_add_OnExplorerDroneEnergyModeChanged_Public_Abstract_Virtual_New_add_Void_ExplorerDroneEnergyModeChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694189);
			IExplorerDroneInterface.NativeMethodInfoPtr_remove_OnExplorerDroneEnergyModeChanged_Public_Abstract_Virtual_New_rem_Void_ExplorerDroneEnergyModeChange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694190);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_DroneStationPosition_Public_Abstract_Virtual_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694191);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_DroneStationRestingPosition_Public_Abstract_Virtual_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694192);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_DroneStationRestingRotation_Public_Abstract_Virtual_New_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694193);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_ExplorerDroneOperationRadius_Public_Abstract_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694194);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_CollectionTimer_Public_Abstract_Virtual_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694195);
			IExplorerDroneInterface.NativeMethodInfoPtr_get_SecondsUntilNextCollection_Public_Abstract_Virtual_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694196);
			IExplorerDroneInterface.NativeMethodInfoPtr_add_OnCollectionFinished_Public_Abstract_Virtual_New_add_Void_CollectionFinished_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694197);
			IExplorerDroneInterface.NativeMethodInfoPtr_remove_OnCollectionFinished_Public_Abstract_Virtual_New_rem_Void_CollectionFinished_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, 100694198);
		}

		// Token: 0x17005150 RID: 20816
		// (get) Token: 0x0600FBE0 RID: 64480 RVA: 0x0040AF38 File Offset: 0x00409138
		// (set) Token: 0x0600FBE1 RID: 64481 RVA: 0x0040AF80 File Offset: 0x00409180
		public unsafe virtual IExplorerDroneInterface.ExplorerDroneState CurrentExplorerDroneState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_CurrentExplorerDroneState_Public_Abstract_Virtual_New_get_ExplorerDroneState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_set_CurrentExplorerDroneState_Public_Abstract_Virtual_New_set_Void_ExplorerDroneState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FBE2 RID: 64482 RVA: 0x0040AFCC File Offset: 0x004091CC
		[CallerCount(0)]
		public unsafe virtual void add_OnExplorerDroneStateChanged(IExplorerDroneInterface.ExplorerDroneStateChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_add_OnExplorerDroneStateChanged_Public_Abstract_Virtual_New_add_Void_ExplorerDroneStateChange_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBE3 RID: 64483 RVA: 0x0040B01C File Offset: 0x0040921C
		[CallerCount(0)]
		public unsafe virtual void remove_OnExplorerDroneStateChanged(IExplorerDroneInterface.ExplorerDroneStateChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_remove_OnExplorerDroneStateChanged_Public_Abstract_Virtual_New_rem_Void_ExplorerDroneStateChange_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005151 RID: 20817
		// (get) Token: 0x0600FBE4 RID: 64484 RVA: 0x0040B06C File Offset: 0x0040926C
		// (set) Token: 0x0600FBE5 RID: 64485 RVA: 0x0040B0B4 File Offset: 0x004092B4
		public unsafe virtual EnergyMode CurrentExplorerDroneEnergyMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_CurrentExplorerDroneEnergyMode_Public_Abstract_Virtual_New_get_EnergyMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_set_CurrentExplorerDroneEnergyMode_Public_Abstract_Virtual_New_set_Void_EnergyMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600FBE6 RID: 64486 RVA: 0x0040B100 File Offset: 0x00409300
		[CallerCount(0)]
		public unsafe virtual void add_OnExplorerDroneEnergyModeChanged(IExplorerDroneInterface.ExplorerDroneEnergyModeChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_add_OnExplorerDroneEnergyModeChanged_Public_Abstract_Virtual_New_add_Void_ExplorerDroneEnergyModeChange_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBE7 RID: 64487 RVA: 0x0040B150 File Offset: 0x00409350
		[CallerCount(0)]
		public unsafe virtual void remove_OnExplorerDroneEnergyModeChanged(IExplorerDroneInterface.ExplorerDroneEnergyModeChange value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_remove_OnExplorerDroneEnergyModeChanged_Public_Abstract_Virtual_New_rem_Void_ExplorerDroneEnergyModeChange_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005152 RID: 20818
		// (get) Token: 0x0600FBE8 RID: 64488 RVA: 0x0040B1A0 File Offset: 0x004093A0
		public unsafe virtual Vector3 DroneStationPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_DroneStationPosition_Public_Abstract_Virtual_New_get_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005153 RID: 20819
		// (get) Token: 0x0600FBE9 RID: 64489 RVA: 0x0040B1E8 File Offset: 0x004093E8
		public unsafe virtual Vector3 DroneStationRestingPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_DroneStationRestingPosition_Public_Abstract_Virtual_New_get_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005154 RID: 20820
		// (get) Token: 0x0600FBEA RID: 64490 RVA: 0x0040B230 File Offset: 0x00409430
		public unsafe virtual Quaternion DroneStationRestingRotation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_DroneStationRestingRotation_Public_Abstract_Virtual_New_get_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005155 RID: 20821
		// (get) Token: 0x0600FBEB RID: 64491 RVA: 0x0040B278 File Offset: 0x00409478
		public unsafe virtual float ExplorerDroneOperationRadius
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_ExplorerDroneOperationRadius_Public_Abstract_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005156 RID: 20822
		// (get) Token: 0x0600FBEC RID: 64492 RVA: 0x0040B2C0 File Offset: 0x004094C0
		public unsafe virtual double CollectionTimer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_CollectionTimer_Public_Abstract_Virtual_New_get_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005157 RID: 20823
		// (get) Token: 0x0600FBED RID: 64493 RVA: 0x0040B308 File Offset: 0x00409508
		public unsafe virtual double SecondsUntilNextCollection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_get_SecondsUntilNextCollection_Public_Abstract_Virtual_New_get_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FBEE RID: 64494 RVA: 0x0040B350 File Offset: 0x00409550
		[CallerCount(0)]
		public unsafe virtual void add_OnCollectionFinished(IExplorerDroneInterface.CollectionFinished value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_add_OnCollectionFinished_Public_Abstract_Virtual_New_add_Void_CollectionFinished_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBEF RID: 64495 RVA: 0x0040B3A0 File Offset: 0x004095A0
		[CallerCount(0)]
		public unsafe virtual void remove_OnCollectionFinished(IExplorerDroneInterface.CollectionFinished value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExplorerDroneInterface.NativeMethodInfoPtr_remove_OnCollectionFinished_Public_Abstract_Virtual_New_rem_Void_CollectionFinished_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBF0 RID: 64496 RVA: 0x0008764F File Offset: 0x0008584F
		public IExplorerDroneInterface(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A388 RID: 41864
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentExplorerDroneState_Public_Abstract_Virtual_New_get_ExplorerDroneState_0;

		// Token: 0x0400A389 RID: 41865
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentExplorerDroneState_Public_Abstract_Virtual_New_set_Void_ExplorerDroneState_0;

		// Token: 0x0400A38A RID: 41866
		private static readonly IntPtr NativeMethodInfoPtr_add_OnExplorerDroneStateChanged_Public_Abstract_Virtual_New_add_Void_ExplorerDroneStateChange_0;

		// Token: 0x0400A38B RID: 41867
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnExplorerDroneStateChanged_Public_Abstract_Virtual_New_rem_Void_ExplorerDroneStateChange_0;

		// Token: 0x0400A38C RID: 41868
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentExplorerDroneEnergyMode_Public_Abstract_Virtual_New_get_EnergyMode_0;

		// Token: 0x0400A38D RID: 41869
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentExplorerDroneEnergyMode_Public_Abstract_Virtual_New_set_Void_EnergyMode_0;

		// Token: 0x0400A38E RID: 41870
		private static readonly IntPtr NativeMethodInfoPtr_add_OnExplorerDroneEnergyModeChanged_Public_Abstract_Virtual_New_add_Void_ExplorerDroneEnergyModeChange_0;

		// Token: 0x0400A38F RID: 41871
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnExplorerDroneEnergyModeChanged_Public_Abstract_Virtual_New_rem_Void_ExplorerDroneEnergyModeChange_0;

		// Token: 0x0400A390 RID: 41872
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationPosition_Public_Abstract_Virtual_New_get_Vector3_0;

		// Token: 0x0400A391 RID: 41873
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationRestingPosition_Public_Abstract_Virtual_New_get_Vector3_0;

		// Token: 0x0400A392 RID: 41874
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationRestingRotation_Public_Abstract_Virtual_New_get_Quaternion_0;

		// Token: 0x0400A393 RID: 41875
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneOperationRadius_Public_Abstract_Virtual_New_get_Single_0;

		// Token: 0x0400A394 RID: 41876
		private static readonly IntPtr NativeMethodInfoPtr_get_CollectionTimer_Public_Abstract_Virtual_New_get_Double_0;

		// Token: 0x0400A395 RID: 41877
		private static readonly IntPtr NativeMethodInfoPtr_get_SecondsUntilNextCollection_Public_Abstract_Virtual_New_get_Double_0;

		// Token: 0x0400A396 RID: 41878
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCollectionFinished_Public_Abstract_Virtual_New_add_Void_CollectionFinished_0;

		// Token: 0x0400A397 RID: 41879
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCollectionFinished_Public_Abstract_Virtual_New_rem_Void_CollectionFinished_0;

		// Token: 0x02001795 RID: 6037
		[OriginalName("Assembly-CSharp.dll", "", "ExplorerDroneState")]
		public enum ExplorerDroneState
		{
			// Token: 0x040104D4 RID: 66772
			NO_PROGRAM,
			// Token: 0x040104D5 RID: 66773
			NO_AVAILABLE_WORK,
			// Token: 0x040104D6 RID: 66774
			COLLECTING
		}

		// Token: 0x02001796 RID: 6038
		public sealed class ExplorerDroneStateChange : MulticastDelegate
		{
			// Token: 0x060193C6 RID: 103366 RVA: 0x005E4978 File Offset: 0x005E2B78
			// Note: this type is marked as 'beforefieldinit'.
			static ExplorerDroneStateChange()
			{
				Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneStateChange>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, "ExplorerDroneStateChange");
				IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneStateChange>.NativeClassPtr, 100694199);
				IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ExplorerDroneState_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneStateChange>.NativeClassPtr, 100694200);
				IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ExplorerDroneState_DroneTaskTarget_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneStateChange>.NativeClassPtr, 100694201);
				IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneStateChange>.NativeClassPtr, 100694202);
			}

			// Token: 0x060193C7 RID: 103367 RVA: 0x005E49EC File Offset: 0x005E2BEC
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 319791, RefRangeEnd = 319800, XrefRangeStart = 319788, XrefRangeEnd = 319791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExplorerDroneStateChange(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneStateChange>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193C8 RID: 103368 RVA: 0x005E4A48 File Offset: 0x005E2C48
			[CallerCount(0)]
			public unsafe void Invoke(IExplorerDroneInterface.ExplorerDroneState newState, DroneTaskTarget newTarget = null)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref newState;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newTarget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ExplorerDroneState_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193C9 RID: 103369 RVA: 0x005E4A98 File Offset: 0x005E2C98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319800, XrefRangeEnd = 319804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IExplorerDroneInterface.ExplorerDroneState newState, DroneTaskTarget newTarget, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref newState;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newTarget);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ExplorerDroneState_DroneTaskTarget_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060193CA RID: 103370 RVA: 0x005E4B1C File Offset: 0x005E2D1C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneStateChange.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193CB RID: 103371 RVA: 0x000D302A File Offset: 0x000D122A
			public ExplorerDroneStateChange(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060193CC RID: 103372 RVA: 0x000D3033 File Offset: 0x000D1233
			public static implicit operator IExplorerDroneInterface.ExplorerDroneStateChange(Action<IExplorerDroneInterface.ExplorerDroneState, DroneTaskTarget> A_0)
			{
				return DelegateSupport.ConvertDelegate<IExplorerDroneInterface.ExplorerDroneStateChange>(A_0);
			}

			// Token: 0x060193CD RID: 103373 RVA: 0x000D303B File Offset: 0x000D123B
			public static IExplorerDroneInterface.ExplorerDroneStateChange operator +(IExplorerDroneInterface.ExplorerDroneStateChange A_0, IExplorerDroneInterface.ExplorerDroneStateChange A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<IExplorerDroneInterface.ExplorerDroneStateChange>();
			}

			// Token: 0x060193CE RID: 103374 RVA: 0x000D3049 File Offset: 0x000D1249
			public static IExplorerDroneInterface.ExplorerDroneStateChange operator -(IExplorerDroneInterface.ExplorerDroneStateChange A_0, IExplorerDroneInterface.ExplorerDroneStateChange A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<IExplorerDroneInterface.ExplorerDroneStateChange>();
				}
				return result;
			}

			// Token: 0x040104D7 RID: 66775
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040104D8 RID: 66776
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ExplorerDroneState_DroneTaskTarget_0;

			// Token: 0x040104D9 RID: 66777
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ExplorerDroneState_DroneTaskTarget_AsyncCallback_Object_0;

			// Token: 0x040104DA RID: 66778
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001797 RID: 6039
		public sealed class ExplorerDroneEnergyModeChange : MulticastDelegate
		{
			// Token: 0x060193CF RID: 103375 RVA: 0x005E4B60 File Offset: 0x005E2D60
			// Note: this type is marked as 'beforefieldinit'.
			static ExplorerDroneEnergyModeChange()
			{
				Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, "ExplorerDroneEnergyModeChange");
				IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>.NativeClassPtr, 100694203);
				IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>.NativeClassPtr, 100694204);
				IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnergyMode_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>.NativeClassPtr, 100694205);
				IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>.NativeClassPtr, 100694206);
			}

			// Token: 0x060193D0 RID: 103376 RVA: 0x005E4BD4 File Offset: 0x005E2DD4
			[CallerCount(260)]
			[CachedScanResults(RefRangeStart = 92478, RefRangeEnd = 92738, XrefRangeStart = 92478, XrefRangeEnd = 92738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExplorerDroneEnergyModeChange(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193D1 RID: 103377 RVA: 0x005E4C30 File Offset: 0x005E2E30
			[CallerCount(0)]
			public unsafe void Invoke(EnergyMode newState)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref newState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193D2 RID: 103378 RVA: 0x005E4C70 File Offset: 0x005E2E70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319804, XrefRangeEnd = 319808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(EnergyMode newState, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref newState;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnergyMode_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060193D3 RID: 103379 RVA: 0x005E4CE0 File Offset: 0x005E2EE0
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.ExplorerDroneEnergyModeChange.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193D4 RID: 103380 RVA: 0x000D305A File Offset: 0x000D125A
			public ExplorerDroneEnergyModeChange(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060193D5 RID: 103381 RVA: 0x000D3063 File Offset: 0x000D1263
			public static implicit operator IExplorerDroneInterface.ExplorerDroneEnergyModeChange(Action<EnergyMode> A_0)
			{
				return DelegateSupport.ConvertDelegate<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>(A_0);
			}

			// Token: 0x060193D6 RID: 103382 RVA: 0x000D306B File Offset: 0x000D126B
			public static IExplorerDroneInterface.ExplorerDroneEnergyModeChange operator +(IExplorerDroneInterface.ExplorerDroneEnergyModeChange A_0, IExplorerDroneInterface.ExplorerDroneEnergyModeChange A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>();
			}

			// Token: 0x060193D7 RID: 103383 RVA: 0x000D3079 File Offset: 0x000D1279
			public static IExplorerDroneInterface.ExplorerDroneEnergyModeChange operator -(IExplorerDroneInterface.ExplorerDroneEnergyModeChange A_0, IExplorerDroneInterface.ExplorerDroneEnergyModeChange A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<IExplorerDroneInterface.ExplorerDroneEnergyModeChange>();
				}
				return result;
			}

			// Token: 0x040104DB RID: 66779
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040104DC RID: 66780
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnergyMode_0;

			// Token: 0x040104DD RID: 66781
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnergyMode_AsyncCallback_Object_0;

			// Token: 0x040104DE RID: 66782
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001798 RID: 6040
		public sealed class CollectionFinished : MulticastDelegate
		{
			// Token: 0x060193D8 RID: 103384 RVA: 0x005E4D24 File Offset: 0x005E2F24
			// Note: this type is marked as 'beforefieldinit'.
			static CollectionFinished()
			{
				Il2CppClassPointerStore<IExplorerDroneInterface.CollectionFinished>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IExplorerDroneInterface>.NativeClassPtr, "CollectionFinished");
				IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.CollectionFinished>.NativeClassPtr, 100694207);
				IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.CollectionFinished>.NativeClassPtr, 100694208);
				IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.CollectionFinished>.NativeClassPtr, 100694209);
				IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExplorerDroneInterface.CollectionFinished>.NativeClassPtr, 100694210);
			}

			// Token: 0x060193D9 RID: 103385 RVA: 0x005E4D98 File Offset: 0x005E2F98
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CollectionFinished(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IExplorerDroneInterface.CollectionFinished>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193DA RID: 103386 RVA: 0x005E4DF4 File Offset: 0x005E2FF4
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193DB RID: 103387 RVA: 0x005E4E28 File Offset: 0x005E3028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060193DC RID: 103388 RVA: 0x005E4E8C File Offset: 0x005E308C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IExplorerDroneInterface.CollectionFinished.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193DD RID: 103389 RVA: 0x000D308A File Offset: 0x000D128A
			public CollectionFinished(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060193DE RID: 103390 RVA: 0x000D3093 File Offset: 0x000D1293
			public static implicit operator IExplorerDroneInterface.CollectionFinished(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<IExplorerDroneInterface.CollectionFinished>(A_0);
			}

			// Token: 0x060193DF RID: 103391 RVA: 0x000D309B File Offset: 0x000D129B
			public static IExplorerDroneInterface.CollectionFinished operator +(IExplorerDroneInterface.CollectionFinished A_0, IExplorerDroneInterface.CollectionFinished A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<IExplorerDroneInterface.CollectionFinished>();
			}

			// Token: 0x060193E0 RID: 103392 RVA: 0x000D30A9 File Offset: 0x000D12A9
			public static IExplorerDroneInterface.CollectionFinished operator -(IExplorerDroneInterface.CollectionFinished A_0, IExplorerDroneInterface.CollectionFinished A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<IExplorerDroneInterface.CollectionFinished>();
				}
				return result;
			}

			// Token: 0x040104DF RID: 66783
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040104E0 RID: 66784
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x040104E1 RID: 66785
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x040104E2 RID: 66786
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
