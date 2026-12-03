using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C25 RID: 3109
	public class RanchDroneMarkItemController : MonoBehaviour
	{
		// Token: 0x0600FF7B RID: 65403 RVA: 0x00415B94 File Offset: 0x00413D94
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneMarkItemController()
		{
			Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneMarkItemController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr);
			RanchDroneMarkItemController.NativeFieldInfoPtr__particleSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, "_particleSystems");
			RanchDroneMarkItemController.NativeFieldInfoPtr__delayTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, "_delayTimer");
			RanchDroneMarkItemController.NativeFieldInfoPtr__startDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, "_startDelay");
			RanchDroneMarkItemController.NativeFieldInfoPtr__cue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, "_cue");
			RanchDroneMarkItemController.NativeFieldInfoPtr__isPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, "_isPlaying");
			RanchDroneMarkItemController.NativeMethodInfoPtr_Init_Public_Void_Single_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, 100694509);
			RanchDroneMarkItemController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, 100694510);
			RanchDroneMarkItemController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr, 100694511);
		}

		// Token: 0x0600FF7C RID: 65404 RVA: 0x00415C64 File Offset: 0x00413E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322027, XrefRangeEnd = 322028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(float startDelay, SECTR_AudioCue cue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startDelay;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMarkItemController.NativeMethodInfoPtr_Init_Public_Void_Single_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF7D RID: 65405 RVA: 0x00415CB4 File Offset: 0x00413EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322028, XrefRangeEnd = 322048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMarkItemController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF7E RID: 65406 RVA: 0x00415CE8 File Offset: 0x00413EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322048, XrefRangeEnd = 322056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneMarkItemController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneMarkItemController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneMarkItemController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF7F RID: 65407 RVA: 0x0008985D File Offset: 0x00087A5D
		public RanchDroneMarkItemController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170052C2 RID: 21186
		// (get) Token: 0x0600FF80 RID: 65408 RVA: 0x00415D24 File Offset: 0x00413F24
		// (set) Token: 0x0600FF81 RID: 65409 RVA: 0x00089866 File Offset: 0x00087A66
		public unsafe List<ParticleSystem> _particleSystems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__particleSystems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ParticleSystem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__particleSystems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052C3 RID: 21187
		// (get) Token: 0x0600FF82 RID: 65410 RVA: 0x00415D54 File Offset: 0x00413F54
		// (set) Token: 0x0600FF83 RID: 65411 RVA: 0x00089885 File Offset: 0x00087A85
		public unsafe float _delayTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__delayTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__delayTimer)) = value;
			}
		}

		// Token: 0x170052C4 RID: 21188
		// (get) Token: 0x0600FF84 RID: 65412 RVA: 0x00415D7C File Offset: 0x00413F7C
		// (set) Token: 0x0600FF85 RID: 65413 RVA: 0x000898A0 File Offset: 0x00087AA0
		public unsafe float _startDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__startDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__startDelay)) = value;
			}
		}

		// Token: 0x170052C5 RID: 21189
		// (get) Token: 0x0600FF86 RID: 65414 RVA: 0x00415DA4 File Offset: 0x00413FA4
		// (set) Token: 0x0600FF87 RID: 65415 RVA: 0x000898BB File Offset: 0x00087ABB
		public unsafe SECTR_AudioCue _cue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__cue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__cue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052C6 RID: 21190
		// (get) Token: 0x0600FF88 RID: 65416 RVA: 0x00415DD4 File Offset: 0x00413FD4
		// (set) Token: 0x0600FF89 RID: 65417 RVA: 0x000898DA File Offset: 0x00087ADA
		public unsafe bool _isPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__isPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneMarkItemController.NativeFieldInfoPtr__isPlaying)) = value;
			}
		}

		// Token: 0x0400A5C6 RID: 42438
		private static readonly IntPtr NativeFieldInfoPtr__particleSystems;

		// Token: 0x0400A5C7 RID: 42439
		private static readonly IntPtr NativeFieldInfoPtr__delayTimer;

		// Token: 0x0400A5C8 RID: 42440
		private static readonly IntPtr NativeFieldInfoPtr__startDelay;

		// Token: 0x0400A5C9 RID: 42441
		private static readonly IntPtr NativeFieldInfoPtr__cue;

		// Token: 0x0400A5CA RID: 42442
		private static readonly IntPtr NativeFieldInfoPtr__isPlaying;

		// Token: 0x0400A5CB RID: 42443
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_Single_SECTR_AudioCue_0;

		// Token: 0x0400A5CC RID: 42444
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A5CD RID: 42445
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
