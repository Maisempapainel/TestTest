using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200021A RID: 538
	public class FeederSpeedSelector : MonoBehaviour
	{
		// Token: 0x0600320B RID: 12811 RVA: 0x00179D7C File Offset: 0x00177F7C
		// Note: this type is marked as 'beforefieldinit'.
		static FeederSpeedSelector()
		{
			Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FeederSpeedSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr);
			FeederSpeedSelector.NativeFieldInfoPtr_Feeder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "Feeder");
			FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueSlow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "PressButtonCueSlow");
			FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "PressButtonCueNormal");
			FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueFast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "PressButtonCueFast");
			FeederSpeedSelector.NativeFieldInfoPtr__buttonAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "_buttonAnimator");
			FeederSpeedSelector.NativeFieldInfoPtr__buttonPressedTriggerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "_buttonPressedTriggerId");
			FeederSpeedSelector.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "TIME_BETWEEN_ACTIVATIONS");
			FeederSpeedSelector.NativeFieldInfoPtr__nextAllowedActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, "_nextAllowedActivationTime");
			FeederSpeedSelector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, 100668803);
			FeederSpeedSelector.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, 100668804);
			FeederSpeedSelector.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, 100668805);
			FeederSpeedSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr, 100668806);
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x00179E9C File Offset: 0x0017809C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 86593, XrefRangeEnd = 86603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederSpeedSelector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x00179ED0 File Offset: 0x001780D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 86603, XrefRangeEnd = 86624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederSpeedSelector.NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x00179F04 File Offset: 0x00178104
		[CallerCount(354)]
		[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GameObject GetCustomGuiPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederSpeedSelector.NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x00179F44 File Offset: 0x00178144
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FeederSpeedSelector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FeederSpeedSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederSpeedSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x0001CA0C File Offset: 0x0001AC0C
		public FeederSpeedSelector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x00179F80 File Offset: 0x00178180
		// (set) Token: 0x06003212 RID: 12818 RVA: 0x0001CA15 File Offset: 0x0001AC15
		public unsafe SlimeFeeder Feeder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_Feeder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeFeeder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_Feeder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06003213 RID: 12819 RVA: 0x00179FB0 File Offset: 0x001781B0
		// (set) Token: 0x06003214 RID: 12820 RVA: 0x0001CA34 File Offset: 0x0001AC34
		public unsafe SECTR_AudioCue PressButtonCueSlow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueSlow);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueSlow), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06003215 RID: 12821 RVA: 0x00179FE0 File Offset: 0x001781E0
		// (set) Token: 0x06003216 RID: 12822 RVA: 0x0001CA53 File Offset: 0x0001AC53
		public unsafe SECTR_AudioCue PressButtonCueNormal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueNormal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueNormal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06003217 RID: 12823 RVA: 0x0017A010 File Offset: 0x00178210
		// (set) Token: 0x06003218 RID: 12824 RVA: 0x0001CA72 File Offset: 0x0001AC72
		public unsafe SECTR_AudioCue PressButtonCueFast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueFast);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr_PressButtonCueFast), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x0017A040 File Offset: 0x00178240
		// (set) Token: 0x0600321A RID: 12826 RVA: 0x0001CA91 File Offset: 0x0001AC91
		public unsafe Animator _buttonAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr__buttonAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr__buttonAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x0017A070 File Offset: 0x00178270
		// (set) Token: 0x0600321C RID: 12828 RVA: 0x0001CAB0 File Offset: 0x0001ACB0
		public unsafe int _buttonPressedTriggerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr__buttonPressedTriggerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr__buttonPressedTriggerId)) = value;
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x0017A098 File Offset: 0x00178298
		// (set) Token: 0x0600321E RID: 12830 RVA: 0x0001CACB File Offset: 0x0001ACCB
		public unsafe static float TIME_BETWEEN_ACTIVATIONS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(FeederSpeedSelector.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FeederSpeedSelector.NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS, (void*)(&value));
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x0600321F RID: 12831 RVA: 0x0017A0B4 File Offset: 0x001782B4
		// (set) Token: 0x06003220 RID: 12832 RVA: 0x0001CAD9 File Offset: 0x0001ACD9
		public unsafe double _nextAllowedActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr__nextAllowedActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FeederSpeedSelector.NativeFieldInfoPtr__nextAllowedActivationTime)) = value;
			}
		}

		// Token: 0x04001F62 RID: 8034
		private static readonly IntPtr NativeFieldInfoPtr_Feeder;

		// Token: 0x04001F63 RID: 8035
		private static readonly IntPtr NativeFieldInfoPtr_PressButtonCueSlow;

		// Token: 0x04001F64 RID: 8036
		private static readonly IntPtr NativeFieldInfoPtr_PressButtonCueNormal;

		// Token: 0x04001F65 RID: 8037
		private static readonly IntPtr NativeFieldInfoPtr_PressButtonCueFast;

		// Token: 0x04001F66 RID: 8038
		private static readonly IntPtr NativeFieldInfoPtr__buttonAnimator;

		// Token: 0x04001F67 RID: 8039
		private static readonly IntPtr NativeFieldInfoPtr__buttonPressedTriggerId;

		// Token: 0x04001F68 RID: 8040
		private static readonly IntPtr NativeFieldInfoPtr_TIME_BETWEEN_ACTIVATIONS;

		// Token: 0x04001F69 RID: 8041
		private static readonly IntPtr NativeFieldInfoPtr__nextAllowedActivationTime;

		// Token: 0x04001F6A RID: 8042
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04001F6B RID: 8043
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001F6C RID: 8044
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomGuiPrefab_Public_Virtual_Final_New_GameObject_0;

		// Token: 0x04001F6D RID: 8045
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
