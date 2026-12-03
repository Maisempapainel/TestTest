using System;
using Il2CppDG.Tweening;
using Il2CppDG.Tweening.Core;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Player.CharacterController;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Il2Cpp
{
	// Token: 0x0200007B RID: 123
	public class GadgetDashPad : SRBehaviour
	{
		// Token: 0x06000A90 RID: 2704 RVA: 0x00100EA4 File Offset: 0x000FF0A4
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetDashPad()
		{
			Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetDashPad");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr);
			GadgetDashPad.NativeFieldInfoPtr_onActivationFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "onActivationFX");
			GadgetDashPad.NativeFieldInfoPtr_activationDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "activationDuration");
			GadgetDashPad.NativeFieldInfoPtr_hudFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "hudFX");
			GadgetDashPad.NativeFieldInfoPtr_timeDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "timeDirector");
			GadgetDashPad.NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "player");
			GadgetDashPad.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "_gadget");
			GadgetDashPad.NativeFieldInfoPtr_playerController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "playerController");
			GadgetDashPad.NativeFieldInfoPtr_COOLDOWN_DURATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "COOLDOWN_DURATION");
			GadgetDashPad.NativeFieldInfoPtr_activationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "activationTime");
			GadgetDashPad.NativeFieldInfoPtr_hasActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "hasActivated");
			GadgetDashPad.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, 100664595);
			GadgetDashPad.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, 100664596);
			GadgetDashPad.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, 100664597);
			GadgetDashPad.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, 100664598);
			GadgetDashPad.NativeMethodInfoPtr_DoExitDashpad_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, 100664599);
			GadgetDashPad.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, 100664600);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00101014 File Offset: 0x000FF214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43291, XrefRangeEnd = 43312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00101048 File Offset: 0x000FF248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43312, XrefRangeEnd = 43313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0010107C File Offset: 0x000FF27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43313, XrefRangeEnd = 43345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x001010C0 File Offset: 0x000FF2C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43345, XrefRangeEnd = 43360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00101104 File Offset: 0x000FF304
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 43381, RefRangeEnd = 43383, XrefRangeStart = 43360, XrefRangeEnd = 43381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoExitDashpad()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.NativeMethodInfoPtr_DoExitDashpad_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00101138 File Offset: 0x000FF338
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDashPad() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00007101 File Offset: 0x00005301
		public GadgetDashPad(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00101174 File Offset: 0x000FF374
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0000710A File Offset: 0x0000530A
		public unsafe GameObject onActivationFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_onActivationFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_onActivationFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x001011A4 File Offset: 0x000FF3A4
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00007129 File Offset: 0x00005329
		public unsafe float activationDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_activationDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_activationDuration)) = value;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x001011CC File Offset: 0x000FF3CC
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00007144 File Offset: 0x00005344
		public unsafe GadgetDashPad.HudFX hudFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_hudFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDashPad.HudFX>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_hudFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x001011FC File Offset: 0x000FF3FC
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x00007163 File Offset: 0x00005363
		public unsafe TimeDirector timeDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_timeDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_timeDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0010122C File Offset: 0x000FF42C
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00007182 File Offset: 0x00005382
		public unsafe PlayerModel player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0010125C File Offset: 0x000FF45C
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x000071A1 File Offset: 0x000053A1
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0010128C File Offset: 0x000FF48C
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x000071C0 File Offset: 0x000053C0
		public unsafe SRCharacterController playerController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_playerController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRCharacterController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_playerController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x001012BC File Offset: 0x000FF4BC
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x000071DF File Offset: 0x000053DF
		public unsafe static float COOLDOWN_DURATION
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.NativeFieldInfoPtr_COOLDOWN_DURATION, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.NativeFieldInfoPtr_COOLDOWN_DURATION, (void*)(&value));
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x001012D8 File Offset: 0x000FF4D8
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x000071ED File Offset: 0x000053ED
		public unsafe float activationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_activationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_activationTime)) = value;
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00101300 File Offset: 0x000FF500
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x00007208 File Offset: 0x00005408
		public unsafe bool hasActivated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_hasActivated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.NativeFieldInfoPtr_hasActivated)) = value;
			}
		}

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeFieldInfoPtr_onActivationFX;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeFieldInfoPtr_activationDuration;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeFieldInfoPtr_hudFX;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeFieldInfoPtr_timeDirector;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeFieldInfoPtr_player;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeFieldInfoPtr_playerController;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeFieldInfoPtr_COOLDOWN_DURATION;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeFieldInfoPtr_activationTime;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeFieldInfoPtr_hasActivated;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040006D6 RID: 1750
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x040006D7 RID: 1751
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x040006D8 RID: 1752
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0;

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeMethodInfoPtr_DoExitDashpad_Private_Void_0;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F43 RID: 3907
		[Serializable]
		public class HudFX : Il2CppSystem.Object
		{
			// Token: 0x06013F58 RID: 81752 RVA: 0x004E2824 File Offset: 0x004E0A24
			// Note: this type is marked as 'beforefieldinit'.
			static HudFX()
			{
				Il2CppClassPointerStore<GadgetDashPad.HudFX>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "HudFX");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDashPad.HudFX>.NativeClassPtr);
				GadgetDashPad.HudFX.NativeFieldInfoPtr_onActiveSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.HudFX>.NativeClassPtr, "onActiveSFX");
				GadgetDashPad.HudFX.NativeFieldInfoPtr_onDeactivatedSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.HudFX>.NativeClassPtr, "onDeactivatedSFX");
				GadgetDashPad.HudFX.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.HudFX>.NativeClassPtr, 100664601);
			}

			// Token: 0x06013F59 RID: 81753 RVA: 0x004E288C File Offset: 0x004E0A8C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HudFX() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDashPad.HudFX>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.HudFX.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F5A RID: 81754 RVA: 0x000ABDA1 File Offset: 0x000A9FA1
			public HudFX(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006744 RID: 26436
			// (get) Token: 0x06013F5B RID: 81755 RVA: 0x004E28C8 File Offset: 0x004E0AC8
			// (set) Token: 0x06013F5C RID: 81756 RVA: 0x000ABDAA File Offset: 0x000A9FAA
			public unsafe SECTR_AudioCue onActiveSFX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.HudFX.NativeFieldInfoPtr_onActiveSFX);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.HudFX.NativeFieldInfoPtr_onActiveSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006745 RID: 26437
			// (get) Token: 0x06013F5D RID: 81757 RVA: 0x004E28F8 File Offset: 0x004E0AF8
			// (set) Token: 0x06013F5E RID: 81758 RVA: 0x000ABDC9 File Offset: 0x000A9FC9
			public unsafe SECTR_AudioCue onDeactivatedSFX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.HudFX.NativeFieldInfoPtr_onDeactivatedSFX);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.HudFX.NativeFieldInfoPtr_onDeactivatedSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE49 RID: 52809
			private static readonly IntPtr NativeFieldInfoPtr_onActiveSFX;

			// Token: 0x0400CE4A RID: 52810
			private static readonly IntPtr NativeFieldInfoPtr_onDeactivatedSFX;

			// Token: 0x0400CE4B RID: 52811
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000F44 RID: 3908
		public class FXHelper : SRSingleton<GadgetDashPad.FXHelper>
		{
			// Token: 0x06013F5F RID: 81759 RVA: 0x004E2928 File Offset: 0x004E0B28
			// Note: this type is marked as 'beforefieldinit'.
			static FXHelper()
			{
				Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDashPad>.NativeClassPtr, "FXHelper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr);
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_FX_FADE_TIME_IN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "FX_FADE_TIME_IN");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_FX_FADE_TIME_OUT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "FX_FADE_TIME_OUT");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_overlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "overlay");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_meter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "meter");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_alpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "alpha");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_onActiveSFXInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "onActiveSFXInstance");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_onDeactivatedSFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "onDeactivatedSFX");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_tween = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "tween");
				GadgetDashPad.FXHelper.NativeFieldInfoPtr_image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "image");
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnRunEnergyDepletionTimeChanged_Public_Static_Void_HudFX_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664602);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnRunEnergyDepletionTimeChanged_Coroutine_Private_Static_IEnumerator_HudFX_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664603);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_InitializeForPlayInEditor_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664604);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664605);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664606);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_SetFXAlpha_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664607);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnFadeOutStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664608);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr_GetColor_Private_Static_Color_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664609);
				GadgetDashPad.FXHelper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, 100664610);
			}

			// Token: 0x06013F60 RID: 81760 RVA: 0x004E2ABC File Offset: 0x004E0CBC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 43219, RefRangeEnd = 43221, XrefRangeStart = 43209, XrefRangeEnd = 43219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void OnRunEnergyDepletionTimeChanged(GadgetDashPad.HudFX args)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnRunEnergyDepletionTimeChanged_Public_Static_Void_HudFX_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F61 RID: 81761 RVA: 0x004E2AF4 File Offset: 0x004E0CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43221, XrefRangeEnd = 43226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IEnumerator OnRunEnergyDepletionTimeChanged_Coroutine(GadgetDashPad.HudFX args)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnRunEnergyDepletionTimeChanged_Coroutine_Private_Static_IEnumerator_HudFX_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06013F62 RID: 81762 RVA: 0x004E2B38 File Offset: 0x004E0D38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43226, XrefRangeEnd = 43229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void InitializeForPlayInEditor()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr_InitializeForPlayInEditor_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F63 RID: 81763 RVA: 0x004E2B60 File Offset: 0x004E0D60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43229, XrefRangeEnd = 43240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Awake()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetDashPad.FXHelper.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F64 RID: 81764 RVA: 0x004E2B9C File Offset: 0x004E0D9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43240, XrefRangeEnd = 43258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnDestroy()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F65 RID: 81765 RVA: 0x004E2BD8 File Offset: 0x004E0DD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43258, XrefRangeEnd = 43266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetFXAlpha(float alpha)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref alpha;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr_SetFXAlpha_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F66 RID: 81766 RVA: 0x004E2C18 File Offset: 0x004E0E18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43266, XrefRangeEnd = 43275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnFadeOutStart()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr_OnFadeOutStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F67 RID: 81767 RVA: 0x004E2C4C File Offset: 0x004E0E4C
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 43275, RefRangeEnd = 43288, XrefRangeStart = 43275, XrefRangeEnd = 43275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Color GetColor(Color color, float alpha)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref color;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alpha;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr_GetColor_Private_Static_Color_Color_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06013F68 RID: 81768 RVA: 0x004E2C98 File Offset: 0x004E0E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43288, XrefRangeEnd = 43291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FXHelper() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F69 RID: 81769 RVA: 0x000ABDE8 File Offset: 0x000A9FE8
			public FXHelper(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006746 RID: 26438
			// (get) Token: 0x06013F6A RID: 81770 RVA: 0x004E2CD4 File Offset: 0x004E0ED4
			// (set) Token: 0x06013F6B RID: 81771 RVA: 0x000ABDF1 File Offset: 0x000A9FF1
			public unsafe static float FX_FADE_TIME_IN
			{
				get
				{
					float result;
					IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.FXHelper.NativeFieldInfoPtr_FX_FADE_TIME_IN, (void*)(&result));
					return result;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.FXHelper.NativeFieldInfoPtr_FX_FADE_TIME_IN, (void*)(&value));
				}
			}

			// Token: 0x17006747 RID: 26439
			// (get) Token: 0x06013F6C RID: 81772 RVA: 0x004E2CF0 File Offset: 0x004E0EF0
			// (set) Token: 0x06013F6D RID: 81773 RVA: 0x000ABDFF File Offset: 0x000A9FFF
			public unsafe static float FX_FADE_TIME_OUT
			{
				get
				{
					float result;
					IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.FXHelper.NativeFieldInfoPtr_FX_FADE_TIME_OUT, (void*)(&result));
					return result;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.FXHelper.NativeFieldInfoPtr_FX_FADE_TIME_OUT, (void*)(&value));
				}
			}

			// Token: 0x17006748 RID: 26440
			// (get) Token: 0x06013F6E RID: 81774 RVA: 0x004E2D0C File Offset: 0x004E0F0C
			// (set) Token: 0x06013F6F RID: 81775 RVA: 0x000ABE0D File Offset: 0x000AA00D
			public unsafe GameObject overlay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_overlay);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_overlay), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006749 RID: 26441
			// (get) Token: 0x06013F70 RID: 81776 RVA: 0x004E2D3C File Offset: 0x004E0F3C
			// (set) Token: 0x06013F71 RID: 81777 RVA: 0x000ABE2C File Offset: 0x000AA02C
			public unsafe GameObject meter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_meter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_meter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700674A RID: 26442
			// (get) Token: 0x06013F72 RID: 81778 RVA: 0x004E2D6C File Offset: 0x004E0F6C
			// (set) Token: 0x06013F73 RID: 81779 RVA: 0x000ABE4B File Offset: 0x000AA04B
			public unsafe float alpha
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_alpha);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_alpha)) = value;
				}
			}

			// Token: 0x1700674B RID: 26443
			// (get) Token: 0x06013F74 RID: 81780 RVA: 0x004E2D94 File Offset: 0x004E0F94
			// (set) Token: 0x06013F75 RID: 81781 RVA: 0x000ABE66 File Offset: 0x000AA066
			public SECTR_AudioCueInstance onActiveSFXInstance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_onActiveSFXInstance);
					return new SECTR_AudioCueInstance(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SECTR_AudioCueInstance>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_onActiveSFXInstance), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<SECTR_AudioCueInstance>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700674C RID: 26444
			// (get) Token: 0x06013F76 RID: 81782 RVA: 0x004E2DC4 File Offset: 0x004E0FC4
			// (set) Token: 0x06013F77 RID: 81783 RVA: 0x000ABE94 File Offset: 0x000AA094
			public unsafe SECTR_AudioCue onDeactivatedSFX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_onDeactivatedSFX);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_onDeactivatedSFX), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700674D RID: 26445
			// (get) Token: 0x06013F78 RID: 81784 RVA: 0x004E2DF4 File Offset: 0x004E0FF4
			// (set) Token: 0x06013F79 RID: 81785 RVA: 0x000ABEB3 File Offset: 0x000AA0B3
			public unsafe Tween tween
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_tween);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tween>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_tween), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700674E RID: 26446
			// (get) Token: 0x06013F7A RID: 81786 RVA: 0x004E2E24 File Offset: 0x004E1024
			// (set) Token: 0x06013F7B RID: 81787 RVA: 0x000ABED2 File Offset: 0x000AA0D2
			public unsafe Image image
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_image);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper.NativeFieldInfoPtr_image), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE4C RID: 52812
			private static readonly IntPtr NativeFieldInfoPtr_FX_FADE_TIME_IN;

			// Token: 0x0400CE4D RID: 52813
			private static readonly IntPtr NativeFieldInfoPtr_FX_FADE_TIME_OUT;

			// Token: 0x0400CE4E RID: 52814
			private static readonly IntPtr NativeFieldInfoPtr_overlay;

			// Token: 0x0400CE4F RID: 52815
			private static readonly IntPtr NativeFieldInfoPtr_meter;

			// Token: 0x0400CE50 RID: 52816
			private static readonly IntPtr NativeFieldInfoPtr_alpha;

			// Token: 0x0400CE51 RID: 52817
			private static readonly IntPtr NativeFieldInfoPtr_onActiveSFXInstance;

			// Token: 0x0400CE52 RID: 52818
			private static readonly IntPtr NativeFieldInfoPtr_onDeactivatedSFX;

			// Token: 0x0400CE53 RID: 52819
			private static readonly IntPtr NativeFieldInfoPtr_tween;

			// Token: 0x0400CE54 RID: 52820
			private static readonly IntPtr NativeFieldInfoPtr_image;

			// Token: 0x0400CE55 RID: 52821
			private static readonly IntPtr NativeMethodInfoPtr_OnRunEnergyDepletionTimeChanged_Public_Static_Void_HudFX_0;

			// Token: 0x0400CE56 RID: 52822
			private static readonly IntPtr NativeMethodInfoPtr_OnRunEnergyDepletionTimeChanged_Coroutine_Private_Static_IEnumerator_HudFX_0;

			// Token: 0x0400CE57 RID: 52823
			private static readonly IntPtr NativeMethodInfoPtr_InitializeForPlayInEditor_Private_Static_Void_0;

			// Token: 0x0400CE58 RID: 52824
			private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_Void_0;

			// Token: 0x0400CE59 RID: 52825
			private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

			// Token: 0x0400CE5A RID: 52826
			private static readonly IntPtr NativeMethodInfoPtr_SetFXAlpha_Private_Void_Single_0;

			// Token: 0x0400CE5B RID: 52827
			private static readonly IntPtr NativeMethodInfoPtr_OnFadeOutStart_Private_Void_0;

			// Token: 0x0400CE5C RID: 52828
			private static readonly IntPtr NativeMethodInfoPtr_GetColor_Private_Static_Color_Color_Single_0;

			// Token: 0x0400CE5D RID: 52829
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200199A RID: 6554
			[ObfuscatedName("GadgetDashPad+FXHelper+<>c")]
			[Serializable]
			public sealed class __c : Il2CppSystem.Object
			{
				// Token: 0x0601A61C RID: 108060 RVA: 0x00619D2C File Offset: 0x00617F2C
				// Note: this type is marked as 'beforefieldinit'.
				static __c()
				{
					Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr);
					GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, "<>9");
					GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, "<>9__9_0");
					GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, "<>9__9_1");
					GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, "<>9__9_2");
					GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, 100664612);
					GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, 100664613);
					GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_1_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, 100664614);
					GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_2_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr, 100664615);
				}

				// Token: 0x0601A61D RID: 108061 RVA: 0x00619DF8 File Offset: 0x00617FF8
				[CallerCount(3616)]
				[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDashPad.FXHelper.__c>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A61E RID: 108062 RVA: 0x00619E34 File Offset: 0x00618034
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43116, XrefRangeEnd = 43119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe float _OnRunEnergyDepletionTimeChanged_Coroutine_b__9_0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0601A61F RID: 108063 RVA: 0x00619E70 File Offset: 0x00618070
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43119, XrefRangeEnd = 43122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe float _OnRunEnergyDepletionTimeChanged_Coroutine_b__9_1()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_1_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0601A620 RID: 108064 RVA: 0x00619EAC File Offset: 0x006180AC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43122, XrefRangeEnd = 43134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _OnRunEnergyDepletionTimeChanged_Coroutine_b__9_2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper.__c.NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_2_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A621 RID: 108065 RVA: 0x000DC2F7 File Offset: 0x000DA4F7
				public __c(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x17008603 RID: 34307
				// (get) Token: 0x0601A622 RID: 108066 RVA: 0x00619EE0 File Offset: 0x006180E0
				// (set) Token: 0x0601A623 RID: 108067 RVA: 0x000DC300 File Offset: 0x000DA500
				public unsafe static GadgetDashPad.FXHelper.__c __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDashPad.FXHelper.__c>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17008604 RID: 34308
				// (get) Token: 0x0601A624 RID: 108068 RVA: 0x00619F08 File Offset: 0x00618108
				// (set) Token: 0x0601A625 RID: 108069 RVA: 0x000DC312 File Offset: 0x000DA512
				public unsafe static DOGetter<float> __9__9_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DOGetter<float>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17008605 RID: 34309
				// (get) Token: 0x0601A626 RID: 108070 RVA: 0x00619F30 File Offset: 0x00618130
				// (set) Token: 0x0601A627 RID: 108071 RVA: 0x000DC324 File Offset: 0x000DA524
				public unsafe static DOGetter<float> __9__9_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DOGetter<float>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17008606 RID: 34310
				// (get) Token: 0x0601A628 RID: 108072 RVA: 0x00619F58 File Offset: 0x00618158
				// (set) Token: 0x0601A629 RID: 108073 RVA: 0x000DC336 File Offset: 0x000DA536
				public unsafe static TweenCallback __9__9_2
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_2, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TweenCallback>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(GadgetDashPad.FXHelper.__c.NativeFieldInfoPtr___9__9_2, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04011041 RID: 69697
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04011042 RID: 69698
				private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

				// Token: 0x04011043 RID: 69699
				private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

				// Token: 0x04011044 RID: 69700
				private static readonly IntPtr NativeFieldInfoPtr___9__9_2;

				// Token: 0x04011045 RID: 69701
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04011046 RID: 69702
				private static readonly IntPtr NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_0_Internal_Single_0;

				// Token: 0x04011047 RID: 69703
				private static readonly IntPtr NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_1_Internal_Single_0;

				// Token: 0x04011048 RID: 69704
				private static readonly IntPtr NativeMethodInfoPtr__OnRunEnergyDepletionTimeChanged_Coroutine_b__9_2_Internal_Void_0;
			}

			// Token: 0x0200199B RID: 6555
			[ObfuscatedName("GadgetDashPad+FXHelper+<OnRunEnergyDepletionTimeChanged_Coroutine>d__9")]
			public sealed class _OnRunEnergyDepletionTimeChanged_Coroutine_d__9 : Il2CppSystem.Object
			{
				// Token: 0x0601A62A RID: 108074 RVA: 0x00619F80 File Offset: 0x00618180
				// Note: this type is marked as 'beforefieldinit'.
				static _OnRunEnergyDepletionTimeChanged_Coroutine_d__9()
				{
					Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetDashPad.FXHelper>.NativeClassPtr, "<OnRunEnergyDepletionTimeChanged_Coroutine>d__9");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr);
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, "<>1__state");
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, "<>2__current");
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, "args");
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr__timeDirector_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, "<timeDirector>5__2");
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr__time_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, "<time>5__3");
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, 100664616);
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, 100664617);
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, 100664618);
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, 100664619);
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, 100664620);
					GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr, 100664621);
				}

				// Token: 0x0601A62B RID: 108075 RVA: 0x0061A088 File Offset: 0x00618288
				[CallerCount(42)]
				[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _OnRunEnergyDepletionTimeChanged_Coroutine_d__9(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9>.NativeClassPtr))
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref <>1__state;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A62C RID: 108076 RVA: 0x0061A0D0 File Offset: 0x006182D0
				[CallerCount(19222)]
				[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A62D RID: 108077 RVA: 0x0061A104 File Offset: 0x00618304
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43134, XrefRangeEnd = 43204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x1700860C RID: 34316
				// (get) Token: 0x0601A62E RID: 108078 RVA: 0x0061A140 File Offset: 0x00618340
				public unsafe Il2CppSystem.Object Current
				{
					[CallerCount(20)]
					[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x0601A62F RID: 108079 RVA: 0x0061A180 File Offset: 0x00618380
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43204, XrefRangeEnd = 43209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x1700860D RID: 34317
				// (get) Token: 0x0601A630 RID: 108080 RVA: 0x0061A1B4 File Offset: 0x006183B4
				public unsafe Il2CppSystem.Object Current
				{
					[CallerCount(20)]
					[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
					}
				}

				// Token: 0x0601A631 RID: 108081 RVA: 0x000DC348 File Offset: 0x000DA548
				public _OnRunEnergyDepletionTimeChanged_Coroutine_d__9(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x17008607 RID: 34311
				// (get) Token: 0x0601A632 RID: 108082 RVA: 0x0061A1F4 File Offset: 0x006183F4
				// (set) Token: 0x0601A633 RID: 108083 RVA: 0x000DC351 File Offset: 0x000DA551
				public unsafe int __1__state
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr___1__state);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr___1__state)) = value;
					}
				}

				// Token: 0x17008608 RID: 34312
				// (get) Token: 0x0601A634 RID: 108084 RVA: 0x0061A21C File Offset: 0x0061841C
				// (set) Token: 0x0601A635 RID: 108085 RVA: 0x000DC36C File Offset: 0x000DA56C
				public unsafe Il2CppSystem.Object __2__current
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr___2__current);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17008609 RID: 34313
				// (get) Token: 0x0601A636 RID: 108086 RVA: 0x0061A24C File Offset: 0x0061844C
				// (set) Token: 0x0601A637 RID: 108087 RVA: 0x000DC38B File Offset: 0x000DA58B
				public unsafe GadgetDashPad.HudFX args
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr_args);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDashPad.HudFX>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700860A RID: 34314
				// (get) Token: 0x0601A638 RID: 108088 RVA: 0x0061A27C File Offset: 0x0061847C
				// (set) Token: 0x0601A639 RID: 108089 RVA: 0x000DC3AA File Offset: 0x000DA5AA
				public unsafe TimeDirector _timeDirector_5__2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr__timeDirector_5__2);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr__timeDirector_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700860B RID: 34315
				// (get) Token: 0x0601A63A RID: 108090 RVA: 0x0061A2AC File Offset: 0x006184AC
				// (set) Token: 0x0601A63B RID: 108091 RVA: 0x000DC3C9 File Offset: 0x000DA5C9
				public unsafe double _time_5__3
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr__time_5__3);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDashPad.FXHelper._OnRunEnergyDepletionTimeChanged_Coroutine_d__9.NativeFieldInfoPtr__time_5__3)) = value;
					}
				}

				// Token: 0x04011049 RID: 69705
				private static readonly IntPtr NativeFieldInfoPtr___1__state;

				// Token: 0x0401104A RID: 69706
				private static readonly IntPtr NativeFieldInfoPtr___2__current;

				// Token: 0x0401104B RID: 69707
				private static readonly IntPtr NativeFieldInfoPtr_args;

				// Token: 0x0401104C RID: 69708
				private static readonly IntPtr NativeFieldInfoPtr__timeDirector_5__2;

				// Token: 0x0401104D RID: 69709
				private static readonly IntPtr NativeFieldInfoPtr__time_5__3;

				// Token: 0x0401104E RID: 69710
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x0401104F RID: 69711
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x04011050 RID: 69712
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x04011051 RID: 69713
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

				// Token: 0x04011052 RID: 69714
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x04011053 RID: 69715
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}
	}
}
