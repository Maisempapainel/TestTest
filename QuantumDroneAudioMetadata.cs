using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C17 RID: 3095
	public class QuantumDroneAudioMetadata : ScriptableObject
	{
		// Token: 0x0600FCC1 RID: 64705 RVA: 0x0040E15C File Offset: 0x0040C35C
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAudioMetadata()
		{
			Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAudioMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr);
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneActiveAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneActiveAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneInactiveAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneInactiveAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneOverchargedAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneOverchargedAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__dronePhasingAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_dronePhasingAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSpawnAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneSpawnAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneAwakenAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneAwakenAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneLandingAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneLandingAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBadProgramAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneBadProgramAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneTeleportStartAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneTeleportStartAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneTeleportEndAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneTeleportEndAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneHappyAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneHappyAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneGrumpAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneGrumpAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSleepyAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneSleepyAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneOverchargedFaceAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneOverchargedFaceAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneLowBatteryFaceAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneLowBatteryFaceAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneNoWorkIdleAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneNoWorkIdleAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBackflipFlourishAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneBackflipFlourishAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSpinFlourishAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneSpinFlourishAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneCelebrateFlourishAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneCelebrateFlourishAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBarrelRollFlourishAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneBarrelRollFlourishAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSomersaultFlourishAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneSomersaultFlourishAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneVerticalFlipFlourishAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_droneVerticalFlipFlourishAudioCue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__minPitchEnergyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_minPitchEnergyValue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__maxPitchEnergyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_maxPitchEnergyValue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__pitchCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_pitchCurve");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__minVolumeEnergyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_minVolumeEnergyValue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__maxVolumeEnergyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_maxVolumeEnergyValue");
			QuantumDroneAudioMetadata.NativeFieldInfoPtr__volumeCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, "_volumeCurve");
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneActiveAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694324);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneInactiveAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694325);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneOverchargedAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694326);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DronePhasingAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694327);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSpawnAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694328);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneAwakenAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694329);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneLandingAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694330);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneBadProgramAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694331);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneTeleportStartAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694332);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneTeleportEndAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694333);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneHappyAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694334);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneGrumpyAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694335);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSleepyAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694336);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneOverchargedFaceAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694337);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneLowBatteryAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694338);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneNoWorkIdleAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694339);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneBackflipFlourishAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694340);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSpinFlourishAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694341);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneCelebrateFlourishAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694342);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneBarrelRollFlourishAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694343);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSomersaultFlourishAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694344);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneVerticalFlipFlourishAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694345);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MinPitchEnergyValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694346);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MaxPitchEnergyValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694347);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_PitchCurve_Public_get_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694348);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MinVolumeEnergyValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694349);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MaxVolumeEnergyValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694350);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_VolumeCurve_Public_get_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694351);
			QuantumDroneAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr, 100694352);
		}

		// Token: 0x170051A2 RID: 20898
		// (get) Token: 0x0600FCC2 RID: 64706 RVA: 0x0040E600 File Offset: 0x0040C800
		public unsafe SECTR_AudioCue DroneActiveAudioCue
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneActiveAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A3 RID: 20899
		// (get) Token: 0x0600FCC3 RID: 64707 RVA: 0x0040E640 File Offset: 0x0040C840
		public unsafe SECTR_AudioCue DroneInactiveAudioCue
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneInactiveAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A4 RID: 20900
		// (get) Token: 0x0600FCC4 RID: 64708 RVA: 0x0040E680 File Offset: 0x0040C880
		public unsafe SECTR_AudioCue DroneOverchargedAudioCue
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneOverchargedAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A5 RID: 20901
		// (get) Token: 0x0600FCC5 RID: 64709 RVA: 0x0040E6C0 File Offset: 0x0040C8C0
		public unsafe SECTR_AudioCue DronePhasingAudioCue
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DronePhasingAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A6 RID: 20902
		// (get) Token: 0x0600FCC6 RID: 64710 RVA: 0x0040E700 File Offset: 0x0040C900
		public unsafe SECTR_AudioCue DroneSpawnAudioCue
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSpawnAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A7 RID: 20903
		// (get) Token: 0x0600FCC7 RID: 64711 RVA: 0x0040E740 File Offset: 0x0040C940
		public unsafe SECTR_AudioCue DroneAwakenAudioCue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneAwakenAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A8 RID: 20904
		// (get) Token: 0x0600FCC8 RID: 64712 RVA: 0x0040E780 File Offset: 0x0040C980
		public unsafe SECTR_AudioCue DroneLandingAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneLandingAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051A9 RID: 20905
		// (get) Token: 0x0600FCC9 RID: 64713 RVA: 0x0040E7C0 File Offset: 0x0040C9C0
		public unsafe SECTR_AudioCue DroneBadProgramAudioCue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneBadProgramAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051AA RID: 20906
		// (get) Token: 0x0600FCCA RID: 64714 RVA: 0x0040E800 File Offset: 0x0040CA00
		public unsafe SECTR_AudioCue DroneTeleportStartAudioCue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneTeleportStartAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051AB RID: 20907
		// (get) Token: 0x0600FCCB RID: 64715 RVA: 0x0040E840 File Offset: 0x0040CA40
		public unsafe SECTR_AudioCue DroneTeleportEndAudioCue
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneTeleportEndAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051AC RID: 20908
		// (get) Token: 0x0600FCCC RID: 64716 RVA: 0x0040E880 File Offset: 0x0040CA80
		public unsafe SECTR_AudioCue DroneHappyAudioCue
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneHappyAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051AD RID: 20909
		// (get) Token: 0x0600FCCD RID: 64717 RVA: 0x0040E8C0 File Offset: 0x0040CAC0
		public unsafe SECTR_AudioCue DroneGrumpyAudioCue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 46230, RefRangeEnd = 46231, XrefRangeStart = 46230, XrefRangeEnd = 46231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneGrumpyAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051AE RID: 20910
		// (get) Token: 0x0600FCCE RID: 64718 RVA: 0x0040E900 File Offset: 0x0040CB00
		public unsafe SECTR_AudioCue DroneSleepyAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSleepyAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051AF RID: 20911
		// (get) Token: 0x0600FCCF RID: 64719 RVA: 0x0040E940 File Offset: 0x0040CB40
		public unsafe SECTR_AudioCue DroneOverchargedFaceAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneOverchargedFaceAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B0 RID: 20912
		// (get) Token: 0x0600FCD0 RID: 64720 RVA: 0x0040E980 File Offset: 0x0040CB80
		public unsafe SECTR_AudioCue DroneLowBatteryAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneLowBatteryAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B1 RID: 20913
		// (get) Token: 0x0600FCD1 RID: 64721 RVA: 0x0040E9C0 File Offset: 0x0040CBC0
		public unsafe SECTR_AudioCue DroneNoWorkIdleAudioCue
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 49279, RefRangeEnd = 49286, XrefRangeStart = 49279, XrefRangeEnd = 49286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneNoWorkIdleAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B2 RID: 20914
		// (get) Token: 0x0600FCD2 RID: 64722 RVA: 0x0040EA00 File Offset: 0x0040CC00
		public unsafe SECTR_AudioCue DroneBackflipFlourishAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneBackflipFlourishAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B3 RID: 20915
		// (get) Token: 0x0600FCD3 RID: 64723 RVA: 0x0040EA40 File Offset: 0x0040CC40
		public unsafe SECTR_AudioCue DroneSpinFlourishAudioCue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 59708, RefRangeEnd = 59709, XrefRangeStart = 59708, XrefRangeEnd = 59709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSpinFlourishAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B4 RID: 20916
		// (get) Token: 0x0600FCD4 RID: 64724 RVA: 0x0040EA80 File Offset: 0x0040CC80
		public unsafe SECTR_AudioCue DroneCelebrateFlourishAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneCelebrateFlourishAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B5 RID: 20917
		// (get) Token: 0x0600FCD5 RID: 64725 RVA: 0x0040EAC0 File Offset: 0x0040CCC0
		public unsafe SECTR_AudioCue DroneBarrelRollFlourishAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneBarrelRollFlourishAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B6 RID: 20918
		// (get) Token: 0x0600FCD6 RID: 64726 RVA: 0x0040EB00 File Offset: 0x0040CD00
		public unsafe SECTR_AudioCue DroneSomersaultFlourishAudioCue
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 59711, RefRangeEnd = 59714, XrefRangeStart = 59711, XrefRangeEnd = 59714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneSomersaultFlourishAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B7 RID: 20919
		// (get) Token: 0x0600FCD7 RID: 64727 RVA: 0x0040EB40 File Offset: 0x0040CD40
		public unsafe SECTR_AudioCue DroneVerticalFlipFlourishAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_DroneVerticalFlipFlourishAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170051B8 RID: 20920
		// (get) Token: 0x0600FCD8 RID: 64728 RVA: 0x0040EB80 File Offset: 0x0040CD80
		public unsafe float MinPitchEnergyValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MinPitchEnergyValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051B9 RID: 20921
		// (get) Token: 0x0600FCD9 RID: 64729 RVA: 0x0040EBBC File Offset: 0x0040CDBC
		public unsafe float MaxPitchEnergyValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MaxPitchEnergyValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051BA RID: 20922
		// (get) Token: 0x0600FCDA RID: 64730 RVA: 0x0040EBF8 File Offset: 0x0040CDF8
		public unsafe AnimationCurve PitchCurve
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_PitchCurve_Public_get_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
			}
		}

		// Token: 0x170051BB RID: 20923
		// (get) Token: 0x0600FCDB RID: 64731 RVA: 0x0040EC38 File Offset: 0x0040CE38
		public unsafe float MinVolumeEnergyValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MinVolumeEnergyValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051BC RID: 20924
		// (get) Token: 0x0600FCDC RID: 64732 RVA: 0x0040EC74 File Offset: 0x0040CE74
		public unsafe float MaxVolumeEnergyValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_MaxVolumeEnergyValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051BD RID: 20925
		// (get) Token: 0x0600FCDD RID: 64733 RVA: 0x0040ECB0 File Offset: 0x0040CEB0
		public unsafe AnimationCurve VolumeCurve
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr_get_VolumeCurve_Public_get_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
			}
		}

		// Token: 0x0600FCDE RID: 64734 RVA: 0x0040ECF0 File Offset: 0x0040CEF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318330, RefRangeEnd = 318331, XrefRangeStart = 318330, XrefRangeEnd = 318331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAudioMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAudioMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FCDF RID: 64735 RVA: 0x00087B8A File Offset: 0x00085D8A
		public QuantumDroneAudioMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005186 RID: 20870
		// (get) Token: 0x0600FCE0 RID: 64736 RVA: 0x0040ED2C File Offset: 0x0040CF2C
		// (set) Token: 0x0600FCE1 RID: 64737 RVA: 0x00087B93 File Offset: 0x00085D93
		public unsafe SECTR_AudioCue _droneActiveAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneActiveAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneActiveAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005187 RID: 20871
		// (get) Token: 0x0600FCE2 RID: 64738 RVA: 0x0040ED5C File Offset: 0x0040CF5C
		// (set) Token: 0x0600FCE3 RID: 64739 RVA: 0x00087BB2 File Offset: 0x00085DB2
		public unsafe SECTR_AudioCue _droneInactiveAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneInactiveAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneInactiveAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005188 RID: 20872
		// (get) Token: 0x0600FCE4 RID: 64740 RVA: 0x0040ED8C File Offset: 0x0040CF8C
		// (set) Token: 0x0600FCE5 RID: 64741 RVA: 0x00087BD1 File Offset: 0x00085DD1
		public unsafe SECTR_AudioCue _droneOverchargedAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneOverchargedAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneOverchargedAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005189 RID: 20873
		// (get) Token: 0x0600FCE6 RID: 64742 RVA: 0x0040EDBC File Offset: 0x0040CFBC
		// (set) Token: 0x0600FCE7 RID: 64743 RVA: 0x00087BF0 File Offset: 0x00085DF0
		public unsafe SECTR_AudioCue _dronePhasingAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__dronePhasingAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__dronePhasingAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700518A RID: 20874
		// (get) Token: 0x0600FCE8 RID: 64744 RVA: 0x0040EDEC File Offset: 0x0040CFEC
		// (set) Token: 0x0600FCE9 RID: 64745 RVA: 0x00087C0F File Offset: 0x00085E0F
		public unsafe SECTR_AudioCue _droneSpawnAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSpawnAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSpawnAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700518B RID: 20875
		// (get) Token: 0x0600FCEA RID: 64746 RVA: 0x0040EE1C File Offset: 0x0040D01C
		// (set) Token: 0x0600FCEB RID: 64747 RVA: 0x00087C2E File Offset: 0x00085E2E
		public unsafe SECTR_AudioCue _droneAwakenAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneAwakenAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneAwakenAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700518C RID: 20876
		// (get) Token: 0x0600FCEC RID: 64748 RVA: 0x0040EE4C File Offset: 0x0040D04C
		// (set) Token: 0x0600FCED RID: 64749 RVA: 0x00087C4D File Offset: 0x00085E4D
		public unsafe SECTR_AudioCue _droneLandingAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneLandingAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneLandingAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700518D RID: 20877
		// (get) Token: 0x0600FCEE RID: 64750 RVA: 0x0040EE7C File Offset: 0x0040D07C
		// (set) Token: 0x0600FCEF RID: 64751 RVA: 0x00087C6C File Offset: 0x00085E6C
		public unsafe SECTR_AudioCue _droneBadProgramAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBadProgramAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBadProgramAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700518E RID: 20878
		// (get) Token: 0x0600FCF0 RID: 64752 RVA: 0x0040EEAC File Offset: 0x0040D0AC
		// (set) Token: 0x0600FCF1 RID: 64753 RVA: 0x00087C8B File Offset: 0x00085E8B
		public unsafe SECTR_AudioCue _droneTeleportStartAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneTeleportStartAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneTeleportStartAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700518F RID: 20879
		// (get) Token: 0x0600FCF2 RID: 64754 RVA: 0x0040EEDC File Offset: 0x0040D0DC
		// (set) Token: 0x0600FCF3 RID: 64755 RVA: 0x00087CAA File Offset: 0x00085EAA
		public unsafe SECTR_AudioCue _droneTeleportEndAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneTeleportEndAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneTeleportEndAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005190 RID: 20880
		// (get) Token: 0x0600FCF4 RID: 64756 RVA: 0x0040EF0C File Offset: 0x0040D10C
		// (set) Token: 0x0600FCF5 RID: 64757 RVA: 0x00087CC9 File Offset: 0x00085EC9
		public unsafe SECTR_AudioCue _droneHappyAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneHappyAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneHappyAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005191 RID: 20881
		// (get) Token: 0x0600FCF6 RID: 64758 RVA: 0x0040EF3C File Offset: 0x0040D13C
		// (set) Token: 0x0600FCF7 RID: 64759 RVA: 0x00087CE8 File Offset: 0x00085EE8
		public unsafe SECTR_AudioCue _droneGrumpAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneGrumpAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneGrumpAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005192 RID: 20882
		// (get) Token: 0x0600FCF8 RID: 64760 RVA: 0x0040EF6C File Offset: 0x0040D16C
		// (set) Token: 0x0600FCF9 RID: 64761 RVA: 0x00087D07 File Offset: 0x00085F07
		public unsafe SECTR_AudioCue _droneSleepyAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSleepyAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSleepyAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005193 RID: 20883
		// (get) Token: 0x0600FCFA RID: 64762 RVA: 0x0040EF9C File Offset: 0x0040D19C
		// (set) Token: 0x0600FCFB RID: 64763 RVA: 0x00087D26 File Offset: 0x00085F26
		public unsafe SECTR_AudioCue _droneOverchargedFaceAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneOverchargedFaceAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneOverchargedFaceAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005194 RID: 20884
		// (get) Token: 0x0600FCFC RID: 64764 RVA: 0x0040EFCC File Offset: 0x0040D1CC
		// (set) Token: 0x0600FCFD RID: 64765 RVA: 0x00087D45 File Offset: 0x00085F45
		public unsafe SECTR_AudioCue _droneLowBatteryFaceAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneLowBatteryFaceAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneLowBatteryFaceAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005195 RID: 20885
		// (get) Token: 0x0600FCFE RID: 64766 RVA: 0x0040EFFC File Offset: 0x0040D1FC
		// (set) Token: 0x0600FCFF RID: 64767 RVA: 0x00087D64 File Offset: 0x00085F64
		public unsafe SECTR_AudioCue _droneNoWorkIdleAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneNoWorkIdleAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneNoWorkIdleAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005196 RID: 20886
		// (get) Token: 0x0600FD00 RID: 64768 RVA: 0x0040F02C File Offset: 0x0040D22C
		// (set) Token: 0x0600FD01 RID: 64769 RVA: 0x00087D83 File Offset: 0x00085F83
		public unsafe SECTR_AudioCue _droneBackflipFlourishAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBackflipFlourishAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBackflipFlourishAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005197 RID: 20887
		// (get) Token: 0x0600FD02 RID: 64770 RVA: 0x0040F05C File Offset: 0x0040D25C
		// (set) Token: 0x0600FD03 RID: 64771 RVA: 0x00087DA2 File Offset: 0x00085FA2
		public unsafe SECTR_AudioCue _droneSpinFlourishAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSpinFlourishAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSpinFlourishAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005198 RID: 20888
		// (get) Token: 0x0600FD04 RID: 64772 RVA: 0x0040F08C File Offset: 0x0040D28C
		// (set) Token: 0x0600FD05 RID: 64773 RVA: 0x00087DC1 File Offset: 0x00085FC1
		public unsafe SECTR_AudioCue _droneCelebrateFlourishAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneCelebrateFlourishAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneCelebrateFlourishAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005199 RID: 20889
		// (get) Token: 0x0600FD06 RID: 64774 RVA: 0x0040F0BC File Offset: 0x0040D2BC
		// (set) Token: 0x0600FD07 RID: 64775 RVA: 0x00087DE0 File Offset: 0x00085FE0
		public unsafe SECTR_AudioCue _droneBarrelRollFlourishAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBarrelRollFlourishAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneBarrelRollFlourishAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700519A RID: 20890
		// (get) Token: 0x0600FD08 RID: 64776 RVA: 0x0040F0EC File Offset: 0x0040D2EC
		// (set) Token: 0x0600FD09 RID: 64777 RVA: 0x00087DFF File Offset: 0x00085FFF
		public unsafe SECTR_AudioCue _droneSomersaultFlourishAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSomersaultFlourishAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneSomersaultFlourishAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700519B RID: 20891
		// (get) Token: 0x0600FD0A RID: 64778 RVA: 0x0040F11C File Offset: 0x0040D31C
		// (set) Token: 0x0600FD0B RID: 64779 RVA: 0x00087E1E File Offset: 0x0008601E
		public unsafe SECTR_AudioCue _droneVerticalFlipFlourishAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneVerticalFlipFlourishAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__droneVerticalFlipFlourishAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700519C RID: 20892
		// (get) Token: 0x0600FD0C RID: 64780 RVA: 0x0040F14C File Offset: 0x0040D34C
		// (set) Token: 0x0600FD0D RID: 64781 RVA: 0x00087E3D File Offset: 0x0008603D
		public unsafe float _minPitchEnergyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__minPitchEnergyValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__minPitchEnergyValue)) = value;
			}
		}

		// Token: 0x1700519D RID: 20893
		// (get) Token: 0x0600FD0E RID: 64782 RVA: 0x0040F174 File Offset: 0x0040D374
		// (set) Token: 0x0600FD0F RID: 64783 RVA: 0x00087E58 File Offset: 0x00086058
		public unsafe float _maxPitchEnergyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__maxPitchEnergyValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__maxPitchEnergyValue)) = value;
			}
		}

		// Token: 0x1700519E RID: 20894
		// (get) Token: 0x0600FD10 RID: 64784 RVA: 0x0040F19C File Offset: 0x0040D39C
		// (set) Token: 0x0600FD11 RID: 64785 RVA: 0x00087E73 File Offset: 0x00086073
		public unsafe AnimationCurve _pitchCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__pitchCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__pitchCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700519F RID: 20895
		// (get) Token: 0x0600FD12 RID: 64786 RVA: 0x0040F1CC File Offset: 0x0040D3CC
		// (set) Token: 0x0600FD13 RID: 64787 RVA: 0x00087E92 File Offset: 0x00086092
		public unsafe float _minVolumeEnergyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__minVolumeEnergyValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__minVolumeEnergyValue)) = value;
			}
		}

		// Token: 0x170051A0 RID: 20896
		// (get) Token: 0x0600FD14 RID: 64788 RVA: 0x0040F1F4 File Offset: 0x0040D3F4
		// (set) Token: 0x0600FD15 RID: 64789 RVA: 0x00087EAD File Offset: 0x000860AD
		public unsafe float _maxVolumeEnergyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__maxVolumeEnergyValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__maxVolumeEnergyValue)) = value;
			}
		}

		// Token: 0x170051A1 RID: 20897
		// (get) Token: 0x0600FD16 RID: 64790 RVA: 0x0040F21C File Offset: 0x0040D41C
		// (set) Token: 0x0600FD17 RID: 64791 RVA: 0x00087EC8 File Offset: 0x000860C8
		public unsafe AnimationCurve _volumeCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__volumeCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioMetadata.NativeFieldInfoPtr__volumeCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A423 RID: 42019
		private static readonly IntPtr NativeFieldInfoPtr__droneActiveAudioCue;

		// Token: 0x0400A424 RID: 42020
		private static readonly IntPtr NativeFieldInfoPtr__droneInactiveAudioCue;

		// Token: 0x0400A425 RID: 42021
		private static readonly IntPtr NativeFieldInfoPtr__droneOverchargedAudioCue;

		// Token: 0x0400A426 RID: 42022
		private static readonly IntPtr NativeFieldInfoPtr__dronePhasingAudioCue;

		// Token: 0x0400A427 RID: 42023
		private static readonly IntPtr NativeFieldInfoPtr__droneSpawnAudioCue;

		// Token: 0x0400A428 RID: 42024
		private static readonly IntPtr NativeFieldInfoPtr__droneAwakenAudioCue;

		// Token: 0x0400A429 RID: 42025
		private static readonly IntPtr NativeFieldInfoPtr__droneLandingAudioCue;

		// Token: 0x0400A42A RID: 42026
		private static readonly IntPtr NativeFieldInfoPtr__droneBadProgramAudioCue;

		// Token: 0x0400A42B RID: 42027
		private static readonly IntPtr NativeFieldInfoPtr__droneTeleportStartAudioCue;

		// Token: 0x0400A42C RID: 42028
		private static readonly IntPtr NativeFieldInfoPtr__droneTeleportEndAudioCue;

		// Token: 0x0400A42D RID: 42029
		private static readonly IntPtr NativeFieldInfoPtr__droneHappyAudioCue;

		// Token: 0x0400A42E RID: 42030
		private static readonly IntPtr NativeFieldInfoPtr__droneGrumpAudioCue;

		// Token: 0x0400A42F RID: 42031
		private static readonly IntPtr NativeFieldInfoPtr__droneSleepyAudioCue;

		// Token: 0x0400A430 RID: 42032
		private static readonly IntPtr NativeFieldInfoPtr__droneOverchargedFaceAudioCue;

		// Token: 0x0400A431 RID: 42033
		private static readonly IntPtr NativeFieldInfoPtr__droneLowBatteryFaceAudioCue;

		// Token: 0x0400A432 RID: 42034
		private static readonly IntPtr NativeFieldInfoPtr__droneNoWorkIdleAudioCue;

		// Token: 0x0400A433 RID: 42035
		private static readonly IntPtr NativeFieldInfoPtr__droneBackflipFlourishAudioCue;

		// Token: 0x0400A434 RID: 42036
		private static readonly IntPtr NativeFieldInfoPtr__droneSpinFlourishAudioCue;

		// Token: 0x0400A435 RID: 42037
		private static readonly IntPtr NativeFieldInfoPtr__droneCelebrateFlourishAudioCue;

		// Token: 0x0400A436 RID: 42038
		private static readonly IntPtr NativeFieldInfoPtr__droneBarrelRollFlourishAudioCue;

		// Token: 0x0400A437 RID: 42039
		private static readonly IntPtr NativeFieldInfoPtr__droneSomersaultFlourishAudioCue;

		// Token: 0x0400A438 RID: 42040
		private static readonly IntPtr NativeFieldInfoPtr__droneVerticalFlipFlourishAudioCue;

		// Token: 0x0400A439 RID: 42041
		private static readonly IntPtr NativeFieldInfoPtr__minPitchEnergyValue;

		// Token: 0x0400A43A RID: 42042
		private static readonly IntPtr NativeFieldInfoPtr__maxPitchEnergyValue;

		// Token: 0x0400A43B RID: 42043
		private static readonly IntPtr NativeFieldInfoPtr__pitchCurve;

		// Token: 0x0400A43C RID: 42044
		private static readonly IntPtr NativeFieldInfoPtr__minVolumeEnergyValue;

		// Token: 0x0400A43D RID: 42045
		private static readonly IntPtr NativeFieldInfoPtr__maxVolumeEnergyValue;

		// Token: 0x0400A43E RID: 42046
		private static readonly IntPtr NativeFieldInfoPtr__volumeCurve;

		// Token: 0x0400A43F RID: 42047
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneActiveAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A440 RID: 42048
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneInactiveAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A441 RID: 42049
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneOverchargedAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A442 RID: 42050
		private static readonly IntPtr NativeMethodInfoPtr_get_DronePhasingAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A443 RID: 42051
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneSpawnAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A444 RID: 42052
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneAwakenAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A445 RID: 42053
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneLandingAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A446 RID: 42054
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneBadProgramAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A447 RID: 42055
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneTeleportStartAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A448 RID: 42056
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneTeleportEndAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A449 RID: 42057
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneHappyAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A44A RID: 42058
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneGrumpyAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A44B RID: 42059
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneSleepyAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A44C RID: 42060
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneOverchargedFaceAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A44D RID: 42061
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneLowBatteryAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A44E RID: 42062
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneNoWorkIdleAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A44F RID: 42063
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneBackflipFlourishAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A450 RID: 42064
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneSpinFlourishAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A451 RID: 42065
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneCelebrateFlourishAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A452 RID: 42066
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneBarrelRollFlourishAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A453 RID: 42067
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneSomersaultFlourishAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A454 RID: 42068
		private static readonly IntPtr NativeMethodInfoPtr_get_DroneVerticalFlipFlourishAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A455 RID: 42069
		private static readonly IntPtr NativeMethodInfoPtr_get_MinPitchEnergyValue_Public_get_Single_0;

		// Token: 0x0400A456 RID: 42070
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxPitchEnergyValue_Public_get_Single_0;

		// Token: 0x0400A457 RID: 42071
		private static readonly IntPtr NativeMethodInfoPtr_get_PitchCurve_Public_get_AnimationCurve_0;

		// Token: 0x0400A458 RID: 42072
		private static readonly IntPtr NativeMethodInfoPtr_get_MinVolumeEnergyValue_Public_get_Single_0;

		// Token: 0x0400A459 RID: 42073
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxVolumeEnergyValue_Public_get_Single_0;

		// Token: 0x0400A45A RID: 42074
		private static readonly IntPtr NativeMethodInfoPtr_get_VolumeCurve_Public_get_AnimationCurve_0;

		// Token: 0x0400A45B RID: 42075
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
