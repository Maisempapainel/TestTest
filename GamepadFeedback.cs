using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200038A RID: 906
	public class GamepadFeedback : ScriptableObject
	{
		// Token: 0x06004F62 RID: 20322 RVA: 0x001DE58C File Offset: 0x001DC78C
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadFeedback()
		{
			Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GamepadFeedback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr);
			GamepadFeedback.NativeFieldInfoPtr_RumbleAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "RumbleAudioClip");
			GamepadFeedback.NativeFieldInfoPtr_SpeakerAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "SpeakerAudioClip");
			GamepadFeedback.NativeFieldInfoPtr_HasLeftTriggerRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "HasLeftTriggerRumble");
			GamepadFeedback.NativeFieldInfoPtr_LeftTriggerRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "LeftTriggerRumble");
			GamepadFeedback.NativeFieldInfoPtr_HasRightTriggerRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "HasRightTriggerRumble");
			GamepadFeedback.NativeFieldInfoPtr_RightTriggerRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "RightTriggerRumble");
			GamepadFeedback.NativeFieldInfoPtr_TriggerRumbleDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "TriggerRumbleDuration");
			GamepadFeedback.NativeFieldInfoPtr_LeftMotorRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "LeftMotorRumble");
			GamepadFeedback.NativeFieldInfoPtr__leftMotorRumbleDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "_leftMotorRumbleDuration");
			GamepadFeedback.NativeFieldInfoPtr_LeftTriggerMotorRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "LeftTriggerMotorRumble");
			GamepadFeedback.NativeFieldInfoPtr__leftTriggerMotorRumbleDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "_leftTriggerMotorRumbleDuration");
			GamepadFeedback.NativeFieldInfoPtr_RightMotorRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "RightMotorRumble");
			GamepadFeedback.NativeFieldInfoPtr__rightMotorRumbleDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "_rightMotorRumbleDuration");
			GamepadFeedback.NativeFieldInfoPtr_RightTriggerMotorRumble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "RightTriggerMotorRumble");
			GamepadFeedback.NativeFieldInfoPtr__rightTriggerMotorDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "_rightTriggerMotorDuration");
			GamepadFeedback.NativeFieldInfoPtr_IgnorePause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, "IgnorePause");
			GamepadFeedback.NativeMethodInfoPtr_get_LeftMotorRumbleDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674233);
			GamepadFeedback.NativeMethodInfoPtr_get_LeftTriggerMotorRumbleDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674234);
			GamepadFeedback.NativeMethodInfoPtr_get_RightMotorRumbleDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674235);
			GamepadFeedback.NativeMethodInfoPtr_get_RightTriggerMotorDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674236);
			GamepadFeedback.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674237);
			GamepadFeedback.NativeMethodInfoPtr_ValidateAnimationCurve_Private_Single_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674238);
			GamepadFeedback.NativeMethodInfoPtr_Play_Public_GamepadFeedbackHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674239);
			GamepadFeedback.NativeMethodInfoPtr_PlayOnce_Public_GamepadFeedbackHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674240);
			GamepadFeedback.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr, 100674241);
		}

		// Token: 0x17001971 RID: 6513
		// (get) Token: 0x06004F63 RID: 20323 RVA: 0x001DE7B0 File Offset: 0x001DC9B0
		public unsafe float LeftMotorRumbleDuration
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29050, RefRangeEnd = 29051, XrefRangeStart = 29050, XrefRangeEnd = 29051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_get_LeftMotorRumbleDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001972 RID: 6514
		// (get) Token: 0x06004F64 RID: 20324 RVA: 0x001DE7EC File Offset: 0x001DC9EC
		public unsafe float LeftTriggerMotorRumbleDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_get_LeftTriggerMotorRumbleDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001973 RID: 6515
		// (get) Token: 0x06004F65 RID: 20325 RVA: 0x001DE828 File Offset: 0x001DCA28
		public unsafe float RightMotorRumbleDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_get_RightMotorRumbleDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001974 RID: 6516
		// (get) Token: 0x06004F66 RID: 20326 RVA: 0x001DE864 File Offset: 0x001DCA64
		public unsafe float RightTriggerMotorDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_get_RightTriggerMotorDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x001DE8A0 File Offset: 0x001DCAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127569, XrefRangeEnd = 127573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F68 RID: 20328 RVA: 0x001DE8D4 File Offset: 0x001DCAD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 127586, RefRangeEnd = 127590, XrefRangeStart = 127573, XrefRangeEnd = 127586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ValidateAnimationCurve(AnimationCurve curve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(curve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_ValidateAnimationCurve_Private_Single_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x001DE924 File Offset: 0x001DCB24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127601, RefRangeEnd = 127602, XrefRangeStart = 127590, XrefRangeEnd = 127601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadFeedbackHandle Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_Play_Public_GamepadFeedbackHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GamepadFeedbackHandle>(intPtr3) : null;
		}

		// Token: 0x06004F6A RID: 20330 RVA: 0x001DE964 File Offset: 0x001DCB64
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 127613, RefRangeEnd = 127635, XrefRangeStart = 127602, XrefRangeEnd = 127613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadFeedbackHandle PlayOnce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr_PlayOnce_Public_GamepadFeedbackHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GamepadFeedbackHandle>(intPtr3) : null;
		}

		// Token: 0x06004F6B RID: 20331 RVA: 0x001DE9A4 File Offset: 0x001DCBA4
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadFeedback() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadFeedback>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedback.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x0002AAC0 File Offset: 0x00028CC0
		public GamepadFeedback(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x06004F6D RID: 20333 RVA: 0x001DE9E0 File Offset: 0x001DCBE0
		// (set) Token: 0x06004F6E RID: 20334 RVA: 0x0002AAC9 File Offset: 0x00028CC9
		public unsafe AudioClip RumbleAudioClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RumbleAudioClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RumbleAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x06004F6F RID: 20335 RVA: 0x001DEA10 File Offset: 0x001DCC10
		// (set) Token: 0x06004F70 RID: 20336 RVA: 0x0002AAE8 File Offset: 0x00028CE8
		public unsafe AudioClip SpeakerAudioClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_SpeakerAudioClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_SpeakerAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x06004F71 RID: 20337 RVA: 0x001DEA40 File Offset: 0x001DCC40
		// (set) Token: 0x06004F72 RID: 20338 RVA: 0x0002AB07 File Offset: 0x00028D07
		public unsafe bool HasLeftTriggerRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_HasLeftTriggerRumble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_HasLeftTriggerRumble)) = value;
			}
		}

		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x06004F73 RID: 20339 RVA: 0x001DEA68 File Offset: 0x001DCC68
		// (set) Token: 0x06004F74 RID: 20340 RVA: 0x0002AB22 File Offset: 0x00028D22
		public unsafe TriggerEffectVibrationParam LeftTriggerRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_LeftTriggerRumble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_LeftTriggerRumble)) = value;
			}
		}

		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x06004F75 RID: 20341 RVA: 0x001DEA90 File Offset: 0x001DCC90
		// (set) Token: 0x06004F76 RID: 20342 RVA: 0x0002AB3D File Offset: 0x00028D3D
		public unsafe bool HasRightTriggerRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_HasRightTriggerRumble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_HasRightTriggerRumble)) = value;
			}
		}

		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x06004F77 RID: 20343 RVA: 0x001DEAB8 File Offset: 0x001DCCB8
		// (set) Token: 0x06004F78 RID: 20344 RVA: 0x0002AB58 File Offset: 0x00028D58
		public unsafe TriggerEffectVibrationParam RightTriggerRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RightTriggerRumble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RightTriggerRumble)) = value;
			}
		}

		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x06004F79 RID: 20345 RVA: 0x001DEAE0 File Offset: 0x001DCCE0
		// (set) Token: 0x06004F7A RID: 20346 RVA: 0x0002AB73 File Offset: 0x00028D73
		public unsafe float TriggerRumbleDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_TriggerRumbleDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_TriggerRumbleDuration)) = value;
			}
		}

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x06004F7B RID: 20347 RVA: 0x001DEB08 File Offset: 0x001DCD08
		// (set) Token: 0x06004F7C RID: 20348 RVA: 0x0002AB8E File Offset: 0x00028D8E
		public unsafe AnimationCurve LeftMotorRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_LeftMotorRumble);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_LeftMotorRumble), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x06004F7D RID: 20349 RVA: 0x001DEB38 File Offset: 0x001DCD38
		// (set) Token: 0x06004F7E RID: 20350 RVA: 0x0002ABAD File Offset: 0x00028DAD
		public unsafe float _leftMotorRumbleDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__leftMotorRumbleDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__leftMotorRumbleDuration)) = value;
			}
		}

		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x06004F7F RID: 20351 RVA: 0x001DEB60 File Offset: 0x001DCD60
		// (set) Token: 0x06004F80 RID: 20352 RVA: 0x0002ABC8 File Offset: 0x00028DC8
		public unsafe AnimationCurve LeftTriggerMotorRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_LeftTriggerMotorRumble);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_LeftTriggerMotorRumble), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x06004F81 RID: 20353 RVA: 0x001DEB90 File Offset: 0x001DCD90
		// (set) Token: 0x06004F82 RID: 20354 RVA: 0x0002ABE7 File Offset: 0x00028DE7
		public unsafe float _leftTriggerMotorRumbleDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__leftTriggerMotorRumbleDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__leftTriggerMotorRumbleDuration)) = value;
			}
		}

		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x06004F83 RID: 20355 RVA: 0x001DEBB8 File Offset: 0x001DCDB8
		// (set) Token: 0x06004F84 RID: 20356 RVA: 0x0002AC02 File Offset: 0x00028E02
		public unsafe AnimationCurve RightMotorRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RightMotorRumble);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RightMotorRumble), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x06004F85 RID: 20357 RVA: 0x001DEBE8 File Offset: 0x001DCDE8
		// (set) Token: 0x06004F86 RID: 20358 RVA: 0x0002AC21 File Offset: 0x00028E21
		public unsafe float _rightMotorRumbleDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__rightMotorRumbleDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__rightMotorRumbleDuration)) = value;
			}
		}

		// Token: 0x1700196E RID: 6510
		// (get) Token: 0x06004F87 RID: 20359 RVA: 0x001DEC10 File Offset: 0x001DCE10
		// (set) Token: 0x06004F88 RID: 20360 RVA: 0x0002AC3C File Offset: 0x00028E3C
		public unsafe AnimationCurve RightTriggerMotorRumble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RightTriggerMotorRumble);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_RightTriggerMotorRumble), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700196F RID: 6511
		// (get) Token: 0x06004F89 RID: 20361 RVA: 0x001DEC40 File Offset: 0x001DCE40
		// (set) Token: 0x06004F8A RID: 20362 RVA: 0x0002AC5B File Offset: 0x00028E5B
		public unsafe float _rightTriggerMotorDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__rightTriggerMotorDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr__rightTriggerMotorDuration)) = value;
			}
		}

		// Token: 0x17001970 RID: 6512
		// (get) Token: 0x06004F8B RID: 20363 RVA: 0x001DEC68 File Offset: 0x001DCE68
		// (set) Token: 0x06004F8C RID: 20364 RVA: 0x0002AC76 File Offset: 0x00028E76
		public unsafe bool IgnorePause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_IgnorePause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedback.NativeFieldInfoPtr_IgnorePause)) = value;
			}
		}

		// Token: 0x040034C9 RID: 13513
		private static readonly IntPtr NativeFieldInfoPtr_RumbleAudioClip;

		// Token: 0x040034CA RID: 13514
		private static readonly IntPtr NativeFieldInfoPtr_SpeakerAudioClip;

		// Token: 0x040034CB RID: 13515
		private static readonly IntPtr NativeFieldInfoPtr_HasLeftTriggerRumble;

		// Token: 0x040034CC RID: 13516
		private static readonly IntPtr NativeFieldInfoPtr_LeftTriggerRumble;

		// Token: 0x040034CD RID: 13517
		private static readonly IntPtr NativeFieldInfoPtr_HasRightTriggerRumble;

		// Token: 0x040034CE RID: 13518
		private static readonly IntPtr NativeFieldInfoPtr_RightTriggerRumble;

		// Token: 0x040034CF RID: 13519
		private static readonly IntPtr NativeFieldInfoPtr_TriggerRumbleDuration;

		// Token: 0x040034D0 RID: 13520
		private static readonly IntPtr NativeFieldInfoPtr_LeftMotorRumble;

		// Token: 0x040034D1 RID: 13521
		private static readonly IntPtr NativeFieldInfoPtr__leftMotorRumbleDuration;

		// Token: 0x040034D2 RID: 13522
		private static readonly IntPtr NativeFieldInfoPtr_LeftTriggerMotorRumble;

		// Token: 0x040034D3 RID: 13523
		private static readonly IntPtr NativeFieldInfoPtr__leftTriggerMotorRumbleDuration;

		// Token: 0x040034D4 RID: 13524
		private static readonly IntPtr NativeFieldInfoPtr_RightMotorRumble;

		// Token: 0x040034D5 RID: 13525
		private static readonly IntPtr NativeFieldInfoPtr__rightMotorRumbleDuration;

		// Token: 0x040034D6 RID: 13526
		private static readonly IntPtr NativeFieldInfoPtr_RightTriggerMotorRumble;

		// Token: 0x040034D7 RID: 13527
		private static readonly IntPtr NativeFieldInfoPtr__rightTriggerMotorDuration;

		// Token: 0x040034D8 RID: 13528
		private static readonly IntPtr NativeFieldInfoPtr_IgnorePause;

		// Token: 0x040034D9 RID: 13529
		private static readonly IntPtr NativeMethodInfoPtr_get_LeftMotorRumbleDuration_Public_get_Single_0;

		// Token: 0x040034DA RID: 13530
		private static readonly IntPtr NativeMethodInfoPtr_get_LeftTriggerMotorRumbleDuration_Public_get_Single_0;

		// Token: 0x040034DB RID: 13531
		private static readonly IntPtr NativeMethodInfoPtr_get_RightMotorRumbleDuration_Public_get_Single_0;

		// Token: 0x040034DC RID: 13532
		private static readonly IntPtr NativeMethodInfoPtr_get_RightTriggerMotorDuration_Public_get_Single_0;

		// Token: 0x040034DD RID: 13533
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x040034DE RID: 13534
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAnimationCurve_Private_Single_AnimationCurve_0;

		// Token: 0x040034DF RID: 13535
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_GamepadFeedbackHandle_0;

		// Token: 0x040034E0 RID: 13536
		private static readonly IntPtr NativeMethodInfoPtr_PlayOnce_Public_GamepadFeedbackHandle_0;

		// Token: 0x040034E1 RID: 13537
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
