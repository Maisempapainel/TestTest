using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF0 RID: 3056
	public class DroneStationAudioController : MonoBehaviour
	{
		// Token: 0x0600F92C RID: 63788 RVA: 0x00402A00 File Offset: 0x00400C00
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationAudioController()
		{
			Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationAudioController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr);
			DroneStationAudioController.NativeFieldInfoPtr__droneStationAudioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, "_droneStationAudioMetadata");
			DroneStationAudioController.NativeFieldInfoPtr__idleAudioPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, "_idleAudioPointSource");
			DroneStationAudioController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, 100693922);
			DroneStationAudioController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, 100693923);
			DroneStationAudioController.NativeMethodInfoPtr_PlayDroneStationLandingAudio_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, 100693924);
			DroneStationAudioController.NativeMethodInfoPtr_PlayDroneStationLeavingAudio_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, 100693925);
			DroneStationAudioController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr, 100693926);
		}

		// Token: 0x0600F92D RID: 63789 RVA: 0x00402ABC File Offset: 0x00400CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317608, XrefRangeEnd = 317615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F92E RID: 63790 RVA: 0x00402AF0 File Offset: 0x00400CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317615, XrefRangeEnd = 317617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F92F RID: 63791 RVA: 0x00402B24 File Offset: 0x00400D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317617, XrefRangeEnd = 317620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneStationLandingAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioController.NativeMethodInfoPtr_PlayDroneStationLandingAudio_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F930 RID: 63792 RVA: 0x00402B58 File Offset: 0x00400D58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317620, XrefRangeEnd = 317623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayDroneStationLeavingAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioController.NativeMethodInfoPtr_PlayDroneStationLeavingAudio_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F931 RID: 63793 RVA: 0x00402B8C File Offset: 0x00400D8C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationAudioController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationAudioController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAudioController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F932 RID: 63794 RVA: 0x00085CB7 File Offset: 0x00083EB7
		public DroneStationAudioController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700503C RID: 20540
		// (get) Token: 0x0600F933 RID: 63795 RVA: 0x00402BC8 File Offset: 0x00400DC8
		// (set) Token: 0x0600F934 RID: 63796 RVA: 0x00085CC0 File Offset: 0x00083EC0
		public unsafe DroneStationAudioMetadata _droneStationAudioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioController.NativeFieldInfoPtr__droneStationAudioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStationAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioController.NativeFieldInfoPtr__droneStationAudioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700503D RID: 20541
		// (get) Token: 0x0600F935 RID: 63797 RVA: 0x00402BF8 File Offset: 0x00400DF8
		// (set) Token: 0x0600F936 RID: 63798 RVA: 0x00085CDF File Offset: 0x00083EDF
		public unsafe SECTR_PointSource _idleAudioPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioController.NativeFieldInfoPtr__idleAudioPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAudioController.NativeFieldInfoPtr__idleAudioPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A1BD RID: 41405
		private static readonly IntPtr NativeFieldInfoPtr__droneStationAudioMetadata;

		// Token: 0x0400A1BE RID: 41406
		private static readonly IntPtr NativeFieldInfoPtr__idleAudioPointSource;

		// Token: 0x0400A1BF RID: 41407
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A1C0 RID: 41408
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400A1C1 RID: 41409
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneStationLandingAudio_Public_Void_0;

		// Token: 0x0400A1C2 RID: 41410
		private static readonly IntPtr NativeMethodInfoPtr_PlayDroneStationLeavingAudio_Public_Void_0;

		// Token: 0x0400A1C3 RID: 41411
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
