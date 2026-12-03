using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C07 RID: 3079
	public class GhostDroneAudioMetadata : ScriptableObject
	{
		// Token: 0x0600FBBD RID: 64445 RVA: 0x0040A4E0 File Offset: 0x004086E0
		// Note: this type is marked as 'beforefieldinit'.
		static GhostDroneAudioMetadata()
		{
			Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "GhostDroneAudioMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr);
			GhostDroneAudioMetadata.NativeFieldInfoPtr__droneWaitingAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, "_droneWaitingAudioCue");
			GhostDroneAudioMetadata.NativeFieldInfoPtr__droneMovingAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, "_droneMovingAudioCue");
			GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePhaseInAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, "_dronePhaseInAudioCue");
			GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePulseAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, "_dronePulseAudioCue");
			GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePhaseOutAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, "_dronePhaseOutAudioCue");
			GhostDroneAudioMetadata.NativeFieldInfoPtr__droneAwardAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, "_droneAwardAudioCue");
			GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DroneWaitingAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694161);
			GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DroneMovingAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694162);
			GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DronePhaseInAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694163);
			GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DronePulseAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694164);
			GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DronePhaseOutAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694165);
			GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DroneAwardAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694166);
			GhostDroneAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr, 100694167);
		}

		// Token: 0x1700514A RID: 20810
		// (get) Token: 0x0600FBBE RID: 64446 RVA: 0x0040A614 File Offset: 0x00408814
		public unsafe SECTR_AudioCue DroneWaitingAudioCue
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DroneWaitingAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x1700514B RID: 20811
		// (get) Token: 0x0600FBBF RID: 64447 RVA: 0x0040A654 File Offset: 0x00408854
		public unsafe SECTR_AudioCue DroneMovingAudioCue
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DroneMovingAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x1700514C RID: 20812
		// (get) Token: 0x0600FBC0 RID: 64448 RVA: 0x0040A694 File Offset: 0x00408894
		public unsafe SECTR_AudioCue DronePhaseInAudioCue
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DronePhaseInAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x1700514D RID: 20813
		// (get) Token: 0x0600FBC1 RID: 64449 RVA: 0x0040A6D4 File Offset: 0x004088D4
		public unsafe SECTR_AudioCue DronePulseAudioCue
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DronePulseAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x1700514E RID: 20814
		// (get) Token: 0x0600FBC2 RID: 64450 RVA: 0x0040A714 File Offset: 0x00408914
		public unsafe SECTR_AudioCue DronePhaseOutAudioCue
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DronePhaseOutAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x1700514F RID: 20815
		// (get) Token: 0x0600FBC3 RID: 64451 RVA: 0x0040A754 File Offset: 0x00408954
		public unsafe SECTR_AudioCue DroneAwardAudioCue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr_get_DroneAwardAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x0600FBC4 RID: 64452 RVA: 0x0040A794 File Offset: 0x00408994
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GhostDroneAudioMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GhostDroneAudioMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBC5 RID: 64453 RVA: 0x00087583 File Offset: 0x00085783
		public GhostDroneAudioMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005144 RID: 20804
		// (get) Token: 0x0600FBC6 RID: 64454 RVA: 0x0040A7D0 File Offset: 0x004089D0
		// (set) Token: 0x0600FBC7 RID: 64455 RVA: 0x0008758C File Offset: 0x0008578C
		public unsafe SECTR_AudioCue _droneWaitingAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__droneWaitingAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__droneWaitingAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005145 RID: 20805
		// (get) Token: 0x0600FBC8 RID: 64456 RVA: 0x0040A800 File Offset: 0x00408A00
		// (set) Token: 0x0600FBC9 RID: 64457 RVA: 0x000875AB File Offset: 0x000857AB
		public unsafe SECTR_AudioCue _droneMovingAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__droneMovingAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__droneMovingAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005146 RID: 20806
		// (get) Token: 0x0600FBCA RID: 64458 RVA: 0x0040A830 File Offset: 0x00408A30
		// (set) Token: 0x0600FBCB RID: 64459 RVA: 0x000875CA File Offset: 0x000857CA
		public unsafe SECTR_AudioCue _dronePhaseInAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePhaseInAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePhaseInAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005147 RID: 20807
		// (get) Token: 0x0600FBCC RID: 64460 RVA: 0x0040A860 File Offset: 0x00408A60
		// (set) Token: 0x0600FBCD RID: 64461 RVA: 0x000875E9 File Offset: 0x000857E9
		public unsafe SECTR_AudioCue _dronePulseAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePulseAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePulseAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005148 RID: 20808
		// (get) Token: 0x0600FBCE RID: 64462 RVA: 0x0040A890 File Offset: 0x00408A90
		// (set) Token: 0x0600FBCF RID: 64463 RVA: 0x00087608 File Offset: 0x00085808
		public unsafe SECTR_AudioCue _dronePhaseOutAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePhaseOutAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__dronePhaseOutAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005149 RID: 20809
		// (get) Token: 0x0600FBD0 RID: 64464 RVA: 0x0040A8C0 File Offset: 0x00408AC0
		// (set) Token: 0x0600FBD1 RID: 64465 RVA: 0x00087627 File Offset: 0x00085827
		public unsafe SECTR_AudioCue _droneAwardAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__droneAwardAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GhostDroneAudioMetadata.NativeFieldInfoPtr__droneAwardAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A370 RID: 41840
		private static readonly IntPtr NativeFieldInfoPtr__droneWaitingAudioCue;

		// Token: 0x0400A371 RID: 41841
		private static readonly IntPtr NativeFieldInfoPtr__droneMovingAudioCue;

		// Token: 0x0400A372 RID: 41842
		private static readonly IntPtr NativeFieldInfoPtr__dronePhaseInAudioCue;

		// Token: 0x0400A373 RID: 41843
		private static readonly IntPtr NativeFieldInfoPtr__dronePulseAudioCue;

		// Token: 0x0400A374 RID: 41844
		private static readonly IntPtr NativeFieldInfoPtr__dronePhaseOutAudioCue;

		// Token: 0x0400A375 RID: 41845
		private static readonly IntPtr NativeFieldInfoPtr__droneAwardAudioCue;

		// Token: 0x0400A376 RID: 41846
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneWaitingAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A377 RID: 41847
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneMovingAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A378 RID: 41848
		private static readonly IntPtr NativeMethodInfoPtr_get_DronePhaseInAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A379 RID: 41849
		private static readonly IntPtr NativeMethodInfoPtr_get_DronePulseAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A37A RID: 41850
		private static readonly IntPtr NativeMethodInfoPtr_get_DronePhaseOutAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A37B RID: 41851
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneAwardAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A37C RID: 41852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
