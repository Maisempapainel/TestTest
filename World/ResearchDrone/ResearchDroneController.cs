using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Dialogue.ResearchDrone;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.ResearchDrone
{
	// Token: 0x0200046C RID: 1132
	public class ResearchDroneController : MonoBehaviour
	{
		// Token: 0x060061F2 RID: 25074 RVA: 0x002154D8 File Offset: 0x002136D8
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneController()
		{
			Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResearchDrone", "ResearchDroneController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr);
			ResearchDroneController.NativeFieldInfoPtr_OnStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "OnStateChanged");
			ResearchDroneController.NativeFieldInfoPtr__researchDroneEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "_researchDroneEntry");
			ResearchDroneController.NativeFieldInfoPtr__onActivate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "_onActivate");
			ResearchDroneController.NativeFieldInfoPtr__sleepTimeoutSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "_sleepTimeoutSeconds");
			ResearchDroneController.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "_state");
			ResearchDroneController.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "_model");
			ResearchDroneController.NativeMethodInfoPtr_add_OnStateChanged_Public_add_Void_Action_1_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675894);
			ResearchDroneController.NativeMethodInfoPtr_remove_OnStateChanged_Public_rem_Void_Action_1_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675895);
			ResearchDroneController.NativeMethodInfoPtr_get_ResearchDroneEntry_Public_get_ResearchDroneEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675896);
			ResearchDroneController.NativeMethodInfoPtr_get_State_Public_get_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675897);
			ResearchDroneController.NativeMethodInfoPtr_set_State_Public_set_Void_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675898);
			ResearchDroneController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675899);
			ResearchDroneController.NativeMethodInfoPtr_ActivateDrone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675900);
			ResearchDroneController.NativeMethodInfoPtr_WakeDrone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675901);
			ResearchDroneController.NativeMethodInfoPtr_SleepDrone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675902);
			ResearchDroneController.NativeMethodInfoPtr_SleepDroneImmediate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675903);
			ResearchDroneController.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResearchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675904);
			ResearchDroneController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675905);
			ResearchDroneController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, 100675906);
		}

		// Token: 0x060061F3 RID: 25075 RVA: 0x00215684 File Offset: 0x00213884
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 143677, RefRangeEnd = 143679, XrefRangeStart = 143672, XrefRangeEnd = 143677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnStateChanged(Action<ResearchDroneController.DroneState> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_add_OnStateChanged_Public_add_Void_Action_1_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061F4 RID: 25076 RVA: 0x002156C8 File Offset: 0x002138C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143679, XrefRangeEnd = 143684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnStateChanged(Action<ResearchDroneController.DroneState> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_remove_OnStateChanged_Public_rem_Void_Action_1_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001F85 RID: 8069
		// (get) Token: 0x060061F5 RID: 25077 RVA: 0x0021570C File Offset: 0x0021390C
		public unsafe ResearchDroneEntry ResearchDroneEntry
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_get_ResearchDroneEntry_Public_get_ResearchDroneEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneEntry>(intPtr3) : null;
			}
		}

		// Token: 0x17001F86 RID: 8070
		// (get) Token: 0x060061F6 RID: 25078 RVA: 0x0021574C File Offset: 0x0021394C
		// (set) Token: 0x060061F7 RID: 25079 RVA: 0x00215788 File Offset: 0x00213988
		public unsafe ResearchDroneController.DroneState State
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 37129, RefRangeEnd = 37131, XrefRangeStart = 37129, XrefRangeEnd = 37131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_get_State_Public_get_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_set_State_Public_set_Void_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060061F8 RID: 25080 RVA: 0x002157C8 File Offset: 0x002139C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143684, XrefRangeEnd = 143689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061F9 RID: 25081 RVA: 0x002157FC File Offset: 0x002139FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143689, XrefRangeEnd = 143692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ActivateDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_ActivateDrone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061FA RID: 25082 RVA: 0x00215830 File Offset: 0x00213A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143692, XrefRangeEnd = 143702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WakeDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_WakeDrone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061FB RID: 25083 RVA: 0x00215864 File Offset: 0x00213A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143702, XrefRangeEnd = 143714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SleepDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_SleepDrone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061FC RID: 25084 RVA: 0x00215898 File Offset: 0x00213A98
		[CallerCount(0)]
		public unsafe void SleepDroneImmediate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_SleepDroneImmediate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061FD RID: 25085 RVA: 0x002158CC File Offset: 0x00213ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143714, XrefRangeEnd = 143715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ResearchDroneModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResearchDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061FE RID: 25086 RVA: 0x00215910 File Offset: 0x00213B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143715, XrefRangeEnd = 143718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061FF RID: 25087 RVA: 0x00215944 File Offset: 0x00213B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143718, XrefRangeEnd = 143736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006200 RID: 25088 RVA: 0x00035569 File Offset: 0x00033769
		public ResearchDroneController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F7F RID: 8063
		// (get) Token: 0x06006201 RID: 25089 RVA: 0x00215980 File Offset: 0x00213B80
		// (set) Token: 0x06006202 RID: 25090 RVA: 0x00035572 File Offset: 0x00033772
		public unsafe Action<ResearchDroneController.DroneState> OnStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr_OnStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneController.DroneState>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr_OnStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F80 RID: 8064
		// (get) Token: 0x06006203 RID: 25091 RVA: 0x002159B0 File Offset: 0x00213BB0
		// (set) Token: 0x06006204 RID: 25092 RVA: 0x00035591 File Offset: 0x00033791
		public unsafe ResearchDroneEntry _researchDroneEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__researchDroneEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__researchDroneEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F81 RID: 8065
		// (get) Token: 0x06006205 RID: 25093 RVA: 0x002159E0 File Offset: 0x00213BE0
		// (set) Token: 0x06006206 RID: 25094 RVA: 0x000355B0 File Offset: 0x000337B0
		public unsafe ResearchDroneEventProducer _onActivate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__onActivate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__onActivate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F82 RID: 8066
		// (get) Token: 0x06006207 RID: 25095 RVA: 0x00215A10 File Offset: 0x00213C10
		// (set) Token: 0x06006208 RID: 25096 RVA: 0x000355CF File Offset: 0x000337CF
		public unsafe double _sleepTimeoutSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__sleepTimeoutSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__sleepTimeoutSeconds)) = value;
			}
		}

		// Token: 0x17001F83 RID: 8067
		// (get) Token: 0x06006209 RID: 25097 RVA: 0x00215A38 File Offset: 0x00213C38
		// (set) Token: 0x0600620A RID: 25098 RVA: 0x000355EA File Offset: 0x000337EA
		public unsafe ResearchDroneController.DroneState _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17001F84 RID: 8068
		// (get) Token: 0x0600620B RID: 25099 RVA: 0x00215A60 File Offset: 0x00213C60
		// (set) Token: 0x0600620C RID: 25100 RVA: 0x00035605 File Offset: 0x00033805
		public unsafe ResearchDroneModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneController.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FEB RID: 16363
		private static readonly IntPtr NativeFieldInfoPtr_OnStateChanged;

		// Token: 0x04003FEC RID: 16364
		private static readonly IntPtr NativeFieldInfoPtr__researchDroneEntry;

		// Token: 0x04003FED RID: 16365
		private static readonly IntPtr NativeFieldInfoPtr__onActivate;

		// Token: 0x04003FEE RID: 16366
		private static readonly IntPtr NativeFieldInfoPtr__sleepTimeoutSeconds;

		// Token: 0x04003FEF RID: 16367
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04003FF0 RID: 16368
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04003FF1 RID: 16369
		private static readonly IntPtr NativeMethodInfoPtr_add_OnStateChanged_Public_add_Void_Action_1_DroneState_0;

		// Token: 0x04003FF2 RID: 16370
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnStateChanged_Public_rem_Void_Action_1_DroneState_0;

		// Token: 0x04003FF3 RID: 16371
		private static readonly IntPtr NativeMethodInfoPtr_get_ResearchDroneEntry_Public_get_ResearchDroneEntry_0;

		// Token: 0x04003FF4 RID: 16372
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_get_DroneState_0;

		// Token: 0x04003FF5 RID: 16373
		private static readonly IntPtr NativeMethodInfoPtr_set_State_Public_set_Void_DroneState_0;

		// Token: 0x04003FF6 RID: 16374
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003FF7 RID: 16375
		private static readonly IntPtr NativeMethodInfoPtr_ActivateDrone_Public_Void_0;

		// Token: 0x04003FF8 RID: 16376
		private static readonly IntPtr NativeMethodInfoPtr_WakeDrone_Public_Void_0;

		// Token: 0x04003FF9 RID: 16377
		private static readonly IntPtr NativeMethodInfoPtr_SleepDrone_Public_Void_0;

		// Token: 0x04003FFA RID: 16378
		private static readonly IntPtr NativeMethodInfoPtr_SleepDroneImmediate_Private_Void_0;

		// Token: 0x04003FFB RID: 16379
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResearchDroneModel_0;

		// Token: 0x04003FFC RID: 16380
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003FFD RID: 16381
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200137A RID: 4986
		[OriginalName("Assembly-CSharp.dll", "", "DroneState")]
		public enum DroneState
		{
			// Token: 0x0400E8DC RID: 59612
			SLEEPING,
			// Token: 0x0400E8DD RID: 59613
			WAKING,
			// Token: 0x0400E8DE RID: 59614
			ACTIVATED
		}

		// Token: 0x0200137B RID: 4987
		[ObfuscatedName("MonomiPark.SlimeRancher.World.ResearchDrone.ResearchDroneController+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060165F1 RID: 91633 RVA: 0x00559658 File Offset: 0x00557858
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResearchDroneController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr);
				ResearchDroneController.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr, "<>9");
				ResearchDroneController.__c.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr, "<>9__21_0");
				ResearchDroneController.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr, 100675908);
				ResearchDroneController.__c.NativeMethodInfoPtr___ctor_b__21_0_Internal_Void_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr, 100675909);
			}

			// Token: 0x060165F2 RID: 91634 RVA: 0x005596D4 File Offset: 0x005578D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneController.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165F3 RID: 91635 RVA: 0x00559710 File Offset: 0x00557910
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__21_0(ResearchDroneController.DroneState <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneController.__c.NativeMethodInfoPtr___ctor_b__21_0_Internal_Void_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165F4 RID: 91636 RVA: 0x000BE1D1 File Offset: 0x000BC3D1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007406 RID: 29702
			// (get) Token: 0x060165F5 RID: 91637 RVA: 0x00559750 File Offset: 0x00557950
			// (set) Token: 0x060165F6 RID: 91638 RVA: 0x000BE1DA File Offset: 0x000BC3DA
			public unsafe static ResearchDroneController.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResearchDroneController.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneController.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResearchDroneController.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007407 RID: 29703
			// (get) Token: 0x060165F7 RID: 91639 RVA: 0x00559778 File Offset: 0x00557978
			// (set) Token: 0x060165F8 RID: 91640 RVA: 0x000BE1EC File Offset: 0x000BC3EC
			public unsafe static Action<ResearchDroneController.DroneState> __9__21_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResearchDroneController.__c.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneController.DroneState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResearchDroneController.__c.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E8DF RID: 59615
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E8E0 RID: 59616
			private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

			// Token: 0x0400E8E1 RID: 59617
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8E2 RID: 59618
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__21_0_Internal_Void_DroneState_0;
		}
	}
}
