using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BFF RID: 3071
	public class ExplorerDroneAudioMetadata : QuantumDroneAudioMetadata
	{
		// Token: 0x0600FA6D RID: 64109 RVA: 0x00406544 File Offset: 0x00404744
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneAudioMetadata()
		{
			Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ExplorerDroneAudioMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr);
			ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherStartAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, "_explorerDroneGatherStartAudioCue");
			ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, "_explorerDroneGatherAudioCue");
			ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherMoteSpawnsAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, "_explorerDroneGatherMoteSpawnsAudioCue");
			ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneScanAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, "_explorerDroneScanAudioCue");
			ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneDepositAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, "_explorerDroneDepositAudioCue");
			ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneDepositSecondaryAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, "_explorerDroneDepositSecondaryAudioCue");
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneGatherStartAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694021);
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneGatherAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694022);
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneGatherMoteSpawnsAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694023);
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneScanAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694024);
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneDepositAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694025);
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneDepositSecondaryAudioCue_Public_get_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694026);
			ExplorerDroneAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr, 100694027);
		}

		// Token: 0x170050BD RID: 20669
		// (get) Token: 0x0600FA6E RID: 64110 RVA: 0x00406678 File Offset: 0x00404878
		public unsafe SECTR_AudioCue ExplorerDroneGatherStartAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneGatherStartAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170050BE RID: 20670
		// (get) Token: 0x0600FA6F RID: 64111 RVA: 0x004066B8 File Offset: 0x004048B8
		public unsafe SECTR_AudioCue ExplorerDroneGatherAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneGatherAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170050BF RID: 20671
		// (get) Token: 0x0600FA70 RID: 64112 RVA: 0x004066F8 File Offset: 0x004048F8
		public unsafe SECTR_AudioCue ExplorerDroneGatherMoteSpawnsAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneGatherMoteSpawnsAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170050C0 RID: 20672
		// (get) Token: 0x0600FA71 RID: 64113 RVA: 0x00406738 File Offset: 0x00404938
		public unsafe SECTR_AudioCue ExplorerDroneScanAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneScanAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170050C1 RID: 20673
		// (get) Token: 0x0600FA72 RID: 64114 RVA: 0x00406778 File Offset: 0x00404978
		public unsafe SECTR_AudioCue ExplorerDroneDepositAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneDepositAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x170050C2 RID: 20674
		// (get) Token: 0x0600FA73 RID: 64115 RVA: 0x004067B8 File Offset: 0x004049B8
		public unsafe SECTR_AudioCue ExplorerDroneDepositSecondaryAudioCue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr_get_ExplorerDroneDepositSecondaryAudioCue_Public_get_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
			}
		}

		// Token: 0x0600FA74 RID: 64116 RVA: 0x004067F8 File Offset: 0x004049F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 318330, RefRangeEnd = 318331, XrefRangeStart = 318325, XrefRangeEnd = 318330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneAudioMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneAudioMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneAudioMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA75 RID: 64117 RVA: 0x000868F9 File Offset: 0x00084AF9
		public ExplorerDroneAudioMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170050B7 RID: 20663
		// (get) Token: 0x0600FA76 RID: 64118 RVA: 0x00406834 File Offset: 0x00404A34
		// (set) Token: 0x0600FA77 RID: 64119 RVA: 0x00086902 File Offset: 0x00084B02
		public unsafe SECTR_AudioCue _explorerDroneGatherStartAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherStartAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherStartAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050B8 RID: 20664
		// (get) Token: 0x0600FA78 RID: 64120 RVA: 0x00406864 File Offset: 0x00404A64
		// (set) Token: 0x0600FA79 RID: 64121 RVA: 0x00086921 File Offset: 0x00084B21
		public unsafe SECTR_AudioCue _explorerDroneGatherAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050B9 RID: 20665
		// (get) Token: 0x0600FA7A RID: 64122 RVA: 0x00406894 File Offset: 0x00404A94
		// (set) Token: 0x0600FA7B RID: 64123 RVA: 0x00086940 File Offset: 0x00084B40
		public unsafe SECTR_AudioCue _explorerDroneGatherMoteSpawnsAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherMoteSpawnsAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneGatherMoteSpawnsAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050BA RID: 20666
		// (get) Token: 0x0600FA7C RID: 64124 RVA: 0x004068C4 File Offset: 0x00404AC4
		// (set) Token: 0x0600FA7D RID: 64125 RVA: 0x0008695F File Offset: 0x00084B5F
		public unsafe SECTR_AudioCue _explorerDroneScanAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneScanAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneScanAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050BB RID: 20667
		// (get) Token: 0x0600FA7E RID: 64126 RVA: 0x004068F4 File Offset: 0x00404AF4
		// (set) Token: 0x0600FA7F RID: 64127 RVA: 0x0008697E File Offset: 0x00084B7E
		public unsafe SECTR_AudioCue _explorerDroneDepositAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneDepositAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneDepositAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170050BC RID: 20668
		// (get) Token: 0x0600FA80 RID: 64128 RVA: 0x00406924 File Offset: 0x00404B24
		// (set) Token: 0x0600FA81 RID: 64129 RVA: 0x0008699D File Offset: 0x00084B9D
		public unsafe SECTR_AudioCue _explorerDroneDepositSecondaryAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneDepositSecondaryAudioCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneAudioMetadata.NativeFieldInfoPtr__explorerDroneDepositSecondaryAudioCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A29E RID: 41630
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneGatherStartAudioCue;

		// Token: 0x0400A29F RID: 41631
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneGatherAudioCue;

		// Token: 0x0400A2A0 RID: 41632
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneGatherMoteSpawnsAudioCue;

		// Token: 0x0400A2A1 RID: 41633
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneScanAudioCue;

		// Token: 0x0400A2A2 RID: 41634
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneDepositAudioCue;

		// Token: 0x0400A2A3 RID: 41635
		private static readonly IntPtr NativeFieldInfoPtr__explorerDroneDepositSecondaryAudioCue;

		// Token: 0x0400A2A4 RID: 41636
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneGatherStartAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A2A5 RID: 41637
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneGatherAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A2A6 RID: 41638
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneGatherMoteSpawnsAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A2A7 RID: 41639
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneScanAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A2A8 RID: 41640
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneDepositAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A2A9 RID: 41641
		private static readonly IntPtr NativeMethodInfoPtr_get_ExplorerDroneDepositSecondaryAudioCue_Public_get_SECTR_AudioCue_0;

		// Token: 0x0400A2AA RID: 41642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
