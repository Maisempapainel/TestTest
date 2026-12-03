using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200044A RID: 1098
	public class SwitchableSlidingDoor : SwitchHandler.Switchable
	{
		// Token: 0x06005F42 RID: 24386 RVA: 0x0020D1C8 File Offset: 0x0020B3C8
		// Note: this type is marked as 'beforefieldinit'.
		static SwitchableSlidingDoor()
		{
			Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "SwitchableSlidingDoor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr);
			SwitchableSlidingDoor.NativeFieldInfoPtr_UpTrans = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "UpTrans");
			SwitchableSlidingDoor.NativeFieldInfoPtr_DownTrans = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "DownTrans");
			SwitchableSlidingDoor.NativeFieldInfoPtr__openStateQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_openStateQuery");
			SwitchableSlidingDoor.NativeFieldInfoPtr__elevationCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_elevationCurve");
			SwitchableSlidingDoor.NativeFieldInfoPtr__duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_duration");
			SwitchableSlidingDoor.NativeFieldInfoPtr__delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_delay");
			SwitchableSlidingDoor.NativeFieldInfoPtr__objToMoveIsteadOfSelf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_objToMoveIsteadOfSelf");
			SwitchableSlidingDoor.NativeFieldInfoPtr__slidingSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_slidingSound");
			SwitchableSlidingDoor.NativeFieldInfoPtr__upPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_upPos");
			SwitchableSlidingDoor.NativeFieldInfoPtr__downPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_downPos");
			SwitchableSlidingDoor.NativeFieldInfoPtr__targetDisplacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_targetDisplacement");
			SwitchableSlidingDoor.NativeFieldInfoPtr__currentDisplacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_currentDisplacement");
			SwitchableSlidingDoor.NativeFieldInfoPtr__movementStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_movementStartTime");
			SwitchableSlidingDoor.NativeFieldInfoPtr__currentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_currentState");
			SwitchableSlidingDoor.NativeFieldInfoPtr__transformToMove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, "_transformToMove");
			SwitchableSlidingDoor.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675606);
			SwitchableSlidingDoor.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675607);
			SwitchableSlidingDoor.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675608);
			SwitchableSlidingDoor.NativeMethodInfoPtr_UpdateStateFromQuery_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675609);
			SwitchableSlidingDoor.NativeMethodInfoPtr_SetState_Public_Virtual_Void_State_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675610);
			SwitchableSlidingDoor.NativeMethodInfoPtr_FixedUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675611);
			SwitchableSlidingDoor.NativeMethodInfoPtr_AdjustPosition_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675612);
			SwitchableSlidingDoor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr, 100675613);
		}

		// Token: 0x06005F43 RID: 24387 RVA: 0x0020D3C4 File Offset: 0x0020B5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141432, XrefRangeEnd = 141455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F44 RID: 24388 RVA: 0x0020D3F8 File Offset: 0x0020B5F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141455, XrefRangeEnd = 141467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F45 RID: 24389 RVA: 0x0020D42C File Offset: 0x0020B62C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141467, XrefRangeEnd = 141478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F46 RID: 24390 RVA: 0x0020D460 File Offset: 0x0020B660
		[CallerCount(0)]
		public unsafe void UpdateStateFromQuery(bool up)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref up;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr_UpdateStateFromQuery_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F47 RID: 24391 RVA: 0x0020D4A0 File Offset: 0x0020B6A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141478, XrefRangeEnd = 141483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetState(SwitchHandler.State state, bool immediate = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref immediate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SwitchableSlidingDoor.NativeMethodInfoPtr_SetState_Public_Virtual_Void_State_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F48 RID: 24392 RVA: 0x0020D4F8 File Offset: 0x0020B6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141483, XrefRangeEnd = 141491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr_FixedUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F49 RID: 24393 RVA: 0x0020D52C File Offset: 0x0020B72C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141494, RefRangeEnd = 141495, XrefRangeStart = 141491, XrefRangeEnd = 141494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustPosition(float displacement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref displacement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr_AdjustPosition_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F4A RID: 24394 RVA: 0x0020D56C File Offset: 0x0020B76C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141495, XrefRangeEnd = 141498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchableSlidingDoor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SwitchableSlidingDoor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableSlidingDoor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F4B RID: 24395 RVA: 0x00033E17 File Offset: 0x00032017
		public SwitchableSlidingDoor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E8F RID: 7823
		// (get) Token: 0x06005F4C RID: 24396 RVA: 0x0020D5A8 File Offset: 0x0020B7A8
		// (set) Token: 0x06005F4D RID: 24397 RVA: 0x00033E20 File Offset: 0x00032020
		public unsafe Transform UpTrans
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr_UpTrans);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr_UpTrans), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E90 RID: 7824
		// (get) Token: 0x06005F4E RID: 24398 RVA: 0x0020D5D8 File Offset: 0x0020B7D8
		// (set) Token: 0x06005F4F RID: 24399 RVA: 0x00033E3F File Offset: 0x0003203F
		public unsafe Transform DownTrans
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr_DownTrans);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr_DownTrans), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E91 RID: 7825
		// (get) Token: 0x06005F50 RID: 24400 RVA: 0x0020D608 File Offset: 0x0020B808
		// (set) Token: 0x06005F51 RID: 24401 RVA: 0x00033E5E File Offset: 0x0003205E
		public unsafe Query _openStateQuery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__openStateQuery);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__openStateQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E92 RID: 7826
		// (get) Token: 0x06005F52 RID: 24402 RVA: 0x0020D638 File Offset: 0x0020B838
		// (set) Token: 0x06005F53 RID: 24403 RVA: 0x00033E7D File Offset: 0x0003207D
		public unsafe AnimationCurve _elevationCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__elevationCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__elevationCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E93 RID: 7827
		// (get) Token: 0x06005F54 RID: 24404 RVA: 0x0020D668 File Offset: 0x0020B868
		// (set) Token: 0x06005F55 RID: 24405 RVA: 0x00033E9C File Offset: 0x0003209C
		public unsafe float _duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__duration)) = value;
			}
		}

		// Token: 0x17001E94 RID: 7828
		// (get) Token: 0x06005F56 RID: 24406 RVA: 0x0020D690 File Offset: 0x0020B890
		// (set) Token: 0x06005F57 RID: 24407 RVA: 0x00033EB7 File Offset: 0x000320B7
		public unsafe float _delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__delay)) = value;
			}
		}

		// Token: 0x17001E95 RID: 7829
		// (get) Token: 0x06005F58 RID: 24408 RVA: 0x0020D6B8 File Offset: 0x0020B8B8
		// (set) Token: 0x06005F59 RID: 24409 RVA: 0x00033ED2 File Offset: 0x000320D2
		public unsafe GameObject _objToMoveIsteadOfSelf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__objToMoveIsteadOfSelf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__objToMoveIsteadOfSelf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E96 RID: 7830
		// (get) Token: 0x06005F5A RID: 24410 RVA: 0x0020D6E8 File Offset: 0x0020B8E8
		// (set) Token: 0x06005F5B RID: 24411 RVA: 0x00033EF1 File Offset: 0x000320F1
		public unsafe SECTR_PointSource _slidingSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__slidingSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__slidingSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E97 RID: 7831
		// (get) Token: 0x06005F5C RID: 24412 RVA: 0x0020D718 File Offset: 0x0020B918
		// (set) Token: 0x06005F5D RID: 24413 RVA: 0x00033F10 File Offset: 0x00032110
		public unsafe Vector3 _upPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__upPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__upPos)) = value;
			}
		}

		// Token: 0x17001E98 RID: 7832
		// (get) Token: 0x06005F5E RID: 24414 RVA: 0x0020D740 File Offset: 0x0020B940
		// (set) Token: 0x06005F5F RID: 24415 RVA: 0x00033F2B File Offset: 0x0003212B
		public unsafe Vector3 _downPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__downPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__downPos)) = value;
			}
		}

		// Token: 0x17001E99 RID: 7833
		// (get) Token: 0x06005F60 RID: 24416 RVA: 0x0020D768 File Offset: 0x0020B968
		// (set) Token: 0x06005F61 RID: 24417 RVA: 0x00033F46 File Offset: 0x00032146
		public unsafe float _targetDisplacement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__targetDisplacement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__targetDisplacement)) = value;
			}
		}

		// Token: 0x17001E9A RID: 7834
		// (get) Token: 0x06005F62 RID: 24418 RVA: 0x0020D790 File Offset: 0x0020B990
		// (set) Token: 0x06005F63 RID: 24419 RVA: 0x00033F61 File Offset: 0x00032161
		public unsafe float _currentDisplacement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__currentDisplacement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__currentDisplacement)) = value;
			}
		}

		// Token: 0x17001E9B RID: 7835
		// (get) Token: 0x06005F64 RID: 24420 RVA: 0x0020D7B8 File Offset: 0x0020B9B8
		// (set) Token: 0x06005F65 RID: 24421 RVA: 0x00033F7C File Offset: 0x0003217C
		public unsafe double _movementStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__movementStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__movementStartTime)) = value;
			}
		}

		// Token: 0x17001E9C RID: 7836
		// (get) Token: 0x06005F66 RID: 24422 RVA: 0x0020D7E0 File Offset: 0x0020B9E0
		// (set) Token: 0x06005F67 RID: 24423 RVA: 0x00033F97 File Offset: 0x00032197
		public unsafe SwitchHandler.State _currentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__currentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__currentState)) = value;
			}
		}

		// Token: 0x17001E9D RID: 7837
		// (get) Token: 0x06005F68 RID: 24424 RVA: 0x0020D808 File Offset: 0x0020BA08
		// (set) Token: 0x06005F69 RID: 24425 RVA: 0x00033FB2 File Offset: 0x000321B2
		public unsafe Transform _transformToMove
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__transformToMove);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableSlidingDoor.NativeFieldInfoPtr__transformToMove), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E42 RID: 15938
		private static readonly IntPtr NativeFieldInfoPtr_UpTrans;

		// Token: 0x04003E43 RID: 15939
		private static readonly IntPtr NativeFieldInfoPtr_DownTrans;

		// Token: 0x04003E44 RID: 15940
		private static readonly IntPtr NativeFieldInfoPtr__openStateQuery;

		// Token: 0x04003E45 RID: 15941
		private static readonly IntPtr NativeFieldInfoPtr__elevationCurve;

		// Token: 0x04003E46 RID: 15942
		private static readonly IntPtr NativeFieldInfoPtr__duration;

		// Token: 0x04003E47 RID: 15943
		private static readonly IntPtr NativeFieldInfoPtr__delay;

		// Token: 0x04003E48 RID: 15944
		private static readonly IntPtr NativeFieldInfoPtr__objToMoveIsteadOfSelf;

		// Token: 0x04003E49 RID: 15945
		private static readonly IntPtr NativeFieldInfoPtr__slidingSound;

		// Token: 0x04003E4A RID: 15946
		private static readonly IntPtr NativeFieldInfoPtr__upPos;

		// Token: 0x04003E4B RID: 15947
		private static readonly IntPtr NativeFieldInfoPtr__downPos;

		// Token: 0x04003E4C RID: 15948
		private static readonly IntPtr NativeFieldInfoPtr__targetDisplacement;

		// Token: 0x04003E4D RID: 15949
		private static readonly IntPtr NativeFieldInfoPtr__currentDisplacement;

		// Token: 0x04003E4E RID: 15950
		private static readonly IntPtr NativeFieldInfoPtr__movementStartTime;

		// Token: 0x04003E4F RID: 15951
		private static readonly IntPtr NativeFieldInfoPtr__currentState;

		// Token: 0x04003E50 RID: 15952
		private static readonly IntPtr NativeFieldInfoPtr__transformToMove;

		// Token: 0x04003E51 RID: 15953
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04003E52 RID: 15954
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003E53 RID: 15955
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003E54 RID: 15956
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStateFromQuery_Private_Void_Boolean_0;

		// Token: 0x04003E55 RID: 15957
		private static readonly IntPtr NativeMethodInfoPtr_SetState_Public_Virtual_Void_State_Boolean_0;

		// Token: 0x04003E56 RID: 15958
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Void_0;

		// Token: 0x04003E57 RID: 15959
		private static readonly IntPtr NativeMethodInfoPtr_AdjustPosition_Private_Void_Single_0;

		// Token: 0x04003E58 RID: 15960
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
