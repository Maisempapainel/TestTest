using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200044B RID: 1099
	public class TornadoAnalyticsZone : MonoBehaviour
	{
		// Token: 0x06005F6A RID: 24426 RVA: 0x0020D838 File Offset: 0x0020BA38
		// Note: this type is marked as 'beforefieldinit'.
		static TornadoAnalyticsZone()
		{
			Il2CppClassPointerStore<TornadoAnalyticsZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "TornadoAnalyticsZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TornadoAnalyticsZone>.NativeClassPtr);
			TornadoAnalyticsZone.NativeFieldInfoPtr__analyticsSent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TornadoAnalyticsZone>.NativeClassPtr, "_analyticsSent");
			TornadoAnalyticsZone.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TornadoAnalyticsZone>.NativeClassPtr, 100675614);
			TornadoAnalyticsZone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TornadoAnalyticsZone>.NativeClassPtr, 100675615);
		}

		// Token: 0x06005F6B RID: 24427 RVA: 0x0020D8A4 File Offset: 0x0020BAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141498, XrefRangeEnd = 141515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TornadoAnalyticsZone.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F6C RID: 24428 RVA: 0x0020D8E8 File Offset: 0x0020BAE8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TornadoAnalyticsZone() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TornadoAnalyticsZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TornadoAnalyticsZone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F6D RID: 24429 RVA: 0x00033FD1 File Offset: 0x000321D1
		public TornadoAnalyticsZone(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E9E RID: 7838
		// (get) Token: 0x06005F6E RID: 24430 RVA: 0x0020D924 File Offset: 0x0020BB24
		// (set) Token: 0x06005F6F RID: 24431 RVA: 0x00033FDA File Offset: 0x000321DA
		public unsafe bool _analyticsSent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TornadoAnalyticsZone.NativeFieldInfoPtr__analyticsSent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TornadoAnalyticsZone.NativeFieldInfoPtr__analyticsSent)) = value;
			}
		}

		// Token: 0x04003E59 RID: 15961
		private static readonly IntPtr NativeFieldInfoPtr__analyticsSent;

		// Token: 0x04003E5A RID: 15962
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x04003E5B RID: 15963
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
