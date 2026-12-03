using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D14 RID: 3348
	public class EndGameRewardsDataModel : Object
	{
		// Token: 0x060113AA RID: 70570 RVA: 0x0045A220 File Offset: 0x00458420
		// Note: this type is marked as 'beforefieldinit'.
		static EndGameRewardsDataModel()
		{
			Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "EndGameRewardsDataModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr);
			EndGameRewardsDataModel.NativeFieldInfoPtr_RewardsProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "RewardsProgress");
			EndGameRewardsDataModel.NativeFieldInfoPtr_OnModelChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "OnModelChanged");
			EndGameRewardsDataModel.NativeFieldInfoPtr_OnRewardProgressChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "OnRewardProgressChanged");
			EndGameRewardsDataModel.NativeFieldInfoPtr_OnItemCountChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "OnItemCountChanged");
			EndGameRewardsDataModel.NativeMethodInfoPtr_add_OnModelChanged_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697032);
			EndGameRewardsDataModel.NativeMethodInfoPtr_remove_OnModelChanged_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697033);
			EndGameRewardsDataModel.NativeMethodInfoPtr_add_OnRewardProgressChanged_Public_add_Void_OnRewardChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697034);
			EndGameRewardsDataModel.NativeMethodInfoPtr_remove_OnRewardProgressChanged_Public_rem_Void_OnRewardChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697035);
			EndGameRewardsDataModel.NativeMethodInfoPtr_add_OnItemCountChanged_Public_add_Void_OnRewardItemCountChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697036);
			EndGameRewardsDataModel.NativeMethodInfoPtr_remove_OnItemCountChanged_Public_rem_Void_OnRewardItemCountChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697037);
			EndGameRewardsDataModel.NativeMethodInfoPtr_Debug_AddProgressToAll_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697038);
			EndGameRewardsDataModel.NativeMethodInfoPtr_GetItemProgressOrDefault_Public_Int32_String_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697039);
			EndGameRewardsDataModel.NativeMethodInfoPtr_SetItemProgress_Public_Void_String_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697040);
			EndGameRewardsDataModel.NativeMethodInfoPtr_ClearItemProgress_Public_Void_String_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697041);
			EndGameRewardsDataModel.NativeMethodInfoPtr_ClearRewardProgress_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697042);
			EndGameRewardsDataModel.NativeMethodInfoPtr_HasRewardProgress_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697043);
			EndGameRewardsDataModel.NativeMethodInfoPtr_LoadFrom_Public_Void_EndGameRewardsDataV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697044);
			EndGameRewardsDataModel.NativeMethodInfoPtr_SaveTo_Public_Void_EndGameRewardsDataV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697045);
			EndGameRewardsDataModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, 100697046);
		}

		// Token: 0x060113AB RID: 70571 RVA: 0x0045A3CC File Offset: 0x004585CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 344634, RefRangeEnd = 344637, XrefRangeStart = 344630, XrefRangeEnd = 344634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnModelChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_add_OnModelChanged_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113AC RID: 70572 RVA: 0x0045A410 File Offset: 0x00458610
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344641, RefRangeEnd = 344643, XrefRangeStart = 344637, XrefRangeEnd = 344641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnModelChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_remove_OnModelChanged_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113AD RID: 70573 RVA: 0x0045A454 File Offset: 0x00458654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344647, RefRangeEnd = 344648, XrefRangeStart = 344643, XrefRangeEnd = 344647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnRewardProgressChanged(EndGameRewardsDataModel.OnRewardChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_add_OnRewardProgressChanged_Public_add_Void_OnRewardChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113AE RID: 70574 RVA: 0x0045A498 File Offset: 0x00458698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344652, RefRangeEnd = 344653, XrefRangeStart = 344648, XrefRangeEnd = 344652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnRewardProgressChanged(EndGameRewardsDataModel.OnRewardChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_remove_OnRewardProgressChanged_Public_rem_Void_OnRewardChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113AF RID: 70575 RVA: 0x0045A4DC File Offset: 0x004586DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 344657, RefRangeEnd = 344661, XrefRangeStart = 344653, XrefRangeEnd = 344657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnItemCountChanged(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_add_OnItemCountChanged_Public_add_Void_OnRewardItemCountChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B0 RID: 70576 RVA: 0x0045A520 File Offset: 0x00458720
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 344665, RefRangeEnd = 344670, XrefRangeStart = 344661, XrefRangeEnd = 344665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnItemCountChanged(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_remove_OnItemCountChanged_Public_rem_Void_OnRewardItemCountChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B1 RID: 70577 RVA: 0x0045A564 File Offset: 0x00458764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344670, XrefRangeEnd = 344713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Debug_AddProgressToAll(int count)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_Debug_AddProgressToAll_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B2 RID: 70578 RVA: 0x0045A598 File Offset: 0x00458798
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 344719, RefRangeEnd = 344723, XrefRangeStart = 344713, XrefRangeEnd = 344719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetItemProgressOrDefault(string rewardId, IdentifiableType identifiableType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_GetItemProgressOrDefault_Public_Int32_String_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113B3 RID: 70579 RVA: 0x0045A5F8 File Offset: 0x004587F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344750, RefRangeEnd = 344752, XrefRangeStart = 344723, XrefRangeEnd = 344750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetItemProgress(string rewardId, IdentifiableType identifiableType, int countCollected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countCollected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_SetItemProgress_Public_Void_String_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B4 RID: 70580 RVA: 0x0045A65C File Offset: 0x0045885C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344752, XrefRangeEnd = 344764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearItemProgress(string rewardId, IdentifiableType identifiableType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_ClearItemProgress_Public_Void_String_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B5 RID: 70581 RVA: 0x0045A6B0 File Offset: 0x004588B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344767, RefRangeEnd = 344769, XrefRangeStart = 344764, XrefRangeEnd = 344767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ClearRewardProgress(string rewardId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_ClearRewardProgress_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113B6 RID: 70582 RVA: 0x0045A700 File Offset: 0x00458900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344773, RefRangeEnd = 344774, XrefRangeStart = 344769, XrefRangeEnd = 344773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasRewardProgress(string rewardId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_HasRewardProgress_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113B7 RID: 70583 RVA: 0x0045A750 File Offset: 0x00458950
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344842, RefRangeEnd = 344843, XrefRangeStart = 344774, XrefRangeEnd = 344842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFrom(EndGameRewardsDataV01 model, ILoadReferenceTranslation loadTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_LoadFrom_Public_Void_EndGameRewardsDataV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B8 RID: 70584 RVA: 0x0045A7A4 File Offset: 0x004589A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344899, RefRangeEnd = 344900, XrefRangeStart = 344843, XrefRangeEnd = 344899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTo(EndGameRewardsDataV01 model, ISaveReferenceTranslation saveTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr_SaveTo_Public_Void_EndGameRewardsDataV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113B9 RID: 70585 RVA: 0x0045A7F8 File Offset: 0x004589F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344900, XrefRangeEnd = 344908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndGameRewardsDataModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113BA RID: 70586 RVA: 0x00093FA3 File Offset: 0x000921A3
		public EndGameRewardsDataModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005942 RID: 22850
		// (get) Token: 0x060113BB RID: 70587 RVA: 0x0045A834 File Offset: 0x00458A34
		// (set) Token: 0x060113BC RID: 70588 RVA: 0x00093FAC File Offset: 0x000921AC
		public unsafe Dictionary<string, EndGameRewardsDataModel.RewardProgress> RewardsProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_RewardsProgress);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, EndGameRewardsDataModel.RewardProgress>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_RewardsProgress), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005943 RID: 22851
		// (get) Token: 0x060113BD RID: 70589 RVA: 0x0045A864 File Offset: 0x00458A64
		// (set) Token: 0x060113BE RID: 70590 RVA: 0x00093FCB File Offset: 0x000921CB
		public unsafe Action OnModelChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_OnModelChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_OnModelChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005944 RID: 22852
		// (get) Token: 0x060113BF RID: 70591 RVA: 0x0045A894 File Offset: 0x00458A94
		// (set) Token: 0x060113C0 RID: 70592 RVA: 0x00093FEA File Offset: 0x000921EA
		public unsafe EndGameRewardsDataModel.OnRewardChangedDelegate OnRewardProgressChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_OnRewardProgressChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataModel.OnRewardChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_OnRewardProgressChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005945 RID: 22853
		// (get) Token: 0x060113C1 RID: 70593 RVA: 0x0045A8C4 File Offset: 0x00458AC4
		// (set) Token: 0x060113C2 RID: 70594 RVA: 0x00094009 File Offset: 0x00092209
		public unsafe EndGameRewardsDataModel.OnRewardItemCountChangedDelegate OnItemCountChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_OnItemCountChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.NativeFieldInfoPtr_OnItemCountChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B2D3 RID: 45779
		private static readonly IntPtr NativeFieldInfoPtr_RewardsProgress;

		// Token: 0x0400B2D4 RID: 45780
		private static readonly IntPtr NativeFieldInfoPtr_OnModelChanged;

		// Token: 0x0400B2D5 RID: 45781
		private static readonly IntPtr NativeFieldInfoPtr_OnRewardProgressChanged;

		// Token: 0x0400B2D6 RID: 45782
		private static readonly IntPtr NativeFieldInfoPtr_OnItemCountChanged;

		// Token: 0x0400B2D7 RID: 45783
		private static readonly IntPtr NativeMethodInfoPtr_add_OnModelChanged_Public_add_Void_Action_0;

		// Token: 0x0400B2D8 RID: 45784
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnModelChanged_Public_rem_Void_Action_0;

		// Token: 0x0400B2D9 RID: 45785
		private static readonly IntPtr NativeMethodInfoPtr_add_OnRewardProgressChanged_Public_add_Void_OnRewardChangedDelegate_0;

		// Token: 0x0400B2DA RID: 45786
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnRewardProgressChanged_Public_rem_Void_OnRewardChangedDelegate_0;

		// Token: 0x0400B2DB RID: 45787
		private static readonly IntPtr NativeMethodInfoPtr_add_OnItemCountChanged_Public_add_Void_OnRewardItemCountChangedDelegate_0;

		// Token: 0x0400B2DC RID: 45788
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnItemCountChanged_Public_rem_Void_OnRewardItemCountChangedDelegate_0;

		// Token: 0x0400B2DD RID: 45789
		private static readonly IntPtr NativeMethodInfoPtr_Debug_AddProgressToAll_Public_Static_Void_Int32_0;

		// Token: 0x0400B2DE RID: 45790
		private static readonly IntPtr NativeMethodInfoPtr_GetItemProgressOrDefault_Public_Int32_String_IdentifiableType_0;

		// Token: 0x0400B2DF RID: 45791
		private static readonly IntPtr NativeMethodInfoPtr_SetItemProgress_Public_Void_String_IdentifiableType_Int32_0;

		// Token: 0x0400B2E0 RID: 45792
		private static readonly IntPtr NativeMethodInfoPtr_ClearItemProgress_Public_Void_String_IdentifiableType_0;

		// Token: 0x0400B2E1 RID: 45793
		private static readonly IntPtr NativeMethodInfoPtr_ClearRewardProgress_Public_Boolean_String_0;

		// Token: 0x0400B2E2 RID: 45794
		private static readonly IntPtr NativeMethodInfoPtr_HasRewardProgress_Public_Boolean_String_0;

		// Token: 0x0400B2E3 RID: 45795
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_EndGameRewardsDataV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B2E4 RID: 45796
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_EndGameRewardsDataV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B2E5 RID: 45797
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001860 RID: 6240
		public sealed class OnRewardChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019ACB RID: 105163 RVA: 0x005F92EC File Offset: 0x005F74EC
			// Note: this type is marked as 'beforefieldinit'.
			static OnRewardChangedDelegate()
			{
				Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "OnRewardChangedDelegate");
				EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardChangedDelegate>.NativeClassPtr, 100697047);
				EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardChangedDelegate>.NativeClassPtr, 100697048);
				EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardChangedDelegate>.NativeClassPtr, 100697049);
				EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardChangedDelegate>.NativeClassPtr, 100697050);
			}

			// Token: 0x06019ACC RID: 105164 RVA: 0x005F9360 File Offset: 0x005F7560
			[CallerCount(31)]
			[CachedScanResults(RefRangeStart = 56896, RefRangeEnd = 56927, XrefRangeStart = 56896, XrefRangeEnd = 56927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnRewardChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019ACD RID: 105165 RVA: 0x005F93BC File Offset: 0x005F75BC
			[CallerCount(0)]
			public unsafe void Invoke(string rewardId)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019ACE RID: 105166 RVA: 0x005F9400 File Offset: 0x005F7600
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(string rewardId, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019ACF RID: 105167 RVA: 0x005F9474 File Offset: 0x005F7674
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AD0 RID: 105168 RVA: 0x000D67D1 File Offset: 0x000D49D1
			public OnRewardChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019AD1 RID: 105169 RVA: 0x000D67DA File Offset: 0x000D49DA
			public static implicit operator EndGameRewardsDataModel.OnRewardChangedDelegate(Action<string> A_0)
			{
				return DelegateSupport.ConvertDelegate<EndGameRewardsDataModel.OnRewardChangedDelegate>(A_0);
			}

			// Token: 0x06019AD2 RID: 105170 RVA: 0x000D67E2 File Offset: 0x000D49E2
			public static EndGameRewardsDataModel.OnRewardChangedDelegate operator +(EndGameRewardsDataModel.OnRewardChangedDelegate A_0, EndGameRewardsDataModel.OnRewardChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<EndGameRewardsDataModel.OnRewardChangedDelegate>();
			}

			// Token: 0x06019AD3 RID: 105171 RVA: 0x000D67F0 File Offset: 0x000D49F0
			public static EndGameRewardsDataModel.OnRewardChangedDelegate operator -(EndGameRewardsDataModel.OnRewardChangedDelegate A_0, EndGameRewardsDataModel.OnRewardChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<EndGameRewardsDataModel.OnRewardChangedDelegate>();
				}
				return result;
			}

			// Token: 0x0401094C RID: 67916
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401094D RID: 67917
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0;

			// Token: 0x0401094E RID: 67918
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0;

			// Token: 0x0401094F RID: 67919
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001861 RID: 6241
		public sealed class OnRewardItemCountChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019AD4 RID: 105172 RVA: 0x005F94B8 File Offset: 0x005F76B8
			// Note: this type is marked as 'beforefieldinit'.
			static OnRewardItemCountChangedDelegate()
			{
				Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "OnRewardItemCountChangedDelegate");
				EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>.NativeClassPtr, 100697051);
				EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>.NativeClassPtr, 100697052);
				EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_IdentifiableType_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>.NativeClassPtr, 100697053);
				EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>.NativeClassPtr, 100697054);
			}

			// Token: 0x06019AD5 RID: 105173 RVA: 0x005F952C File Offset: 0x005F772C
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 344583, RefRangeEnd = 344595, XrefRangeStart = 344579, XrefRangeEnd = 344583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnRewardItemCountChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AD6 RID: 105174 RVA: 0x005F9588 File Offset: 0x005F7788
			[CallerCount(0)]
			public unsafe void Invoke(string rewardId, IdentifiableType item, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AD7 RID: 105175 RVA: 0x005F95EC File Offset: 0x005F77EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344595, XrefRangeEnd = 344598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(string rewardId, IdentifiableType item, int count, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rewardId);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_IdentifiableType_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019AD8 RID: 105176 RVA: 0x005F9684 File Offset: 0x005F7884
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AD9 RID: 105177 RVA: 0x000D6801 File Offset: 0x000D4A01
			public OnRewardItemCountChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019ADA RID: 105178 RVA: 0x000D680A File Offset: 0x000D4A0A
			public static implicit operator EndGameRewardsDataModel.OnRewardItemCountChangedDelegate(Action<string, IdentifiableType, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>(A_0);
			}

			// Token: 0x06019ADB RID: 105179 RVA: 0x000D6812 File Offset: 0x000D4A12
			public static EndGameRewardsDataModel.OnRewardItemCountChangedDelegate operator +(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate A_0, EndGameRewardsDataModel.OnRewardItemCountChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>();
			}

			// Token: 0x06019ADC RID: 105180 RVA: 0x000D6820 File Offset: 0x000D4A20
			public static EndGameRewardsDataModel.OnRewardItemCountChangedDelegate operator -(EndGameRewardsDataModel.OnRewardItemCountChangedDelegate A_0, EndGameRewardsDataModel.OnRewardItemCountChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<EndGameRewardsDataModel.OnRewardItemCountChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010950 RID: 67920
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010951 RID: 67921
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_IdentifiableType_Int32_0;

			// Token: 0x04010952 RID: 67922
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_IdentifiableType_Int32_AsyncCallback_Object_0;

			// Token: 0x04010953 RID: 67923
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001862 RID: 6242
		public class RewardProgress : Object
		{
			// Token: 0x06019ADD RID: 105181 RVA: 0x005F96C8 File Offset: 0x005F78C8
			// Note: this type is marked as 'beforefieldinit'.
			static RewardProgress()
			{
				Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "RewardProgress");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr);
				EndGameRewardsDataModel.RewardProgress.NativeFieldInfoPtr_Identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr, "Identifier");
				EndGameRewardsDataModel.RewardProgress.NativeFieldInfoPtr_CountsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr, "CountsCollected");
				EndGameRewardsDataModel.RewardProgress.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr, 100697055);
				EndGameRewardsDataModel.RewardProgress.NativeMethodInfoPtr__ctor_Public_Void_String_Dictionary_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr, 100697056);
				EndGameRewardsDataModel.RewardProgress.NativeMethodInfoPtr_GetCountCollectedOrDefault_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr, 100697057);
			}

			// Token: 0x06019ADE RID: 105182 RVA: 0x005F9758 File Offset: 0x005F7958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344598, XrefRangeEnd = 344607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RewardProgress(string identifier) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.RewardProgress.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019ADF RID: 105183 RVA: 0x005F97A4 File Offset: 0x005F79A4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 344617, RefRangeEnd = 344618, XrefRangeStart = 344607, XrefRangeEnd = 344617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RewardProgress(string identifier, Dictionary<IdentifiableType, int> counts) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel.RewardProgress>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(counts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.RewardProgress.NativeMethodInfoPtr__ctor_Public_Void_String_Dictionary_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AE0 RID: 105184 RVA: 0x005F9804 File Offset: 0x005F7A04
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 344621, RefRangeEnd = 344624, XrefRangeStart = 344618, XrefRangeEnd = 344621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetCountCollectedOrDefault(IdentifiableType identType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.RewardProgress.NativeMethodInfoPtr_GetCountCollectedOrDefault_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019AE1 RID: 105185 RVA: 0x000D6831 File Offset: 0x000D4A31
			public RewardProgress(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082E6 RID: 33510
			// (get) Token: 0x06019AE2 RID: 105186 RVA: 0x005F9854 File Offset: 0x005F7A54
			// (set) Token: 0x06019AE3 RID: 105187 RVA: 0x000D683A File Offset: 0x000D4A3A
			public unsafe string Identifier
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.RewardProgress.NativeFieldInfoPtr_Identifier);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.RewardProgress.NativeFieldInfoPtr_Identifier), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170082E7 RID: 33511
			// (get) Token: 0x06019AE4 RID: 105188 RVA: 0x005F987C File Offset: 0x005F7A7C
			// (set) Token: 0x06019AE5 RID: 105189 RVA: 0x000D6859 File Offset: 0x000D4A59
			public unsafe Dictionary<IdentifiableType, int> CountsCollected
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.RewardProgress.NativeFieldInfoPtr_CountsCollected);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.RewardProgress.NativeFieldInfoPtr_CountsCollected), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010954 RID: 67924
			private static readonly IntPtr NativeFieldInfoPtr_Identifier;

			// Token: 0x04010955 RID: 67925
			private static readonly IntPtr NativeFieldInfoPtr_CountsCollected;

			// Token: 0x04010956 RID: 67926
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

			// Token: 0x04010957 RID: 67927
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Dictionary_2_IdentifiableType_Int32_0;

			// Token: 0x04010958 RID: 67928
			private static readonly IntPtr NativeMethodInfoPtr_GetCountCollectedOrDefault_Public_Int32_IdentifiableType_0;
		}

		// Token: 0x02001863 RID: 6243
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.EndGameRewardsDataModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019AE6 RID: 105190 RVA: 0x005F98AC File Offset: 0x005F7AAC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr);
				EndGameRewardsDataModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr, "<>9");
				EndGameRewardsDataModel.__c.NativeFieldInfoPtr___9__20_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr, "<>9__20_1");
				EndGameRewardsDataModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr, 100697059);
				EndGameRewardsDataModel.__c.NativeMethodInfoPtr__SaveTo_b__20_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr, 100697060);
			}

			// Token: 0x06019AE7 RID: 105191 RVA: 0x005F9928 File Offset: 0x005F7B28
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AE8 RID: 105192 RVA: 0x005F9964 File Offset: 0x005F7B64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344624, XrefRangeEnd = 344625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SaveTo_b__20_1(KeyValuePair<IdentifiableType, int> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.__c.NativeMethodInfoPtr__SaveTo_b__20_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019AE9 RID: 105193 RVA: 0x000D6878 File Offset: 0x000D4A78
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082E8 RID: 33512
			// (get) Token: 0x06019AEA RID: 105194 RVA: 0x005F99B8 File Offset: 0x005F7BB8
			// (set) Token: 0x06019AEB RID: 105195 RVA: 0x000D6881 File Offset: 0x000D4A81
			public unsafe static EndGameRewardsDataModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardsDataModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardsDataModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082E9 RID: 33513
			// (get) Token: 0x06019AEC RID: 105196 RVA: 0x005F99E0 File Offset: 0x005F7BE0
			// (set) Token: 0x06019AED RID: 105197 RVA: 0x000D6893 File Offset: 0x000D4A93
			public unsafe static Func<KeyValuePair<IdentifiableType, int>, int> __9__20_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardsDataModel.__c.NativeFieldInfoPtr___9__20_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardsDataModel.__c.NativeFieldInfoPtr___9__20_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010959 RID: 67929
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401095A RID: 67930
			private static readonly IntPtr NativeFieldInfoPtr___9__20_1;

			// Token: 0x0401095B RID: 67931
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401095C RID: 67932
			private static readonly IntPtr NativeMethodInfoPtr__SaveTo_b__20_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;
		}

		// Token: 0x02001864 RID: 6244
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.EndGameRewardsDataModel+<>c__DisplayClass20_0")]
		public sealed class __c__DisplayClass20_0 : Object
		{
			// Token: 0x06019AEE RID: 105198 RVA: 0x005F9A08 File Offset: 0x005F7C08
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass20_0()
			{
				Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataModel>.NativeClassPtr, "<>c__DisplayClass20_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr);
				EndGameRewardsDataModel.__c__DisplayClass20_0.NativeFieldInfoPtr_saveTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr, "saveTranslation");
				EndGameRewardsDataModel.__c__DisplayClass20_0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr, "<>9__0");
				EndGameRewardsDataModel.__c__DisplayClass20_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr, 100697061);
				EndGameRewardsDataModel.__c__DisplayClass20_0.NativeMethodInfoPtr__SaveTo_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr, 100697062);
			}

			// Token: 0x06019AEF RID: 105199 RVA: 0x005F9A84 File Offset: 0x005F7C84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass20_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataModel.__c__DisplayClass20_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.__c__DisplayClass20_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AF0 RID: 105200 RVA: 0x005F9AC0 File Offset: 0x005F7CC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344625, XrefRangeEnd = 344630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SaveTo_b__0(KeyValuePair<IdentifiableType, int> key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataModel.__c__DisplayClass20_0.NativeMethodInfoPtr__SaveTo_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019AF1 RID: 105201 RVA: 0x000D68A5 File Offset: 0x000D4AA5
			public __c__DisplayClass20_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082EA RID: 33514
			// (get) Token: 0x06019AF2 RID: 105202 RVA: 0x005F9B14 File Offset: 0x005F7D14
			// (set) Token: 0x06019AF3 RID: 105203 RVA: 0x000D68AE File Offset: 0x000D4AAE
			public unsafe ISaveReferenceTranslation saveTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.__c__DisplayClass20_0.NativeFieldInfoPtr_saveTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.__c__DisplayClass20_0.NativeFieldInfoPtr_saveTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082EB RID: 33515
			// (get) Token: 0x06019AF4 RID: 105204 RVA: 0x005F9B44 File Offset: 0x005F7D44
			// (set) Token: 0x06019AF5 RID: 105205 RVA: 0x000D68CD File Offset: 0x000D4ACD
			public unsafe Func<KeyValuePair<IdentifiableType, int>, int> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.__c__DisplayClass20_0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, int>, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataModel.__c__DisplayClass20_0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401095D RID: 67933
			private static readonly IntPtr NativeFieldInfoPtr_saveTranslation;

			// Token: 0x0401095E RID: 67934
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0401095F RID: 67935
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010960 RID: 67936
			private static readonly IntPtr NativeMethodInfoPtr__SaveTo_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;
		}
	}
}
