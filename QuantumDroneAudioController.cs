using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C16 RID: 3094
	public class QuantumDroneAudioController : MonoBehaviour
	{
		// Token: 0x0600FC60 RID: 64608 RVA: 0x0040CD28 File Offset: 0x0040AF28
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAudioController()
		{
			Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAudioController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr);
			QuantumDroneAudioController.NativeFieldInfoPtr__droneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_droneType");
			QuantumDroneAudioController.NativeFieldInfoPtr__droneGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_droneGameObject");
			QuantumDroneAudioController.NativeFieldInfoPtr__explorerAudioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_explorerAudioMetadata");
			QuantumDroneAudioController.NativeFieldInfoPtr__ranchDroneAudioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_ranchDroneAudioMetadata");
			QuantumDroneAudioController.NativeFieldInfoPtr__phasingPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_phasingPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__gatherPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_gatherPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__gatherSecondaryPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_gatherSecondaryPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__gatherMoteSpawnsPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_gatherMoteSpawnsPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__depositPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_depositPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__depositSecondaryPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_depositSecondaryPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__depositMoteSpawnsPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_depositMoteSpawnsPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__dumpAmmoPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_dumpAmmoPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__uploadPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_uploadPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__uploadSecondaryPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_uploadSecondaryPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__flourishPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_flourishPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__overchargedZapPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_overchargedZapPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__dynamicGatherPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_dynamicGatherPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__ranchDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_ranchDrone");
			QuantumDroneAudioController.NativeFieldInfoPtr__explorerDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_explorerDrone");
			QuantumDroneAudioController.NativeFieldInfoPtr__audioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_audioMetadata");
			QuantumDroneAudioController.NativeFieldInfoPtr__loopingPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_loopingPointSource");
			QuantumDroneAudioController.NativeFieldInfoPtr__isPlayingDepositAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_isPlayingDepositAudio");
			QuantumDroneAudioController.NativeFieldInfoPtr__isPlayingGatherAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, "_isPlayingGatherAudio");
			QuantumDroneAudioController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694275);
			QuantumDroneAudioController.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694276);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneAudioCue_Private_Void_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694277);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneActive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694278);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneActive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694279);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneInactive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694280);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneInactive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694281);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDronePhasing_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694282);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopDronePhasing_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694283);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSpawn_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694284);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneAwaken_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694285);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneLanding_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694286);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneBadProgram_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694287);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneDeposit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694288);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopRanchDroneDeposit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694289);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneDumpAmmo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694290);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopRanchDroneDumpAmmo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694291);
			QuantumDroneAudioController.NativeMethodInfoPtr_IsDroneDepositPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694292);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneDeposit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694293);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopExplorerDroneDeposit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694294);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneScan_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694295);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneScan_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694296);
			QuantumDroneAudioController.NativeMethodInfoPtr_IsDroneGatherPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694297);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneGatherStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694298);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694299);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneGatherStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694300);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneDepositStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694301);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694302);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneGather_Public_Void_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694303);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopRanchDroneGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694304);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopExplorerDroneGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694305);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694306);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneDynamicGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694307);
			QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneDynamicGather_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694308);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneTeleportStart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694309);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneTeleportEnd_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694310);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneHappy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694311);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneGrumpy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694312);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSleepy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694313);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneOverchargedFace_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694314);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneLowBatteryFace_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694315);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneNoWorkIdle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694316);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneBackflipFlourish_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694317);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSpinFlourish_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694318);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneCelebrateFlourish_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694319);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneBarrelRollFlourish_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694320);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSomersaultFlourish_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694321);
			QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneVerticalFlipFlourish_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694322);
			QuantumDroneAudioController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr, 100694323);
		}

		// Token: 0x0600FC61 RID: 64609 RVA: 0x0040D2F8 File Offset: 0x0040B4F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320450, XrefRangeEnd = 320478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC62 RID: 64610 RVA: 0x0040D32C File Offset: 0x0040B52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320478, XrefRangeEnd = 320501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC63 RID: 64611 RVA: 0x0040D360 File Offset: 0x0040B560
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 320508, RefRangeEnd = 320528, XrefRangeStart = 320501, XrefRangeEnd = 320508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneAudioCue(SECTR_AudioCue audioCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneAudioCue_Private_Void_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC64 RID: 64612 RVA: 0x0040D3A4 File Offset: 0x0040B5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320528, XrefRangeEnd = 320530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneActive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC65 RID: 64613 RVA: 0x0040D3D8 File Offset: 0x0040B5D8
		[CallerCount(0)]
		public unsafe void StopDroneActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneActive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC66 RID: 64614 RVA: 0x0040D40C File Offset: 0x0040B60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320530, XrefRangeEnd = 320532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneInactive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneInactive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC67 RID: 64615 RVA: 0x0040D440 File Offset: 0x0040B640
		[CallerCount(0)]
		public unsafe void StopDroneInactive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneInactive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC68 RID: 64616 RVA: 0x0040D474 File Offset: 0x0040B674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320532, XrefRangeEnd = 320534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDronePhasing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDronePhasing_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC69 RID: 64617 RVA: 0x0040D4A8 File Offset: 0x0040B6A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320534, RefRangeEnd = 320535, XrefRangeStart = 320534, XrefRangeEnd = 320534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopDronePhasing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopDronePhasing_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC6A RID: 64618 RVA: 0x0040D4DC File Offset: 0x0040B6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320535, XrefRangeEnd = 320537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneSpawn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSpawn_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC6B RID: 64619 RVA: 0x0040D510 File Offset: 0x0040B710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320537, XrefRangeEnd = 320539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneAwaken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneAwaken_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC6C RID: 64620 RVA: 0x0040D544 File Offset: 0x0040B744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320539, XrefRangeEnd = 320541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneLanding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneLanding_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC6D RID: 64621 RVA: 0x0040D578 File Offset: 0x0040B778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320541, XrefRangeEnd = 320543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneBadProgram()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneBadProgram_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC6E RID: 64622 RVA: 0x0040D5AC File Offset: 0x0040B7AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 320545, RefRangeEnd = 320549, XrefRangeStart = 320543, XrefRangeEnd = 320545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayRanchDroneDeposit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneDeposit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC6F RID: 64623 RVA: 0x0040D5E0 File Offset: 0x0040B7E0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 320549, RefRangeEnd = 320561, XrefRangeStart = 320549, XrefRangeEnd = 320549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRanchDroneDeposit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopRanchDroneDeposit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC70 RID: 64624 RVA: 0x0040D614 File Offset: 0x0040B814
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 320563, RefRangeEnd = 320566, XrefRangeStart = 320561, XrefRangeEnd = 320563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayRanchDroneDumpAmmo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneDumpAmmo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC71 RID: 64625 RVA: 0x0040D648 File Offset: 0x0040B848
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 320566, RefRangeEnd = 320573, XrefRangeStart = 320566, XrefRangeEnd = 320566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRanchDroneDumpAmmo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopRanchDroneDumpAmmo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC72 RID: 64626 RVA: 0x0040D67C File Offset: 0x0040B87C
		[CallerCount(0)]
		public unsafe bool IsDroneDepositPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_IsDroneDepositPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC73 RID: 64627 RVA: 0x0040D6B8 File Offset: 0x0040B8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320573, XrefRangeEnd = 320575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayExplorerDroneDeposit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneDeposit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC74 RID: 64628 RVA: 0x0040D6EC File Offset: 0x0040B8EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 320575, RefRangeEnd = 320577, XrefRangeStart = 320575, XrefRangeEnd = 320575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopExplorerDroneDeposit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopExplorerDroneDeposit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC75 RID: 64629 RVA: 0x0040D720 File Offset: 0x0040B920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320579, RefRangeEnd = 320580, XrefRangeStart = 320577, XrefRangeEnd = 320579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayRanchDroneScan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneScan_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC76 RID: 64630 RVA: 0x0040D754 File Offset: 0x0040B954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320580, XrefRangeEnd = 320582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayExplorerDroneScan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneScan_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC77 RID: 64631 RVA: 0x0040D788 File Offset: 0x0040B988
		[CallerCount(0)]
		public unsafe bool IsDroneGatherPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_IsDroneGatherPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC78 RID: 64632 RVA: 0x0040D7C4 File Offset: 0x0040B9C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320582, XrefRangeEnd = 320584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayExplorerDroneGatherStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneGatherStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC79 RID: 64633 RVA: 0x0040D7F8 File Offset: 0x0040B9F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320584, XrefRangeEnd = 320585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayExplorerDroneGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayExplorerDroneGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC7A RID: 64634 RVA: 0x0040D82C File Offset: 0x0040BA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320585, XrefRangeEnd = 320587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayRanchDroneGatherStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneGatherStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC7B RID: 64635 RVA: 0x0040D860 File Offset: 0x0040BA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320587, XrefRangeEnd = 320589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayRanchDroneDepositStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneDepositStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC7C RID: 64636 RVA: 0x0040D894 File Offset: 0x0040BA94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320592, RefRangeEnd = 320593, XrefRangeStart = 320589, XrefRangeEnd = 320592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayRanchDroneGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayRanchDroneGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC7D RID: 64637 RVA: 0x0040D8C8 File Offset: 0x0040BAC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320593, XrefRangeEnd = 320594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneGather(SECTR_AudioCue audioCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneGather_Public_Void_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC7E RID: 64638 RVA: 0x0040D90C File Offset: 0x0040BB0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320594, RefRangeEnd = 320595, XrefRangeStart = 320594, XrefRangeEnd = 320594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRanchDroneGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopRanchDroneGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC7F RID: 64639 RVA: 0x0040D940 File Offset: 0x0040BB40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320594, RefRangeEnd = 320595, XrefRangeStart = 320594, XrefRangeEnd = 320595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopExplorerDroneGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopExplorerDroneGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC80 RID: 64640 RVA: 0x0040D974 File Offset: 0x0040BB74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320594, RefRangeEnd = 320595, XrefRangeStart = 320594, XrefRangeEnd = 320595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopDroneGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC81 RID: 64641 RVA: 0x0040D9A8 File Offset: 0x0040BBA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320597, RefRangeEnd = 320598, XrefRangeStart = 320595, XrefRangeEnd = 320597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneDynamicGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneDynamicGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC82 RID: 64642 RVA: 0x0040D9DC File Offset: 0x0040BBDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 320598, RefRangeEnd = 320600, XrefRangeStart = 320598, XrefRangeEnd = 320598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopDroneDynamicGather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_StopDroneDynamicGather_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC83 RID: 64643 RVA: 0x0040DA10 File Offset: 0x0040BC10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320600, XrefRangeEnd = 320602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneTeleportStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneTeleportStart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC84 RID: 64644 RVA: 0x0040DA44 File Offset: 0x0040BC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320602, XrefRangeEnd = 320604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneTeleportEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneTeleportEnd_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC85 RID: 64645 RVA: 0x0040DA78 File Offset: 0x0040BC78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320604, XrefRangeEnd = 320606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneHappy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneHappy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC86 RID: 64646 RVA: 0x0040DAAC File Offset: 0x0040BCAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320606, XrefRangeEnd = 320608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneGrumpy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneGrumpy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC87 RID: 64647 RVA: 0x0040DAE0 File Offset: 0x0040BCE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320608, XrefRangeEnd = 320610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneSleepy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSleepy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC88 RID: 64648 RVA: 0x0040DB14 File Offset: 0x0040BD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320610, XrefRangeEnd = 320612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneOverchargedFace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneOverchargedFace_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC89 RID: 64649 RVA: 0x0040DB48 File Offset: 0x0040BD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320612, XrefRangeEnd = 320614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneLowBatteryFace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneLowBatteryFace_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC8A RID: 64650 RVA: 0x0040DB7C File Offset: 0x0040BD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320614, XrefRangeEnd = 320616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneNoWorkIdle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneNoWorkIdle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC8B RID: 64651 RVA: 0x0040DBB0 File Offset: 0x0040BDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320616, XrefRangeEnd = 320618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneBackflipFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneBackflipFlourish_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC8C RID: 64652 RVA: 0x0040DBE4 File Offset: 0x0040BDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320618, XrefRangeEnd = 320620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneSpinFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSpinFlourish_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC8D RID: 64653 RVA: 0x0040DC18 File Offset: 0x0040BE18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320620, XrefRangeEnd = 320622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneCelebrateFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneCelebrateFlourish_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC8E RID: 64654 RVA: 0x0040DC4C File Offset: 0x0040BE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320622, XrefRangeEnd = 320624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneBarrelRollFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneBarrelRollFlourish_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC8F RID: 64655 RVA: 0x0040DC80 File Offset: 0x0040BE80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320624, XrefRangeEnd = 320626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneSomersaultFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneSomersaultFlourish_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC90 RID: 64656 RVA: 0x0040DCB4 File Offset: 0x0040BEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320626, XrefRangeEnd = 320628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneVerticalFlipFlourish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr_PlayDroneVerticalFlipFlourish_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC91 RID: 64657 RVA: 0x0040DCE8 File Offset: 0x0040BEE8
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAudioController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAudioController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAudioController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC92 RID: 64658 RVA: 0x000878C4 File Offset: 0x00085AC4
		public QuantumDroneAudioController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700516F RID: 20847
		// (get) Token: 0x0600FC93 RID: 64659 RVA: 0x0040DD24 File Offset: 0x0040BF24
		// (set) Token: 0x0600FC94 RID: 64660 RVA: 0x000878CD File Offset: 0x00085ACD
		public unsafe QuantumDroneAudioController.DroneType _droneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__droneType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__droneType)) = value;
			}
		}

		// Token: 0x17005170 RID: 20848
		// (get) Token: 0x0600FC95 RID: 64661 RVA: 0x0040DD4C File Offset: 0x0040BF4C
		// (set) Token: 0x0600FC96 RID: 64662 RVA: 0x000878E8 File Offset: 0x00085AE8
		public unsafe GameObject _droneGameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__droneGameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__droneGameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005171 RID: 20849
		// (get) Token: 0x0600FC97 RID: 64663 RVA: 0x0040DD7C File Offset: 0x0040BF7C
		// (set) Token: 0x0600FC98 RID: 64664 RVA: 0x00087907 File Offset: 0x00085B07
		public unsafe ExplorerDroneAudioMetadata _explorerAudioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__explorerAudioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__explorerAudioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005172 RID: 20850
		// (get) Token: 0x0600FC99 RID: 64665 RVA: 0x0040DDAC File Offset: 0x0040BFAC
		// (set) Token: 0x0600FC9A RID: 64666 RVA: 0x00087926 File Offset: 0x00085B26
		public unsafe RanchDroneAudioMetadata _ranchDroneAudioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__ranchDroneAudioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__ranchDroneAudioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005173 RID: 20851
		// (get) Token: 0x0600FC9B RID: 64667 RVA: 0x0040DDDC File Offset: 0x0040BFDC
		// (set) Token: 0x0600FC9C RID: 64668 RVA: 0x00087945 File Offset: 0x00085B45
		public unsafe SECTR_PointSource _phasingPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__phasingPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__phasingPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005174 RID: 20852
		// (get) Token: 0x0600FC9D RID: 64669 RVA: 0x0040DE0C File Offset: 0x0040C00C
		// (set) Token: 0x0600FC9E RID: 64670 RVA: 0x00087964 File Offset: 0x00085B64
		public unsafe SECTR_PointSource _gatherPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__gatherPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__gatherPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005175 RID: 20853
		// (get) Token: 0x0600FC9F RID: 64671 RVA: 0x0040DE3C File Offset: 0x0040C03C
		// (set) Token: 0x0600FCA0 RID: 64672 RVA: 0x00087983 File Offset: 0x00085B83
		public unsafe SECTR_PointSource _gatherSecondaryPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__gatherSecondaryPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__gatherSecondaryPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005176 RID: 20854
		// (get) Token: 0x0600FCA1 RID: 64673 RVA: 0x0040DE6C File Offset: 0x0040C06C
		// (set) Token: 0x0600FCA2 RID: 64674 RVA: 0x000879A2 File Offset: 0x00085BA2
		public unsafe SECTR_PointSource _gatherMoteSpawnsPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__gatherMoteSpawnsPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__gatherMoteSpawnsPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005177 RID: 20855
		// (get) Token: 0x0600FCA3 RID: 64675 RVA: 0x0040DE9C File Offset: 0x0040C09C
		// (set) Token: 0x0600FCA4 RID: 64676 RVA: 0x000879C1 File Offset: 0x00085BC1
		public unsafe SECTR_PointSource _depositPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__depositPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__depositPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005178 RID: 20856
		// (get) Token: 0x0600FCA5 RID: 64677 RVA: 0x0040DECC File Offset: 0x0040C0CC
		// (set) Token: 0x0600FCA6 RID: 64678 RVA: 0x000879E0 File Offset: 0x00085BE0
		public unsafe SECTR_PointSource _depositSecondaryPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__depositSecondaryPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__depositSecondaryPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005179 RID: 20857
		// (get) Token: 0x0600FCA7 RID: 64679 RVA: 0x0040DEFC File Offset: 0x0040C0FC
		// (set) Token: 0x0600FCA8 RID: 64680 RVA: 0x000879FF File Offset: 0x00085BFF
		public unsafe SECTR_PointSource _depositMoteSpawnsPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__depositMoteSpawnsPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__depositMoteSpawnsPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700517A RID: 20858
		// (get) Token: 0x0600FCA9 RID: 64681 RVA: 0x0040DF2C File Offset: 0x0040C12C
		// (set) Token: 0x0600FCAA RID: 64682 RVA: 0x00087A1E File Offset: 0x00085C1E
		public unsafe SECTR_PointSource _dumpAmmoPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__dumpAmmoPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__dumpAmmoPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700517B RID: 20859
		// (get) Token: 0x0600FCAB RID: 64683 RVA: 0x0040DF5C File Offset: 0x0040C15C
		// (set) Token: 0x0600FCAC RID: 64684 RVA: 0x00087A3D File Offset: 0x00085C3D
		public unsafe SECTR_PointSource _uploadPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__uploadPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__uploadPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700517C RID: 20860
		// (get) Token: 0x0600FCAD RID: 64685 RVA: 0x0040DF8C File Offset: 0x0040C18C
		// (set) Token: 0x0600FCAE RID: 64686 RVA: 0x00087A5C File Offset: 0x00085C5C
		public unsafe SECTR_PointSource _uploadSecondaryPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__uploadSecondaryPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__uploadSecondaryPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700517D RID: 20861
		// (get) Token: 0x0600FCAF RID: 64687 RVA: 0x0040DFBC File Offset: 0x0040C1BC
		// (set) Token: 0x0600FCB0 RID: 64688 RVA: 0x00087A7B File Offset: 0x00085C7B
		public unsafe SECTR_PointSource _flourishPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__flourishPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__flourishPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700517E RID: 20862
		// (get) Token: 0x0600FCB1 RID: 64689 RVA: 0x0040DFEC File Offset: 0x0040C1EC
		// (set) Token: 0x0600FCB2 RID: 64690 RVA: 0x00087A9A File Offset: 0x00085C9A
		public unsafe SECTR_PointSource _overchargedZapPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__overchargedZapPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__overchargedZapPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700517F RID: 20863
		// (get) Token: 0x0600FCB3 RID: 64691 RVA: 0x0040E01C File Offset: 0x0040C21C
		// (set) Token: 0x0600FCB4 RID: 64692 RVA: 0x00087AB9 File Offset: 0x00085CB9
		public unsafe SECTR_PointSource _dynamicGatherPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__dynamicGatherPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__dynamicGatherPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005180 RID: 20864
		// (get) Token: 0x0600FCB5 RID: 64693 RVA: 0x0040E04C File Offset: 0x0040C24C
		// (set) Token: 0x0600FCB6 RID: 64694 RVA: 0x00087AD8 File Offset: 0x00085CD8
		public unsafe RanchDrone _ranchDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__ranchDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__ranchDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005181 RID: 20865
		// (get) Token: 0x0600FCB7 RID: 64695 RVA: 0x0040E07C File Offset: 0x0040C27C
		// (set) Token: 0x0600FCB8 RID: 64696 RVA: 0x00087AF7 File Offset: 0x00085CF7
		public unsafe ExplorerDrone _explorerDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__explorerDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDrone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__explorerDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005182 RID: 20866
		// (get) Token: 0x0600FCB9 RID: 64697 RVA: 0x0040E0AC File Offset: 0x0040C2AC
		// (set) Token: 0x0600FCBA RID: 64698 RVA: 0x00087B16 File Offset: 0x00085D16
		public unsafe QuantumDroneAudioMetadata _audioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__audioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__audioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005183 RID: 20867
		// (get) Token: 0x0600FCBB RID: 64699 RVA: 0x0040E0DC File Offset: 0x0040C2DC
		// (set) Token: 0x0600FCBC RID: 64700 RVA: 0x00087B35 File Offset: 0x00085D35
		public unsafe SECTR_PointSource _loopingPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__loopingPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__loopingPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005184 RID: 20868
		// (get) Token: 0x0600FCBD RID: 64701 RVA: 0x0040E10C File Offset: 0x0040C30C
		// (set) Token: 0x0600FCBE RID: 64702 RVA: 0x00087B54 File Offset: 0x00085D54
		public unsafe bool _isPlayingDepositAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__isPlayingDepositAudio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__isPlayingDepositAudio)) = value;
			}
		}

		// Token: 0x17005185 RID: 20869
		// (get) Token: 0x0600FCBF RID: 64703 RVA: 0x0040E134 File Offset: 0x0040C334
		// (set) Token: 0x0600FCC0 RID: 64704 RVA: 0x00087B6F File Offset: 0x00085D6F
		public unsafe bool _isPlayingGatherAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__isPlayingGatherAudio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAudioController.NativeFieldInfoPtr__isPlayingGatherAudio)) = value;
			}
		}

		// Token: 0x0400A3DB RID: 41947
		private static readonly IntPtr NativeFieldInfoPtr__droneType;

		// Token: 0x0400A3DC RID: 41948
		private static readonly IntPtr NativeFieldInfoPtr__droneGameObject;

		// Token: 0x0400A3DD RID: 41949
		private static readonly IntPtr NativeFieldInfoPtr__explorerAudioMetadata;

		// Token: 0x0400A3DE RID: 41950
		private static readonly IntPtr NativeFieldInfoPtr__ranchDroneAudioMetadata;

		// Token: 0x0400A3DF RID: 41951
		private static readonly IntPtr NativeFieldInfoPtr__phasingPointSource;

		// Token: 0x0400A3E0 RID: 41952
		private static readonly IntPtr NativeFieldInfoPtr__gatherPointSource;

		// Token: 0x0400A3E1 RID: 41953
		private static readonly IntPtr NativeFieldInfoPtr__gatherSecondaryPointSource;

		// Token: 0x0400A3E2 RID: 41954
		private static readonly IntPtr NativeFieldInfoPtr__gatherMoteSpawnsPointSource;

		// Token: 0x0400A3E3 RID: 41955
		private static readonly IntPtr NativeFieldInfoPtr__depositPointSource;

		// Token: 0x0400A3E4 RID: 41956
		private static readonly IntPtr NativeFieldInfoPtr__depositSecondaryPointSource;

		// Token: 0x0400A3E5 RID: 41957
		private static readonly IntPtr NativeFieldInfoPtr__depositMoteSpawnsPointSource;

		// Token: 0x0400A3E6 RID: 41958
		private static readonly IntPtr NativeFieldInfoPtr__dumpAmmoPointSource;

		// Token: 0x0400A3E7 RID: 41959
		private static readonly IntPtr NativeFieldInfoPtr__uploadPointSource;

		// Token: 0x0400A3E8 RID: 41960
		private static readonly IntPtr NativeFieldInfoPtr__uploadSecondaryPointSource;

		// Token: 0x0400A3E9 RID: 41961
		private static readonly IntPtr NativeFieldInfoPtr__flourishPointSource;

		// Token: 0x0400A3EA RID: 41962
		private static readonly IntPtr NativeFieldInfoPtr__overchargedZapPointSource;

		// Token: 0x0400A3EB RID: 41963
		private static readonly IntPtr NativeFieldInfoPtr__dynamicGatherPointSource;

		// Token: 0x0400A3EC RID: 41964
		private static readonly IntPtr NativeFieldInfoPtr__ranchDrone;

		// Token: 0x0400A3ED RID: 41965
		private static readonly IntPtr NativeFieldInfoPtr__explorerDrone;

		// Token: 0x0400A3EE RID: 41966
		private static readonly IntPtr NativeFieldInfoPtr__audioMetadata;

		// Token: 0x0400A3EF RID: 41967
		private static readonly IntPtr NativeFieldInfoPtr__loopingPointSource;

		// Token: 0x0400A3F0 RID: 41968
		private static readonly IntPtr NativeFieldInfoPtr__isPlayingDepositAudio;

		// Token: 0x0400A3F1 RID: 41969
		private static readonly IntPtr NativeFieldInfoPtr__isPlayingGatherAudio;

		// Token: 0x0400A3F2 RID: 41970
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A3F3 RID: 41971
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400A3F4 RID: 41972
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneAudioCue_Private_Void_SECTR_AudioCue_0;

		// Token: 0x0400A3F5 RID: 41973
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneActive_Public_Void_0;

		// Token: 0x0400A3F6 RID: 41974
		private static readonly IntPtr NativeMethodInfoPtr_StopDroneActive_Public_Void_0;

		// Token: 0x0400A3F7 RID: 41975
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneInactive_Public_Void_0;

		// Token: 0x0400A3F8 RID: 41976
		private static readonly IntPtr NativeMethodInfoPtr_StopDroneInactive_Public_Void_0;

		// Token: 0x0400A3F9 RID: 41977
		private static readonly IntPtr NativeMethodInfoPtr_PlayDronePhasing_Public_Void_0;

		// Token: 0x0400A3FA RID: 41978
		private static readonly IntPtr NativeMethodInfoPtr_StopDronePhasing_Public_Void_0;

		// Token: 0x0400A3FB RID: 41979
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneSpawn_Public_Void_0;

		// Token: 0x0400A3FC RID: 41980
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneAwaken_Public_Void_0;

		// Token: 0x0400A3FD RID: 41981
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneLanding_Public_Void_0;

		// Token: 0x0400A3FE RID: 41982
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneBadProgram_Public_Void_0;

		// Token: 0x0400A3FF RID: 41983
		private static readonly IntPtr NativeMethodInfoPtr_PlayRanchDroneDeposit_Public_Void_0;

		// Token: 0x0400A400 RID: 41984
		private static readonly IntPtr NativeMethodInfoPtr_StopRanchDroneDeposit_Public_Void_0;

		// Token: 0x0400A401 RID: 41985
		private static readonly IntPtr NativeMethodInfoPtr_PlayRanchDroneDumpAmmo_Public_Void_0;

		// Token: 0x0400A402 RID: 41986
		private static readonly IntPtr NativeMethodInfoPtr_StopRanchDroneDumpAmmo_Public_Void_0;

		// Token: 0x0400A403 RID: 41987
		private static readonly IntPtr NativeMethodInfoPtr_IsDroneDepositPlaying_Public_Boolean_0;

		// Token: 0x0400A404 RID: 41988
		private static readonly IntPtr NativeMethodInfoPtr_PlayExplorerDroneDeposit_Public_Void_0;

		// Token: 0x0400A405 RID: 41989
		private static readonly IntPtr NativeMethodInfoPtr_StopExplorerDroneDeposit_Public_Void_0;

		// Token: 0x0400A406 RID: 41990
		private static readonly IntPtr NativeMethodInfoPtr_PlayRanchDroneScan_Public_Void_0;

		// Token: 0x0400A407 RID: 41991
		private static readonly IntPtr NativeMethodInfoPtr_PlayExplorerDroneScan_Public_Void_0;

		// Token: 0x0400A408 RID: 41992
		private static readonly IntPtr NativeMethodInfoPtr_IsDroneGatherPlaying_Public_Boolean_0;

		// Token: 0x0400A409 RID: 41993
		private static readonly IntPtr NativeMethodInfoPtr_PlayExplorerDroneGatherStart_Public_Void_0;

		// Token: 0x0400A40A RID: 41994
		private static readonly IntPtr NativeMethodInfoPtr_PlayExplorerDroneGather_Public_Void_0;

		// Token: 0x0400A40B RID: 41995
		private static readonly IntPtr NativeMethodInfoPtr_PlayRanchDroneGatherStart_Public_Void_0;

		// Token: 0x0400A40C RID: 41996
		private static readonly IntPtr NativeMethodInfoPtr_PlayRanchDroneDepositStart_Public_Void_0;

		// Token: 0x0400A40D RID: 41997
		private static readonly IntPtr NativeMethodInfoPtr_PlayRanchDroneGather_Public_Void_0;

		// Token: 0x0400A40E RID: 41998
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneGather_Public_Void_SECTR_AudioCue_0;

		// Token: 0x0400A40F RID: 41999
		private static readonly IntPtr NativeMethodInfoPtr_StopRanchDroneGather_Public_Void_0;

		// Token: 0x0400A410 RID: 42000
		private static readonly IntPtr NativeMethodInfoPtr_StopExplorerDroneGather_Public_Void_0;

		// Token: 0x0400A411 RID: 42001
		private static readonly IntPtr NativeMethodInfoPtr_StopDroneGather_Public_Void_0;

		// Token: 0x0400A412 RID: 42002
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneDynamicGather_Public_Void_0;

		// Token: 0x0400A413 RID: 42003
		private static readonly IntPtr NativeMethodInfoPtr_StopDroneDynamicGather_Public_Void_0;

		// Token: 0x0400A414 RID: 42004
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneTeleportStart_Public_Void_0;

		// Token: 0x0400A415 RID: 42005
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneTeleportEnd_Public_Void_0;

		// Token: 0x0400A416 RID: 42006
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneHappy_Public_Void_0;

		// Token: 0x0400A417 RID: 42007
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneGrumpy_Public_Void_0;

		// Token: 0x0400A418 RID: 42008
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneSleepy_Public_Void_0;

		// Token: 0x0400A419 RID: 42009
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneOverchargedFace_Public_Void_0;

		// Token: 0x0400A41A RID: 42010
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneLowBatteryFace_Public_Void_0;

		// Token: 0x0400A41B RID: 42011
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneNoWorkIdle_Public_Void_0;

		// Token: 0x0400A41C RID: 42012
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneBackflipFlourish_Public_Void_0;

		// Token: 0x0400A41D RID: 42013
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneSpinFlourish_Public_Void_0;

		// Token: 0x0400A41E RID: 42014
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneCelebrateFlourish_Public_Void_0;

		// Token: 0x0400A41F RID: 42015
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneBarrelRollFlourish_Public_Void_0;

		// Token: 0x0400A420 RID: 42016
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneSomersaultFlourish_Public_Void_0;

		// Token: 0x0400A421 RID: 42017
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneVerticalFlipFlourish_Public_Void_0;

		// Token: 0x0400A422 RID: 42018
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020017A3 RID: 6051
		[OriginalName("Assembly-CSharp.dll", "", "DroneType")]
		[Serializable]
		public enum DroneType
		{
			// Token: 0x0401052C RID: 66860
			RANCH,
			// Token: 0x0401052D RID: 66861
			EXPLORER,
			// Token: 0x0401052E RID: 66862
			DESPAWN_RANCH,
			// Token: 0x0401052F RID: 66863
			DESPAWN_EXPLORER
		}
	}
}
