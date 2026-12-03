using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.ResearchDrone
{
	// Token: 0x0200046B RID: 1131
	public class ResearchDroneAnimator : MonoBehaviour
	{
		// Token: 0x060061E3 RID: 25059 RVA: 0x002152A4 File Offset: 0x002134A4
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneAnimator()
		{
			Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResearchDrone", "ResearchDroneAnimator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr);
			ResearchDroneAnimator.NativeFieldInfoPtr__researchDroneController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, "_researchDroneController");
			ResearchDroneAnimator.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, "_animator");
			ResearchDroneAnimator.NativeFieldInfoPtr_IS_SLEEPING = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, "IS_SLEEPING");
			ResearchDroneAnimator.NativeFieldInfoPtr_IS_WAKING = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, "IS_WAKING");
			ResearchDroneAnimator.NativeFieldInfoPtr_IS_ACTIVATED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, "IS_ACTIVATED");
			ResearchDroneAnimator.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, 100675890);
			ResearchDroneAnimator.NativeMethodInfoPtr_OnDroneStateChanged_Private_Void_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, 100675891);
			ResearchDroneAnimator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr, 100675892);
		}

		// Token: 0x060061E4 RID: 25060 RVA: 0x00215374 File Offset: 0x00213574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143619, XrefRangeEnd = 143641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnimator.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E5 RID: 25061 RVA: 0x002153A8 File Offset: 0x002135A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143671, RefRangeEnd = 143672, XrefRangeStart = 143641, XrefRangeEnd = 143671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDroneStateChanged(ResearchDroneController.DroneState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnimator.NativeMethodInfoPtr_OnDroneStateChanged_Private_Void_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E6 RID: 25062 RVA: 0x002153E8 File Offset: 0x002135E8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneAnimator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneAnimator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneAnimator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E7 RID: 25063 RVA: 0x000354F8 File Offset: 0x000336F8
		public ResearchDroneAnimator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F7A RID: 8058
		// (get) Token: 0x060061E8 RID: 25064 RVA: 0x00215424 File Offset: 0x00213624
		// (set) Token: 0x060061E9 RID: 25065 RVA: 0x00035501 File Offset: 0x00033701
		public unsafe ResearchDroneController _researchDroneController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnimator.NativeFieldInfoPtr__researchDroneController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnimator.NativeFieldInfoPtr__researchDroneController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F7B RID: 8059
		// (get) Token: 0x060061EA RID: 25066 RVA: 0x00215454 File Offset: 0x00213654
		// (set) Token: 0x060061EB RID: 25067 RVA: 0x00035520 File Offset: 0x00033720
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnimator.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneAnimator.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F7C RID: 8060
		// (get) Token: 0x060061EC RID: 25068 RVA: 0x00215484 File Offset: 0x00213684
		// (set) Token: 0x060061ED RID: 25069 RVA: 0x0003553F File Offset: 0x0003373F
		public unsafe static int IS_SLEEPING
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResearchDroneAnimator.NativeFieldInfoPtr_IS_SLEEPING, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResearchDroneAnimator.NativeFieldInfoPtr_IS_SLEEPING, (void*)(&value));
			}
		}

		// Token: 0x17001F7D RID: 8061
		// (get) Token: 0x060061EE RID: 25070 RVA: 0x002154A0 File Offset: 0x002136A0
		// (set) Token: 0x060061EF RID: 25071 RVA: 0x0003554D File Offset: 0x0003374D
		public unsafe static int IS_WAKING
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResearchDroneAnimator.NativeFieldInfoPtr_IS_WAKING, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResearchDroneAnimator.NativeFieldInfoPtr_IS_WAKING, (void*)(&value));
			}
		}

		// Token: 0x17001F7E RID: 8062
		// (get) Token: 0x060061F0 RID: 25072 RVA: 0x002154BC File Offset: 0x002136BC
		// (set) Token: 0x060061F1 RID: 25073 RVA: 0x0003555B File Offset: 0x0003375B
		public unsafe static int IS_ACTIVATED
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ResearchDroneAnimator.NativeFieldInfoPtr_IS_ACTIVATED, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResearchDroneAnimator.NativeFieldInfoPtr_IS_ACTIVATED, (void*)(&value));
			}
		}

		// Token: 0x04003FE3 RID: 16355
		private static readonly IntPtr NativeFieldInfoPtr__researchDroneController;

		// Token: 0x04003FE4 RID: 16356
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x04003FE5 RID: 16357
		private static readonly IntPtr NativeFieldInfoPtr_IS_SLEEPING;

		// Token: 0x04003FE6 RID: 16358
		private static readonly IntPtr NativeFieldInfoPtr_IS_WAKING;

		// Token: 0x04003FE7 RID: 16359
		private static readonly IntPtr NativeFieldInfoPtr_IS_ACTIVATED;

		// Token: 0x04003FE8 RID: 16360
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003FE9 RID: 16361
		private static readonly IntPtr NativeMethodInfoPtr_OnDroneStateChanged_Private_Void_DroneState_0;

		// Token: 0x04003FEA RID: 16362
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
