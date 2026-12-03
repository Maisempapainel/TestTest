using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.Player.Component;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200044D RID: 1101
	public class TreasurePodRewarder : IdHandler
	{
		// Token: 0x06005F7A RID: 24442 RVA: 0x0020DB4C File Offset: 0x0020BD4C
		// Note: this type is marked as 'beforefieldinit'.
		static TreasurePodRewarder()
		{
			Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "TreasurePodRewarder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr);
			TreasurePodRewarder.NativeFieldInfoPtr_OpenCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "OpenCue");
			TreasurePodRewarder.NativeFieldInfoPtr_OpenFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "OpenFX");
			TreasurePodRewarder.NativeFieldInfoPtr_AfterOpenFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "AfterOpenFX");
			TreasurePodRewarder.NativeFieldInfoPtr_UpgradeComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "UpgradeComponent");
			TreasurePodRewarder.NativeFieldInfoPtr_Blueprint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "Blueprint");
			TreasurePodRewarder.NativeFieldInfoPtr_SpawnObjs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "SpawnObjs");
			TreasurePodRewarder.NativeFieldInfoPtr_SpawnObjCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "SpawnObjCue");
			TreasurePodRewarder.NativeFieldInfoPtr_UnlockedSlimeAppearanceDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "UnlockedSlimeAppearanceDefinition");
			TreasurePodRewarder.NativeFieldInfoPtr_UnlockedSlimeAppearance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "UnlockedSlimeAppearance");
			TreasurePodRewarder.NativeFieldInfoPtr__suppressPediaUnlockNotificationCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_suppressPediaUnlockNotificationCondition");
			TreasurePodRewarder.NativeFieldInfoPtr__unsuppressPediaUnlocksIfTutorialsDisabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_unsuppressPediaUnlocksIfTutorialsDisabled");
			TreasurePodRewarder.NativeFieldInfoPtr__eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_eventDirector");
			TreasurePodRewarder.NativeFieldInfoPtr_ItemGapDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "ItemGapDelay");
			TreasurePodRewarder.NativeFieldInfoPtr_OpenDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "OpenDelay");
			TreasurePodRewarder.NativeFieldInfoPtr__ejectVel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_ejectVel");
			TreasurePodRewarder.NativeFieldInfoPtr__ejectOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_ejectOff");
			TreasurePodRewarder.NativeFieldInfoPtr__cellDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_cellDirector");
			TreasurePodRewarder.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "_model");
			TreasurePodRewarder.NativeMethodInfoPtr_get_HasAnyRewards_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675620);
			TreasurePodRewarder.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675621);
			TreasurePodRewarder.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675622);
			TreasurePodRewarder.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675623);
			TreasurePodRewarder.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675624);
			TreasurePodRewarder.NativeMethodInfoPtr_OnEnableCoroutine_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675625);
			TreasurePodRewarder.NativeMethodInfoPtr_Activate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675626);
			TreasurePodRewarder.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_TreasurePodModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675627);
			TreasurePodRewarder.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_TreasurePodModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675628);
			TreasurePodRewarder.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675629);
			TreasurePodRewarder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, 100675630);
		}

		// Token: 0x17001EB3 RID: 7859
		// (get) Token: 0x06005F7B RID: 24443 RVA: 0x0020DDC0 File Offset: 0x0020BFC0
		public unsafe bool HasAnyRewards
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 141554, RefRangeEnd = 141555, XrefRangeStart = 141541, XrefRangeEnd = 141554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_get_HasAnyRewards_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F7C RID: 24444 RVA: 0x0020DDFC File Offset: 0x0020BFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141555, XrefRangeEnd = 141562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F7D RID: 24445 RVA: 0x0020DE30 File Offset: 0x0020C030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141568, RefRangeEnd = 141569, XrefRangeStart = 141562, XrefRangeEnd = 141568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F7E RID: 24446 RVA: 0x0020DE64 File Offset: 0x0020C064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141569, XrefRangeEnd = 141579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F7F RID: 24447 RVA: 0x0020DE98 File Offset: 0x0020C098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141579, XrefRangeEnd = 141590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F80 RID: 24448 RVA: 0x0020DECC File Offset: 0x0020C0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141590, XrefRangeEnd = 141595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator OnEnableCoroutine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_OnEnableCoroutine_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06005F81 RID: 24449 RVA: 0x0020DF0C File Offset: 0x0020C10C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141642, RefRangeEnd = 141643, XrefRangeStart = 141595, XrefRangeEnd = 141642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_Activate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F82 RID: 24450 RVA: 0x0020DF40 File Offset: 0x0020C140
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(TreasurePodModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_TreasurePodModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F83 RID: 24451 RVA: 0x0020DF84 File Offset: 0x0020C184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(TreasurePodModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_TreasurePodModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F84 RID: 24452 RVA: 0x0020DFC8 File Offset: 0x0020C1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141643, XrefRangeEnd = 141645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string IdPrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodRewarder.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005F85 RID: 24453 RVA: 0x0020E00C File Offset: 0x0020C20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141645, XrefRangeEnd = 141651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreasurePodRewarder() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F86 RID: 24454 RVA: 0x0003403C File Offset: 0x0003223C
		public TreasurePodRewarder(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001EA1 RID: 7841
		// (get) Token: 0x06005F87 RID: 24455 RVA: 0x0020E048 File Offset: 0x0020C248
		// (set) Token: 0x06005F88 RID: 24456 RVA: 0x00034045 File Offset: 0x00032245
		public unsafe SECTR_AudioCue OpenCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_OpenCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_OpenCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA2 RID: 7842
		// (get) Token: 0x06005F89 RID: 24457 RVA: 0x0020E078 File Offset: 0x0020C278
		// (set) Token: 0x06005F8A RID: 24458 RVA: 0x00034064 File Offset: 0x00032264
		public unsafe GameObject OpenFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_OpenFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_OpenFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA3 RID: 7843
		// (get) Token: 0x06005F8B RID: 24459 RVA: 0x0020E0A8 File Offset: 0x0020C2A8
		// (set) Token: 0x06005F8C RID: 24460 RVA: 0x00034083 File Offset: 0x00032283
		public unsafe GameObject AfterOpenFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_AfterOpenFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_AfterOpenFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA4 RID: 7844
		// (get) Token: 0x06005F8D RID: 24461 RVA: 0x0020E0D8 File Offset: 0x0020C2D8
		// (set) Token: 0x06005F8E RID: 24462 RVA: 0x000340A2 File Offset: 0x000322A2
		public unsafe UpgradeComponent UpgradeComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_UpgradeComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_UpgradeComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA5 RID: 7845
		// (get) Token: 0x06005F8F RID: 24463 RVA: 0x0020E108 File Offset: 0x0020C308
		// (set) Token: 0x06005F90 RID: 24464 RVA: 0x000340C1 File Offset: 0x000322C1
		public unsafe GadgetDefinition Blueprint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_Blueprint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_Blueprint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA6 RID: 7846
		// (get) Token: 0x06005F91 RID: 24465 RVA: 0x0020E138 File Offset: 0x0020C338
		// (set) Token: 0x06005F92 RID: 24466 RVA: 0x000340E0 File Offset: 0x000322E0
		public unsafe Il2CppReferenceArray<IdentifiableType> SpawnObjs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_SpawnObjs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_SpawnObjs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA7 RID: 7847
		// (get) Token: 0x06005F93 RID: 24467 RVA: 0x0020E168 File Offset: 0x0020C368
		// (set) Token: 0x06005F94 RID: 24468 RVA: 0x000340FF File Offset: 0x000322FF
		public unsafe SECTR_AudioCue SpawnObjCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_SpawnObjCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_SpawnObjCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA8 RID: 7848
		// (get) Token: 0x06005F95 RID: 24469 RVA: 0x0020E198 File Offset: 0x0020C398
		// (set) Token: 0x06005F96 RID: 24470 RVA: 0x0003411E File Offset: 0x0003231E
		public unsafe SlimeDefinition UnlockedSlimeAppearanceDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_UnlockedSlimeAppearanceDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_UnlockedSlimeAppearanceDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EA9 RID: 7849
		// (get) Token: 0x06005F97 RID: 24471 RVA: 0x0020E1C8 File Offset: 0x0020C3C8
		// (set) Token: 0x06005F98 RID: 24472 RVA: 0x0003413D File Offset: 0x0003233D
		public unsafe SlimeAppearance UnlockedSlimeAppearance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_UnlockedSlimeAppearance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeAppearance>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr_UnlockedSlimeAppearance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EAA RID: 7850
		// (get) Token: 0x06005F99 RID: 24473 RVA: 0x0020E1F8 File Offset: 0x0020C3F8
		// (set) Token: 0x06005F9A RID: 24474 RVA: 0x0003415C File Offset: 0x0003235C
		public unsafe CompositeQueryComponent _suppressPediaUnlockNotificationCondition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__suppressPediaUnlockNotificationCondition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompositeQueryComponent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__suppressPediaUnlockNotificationCondition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EAB RID: 7851
		// (get) Token: 0x06005F9B RID: 24475 RVA: 0x0020E228 File Offset: 0x0020C428
		// (set) Token: 0x06005F9C RID: 24476 RVA: 0x0003417B File Offset: 0x0003237B
		public unsafe bool _unsuppressPediaUnlocksIfTutorialsDisabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__unsuppressPediaUnlocksIfTutorialsDisabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__unsuppressPediaUnlocksIfTutorialsDisabled)) = value;
			}
		}

		// Token: 0x17001EAC RID: 7852
		// (get) Token: 0x06005F9D RID: 24477 RVA: 0x0020E250 File Offset: 0x0020C450
		// (set) Token: 0x06005F9E RID: 24478 RVA: 0x00034196 File Offset: 0x00032396
		public unsafe EventDirector _eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EAD RID: 7853
		// (get) Token: 0x06005F9F RID: 24479 RVA: 0x0020E280 File Offset: 0x0020C480
		// (set) Token: 0x06005FA0 RID: 24480 RVA: 0x000341B5 File Offset: 0x000323B5
		public unsafe static float ItemGapDelay
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(TreasurePodRewarder.NativeFieldInfoPtr_ItemGapDelay, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreasurePodRewarder.NativeFieldInfoPtr_ItemGapDelay, (void*)(&value));
			}
		}

		// Token: 0x17001EAE RID: 7854
		// (get) Token: 0x06005FA1 RID: 24481 RVA: 0x0020E29C File Offset: 0x0020C49C
		// (set) Token: 0x06005FA2 RID: 24482 RVA: 0x000341C3 File Offset: 0x000323C3
		public unsafe static float OpenDelay
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(TreasurePodRewarder.NativeFieldInfoPtr_OpenDelay, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreasurePodRewarder.NativeFieldInfoPtr_OpenDelay, (void*)(&value));
			}
		}

		// Token: 0x17001EAF RID: 7855
		// (get) Token: 0x06005FA3 RID: 24483 RVA: 0x0020E2B8 File Offset: 0x0020C4B8
		// (set) Token: 0x06005FA4 RID: 24484 RVA: 0x000341D1 File Offset: 0x000323D1
		public unsafe static Vector3 _ejectVel
		{
			get
			{
				Vector3 result;
				IL2CPP.il2cpp_field_static_get_value(TreasurePodRewarder.NativeFieldInfoPtr__ejectVel, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreasurePodRewarder.NativeFieldInfoPtr__ejectVel, (void*)(&value));
			}
		}

		// Token: 0x17001EB0 RID: 7856
		// (get) Token: 0x06005FA5 RID: 24485 RVA: 0x0020E2D4 File Offset: 0x0020C4D4
		// (set) Token: 0x06005FA6 RID: 24486 RVA: 0x000341DF File Offset: 0x000323DF
		public unsafe static Vector3 _ejectOff
		{
			get
			{
				Vector3 result;
				IL2CPP.il2cpp_field_static_get_value(TreasurePodRewarder.NativeFieldInfoPtr__ejectOff, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreasurePodRewarder.NativeFieldInfoPtr__ejectOff, (void*)(&value));
			}
		}

		// Token: 0x17001EB1 RID: 7857
		// (get) Token: 0x06005FA7 RID: 24487 RVA: 0x0020E2F0 File Offset: 0x0020C4F0
		// (set) Token: 0x06005FA8 RID: 24488 RVA: 0x000341ED File Offset: 0x000323ED
		public unsafe CellDirector _cellDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__cellDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CellDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__cellDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EB2 RID: 7858
		// (get) Token: 0x06005FA9 RID: 24489 RVA: 0x0020E320 File Offset: 0x0020C520
		// (set) Token: 0x06005FAA RID: 24490 RVA: 0x0003420C File Offset: 0x0003240C
		public unsafe TreasurePodModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TreasurePodModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E62 RID: 15970
		private static readonly IntPtr NativeFieldInfoPtr_OpenCue;

		// Token: 0x04003E63 RID: 15971
		private static readonly IntPtr NativeFieldInfoPtr_OpenFX;

		// Token: 0x04003E64 RID: 15972
		private static readonly IntPtr NativeFieldInfoPtr_AfterOpenFX;

		// Token: 0x04003E65 RID: 15973
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComponent;

		// Token: 0x04003E66 RID: 15974
		private static readonly IntPtr NativeFieldInfoPtr_Blueprint;

		// Token: 0x04003E67 RID: 15975
		private static readonly IntPtr NativeFieldInfoPtr_SpawnObjs;

		// Token: 0x04003E68 RID: 15976
		private static readonly IntPtr NativeFieldInfoPtr_SpawnObjCue;

		// Token: 0x04003E69 RID: 15977
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedSlimeAppearanceDefinition;

		// Token: 0x04003E6A RID: 15978
		private static readonly IntPtr NativeFieldInfoPtr_UnlockedSlimeAppearance;

		// Token: 0x04003E6B RID: 15979
		private static readonly IntPtr NativeFieldInfoPtr__suppressPediaUnlockNotificationCondition;

		// Token: 0x04003E6C RID: 15980
		private static readonly IntPtr NativeFieldInfoPtr__unsuppressPediaUnlocksIfTutorialsDisabled;

		// Token: 0x04003E6D RID: 15981
		private static readonly IntPtr NativeFieldInfoPtr__eventDirector;

		// Token: 0x04003E6E RID: 15982
		private static readonly IntPtr NativeFieldInfoPtr_ItemGapDelay;

		// Token: 0x04003E6F RID: 15983
		private static readonly IntPtr NativeFieldInfoPtr_OpenDelay;

		// Token: 0x04003E70 RID: 15984
		private static readonly IntPtr NativeFieldInfoPtr__ejectVel;

		// Token: 0x04003E71 RID: 15985
		private static readonly IntPtr NativeFieldInfoPtr__ejectOff;

		// Token: 0x04003E72 RID: 15986
		private static readonly IntPtr NativeFieldInfoPtr__cellDirector;

		// Token: 0x04003E73 RID: 15987
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04003E74 RID: 15988
		private static readonly IntPtr NativeMethodInfoPtr_get_HasAnyRewards_Public_get_Boolean_0;

		// Token: 0x04003E75 RID: 15989
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003E76 RID: 15990
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x04003E77 RID: 15991
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003E78 RID: 15992
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x04003E79 RID: 15993
		private static readonly IntPtr NativeMethodInfoPtr_OnEnableCoroutine_Private_IEnumerator_0;

		// Token: 0x04003E7A RID: 15994
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Void_0;

		// Token: 0x04003E7B RID: 15995
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_TreasurePodModel_0;

		// Token: 0x04003E7C RID: 15996
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_TreasurePodModel_0;

		// Token: 0x04003E7D RID: 15997
		private static readonly IntPtr NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0;

		// Token: 0x04003E7E RID: 15998
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001369 RID: 4969
		[ObfuscatedName("MonomiPark.SlimeRancher.World.TreasurePodRewarder+<OnEnableCoroutine>d__24")]
		public sealed class _OnEnableCoroutine_d__24 : Il2CppSystem.Object
		{
			// Token: 0x06016527 RID: 91431 RVA: 0x00557420 File Offset: 0x00555620
			// Note: this type is marked as 'beforefieldinit'.
			static _OnEnableCoroutine_d__24()
			{
				Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreasurePodRewarder>.NativeClassPtr, "<OnEnableCoroutine>d__24");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr);
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, "<>1__state");
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, "<>2__current");
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, "<>4__this");
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, 100675632);
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, 100675633);
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, 100675634);
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, 100675635);
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, 100675636);
				TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr, 100675637);
			}

			// Token: 0x06016528 RID: 91432 RVA: 0x00557500 File Offset: 0x00555700
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _OnEnableCoroutine_d__24(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodRewarder._OnEnableCoroutine_d__24>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016529 RID: 91433 RVA: 0x00557548 File Offset: 0x00555748
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601652A RID: 91434 RVA: 0x0055757C File Offset: 0x0055577C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141519, XrefRangeEnd = 141536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170073C6 RID: 29638
			// (get) Token: 0x0601652B RID: 91435 RVA: 0x005575B8 File Offset: 0x005557B8
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601652C RID: 91436 RVA: 0x005575F8 File Offset: 0x005557F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141536, XrefRangeEnd = 141541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170073C7 RID: 29639
			// (get) Token: 0x0601652D RID: 91437 RVA: 0x0055762C File Offset: 0x0055582C
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601652E RID: 91438 RVA: 0x000BDAAE File Offset: 0x000BBCAE
			public _OnEnableCoroutine_d__24(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073C3 RID: 29635
			// (get) Token: 0x0601652F RID: 91439 RVA: 0x0055766C File Offset: 0x0055586C
			// (set) Token: 0x06016530 RID: 91440 RVA: 0x000BDAB7 File Offset: 0x000BBCB7
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170073C4 RID: 29636
			// (get) Token: 0x06016531 RID: 91441 RVA: 0x00557694 File Offset: 0x00555894
			// (set) Token: 0x06016532 RID: 91442 RVA: 0x000BDAD2 File Offset: 0x000BBCD2
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073C5 RID: 29637
			// (get) Token: 0x06016533 RID: 91443 RVA: 0x005576C4 File Offset: 0x005558C4
			// (set) Token: 0x06016534 RID: 91444 RVA: 0x000BDAF1 File Offset: 0x000BBCF1
			public unsafe TreasurePodRewarder __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TreasurePodRewarder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodRewarder._OnEnableCoroutine_d__24.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E865 RID: 59493
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E866 RID: 59494
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E867 RID: 59495
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400E868 RID: 59496
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E869 RID: 59497
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E86A RID: 59498
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E86B RID: 59499
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E86C RID: 59500
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E86D RID: 59501
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
