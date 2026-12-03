using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE8 RID: 3048
	public class DroneMoteAudioTrigger : MonoBehaviour
	{
		// Token: 0x0600F882 RID: 63618 RVA: 0x00400414 File Offset: 0x003FE614
		// Note: this type is marked as 'beforefieldinit'.
		static DroneMoteAudioTrigger()
		{
			Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneMoteAudioTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr);
			DroneMoteAudioTrigger.NativeFieldInfoPtr__transitionAudioCutoff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr, "_transitionAudioCutoff");
			DroneMoteAudioTrigger.NativeFieldInfoPtr__audioPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr, "_audioPointSource");
			DroneMoteAudioTrigger.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr, 100693835);
			DroneMoteAudioTrigger.NativeMethodInfoPtr_OnParticleTrigger_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr, 100693836);
			DroneMoteAudioTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr, 100693837);
		}

		// Token: 0x0600F883 RID: 63619 RVA: 0x004004A8 File Offset: 0x003FE6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316763, XrefRangeEnd = 316770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMoteAudioTrigger.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F884 RID: 63620 RVA: 0x004004DC File Offset: 0x003FE6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316770, XrefRangeEnd = 316784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnParticleTrigger()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMoteAudioTrigger.NativeMethodInfoPtr_OnParticleTrigger_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F885 RID: 63621 RVA: 0x00400510 File Offset: 0x003FE710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316784, XrefRangeEnd = 316785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMoteAudioTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMoteAudioTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMoteAudioTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F886 RID: 63622 RVA: 0x00085789 File Offset: 0x00083989
		public DroneMoteAudioTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700500E RID: 20494
		// (get) Token: 0x0600F887 RID: 63623 RVA: 0x0040054C File Offset: 0x003FE74C
		// (set) Token: 0x0600F888 RID: 63624 RVA: 0x00085792 File Offset: 0x00083992
		public unsafe float _transitionAudioCutoff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMoteAudioTrigger.NativeFieldInfoPtr__transitionAudioCutoff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMoteAudioTrigger.NativeFieldInfoPtr__transitionAudioCutoff)) = value;
			}
		}

		// Token: 0x1700500F RID: 20495
		// (get) Token: 0x0600F889 RID: 63625 RVA: 0x00400574 File Offset: 0x003FE774
		// (set) Token: 0x0600F88A RID: 63626 RVA: 0x000857AD File Offset: 0x000839AD
		public unsafe SECTR_PointSource _audioPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMoteAudioTrigger.NativeFieldInfoPtr__audioPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMoteAudioTrigger.NativeFieldInfoPtr__audioPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A148 RID: 41288
		private static readonly IntPtr NativeFieldInfoPtr__transitionAudioCutoff;

		// Token: 0x0400A149 RID: 41289
		private static readonly IntPtr NativeFieldInfoPtr__audioPointSource;

		// Token: 0x0400A14A RID: 41290
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400A14B RID: 41291
		private static readonly IntPtr NativeMethodInfoPtr_OnParticleTrigger_Private_Void_0;

		// Token: 0x0400A14C RID: 41292
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
