using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200007A RID: 122
	public class GadgetChickenCloner : SRBehaviour
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x00100898 File Offset: 0x000FEA98
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetChickenCloner()
		{
			Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetChickenCloner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr);
			GadgetChickenCloner.NativeFieldInfoPtr_spinner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "spinner");
			GadgetChickenCloner.NativeFieldInfoPtr_spinnerBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "spinnerBlur");
			GadgetChickenCloner.NativeFieldInfoPtr_spinnerRotationSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "spinnerRotationSpeed");
			GadgetChickenCloner.NativeFieldInfoPtr_onSuccessFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "onSuccessFX");
			GadgetChickenCloner.NativeFieldInfoPtr_onFailureFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "onFailureFX");
			GadgetChickenCloner.NativeFieldInfoPtr_onAnimationStartSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "onAnimationStartSFX");
			GadgetChickenCloner.NativeFieldInfoPtr_onAnimationRunSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "onAnimationRunSFX");
			GadgetChickenCloner.NativeFieldInfoPtr_onAnimationEndSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "onAnimationEndSFX");
			GadgetChickenCloner.NativeFieldInfoPtr_meatTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "meatTypeGroup");
			GadgetChickenCloner.NativeFieldInfoPtr_ANIMATION_ACTIVE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "ANIMATION_ACTIVE");
			GadgetChickenCloner.NativeFieldInfoPtr_MIN_BLUR_ROTATION_SPEED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "MIN_BLUR_ROTATION_SPEED");
			GadgetChickenCloner.NativeFieldInfoPtr_timeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "timeDirector");
			GadgetChickenCloner.NativeFieldInfoPtr_audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "audioSource");
			GadgetChickenCloner.NativeFieldInfoPtr_animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "animator");
			GadgetChickenCloner.NativeFieldInfoPtr_ignored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "ignored");
			GadgetChickenCloner.NativeFieldInfoPtr_animatorDeactivateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "animatorDeactivateTime");
			GadgetChickenCloner.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "_gadget");
			GadgetChickenCloner.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, 100664587);
			GadgetChickenCloner.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, 100664588);
			GadgetChickenCloner.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, 100664589);
			GadgetChickenCloner.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, 100664590);
			GadgetChickenCloner.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, 100664591);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00100A80 File Offset: 0x000FEC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 42984, XrefRangeEnd = 43010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00100AB4 File Offset: 0x000FECB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43010, XrefRangeEnd = 43026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00100AE8 File Offset: 0x000FECE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43026, XrefRangeEnd = 43093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00100B2C File Offset: 0x000FED2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43093, XrefRangeEnd = 43108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00100B70 File Offset: 0x000FED70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43108, XrefRangeEnd = 43116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetChickenCloner() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00006F13 File Offset: 0x00005113
		public GadgetChickenCloner(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00100BAC File Offset: 0x000FEDAC
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x00006F1C File Offset: 0x0000511C
		public unsafe GameObject spinner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_spinner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_spinner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00100BDC File Offset: 0x000FEDDC
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x00006F3B File Offset: 0x0000513B
		public unsafe GameObject spinnerBlur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_spinnerBlur);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_spinnerBlur), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00100C0C File Offset: 0x000FEE0C
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00006F5A File Offset: 0x0000515A
		public unsafe float spinnerRotationSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_spinnerRotationSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_spinnerRotationSpeed)) = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00100C34 File Offset: 0x000FEE34
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00006F75 File Offset: 0x00005175
		public unsafe GameObject onSuccessFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onSuccessFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onSuccessFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00100C64 File Offset: 0x000FEE64
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x00006F94 File Offset: 0x00005194
		public unsafe GameObject onFailureFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onFailureFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onFailureFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00100C94 File Offset: 0x000FEE94
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x00006FB3 File Offset: 0x000051B3
		public unsafe SECTR_AudioCue onAnimationStartSFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onAnimationStartSFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onAnimationStartSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00100CC4 File Offset: 0x000FEEC4
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x00006FD2 File Offset: 0x000051D2
		public unsafe SECTR_AudioCue onAnimationRunSFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onAnimationRunSFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onAnimationRunSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x00100CF4 File Offset: 0x000FEEF4
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x00006FF1 File Offset: 0x000051F1
		public unsafe SECTR_AudioCue onAnimationEndSFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onAnimationEndSFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_onAnimationEndSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00100D24 File Offset: 0x000FEF24
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00007010 File Offset: 0x00005210
		public unsafe IdentifiableTypeGroup meatTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_meatTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_meatTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00100D54 File Offset: 0x000FEF54
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x0000702F File Offset: 0x0000522F
		public unsafe static int ANIMATION_ACTIVE
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetChickenCloner.NativeFieldInfoPtr_ANIMATION_ACTIVE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetChickenCloner.NativeFieldInfoPtr_ANIMATION_ACTIVE, (void*)(&value));
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00100D70 File Offset: 0x000FEF70
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x0000703D File Offset: 0x0000523D
		public unsafe static float MIN_BLUR_ROTATION_SPEED
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(GadgetChickenCloner.NativeFieldInfoPtr_MIN_BLUR_ROTATION_SPEED, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetChickenCloner.NativeFieldInfoPtr_MIN_BLUR_ROTATION_SPEED, (void*)(&value));
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00100D8C File Offset: 0x000FEF8C
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x0000704B File Offset: 0x0000524B
		public unsafe TimeDirector timeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_timeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_timeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00100DBC File Offset: 0x000FEFBC
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x0000706A File Offset: 0x0000526A
		public unsafe SECTR_PointSource audioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_audioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x00100DEC File Offset: 0x000FEFEC
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x00007089 File Offset: 0x00005289
		public unsafe Animator animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00100E1C File Offset: 0x000FF01C
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x000070A8 File Offset: 0x000052A8
		public unsafe HashSet<GameObject> ignored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_ignored);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_ignored), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00100E4C File Offset: 0x000FF04C
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x000070C7 File Offset: 0x000052C7
		public unsafe double animatorDeactivateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_animatorDeactivateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr_animatorDeactivateTime)) = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00100E74 File Offset: 0x000FF074
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x000070E2 File Offset: 0x000052E2
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeFieldInfoPtr_spinner;

		// Token: 0x040006B6 RID: 1718
		private static readonly IntPtr NativeFieldInfoPtr_spinnerBlur;

		// Token: 0x040006B7 RID: 1719
		private static readonly IntPtr NativeFieldInfoPtr_spinnerRotationSpeed;

		// Token: 0x040006B8 RID: 1720
		private static readonly IntPtr NativeFieldInfoPtr_onSuccessFX;

		// Token: 0x040006B9 RID: 1721
		private static readonly IntPtr NativeFieldInfoPtr_onFailureFX;

		// Token: 0x040006BA RID: 1722
		private static readonly IntPtr NativeFieldInfoPtr_onAnimationStartSFX;

		// Token: 0x040006BB RID: 1723
		private static readonly IntPtr NativeFieldInfoPtr_onAnimationRunSFX;

		// Token: 0x040006BC RID: 1724
		private static readonly IntPtr NativeFieldInfoPtr_onAnimationEndSFX;

		// Token: 0x040006BD RID: 1725
		private static readonly IntPtr NativeFieldInfoPtr_meatTypeGroup;

		// Token: 0x040006BE RID: 1726
		private static readonly IntPtr NativeFieldInfoPtr_ANIMATION_ACTIVE;

		// Token: 0x040006BF RID: 1727
		private static readonly IntPtr NativeFieldInfoPtr_MIN_BLUR_ROTATION_SPEED;

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeFieldInfoPtr_timeDirector;

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeFieldInfoPtr_audioSource;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeFieldInfoPtr_animator;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeFieldInfoPtr_ignored;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeFieldInfoPtr_animatorDeactivateTime;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F42 RID: 3906
		[ObfuscatedName("GadgetChickenCloner+<>c__DisplayClass20_0")]
		public sealed class __c__DisplayClass20_0 : Il2CppSystem.Object
		{
			// Token: 0x06013F52 RID: 81746 RVA: 0x004E2700 File Offset: 0x004E0900
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass20_0()
			{
				Il2CppClassPointerStore<GadgetChickenCloner.__c__DisplayClass20_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetChickenCloner>.NativeClassPtr, "<>c__DisplayClass20_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetChickenCloner.__c__DisplayClass20_0>.NativeClassPtr);
				GadgetChickenCloner.__c__DisplayClass20_0.NativeFieldInfoPtr_collider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetChickenCloner.__c__DisplayClass20_0>.NativeClassPtr, "collider");
				GadgetChickenCloner.__c__DisplayClass20_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner.__c__DisplayClass20_0>.NativeClassPtr, 100664593);
				GadgetChickenCloner.__c__DisplayClass20_0.NativeMethodInfoPtr__OnTriggerExit_b__0_Internal_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetChickenCloner.__c__DisplayClass20_0>.NativeClassPtr, 100664594);
			}

			// Token: 0x06013F53 RID: 81747 RVA: 0x004E2768 File Offset: 0x004E0968
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass20_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetChickenCloner.__c__DisplayClass20_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.__c__DisplayClass20_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F54 RID: 81748 RVA: 0x004E27A4 File Offset: 0x004E09A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 42980, XrefRangeEnd = 42984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _OnTriggerExit_b__0(GameObject go)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetChickenCloner.__c__DisplayClass20_0.NativeMethodInfoPtr__OnTriggerExit_b__0_Internal_Boolean_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06013F55 RID: 81749 RVA: 0x000ABD79 File Offset: 0x000A9F79
			public __c__DisplayClass20_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006743 RID: 26435
			// (get) Token: 0x06013F56 RID: 81750 RVA: 0x004E27F4 File Offset: 0x004E09F4
			// (set) Token: 0x06013F57 RID: 81751 RVA: 0x000ABD82 File Offset: 0x000A9F82
			public unsafe Collider collider
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.__c__DisplayClass20_0.NativeFieldInfoPtr_collider);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetChickenCloner.__c__DisplayClass20_0.NativeFieldInfoPtr_collider), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE46 RID: 52806
			private static readonly IntPtr NativeFieldInfoPtr_collider;

			// Token: 0x0400CE47 RID: 52807
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CE48 RID: 52808
			private static readonly IntPtr NativeMethodInfoPtr__OnTriggerExit_b__0_Internal_Boolean_GameObject_0;
		}
	}
}
