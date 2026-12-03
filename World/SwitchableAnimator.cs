using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using UnityEngine;
using UnityEngine.Events;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000449 RID: 1097
	public class SwitchableAnimator : SwitchHandler.Switchable
	{
		// Token: 0x06005F13 RID: 24339 RVA: 0x0020C9A0 File Offset: 0x0020ABA0
		// Note: this type is marked as 'beforefieldinit'.
		static SwitchableAnimator()
		{
			Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "SwitchableAnimator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr);
			SwitchableAnimator.NativeFieldInfoPtr__animatorUpTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_animatorUpTrigger");
			SwitchableAnimator.NativeFieldInfoPtr__animatorDownTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_animatorDownTrigger");
			SwitchableAnimator.NativeFieldInfoPtr__animatorUpStateName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_animatorUpStateName");
			SwitchableAnimator.NativeFieldInfoPtr__animatorDownStateName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_animatorDownStateName");
			SwitchableAnimator.NativeFieldInfoPtr__upSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_upSound");
			SwitchableAnimator.NativeFieldInfoPtr__downSound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_downSound");
			SwitchableAnimator.NativeFieldInfoPtr__openStateQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_openStateQuery");
			SwitchableAnimator.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_animator");
			SwitchableAnimator.NativeFieldInfoPtr_CurrentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "CurrentState");
			SwitchableAnimator.NativeFieldInfoPtr_StartingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "StartingState");
			SwitchableAnimator.NativeFieldInfoPtr_OnUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "OnUp");
			SwitchableAnimator.NativeFieldInfoPtr_OnUpImmediate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "OnUpImmediate");
			SwitchableAnimator.NativeFieldInfoPtr_OnDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "OnDown");
			SwitchableAnimator.NativeFieldInfoPtr_OnDownImmediate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "OnDownImmediate");
			SwitchableAnimator.NativeFieldInfoPtr__hasStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "_hasStarted");
			SwitchableAnimator.NativeFieldInfoPtr_delayAnimationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, "delayAnimationTime");
			SwitchableAnimator.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675593);
			SwitchableAnimator.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675594);
			SwitchableAnimator.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675595);
			SwitchableAnimator.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675596);
			SwitchableAnimator.NativeMethodInfoPtr_UpdateStateFromQuery_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675597);
			SwitchableAnimator.NativeMethodInfoPtr_SetState_Public_Virtual_Void_State_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675598);
			SwitchableAnimator.NativeMethodInfoPtr_TriggerUpAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675599);
			SwitchableAnimator.NativeMethodInfoPtr_TriggerDownAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675600);
			SwitchableAnimator.NativeMethodInfoPtr_SetAnimationDelay_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675601);
			SwitchableAnimator.NativeMethodInfoPtr_DebugToggleState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675602);
			SwitchableAnimator.NativeMethodInfoPtr_DebugToggleStateImmediate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675603);
			SwitchableAnimator.NativeMethodInfoPtr_SetStateEditor_Public_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675604);
			SwitchableAnimator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr, 100675605);
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x0020CC14 File Offset: 0x0020AE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141324, XrefRangeEnd = 141336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x0020CC48 File Offset: 0x0020AE48
		[CallerCount(0)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x0020CC7C File Offset: 0x0020AE7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141336, XrefRangeEnd = 141348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x0020CCB0 File Offset: 0x0020AEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141348, XrefRangeEnd = 141359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x0020CCE4 File Offset: 0x0020AEE4
		[CallerCount(0)]
		public unsafe void UpdateStateFromQuery(bool isQuerySatisfied)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isQuerySatisfied;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_UpdateStateFromQuery_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x0020CD24 File Offset: 0x0020AF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141359, XrefRangeEnd = 141363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetState(SwitchHandler.State state, bool immediate = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref immediate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SwitchableAnimator.NativeMethodInfoPtr_SetState_Public_Virtual_Void_State_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1A RID: 24346 RVA: 0x0020CD7C File Offset: 0x0020AF7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141363, XrefRangeEnd = 141369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TriggerUpAnimation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_TriggerUpAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x0020CDB0 File Offset: 0x0020AFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141369, XrefRangeEnd = 141375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TriggerDownAnimation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_TriggerDownAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x0020CDE4 File Offset: 0x0020AFE4
		[CallerCount(0)]
		public unsafe void SetAnimationDelay(float delayBeforeStart)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref delayBeforeStart;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_SetAnimationDelay_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x0020CE24 File Offset: 0x0020B024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141375, XrefRangeEnd = 141393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugToggleState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_DebugToggleState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x0020CE58 File Offset: 0x0020B058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141393, XrefRangeEnd = 141411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugToggleStateImmediate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_DebugToggleStateImmediate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x0020CE8C File Offset: 0x0020B08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141411, XrefRangeEnd = 141415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateEditor(SwitchHandler.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr_SetStateEditor_Public_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F20 RID: 24352 RVA: 0x0020CECC File Offset: 0x0020B0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141415, XrefRangeEnd = 141432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchableAnimator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SwitchableAnimator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchableAnimator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x00033C2E File Offset: 0x00031E2E
		public SwitchableAnimator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E7F RID: 7807
		// (get) Token: 0x06005F22 RID: 24354 RVA: 0x0020CF08 File Offset: 0x0020B108
		// (set) Token: 0x06005F23 RID: 24355 RVA: 0x00033C37 File Offset: 0x00031E37
		public unsafe string _animatorUpTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorUpTrigger);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorUpTrigger), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001E80 RID: 7808
		// (get) Token: 0x06005F24 RID: 24356 RVA: 0x0020CF30 File Offset: 0x0020B130
		// (set) Token: 0x06005F25 RID: 24357 RVA: 0x00033C56 File Offset: 0x00031E56
		public unsafe string _animatorDownTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorDownTrigger);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorDownTrigger), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001E81 RID: 7809
		// (get) Token: 0x06005F26 RID: 24358 RVA: 0x0020CF58 File Offset: 0x0020B158
		// (set) Token: 0x06005F27 RID: 24359 RVA: 0x00033C75 File Offset: 0x00031E75
		public unsafe string _animatorUpStateName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorUpStateName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorUpStateName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001E82 RID: 7810
		// (get) Token: 0x06005F28 RID: 24360 RVA: 0x0020CF80 File Offset: 0x0020B180
		// (set) Token: 0x06005F29 RID: 24361 RVA: 0x00033C94 File Offset: 0x00031E94
		public unsafe string _animatorDownStateName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorDownStateName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animatorDownStateName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001E83 RID: 7811
		// (get) Token: 0x06005F2A RID: 24362 RVA: 0x0020CFA8 File Offset: 0x0020B1A8
		// (set) Token: 0x06005F2B RID: 24363 RVA: 0x00033CB3 File Offset: 0x00031EB3
		public unsafe SECTR_PointSource _upSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__upSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__upSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E84 RID: 7812
		// (get) Token: 0x06005F2C RID: 24364 RVA: 0x0020CFD8 File Offset: 0x0020B1D8
		// (set) Token: 0x06005F2D RID: 24365 RVA: 0x00033CD2 File Offset: 0x00031ED2
		public unsafe SECTR_PointSource _downSound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__downSound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__downSound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E85 RID: 7813
		// (get) Token: 0x06005F2E RID: 24366 RVA: 0x0020D008 File Offset: 0x0020B208
		// (set) Token: 0x06005F2F RID: 24367 RVA: 0x00033CF1 File Offset: 0x00031EF1
		public unsafe Query _openStateQuery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__openStateQuery);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__openStateQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E86 RID: 7814
		// (get) Token: 0x06005F30 RID: 24368 RVA: 0x0020D038 File Offset: 0x0020B238
		// (set) Token: 0x06005F31 RID: 24369 RVA: 0x00033D10 File Offset: 0x00031F10
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E87 RID: 7815
		// (get) Token: 0x06005F32 RID: 24370 RVA: 0x0020D068 File Offset: 0x0020B268
		// (set) Token: 0x06005F33 RID: 24371 RVA: 0x00033D2F File Offset: 0x00031F2F
		public unsafe SwitchHandler.State CurrentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_CurrentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_CurrentState)) = value;
			}
		}

		// Token: 0x17001E88 RID: 7816
		// (get) Token: 0x06005F34 RID: 24372 RVA: 0x0020D090 File Offset: 0x0020B290
		// (set) Token: 0x06005F35 RID: 24373 RVA: 0x00033D4A File Offset: 0x00031F4A
		public unsafe SwitchHandler.State StartingState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_StartingState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_StartingState)) = value;
			}
		}

		// Token: 0x17001E89 RID: 7817
		// (get) Token: 0x06005F36 RID: 24374 RVA: 0x0020D0B8 File Offset: 0x0020B2B8
		// (set) Token: 0x06005F37 RID: 24375 RVA: 0x00033D65 File Offset: 0x00031F65
		public unsafe UnityEvent OnUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnUp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnUp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E8A RID: 7818
		// (get) Token: 0x06005F38 RID: 24376 RVA: 0x0020D0E8 File Offset: 0x0020B2E8
		// (set) Token: 0x06005F39 RID: 24377 RVA: 0x00033D84 File Offset: 0x00031F84
		public unsafe UnityEvent OnUpImmediate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnUpImmediate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnUpImmediate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E8B RID: 7819
		// (get) Token: 0x06005F3A RID: 24378 RVA: 0x0020D118 File Offset: 0x0020B318
		// (set) Token: 0x06005F3B RID: 24379 RVA: 0x00033DA3 File Offset: 0x00031FA3
		public unsafe UnityEvent OnDown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnDown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnDown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E8C RID: 7820
		// (get) Token: 0x06005F3C RID: 24380 RVA: 0x0020D148 File Offset: 0x0020B348
		// (set) Token: 0x06005F3D RID: 24381 RVA: 0x00033DC2 File Offset: 0x00031FC2
		public unsafe UnityEvent OnDownImmediate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnDownImmediate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_OnDownImmediate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E8D RID: 7821
		// (get) Token: 0x06005F3E RID: 24382 RVA: 0x0020D178 File Offset: 0x0020B378
		// (set) Token: 0x06005F3F RID: 24383 RVA: 0x00033DE1 File Offset: 0x00031FE1
		public unsafe bool _hasStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__hasStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr__hasStarted)) = value;
			}
		}

		// Token: 0x17001E8E RID: 7822
		// (get) Token: 0x06005F40 RID: 24384 RVA: 0x0020D1A0 File Offset: 0x0020B3A0
		// (set) Token: 0x06005F41 RID: 24385 RVA: 0x00033DFC File Offset: 0x00031FFC
		public unsafe float delayAnimationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_delayAnimationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchableAnimator.NativeFieldInfoPtr_delayAnimationTime)) = value;
			}
		}

		// Token: 0x04003E25 RID: 15909
		private static readonly IntPtr NativeFieldInfoPtr__animatorUpTrigger;

		// Token: 0x04003E26 RID: 15910
		private static readonly IntPtr NativeFieldInfoPtr__animatorDownTrigger;

		// Token: 0x04003E27 RID: 15911
		private static readonly IntPtr NativeFieldInfoPtr__animatorUpStateName;

		// Token: 0x04003E28 RID: 15912
		private static readonly IntPtr NativeFieldInfoPtr__animatorDownStateName;

		// Token: 0x04003E29 RID: 15913
		private static readonly IntPtr NativeFieldInfoPtr__upSound;

		// Token: 0x04003E2A RID: 15914
		private static readonly IntPtr NativeFieldInfoPtr__downSound;

		// Token: 0x04003E2B RID: 15915
		private static readonly IntPtr NativeFieldInfoPtr__openStateQuery;

		// Token: 0x04003E2C RID: 15916
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x04003E2D RID: 15917
		private static readonly IntPtr NativeFieldInfoPtr_CurrentState;

		// Token: 0x04003E2E RID: 15918
		private static readonly IntPtr NativeFieldInfoPtr_StartingState;

		// Token: 0x04003E2F RID: 15919
		private static readonly IntPtr NativeFieldInfoPtr_OnUp;

		// Token: 0x04003E30 RID: 15920
		private static readonly IntPtr NativeFieldInfoPtr_OnUpImmediate;

		// Token: 0x04003E31 RID: 15921
		private static readonly IntPtr NativeFieldInfoPtr_OnDown;

		// Token: 0x04003E32 RID: 15922
		private static readonly IntPtr NativeFieldInfoPtr_OnDownImmediate;

		// Token: 0x04003E33 RID: 15923
		private static readonly IntPtr NativeFieldInfoPtr__hasStarted;

		// Token: 0x04003E34 RID: 15924
		private static readonly IntPtr NativeFieldInfoPtr_delayAnimationTime;

		// Token: 0x04003E35 RID: 15925
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04003E36 RID: 15926
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04003E37 RID: 15927
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003E38 RID: 15928
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003E39 RID: 15929
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStateFromQuery_Private_Void_Boolean_0;

		// Token: 0x04003E3A RID: 15930
		private static readonly IntPtr NativeMethodInfoPtr_SetState_Public_Virtual_Void_State_Boolean_0;

		// Token: 0x04003E3B RID: 15931
		private static readonly IntPtr NativeMethodInfoPtr_TriggerUpAnimation_Private_Void_0;

		// Token: 0x04003E3C RID: 15932
		private static readonly IntPtr NativeMethodInfoPtr_TriggerDownAnimation_Private_Void_0;

		// Token: 0x04003E3D RID: 15933
		private static readonly IntPtr NativeMethodInfoPtr_SetAnimationDelay_Public_Void_Single_0;

		// Token: 0x04003E3E RID: 15934
		private static readonly IntPtr NativeMethodInfoPtr_DebugToggleState_Private_Void_0;

		// Token: 0x04003E3F RID: 15935
		private static readonly IntPtr NativeMethodInfoPtr_DebugToggleStateImmediate_Private_Void_0;

		// Token: 0x04003E40 RID: 15936
		private static readonly IntPtr NativeMethodInfoPtr_SetStateEditor_Public_Void_State_0;

		// Token: 0x04003E41 RID: 15937
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
