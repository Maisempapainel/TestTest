using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.ResearchDrone
{
	// Token: 0x0200046E RID: 1134
	public class ResearchDroneWakeTrigger : MonoBehaviour
	{
		// Token: 0x06006223 RID: 25123 RVA: 0x00215DFC File Offset: 0x00213FFC
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneWakeTrigger()
		{
			Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResearchDrone", "ResearchDroneWakeTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr);
			ResearchDroneWakeTrigger.NativeFieldInfoPtr__researchDroneController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr, "_researchDroneController");
			ResearchDroneWakeTrigger.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr, 100675914);
			ResearchDroneWakeTrigger.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr, 100675915);
			ResearchDroneWakeTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr, 100675916);
		}

		// Token: 0x06006224 RID: 25124 RVA: 0x00215E7C File Offset: 0x0021407C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143763, XrefRangeEnd = 143774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneWakeTrigger.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006225 RID: 25125 RVA: 0x00215EC0 File Offset: 0x002140C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143774, XrefRangeEnd = 143787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneWakeTrigger.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006226 RID: 25126 RVA: 0x00215F04 File Offset: 0x00214104
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneWakeTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneWakeTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneWakeTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006227 RID: 25127 RVA: 0x00035719 File Offset: 0x00033919
		public ResearchDroneWakeTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x06006228 RID: 25128 RVA: 0x00215F40 File Offset: 0x00214140
		// (set) Token: 0x06006229 RID: 25129 RVA: 0x00035722 File Offset: 0x00033922
		public unsafe ResearchDroneController _researchDroneController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneWakeTrigger.NativeFieldInfoPtr__researchDroneController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneWakeTrigger.NativeFieldInfoPtr__researchDroneController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400400A RID: 16394
		private static readonly IntPtr NativeFieldInfoPtr__researchDroneController;

		// Token: 0x0400400B RID: 16395
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x0400400C RID: 16396
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0;

		// Token: 0x0400400D RID: 16397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
