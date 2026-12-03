using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Platform;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200038B RID: 907
	public class GamepadFeedbackTrigger : MonoBehaviour
	{
		// Token: 0x06004F8D RID: 20365 RVA: 0x001DEC90 File Offset: 0x001DCE90
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadFeedbackTrigger()
		{
			Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GamepadFeedbackTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr);
			GamepadFeedbackTrigger.NativeFieldInfoPtr_feedback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, "feedback");
			GamepadFeedbackTrigger.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, "handle");
			GamepadFeedbackTrigger.NativeFieldInfoPtr_Looping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, "Looping");
			GamepadFeedbackTrigger.NativeFieldInfoPtr_Attenuate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, "Attenuate");
			GamepadFeedbackTrigger.NativeFieldInfoPtr_AttenuateStrengthByDistanceToPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, "AttenuateStrengthByDistanceToPlayer");
			GamepadFeedbackTrigger.NativeFieldInfoPtr__playerTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, "_playerTransform");
			GamepadFeedbackTrigger.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, 100674242);
			GamepadFeedbackTrigger.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, 100674243);
			GamepadFeedbackTrigger.NativeMethodInfoPtr_OnDisable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, 100674244);
			GamepadFeedbackTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr, 100674245);
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x001DED88 File Offset: 0x001DCF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127635, XrefRangeEnd = 127664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedbackTrigger.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x001DEDBC File Offset: 0x001DCFBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127664, XrefRangeEnd = 127674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedbackTrigger.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x001DEDF0 File Offset: 0x001DCFF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127674, XrefRangeEnd = 127675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedbackTrigger.NativeMethodInfoPtr_OnDisable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x001DEE24 File Offset: 0x001DD024
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadFeedbackTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadFeedbackTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadFeedbackTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F92 RID: 20370 RVA: 0x0002AC91 File Offset: 0x00028E91
		public GamepadFeedbackTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001975 RID: 6517
		// (get) Token: 0x06004F93 RID: 20371 RVA: 0x001DEE60 File Offset: 0x001DD060
		// (set) Token: 0x06004F94 RID: 20372 RVA: 0x0002AC9A File Offset: 0x00028E9A
		public unsafe GamepadFeedback feedback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_feedback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadFeedback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_feedback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001976 RID: 6518
		// (get) Token: 0x06004F95 RID: 20373 RVA: 0x001DEE90 File Offset: 0x001DD090
		// (set) Token: 0x06004F96 RID: 20374 RVA: 0x0002ACB9 File Offset: 0x00028EB9
		public unsafe GamepadFeedbackHandle handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_handle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GamepadFeedbackHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_handle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001977 RID: 6519
		// (get) Token: 0x06004F97 RID: 20375 RVA: 0x001DEEC0 File Offset: 0x001DD0C0
		// (set) Token: 0x06004F98 RID: 20376 RVA: 0x0002ACD8 File Offset: 0x00028ED8
		public unsafe bool Looping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_Looping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_Looping)) = value;
			}
		}

		// Token: 0x17001978 RID: 6520
		// (get) Token: 0x06004F99 RID: 20377 RVA: 0x001DEEE8 File Offset: 0x001DD0E8
		// (set) Token: 0x06004F9A RID: 20378 RVA: 0x0002ACF3 File Offset: 0x00028EF3
		public unsafe bool Attenuate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_Attenuate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_Attenuate)) = value;
			}
		}

		// Token: 0x17001979 RID: 6521
		// (get) Token: 0x06004F9B RID: 20379 RVA: 0x001DEF10 File Offset: 0x001DD110
		// (set) Token: 0x06004F9C RID: 20380 RVA: 0x0002AD0E File Offset: 0x00028F0E
		public unsafe AnimationCurve AttenuateStrengthByDistanceToPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_AttenuateStrengthByDistanceToPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr_AttenuateStrengthByDistanceToPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700197A RID: 6522
		// (get) Token: 0x06004F9D RID: 20381 RVA: 0x001DEF40 File Offset: 0x001DD140
		// (set) Token: 0x06004F9E RID: 20382 RVA: 0x0002AD2D File Offset: 0x00028F2D
		public unsafe Transform _playerTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr__playerTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadFeedbackTrigger.NativeFieldInfoPtr__playerTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040034E2 RID: 13538
		private static readonly IntPtr NativeFieldInfoPtr_feedback;

		// Token: 0x040034E3 RID: 13539
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x040034E4 RID: 13540
		private static readonly IntPtr NativeFieldInfoPtr_Looping;

		// Token: 0x040034E5 RID: 13541
		private static readonly IntPtr NativeFieldInfoPtr_Attenuate;

		// Token: 0x040034E6 RID: 13542
		private static readonly IntPtr NativeFieldInfoPtr_AttenuateStrengthByDistanceToPlayer;

		// Token: 0x040034E7 RID: 13543
		private static readonly IntPtr NativeFieldInfoPtr__playerTransform;

		// Token: 0x040034E8 RID: 13544
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x040034E9 RID: 13545
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x040034EA RID: 13546
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Void_0;

		// Token: 0x040034EB RID: 13547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
