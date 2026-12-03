using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF1 RID: 3057
	public class DroneStationAudioMetadata : ScriptableObject
	{
		// Token: 0x0600F937 RID: 63799 RVA: 0x00402C28 File Offset: 0x00400E28
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationAudioMetadata()
		{
			Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationAudioMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr);
			DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationIdleAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, "_droneStationIdleAudioCue");
			DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationLeavingAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, "_droneStationLeavingAudioCue");
			DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationLandingAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, "_droneStationLandingAudioCue");
			DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationCloudWithdrawAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, "_droneStationCloudWithdrawAudioCue");
			DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationIdleAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, 100693927);
			DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationLeavingAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, 100693928);
			DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationLandingAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, 100693929);
			DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationCloudWithdrawAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, 100693930);
			DroneStationAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr, 100693931);
		}

		// Token: 0x17005042 RID: 20546
		// (get) Token: 0x0600F938 RID: 63800 RVA: 0x00402D0C File Offset: 0x00400F0C
		public unsafe SECTR_AudioCue DroneStationIdleAudioCue
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationIdleAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x17005043 RID: 20547
		// (get) Token: 0x0600F939 RID: 63801 RVA: 0x00402D4C File Offset: 0x00400F4C
		public unsafe SECTR_AudioCue DroneStationLeavingAudioCue
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationLeavingAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x17005044 RID: 20548
		// (get) Token: 0x0600F93A RID: 63802 RVA: 0x00402D8C File Offset: 0x00400F8C
		public unsafe SECTR_AudioCue DroneStationLandingAudioCue
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationLandingAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x17005045 RID: 20549
		// (get) Token: 0x0600F93B RID: 63803 RVA: 0x00402DCC File Offset: 0x00400FCC
		public unsafe SECTR_AudioCue DroneStationCloudWithdrawAudioCue
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioMetadata.NativeMethodInfoPtr_get_DroneStationCloudWithdrawAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x0600F93C RID: 63804 RVA: 0x00402E0C File Offset: 0x0040100C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationAudioMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationAudioMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F93D RID: 63805 RVA: 0x00085CFE File Offset: 0x00083EFE
		public DroneStationAudioMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700503E RID: 20542
		// (get) Token: 0x0600F93E RID: 63806 RVA: 0x00402E48 File Offset: 0x00401048
		// (set) Token: 0x0600F93F RID: 63807 RVA: 0x00085D07 File Offset: 0x00083F07
		public unsafe SECTR_AudioCue _droneStationIdleAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationIdleAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationIdleAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700503F RID: 20543
		// (get) Token: 0x0600F940 RID: 63808 RVA: 0x00402E78 File Offset: 0x00401078
		// (set) Token: 0x0600F941 RID: 63809 RVA: 0x00085D26 File Offset: 0x00083F26
		public unsafe SECTR_AudioCue _droneStationLeavingAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationLeavingAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationLeavingAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005040 RID: 20544
		// (get) Token: 0x0600F942 RID: 63810 RVA: 0x00402EA8 File Offset: 0x004010A8
		// (set) Token: 0x0600F943 RID: 63811 RVA: 0x00085D45 File Offset: 0x00083F45
		public unsafe SECTR_AudioCue _droneStationLandingAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationLandingAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationLandingAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005041 RID: 20545
		// (get) Token: 0x0600F944 RID: 63812 RVA: 0x00402ED8 File Offset: 0x004010D8
		// (set) Token: 0x0600F945 RID: 63813 RVA: 0x00085D64 File Offset: 0x00083F64
		public unsafe SECTR_AudioCue _droneStationCloudWithdrawAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationCloudWithdrawAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioMetadata.NativeFieldInfoPtr__droneStationCloudWithdrawAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A1C4 RID: 41412
		private static readonly IntPtr NativeFieldInfoPtr__droneStationIdleAudioCue;

		// Token: 0x0400A1C5 RID: 41413
		private static readonly IntPtr NativeFieldInfoPtr__droneStationLeavingAudioCue;

		// Token: 0x0400A1C6 RID: 41414
		private static readonly IntPtr NativeFieldInfoPtr__droneStationLandingAudioCue;

		// Token: 0x0400A1C7 RID: 41415
		private static readonly IntPtr NativeFieldInfoPtr__droneStationCloudWithdrawAudioCue;

		// Token: 0x0400A1C8 RID: 41416
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationIdleAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A1C9 RID: 41417
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationLeavingAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A1CA RID: 41418
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationLandingAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A1CB RID: 41419
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneStationCloudWithdrawAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A1CC RID: 41420
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
