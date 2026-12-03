using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200007D RID: 125
	public class GadgetMusicPlayer : SRBehaviour
	{
		// Token: 0x06000ABC RID: 2748 RVA: 0x001015EC File Offset: 0x000FF7EC
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetMusicPlayer()
		{
			Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetMusicPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr);
			GadgetMusicPlayer.NativeFieldInfoPtr_gadgetMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "gadgetMusic");
			GadgetMusicPlayer.NativeFieldInfoPtr_onInteractCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "onInteractCue");
			GadgetMusicPlayer.NativeFieldInfoPtr_timeBetweenActivations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "timeBetweenActivations");
			GadgetMusicPlayer.NativeFieldInfoPtr__gadgetAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_gadgetAnimator");
			GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_gadgetActiveFX");
			GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_gadgetActiveAudio");
			GadgetMusicPlayer.NativeFieldInfoPtr_musicController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "musicController");
			GadgetMusicPlayer.NativeFieldInfoPtr_gadgetDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "gadgetDirector");
			GadgetMusicPlayer.NativeFieldInfoPtr_gadgetMusicInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "gadgetMusicInstance");
			GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveAudioInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_gadgetActiveAudioInstance");
			GadgetMusicPlayer.NativeFieldInfoPtr_nextAllowedActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "nextAllowedActivationTime");
			GadgetMusicPlayer.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_animator");
			GadgetMusicPlayer.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_gadget");
			GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, "_gadgetActive");
			GadgetMusicPlayer.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664629);
			GadgetMusicPlayer.NativeMethodInfoPtr_OnInteract_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664630);
			GadgetMusicPlayer.NativeMethodInfoPtr_OnStopPlaying_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664631);
			GadgetMusicPlayer.NativeMethodInfoPtr_CanInteract_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664632);
			GadgetMusicPlayer.NativeMethodInfoPtr_ShowDeactivatePrompt_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664633);
			GadgetMusicPlayer.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664634);
			GadgetMusicPlayer.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664635);
			GadgetMusicPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr, 100664636);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x001017D4 File Offset: 0x000FF9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43479, XrefRangeEnd = 43503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00101808 File Offset: 0x000FFA08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43503, XrefRangeEnd = 43567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnInteract()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_OnInteract_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0010183C File Offset: 0x000FFA3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 43585, RefRangeEnd = 43588, XrefRangeStart = 43567, XrefRangeEnd = 43585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnStopPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_OnStopPlaying_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00101870 File Offset: 0x000FFA70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43588, XrefRangeEnd = 43593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanInteract()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_CanInteract_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x001018AC File Offset: 0x000FFAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43593, XrefRangeEnd = 43598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ShowDeactivatePrompt()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_ShowDeactivatePrompt_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x001018E8 File Offset: 0x000FFAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43598, XrefRangeEnd = 43620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0010191C File Offset: 0x000FFB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43620, XrefRangeEnd = 43623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00101950 File Offset: 0x000FFB50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43623, XrefRangeEnd = 43624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetMusicPlayer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetMusicPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetMusicPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x000072BF File Offset: 0x000054BF
		public GadgetMusicPlayer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0010198C File Offset: 0x000FFB8C
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x000072C8 File Offset: 0x000054C8
		public unsafe MusicDefinition gadgetMusic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_gadgetMusic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MusicDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_gadgetMusic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x001019BC File Offset: 0x000FFBBC
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x000072E7 File Offset: 0x000054E7
		public unsafe SECTR_AudioCue onInteractCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_onInteractCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_onInteractCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x001019EC File Offset: 0x000FFBEC
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x00007306 File Offset: 0x00005506
		public unsafe float timeBetweenActivations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_timeBetweenActivations);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_timeBetweenActivations)) = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00101A14 File Offset: 0x000FFC14
		// (set) Token: 0x06000ACD RID: 2765 RVA: 0x00007321 File Offset: 0x00005521
		public unsafe Animator _gadgetAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00101A44 File Offset: 0x000FFC44
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x00007340 File Offset: 0x00005540
		public unsafe GameObject _gadgetActiveFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00101A74 File Offset: 0x000FFC74
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x0000735F File Offset: 0x0000555F
		public unsafe SECTR_AudioCue _gadgetActiveAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveAudio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveAudio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00101AA4 File Offset: 0x000FFCA4
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x0000737E File Offset: 0x0000557E
		public unsafe MusicController musicController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_musicController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MusicController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_musicController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00101AD4 File Offset: 0x000FFCD4
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x0000739D File Offset: 0x0000559D
		public unsafe GadgetDirector gadgetDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_gadgetDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_gadgetDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00101B04 File Offset: 0x000FFD04
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x000073BC File Offset: 0x000055BC
		public unsafe IMusicInstance gadgetMusicInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_gadgetMusicInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMusicInstance>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_gadgetMusicInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00101B34 File Offset: 0x000FFD34
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x000073DB File Offset: 0x000055DB
		public Nullable<SECTR_AudioCueInstance> _gadgetActiveAudioInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveAudioInstance);
				return new Nullable<SECTR_AudioCueInstance>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<SECTR_AudioCueInstance>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActiveAudioInstance), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<SECTR_AudioCueInstance>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00101B64 File Offset: 0x000FFD64
		// (set) Token: 0x06000ADB RID: 2779 RVA: 0x00007409 File Offset: 0x00005609
		public unsafe double nextAllowedActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_nextAllowedActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr_nextAllowedActivationTime)) = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00101B8C File Offset: 0x000FFD8C
		// (set) Token: 0x06000ADD RID: 2781 RVA: 0x00007424 File Offset: 0x00005624
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00101BBC File Offset: 0x000FFDBC
		// (set) Token: 0x06000ADF RID: 2783 RVA: 0x00007443 File Offset: 0x00005643
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetMusicPlayer.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00101BEC File Offset: 0x000FFDEC
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x00007462 File Offset: 0x00005662
		public unsafe static int _gadgetActive
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActive, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetMusicPlayer.NativeFieldInfoPtr__gadgetActive, (void*)(&value));
			}
		}

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeFieldInfoPtr_gadgetMusic;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeFieldInfoPtr_onInteractCue;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeFieldInfoPtr_timeBetweenActivations;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeFieldInfoPtr__gadgetAnimator;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeFieldInfoPtr__gadgetActiveFX;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeFieldInfoPtr__gadgetActiveAudio;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeFieldInfoPtr_musicController;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeFieldInfoPtr_gadgetDirector;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeFieldInfoPtr_gadgetMusicInstance;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeFieldInfoPtr__gadgetActiveAudioInstance;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeFieldInfoPtr_nextAllowedActivationTime;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeFieldInfoPtr__gadgetActive;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr_OnInteract_Public_Virtual_Final_New_Void_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr_OnStopPlaying_Public_Void_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr_CanInteract_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr_ShowDeactivatePrompt_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
