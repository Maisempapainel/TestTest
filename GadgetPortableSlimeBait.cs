using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200007E RID: 126
	public class GadgetPortableSlimeBait : SRBehaviour
	{
		// Token: 0x06000AE2 RID: 2786 RVA: 0x00101C08 File Offset: 0x000FFE08
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetPortableSlimeBait()
		{
			Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetPortableSlimeBait");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr);
			GadgetPortableSlimeBait.NativeFieldInfoPtr_onHitCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr, "onHitCue");
			GadgetPortableSlimeBait.NativeFieldInfoPtr_nextHitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr, "nextHitTime");
			GadgetPortableSlimeBait.NativeMethodInfoPtr_OnHit_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr, 100664638);
			GadgetPortableSlimeBait.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr, 100664639);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00101C88 File Offset: 0x000FFE88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43624, XrefRangeEnd = 43628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnHit(Transform onHitTransform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(onHitTransform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBait.NativeMethodInfoPtr_OnHit_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00101CCC File Offset: 0x000FFECC
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetPortableSlimeBait() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPortableSlimeBait>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBait.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00007470 File Offset: 0x00005670
		public GadgetPortableSlimeBait(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00101D08 File Offset: 0x000FFF08
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x00007479 File Offset: 0x00005679
		public unsafe SECTR_AudioCue onHitCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBait.NativeFieldInfoPtr_onHitCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBait.NativeFieldInfoPtr_onHitCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00101D38 File Offset: 0x000FFF38
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00007498 File Offset: 0x00005698
		public unsafe double nextHitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBait.NativeFieldInfoPtr_nextHitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBait.NativeFieldInfoPtr_nextHitTime)) = value;
			}
		}

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeFieldInfoPtr_onHitCue;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeFieldInfoPtr_nextHitTime;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeMethodInfoPtr_OnHit_Public_Void_Transform_0;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
