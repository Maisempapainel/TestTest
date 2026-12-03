using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.ResearchDrone
{
	// Token: 0x0200046D RID: 1133
	public class ResearchDroneSfxController : MonoBehaviour
	{
		// Token: 0x0600620D RID: 25101 RVA: 0x00215A90 File Offset: 0x00213C90
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneSfxController()
		{
			Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResearchDrone", "ResearchDroneSfxController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr);
			ResearchDroneSfxController.NativeFieldInfoPtr__researchDroneController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_researchDroneController");
			ResearchDroneSfxController.NativeFieldInfoPtr__sleepingCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_sleepingCue");
			ResearchDroneSfxController.NativeFieldInfoPtr__wakingCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_wakingCue");
			ResearchDroneSfxController.NativeFieldInfoPtr__awakeActionCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_awakeActionCue");
			ResearchDroneSfxController.NativeFieldInfoPtr__loopSleeping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_loopSleeping");
			ResearchDroneSfxController.NativeFieldInfoPtr__loopWaking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_loopWaking");
			ResearchDroneSfxController.NativeFieldInfoPtr__loopActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_loopActivated");
			ResearchDroneSfxController.NativeFieldInfoPtr__audioPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, "_audioPlayer");
			ResearchDroneSfxController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, 100675910);
			ResearchDroneSfxController.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, 100675911);
			ResearchDroneSfxController.NativeMethodInfoPtr_OnDroneStateChanged_Private_Void_DroneState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, 100675912);
			ResearchDroneSfxController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr, 100675913);
		}

		// Token: 0x0600620E RID: 25102 RVA: 0x00215BB0 File Offset: 0x00213DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143736, XrefRangeEnd = 143743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneSfxController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600620F RID: 25103 RVA: 0x00215BE4 File Offset: 0x00213DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143743, XrefRangeEnd = 143752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneSfxController.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006210 RID: 25104 RVA: 0x00215C18 File Offset: 0x00213E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143761, RefRangeEnd = 143762, XrefRangeStart = 143752, XrefRangeEnd = 143761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDroneStateChanged(ResearchDroneController.DroneState droneState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref droneState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneSfxController.NativeMethodInfoPtr_OnDroneStateChanged_Private_Void_DroneState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006211 RID: 25105 RVA: 0x00215C58 File Offset: 0x00213E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143762, XrefRangeEnd = 143763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneSfxController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneSfxController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneSfxController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006212 RID: 25106 RVA: 0x00035624 File Offset: 0x00033824
		public ResearchDroneSfxController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F87 RID: 8071
		// (get) Token: 0x06006213 RID: 25107 RVA: 0x00215C94 File Offset: 0x00213E94
		// (set) Token: 0x06006214 RID: 25108 RVA: 0x0003562D File Offset: 0x0003382D
		public unsafe ResearchDroneController _researchDroneController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__researchDroneController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__researchDroneController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F88 RID: 8072
		// (get) Token: 0x06006215 RID: 25109 RVA: 0x00215CC4 File Offset: 0x00213EC4
		// (set) Token: 0x06006216 RID: 25110 RVA: 0x0003564C File Offset: 0x0003384C
		public unsafe AudioClipDefinition _sleepingCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__sleepingCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClipDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__sleepingCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F89 RID: 8073
		// (get) Token: 0x06006217 RID: 25111 RVA: 0x00215CF4 File Offset: 0x00213EF4
		// (set) Token: 0x06006218 RID: 25112 RVA: 0x0003566B File Offset: 0x0003386B
		public unsafe AudioClipDefinition _wakingCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__wakingCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClipDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__wakingCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x06006219 RID: 25113 RVA: 0x00215D24 File Offset: 0x00213F24
		// (set) Token: 0x0600621A RID: 25114 RVA: 0x0003568A File Offset: 0x0003388A
		public unsafe AudioClipDefinition _awakeActionCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__awakeActionCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClipDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__awakeActionCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x0600621B RID: 25115 RVA: 0x00215D54 File Offset: 0x00213F54
		// (set) Token: 0x0600621C RID: 25116 RVA: 0x000356A9 File Offset: 0x000338A9
		public unsafe bool _loopSleeping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__loopSleeping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__loopSleeping)) = value;
			}
		}

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x0600621D RID: 25117 RVA: 0x00215D7C File Offset: 0x00213F7C
		// (set) Token: 0x0600621E RID: 25118 RVA: 0x000356C4 File Offset: 0x000338C4
		public unsafe bool _loopWaking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__loopWaking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__loopWaking)) = value;
			}
		}

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x0600621F RID: 25119 RVA: 0x00215DA4 File Offset: 0x00213FA4
		// (set) Token: 0x06006220 RID: 25120 RVA: 0x000356DF File Offset: 0x000338DF
		public unsafe bool _loopActivated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__loopActivated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__loopActivated)) = value;
			}
		}

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x06006221 RID: 25121 RVA: 0x00215DCC File Offset: 0x00213FCC
		// (set) Token: 0x06006222 RID: 25122 RVA: 0x000356FA File Offset: 0x000338FA
		public unsafe IAudioPlayer _audioPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__audioPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneSfxController.NativeFieldInfoPtr__audioPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FFE RID: 16382
		private static readonly IntPtr NativeFieldInfoPtr__researchDroneController;

		// Token: 0x04003FFF RID: 16383
		private static readonly IntPtr NativeFieldInfoPtr__sleepingCue;

		// Token: 0x04004000 RID: 16384
		private static readonly IntPtr NativeFieldInfoPtr__wakingCue;

		// Token: 0x04004001 RID: 16385
		private static readonly IntPtr NativeFieldInfoPtr__awakeActionCue;

		// Token: 0x04004002 RID: 16386
		private static readonly IntPtr NativeFieldInfoPtr__loopSleeping;

		// Token: 0x04004003 RID: 16387
		private static readonly IntPtr NativeFieldInfoPtr__loopWaking;

		// Token: 0x04004004 RID: 16388
		private static readonly IntPtr NativeFieldInfoPtr__loopActivated;

		// Token: 0x04004005 RID: 16389
		private static readonly IntPtr NativeFieldInfoPtr__audioPlayer;

		// Token: 0x04004006 RID: 16390
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04004007 RID: 16391
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04004008 RID: 16392
		private static readonly IntPtr NativeMethodInfoPtr_OnDroneStateChanged_Private_Void_DroneState_0;

		// Token: 0x04004009 RID: 16393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
