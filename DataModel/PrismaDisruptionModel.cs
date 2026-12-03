using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Labyrinth;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D30 RID: 3376
	public class PrismaDisruptionModel : Object
	{
		// Token: 0x06011757 RID: 71511 RVA: 0x00469038 File Offset: 0x00467238
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaDisruptionModel()
		{
			Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PrismaDisruptionModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr);
			PrismaDisruptionModel.NativeFieldInfoPtr__areaDatas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "_areaDatas");
			PrismaDisruptionModel.NativeFieldInfoPtr__forecastedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "_forecastedTime");
			PrismaDisruptionModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "_participant");
			PrismaDisruptionModel.NativeFieldInfoPtr__disruptionWorldConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "_disruptionWorldConfig");
			PrismaDisruptionModel.NativeFieldInfoPtr__areaRefreshNeeded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "_areaRefreshNeeded");
			PrismaDisruptionModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697642);
			PrismaDisruptionModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697643);
			PrismaDisruptionModel.NativeMethodInfoPtr_AssignConfig_Public_Void_DisruptionWorldConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697644);
			PrismaDisruptionModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697645);
			PrismaDisruptionModel.NativeMethodInfoPtr_DoesHistoricDataExist_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697646);
			PrismaDisruptionModel.NativeMethodInfoPtr_DoesHistoricGroupDataExist_Public_Boolean_DisruptionAreaGroupConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697647);
			PrismaDisruptionModel.NativeMethodInfoPtr_HasAnyDisruptionOccured_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697648);
			PrismaDisruptionModel.NativeMethodInfoPtr_GetNextChangeTime_Public_Double_DisruptionAreaDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697649);
			PrismaDisruptionModel.NativeMethodInfoPtr_GetStateAtTime_Public_DisruptionLevel_DisruptionAreaDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697650);
			PrismaDisruptionModel.NativeMethodInfoPtr_SetForecastUnlocked_Public_Void_DisruptionAreaGroupConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697651);
			PrismaDisruptionModel.NativeMethodInfoPtr_PopulateTimedForecasts_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697652);
			PrismaDisruptionModel.NativeMethodInfoPtr_PopulateInitialForecasts_Public_Void_DisruptionAreaGroupConfig_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697653);
			PrismaDisruptionModel.NativeMethodInfoPtr_CullPassedForecasts_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697654);
			PrismaDisruptionModel.NativeMethodInfoPtr_CullFutureForecasts_Private_Void_DisruptionAreaDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697655);
			PrismaDisruptionModel.NativeMethodInfoPtr_ForecastAll_Private_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697656);
			PrismaDisruptionModel.NativeMethodInfoPtr_ForecastGroup_Private_Void_Double_Double_DisruptionAreaGroupConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697657);
			PrismaDisruptionModel.NativeMethodInfoPtr_ForecastGroups_Private_Void_Double_Double_List_1_DisruptionAreaGroupConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697658);
			PrismaDisruptionModel.NativeMethodInfoPtr_BuildPattern_Protected_DisruptionPattern_DisruptionAreaDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697659);
			PrismaDisruptionModel.NativeMethodInfoPtr_RefreshArea_Public_Void_DisruptionAreaDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697660);
			PrismaDisruptionModel.NativeMethodInfoPtr_RefreshAreasIfNeeded_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697661);
			PrismaDisruptionModel.NativeMethodInfoPtr_DEBUG_GetNextState_Public_ValueTuple_2_Double_DisruptionLevel_DisruptionAreaDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697662);
			PrismaDisruptionModel.NativeMethodInfoPtr_Push_Public_Void_PrismaDisruptionsV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697663);
			PrismaDisruptionModel.NativeMethodInfoPtr_Pull_Public_Void_PrismaDisruptionsV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697664);
			PrismaDisruptionModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, 100697665);
		}

		// Token: 0x06011758 RID: 71512 RVA: 0x004692AC File Offset: 0x004674AC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 47699, RefRangeEnd = 47708, XrefRangeStart = 47699, XrefRangeEnd = 47708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(PrismaDisruptionModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011759 RID: 71513 RVA: 0x004692F0 File Offset: 0x004674F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 350029, RefRangeEnd = 350032, XrefRangeStart = 350026, XrefRangeEnd = 350029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601175A RID: 71514 RVA: 0x00469324 File Offset: 0x00467524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350066, RefRangeEnd = 350067, XrefRangeStart = 350032, XrefRangeEnd = 350066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignConfig(DisruptionWorldConfig config)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(config);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_AssignConfig_Public_Void_DisruptionWorldConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601175B RID: 71515 RVA: 0x00469368 File Offset: 0x00467568
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 350070, RefRangeEnd = 350073, XrefRangeStart = 350067, XrefRangeEnd = 350070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601175C RID: 71516 RVA: 0x0046939C File Offset: 0x0046759C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350095, RefRangeEnd = 350096, XrefRangeStart = 350073, XrefRangeEnd = 350095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesHistoricDataExist()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_DoesHistoricDataExist_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601175D RID: 71517 RVA: 0x004693D8 File Offset: 0x004675D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350110, RefRangeEnd = 350111, XrefRangeStart = 350096, XrefRangeEnd = 350110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesHistoricGroupDataExist(DisruptionAreaGroupConfig group)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_DoesHistoricGroupDataExist_Public_Boolean_DisruptionAreaGroupConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601175E RID: 71518 RVA: 0x00469428 File Offset: 0x00467628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350128, RefRangeEnd = 350129, XrefRangeStart = 350111, XrefRangeEnd = 350128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAnyDisruptionOccured(double timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_HasAnyDisruptionOccured_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601175F RID: 71519 RVA: 0x00469474 File Offset: 0x00467674
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 350132, RefRangeEnd = 350135, XrefRangeStart = 350129, XrefRangeEnd = 350132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetNextChangeTime(DisruptionAreaDefinition def)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_GetNextChangeTime_Public_Double_DisruptionAreaDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011760 RID: 71520 RVA: 0x004694C4 File Offset: 0x004676C4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 350139, RefRangeEnd = 350145, XrefRangeStart = 350135, XrefRangeEnd = 350139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisruptionLevel GetStateAtTime(DisruptionAreaDefinition def, double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_GetStateAtTime_Public_DisruptionLevel_DisruptionAreaDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011761 RID: 71521 RVA: 0x00469520 File Offset: 0x00467720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350162, RefRangeEnd = 350164, XrefRangeStart = 350145, XrefRangeEnd = 350162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetForecastUnlocked(DisruptionAreaGroupConfig group)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_SetForecastUnlocked_Public_Void_DisruptionAreaGroupConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011762 RID: 71522 RVA: 0x00469564 File Offset: 0x00467764
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350186, RefRangeEnd = 350187, XrefRangeStart = 350164, XrefRangeEnd = 350186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTimedForecasts(double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_PopulateTimedForecasts_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011763 RID: 71523 RVA: 0x004695A4 File Offset: 0x004677A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350264, RefRangeEnd = 350265, XrefRangeStart = 350187, XrefRangeEnd = 350264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateInitialForecasts(DisruptionAreaGroupConfig group, double timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(group);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_PopulateInitialForecasts_Public_Void_DisruptionAreaGroupConfig_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011764 RID: 71524 RVA: 0x004695F4 File Offset: 0x004677F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350322, RefRangeEnd = 350323, XrefRangeStart = 350265, XrefRangeEnd = 350322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CullPassedForecasts(double beforeTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref beforeTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_CullPassedForecasts_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011765 RID: 71525 RVA: 0x00469634 File Offset: 0x00467834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350323, XrefRangeEnd = 350334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CullFutureForecasts(DisruptionAreaDefinition def, double timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_CullFutureForecasts_Private_Void_DisruptionAreaDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011766 RID: 71526 RVA: 0x00469684 File Offset: 0x00467884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350334, XrefRangeEnd = 350335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForecastAll(double fromTime, double toTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref fromTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_ForecastAll_Private_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011767 RID: 71527 RVA: 0x004696D0 File Offset: 0x004678D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350335, XrefRangeEnd = 350349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForecastGroup(double fromTime, double toTime, DisruptionAreaGroupConfig group)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref fromTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(group);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_ForecastGroup_Private_Void_Double_Double_DisruptionAreaGroupConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011768 RID: 71528 RVA: 0x00469730 File Offset: 0x00467930
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 350472, RefRangeEnd = 350476, XrefRangeStart = 350349, XrefRangeEnd = 350472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForecastGroups(double fromTime, double toTime, List<DisruptionAreaGroupConfig> groups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref fromTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(groups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_ForecastGroups_Private_Void_Double_Double_List_1_DisruptionAreaGroupConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011769 RID: 71529 RVA: 0x00469790 File Offset: 0x00467990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350502, RefRangeEnd = 350504, XrefRangeStart = 350476, XrefRangeEnd = 350502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisruptionPattern BuildPattern(DisruptionAreaDefinition def, double startTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_BuildPattern_Protected_DisruptionPattern_DisruptionAreaDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DisruptionPattern>(intPtr3) : null;
		}

		// Token: 0x0601176A RID: 71530 RVA: 0x004697F0 File Offset: 0x004679F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350508, RefRangeEnd = 350509, XrefRangeStart = 350504, XrefRangeEnd = 350508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshArea(DisruptionAreaDefinition def, double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_RefreshArea_Public_Void_DisruptionAreaDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601176B RID: 71531 RVA: 0x00469840 File Offset: 0x00467A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350530, RefRangeEnd = 350531, XrefRangeStart = 350509, XrefRangeEnd = 350530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshAreasIfNeeded(double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_RefreshAreasIfNeeded_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601176C RID: 71532 RVA: 0x00469880 File Offset: 0x00467A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350531, XrefRangeEnd = 350535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<double, DisruptionLevel> DEBUG_GetNextState(DisruptionAreaDefinition def, double afterTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref afterTime;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_DEBUG_GetNextState_Public_ValueTuple_2_Double_DisruptionLevel_DisruptionAreaDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new ValueTuple<double, DisruptionLevel>(pointer);
		}

		// Token: 0x0601176D RID: 71533 RVA: 0x004698D8 File Offset: 0x00467AD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350590, RefRangeEnd = 350592, XrefRangeStart = 350535, XrefRangeEnd = 350590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(PrismaDisruptionsV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_Push_Public_Void_PrismaDisruptionsV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601176E RID: 71534 RVA: 0x0046992C File Offset: 0x00467B2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 350649, RefRangeEnd = 350652, XrefRangeStart = 350592, XrefRangeEnd = 350649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(PrismaDisruptionsV01 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr_Pull_Public_Void_PrismaDisruptionsV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601176F RID: 71535 RVA: 0x00469980 File Offset: 0x00467B80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350660, RefRangeEnd = 350661, XrefRangeStart = 350652, XrefRangeEnd = 350660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaDisruptionModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011770 RID: 71536 RVA: 0x00095834 File Offset: 0x00093A34
		public PrismaDisruptionModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A35 RID: 23093
		// (get) Token: 0x06011771 RID: 71537 RVA: 0x004699BC File Offset: 0x00467BBC
		// (set) Token: 0x06011772 RID: 71538 RVA: 0x0009583D File Offset: 0x00093A3D
		public unsafe Dictionary<DisruptionAreaDefinition, PrismaDisruptionModel.DisruptionAreaData> _areaDatas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__areaDatas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<DisruptionAreaDefinition, PrismaDisruptionModel.DisruptionAreaData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__areaDatas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A36 RID: 23094
		// (get) Token: 0x06011773 RID: 71539 RVA: 0x004699EC File Offset: 0x00467BEC
		// (set) Token: 0x06011774 RID: 71540 RVA: 0x0009585C File Offset: 0x00093A5C
		public unsafe double _forecastedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__forecastedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__forecastedTime)) = value;
			}
		}

		// Token: 0x17005A37 RID: 23095
		// (get) Token: 0x06011775 RID: 71541 RVA: 0x00469A14 File Offset: 0x00467C14
		// (set) Token: 0x06011776 RID: 71542 RVA: 0x00095877 File Offset: 0x00093A77
		public unsafe PrismaDisruptionModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A38 RID: 23096
		// (get) Token: 0x06011777 RID: 71543 RVA: 0x00469A44 File Offset: 0x00467C44
		// (set) Token: 0x06011778 RID: 71544 RVA: 0x00095896 File Offset: 0x00093A96
		public unsafe DisruptionWorldConfig _disruptionWorldConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__disruptionWorldConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionWorldConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__disruptionWorldConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A39 RID: 23097
		// (get) Token: 0x06011779 RID: 71545 RVA: 0x00469A74 File Offset: 0x00467C74
		// (set) Token: 0x0601177A RID: 71546 RVA: 0x000958B5 File Offset: 0x00093AB5
		public unsafe bool _areaRefreshNeeded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__areaRefreshNeeded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.NativeFieldInfoPtr__areaRefreshNeeded)) = value;
			}
		}

		// Token: 0x0400B576 RID: 46454
		private static readonly IntPtr NativeFieldInfoPtr__areaDatas;

		// Token: 0x0400B577 RID: 46455
		private static readonly IntPtr NativeFieldInfoPtr__forecastedTime;

		// Token: 0x0400B578 RID: 46456
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B579 RID: 46457
		private static readonly IntPtr NativeFieldInfoPtr__disruptionWorldConfig;

		// Token: 0x0400B57A RID: 46458
		private static readonly IntPtr NativeFieldInfoPtr__areaRefreshNeeded;

		// Token: 0x0400B57B RID: 46459
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B57C RID: 46460
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B57D RID: 46461
		private static readonly IntPtr NativeMethodInfoPtr_AssignConfig_Public_Void_DisruptionWorldConfig_0;

		// Token: 0x0400B57E RID: 46462
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B57F RID: 46463
		private static readonly IntPtr NativeMethodInfoPtr_DoesHistoricDataExist_Public_Boolean_0;

		// Token: 0x0400B580 RID: 46464
		private static readonly IntPtr NativeMethodInfoPtr_DoesHistoricGroupDataExist_Public_Boolean_DisruptionAreaGroupConfig_0;

		// Token: 0x0400B581 RID: 46465
		private static readonly IntPtr NativeMethodInfoPtr_HasAnyDisruptionOccured_Public_Boolean_Double_0;

		// Token: 0x0400B582 RID: 46466
		private static readonly IntPtr NativeMethodInfoPtr_GetNextChangeTime_Public_Double_DisruptionAreaDefinition_0;

		// Token: 0x0400B583 RID: 46467
		private static readonly IntPtr NativeMethodInfoPtr_GetStateAtTime_Public_DisruptionLevel_DisruptionAreaDefinition_Double_0;

		// Token: 0x0400B584 RID: 46468
		private static readonly IntPtr NativeMethodInfoPtr_SetForecastUnlocked_Public_Void_DisruptionAreaGroupConfig_0;

		// Token: 0x0400B585 RID: 46469
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTimedForecasts_Public_Void_Double_0;

		// Token: 0x0400B586 RID: 46470
		private static readonly IntPtr NativeMethodInfoPtr_PopulateInitialForecasts_Public_Void_DisruptionAreaGroupConfig_Double_0;

		// Token: 0x0400B587 RID: 46471
		private static readonly IntPtr NativeMethodInfoPtr_CullPassedForecasts_Private_Void_Double_0;

		// Token: 0x0400B588 RID: 46472
		private static readonly IntPtr NativeMethodInfoPtr_CullFutureForecasts_Private_Void_DisruptionAreaDefinition_Double_0;

		// Token: 0x0400B589 RID: 46473
		private static readonly IntPtr NativeMethodInfoPtr_ForecastAll_Private_Void_Double_Double_0;

		// Token: 0x0400B58A RID: 46474
		private static readonly IntPtr NativeMethodInfoPtr_ForecastGroup_Private_Void_Double_Double_DisruptionAreaGroupConfig_0;

		// Token: 0x0400B58B RID: 46475
		private static readonly IntPtr NativeMethodInfoPtr_ForecastGroups_Private_Void_Double_Double_List_1_DisruptionAreaGroupConfig_0;

		// Token: 0x0400B58C RID: 46476
		private static readonly IntPtr NativeMethodInfoPtr_BuildPattern_Protected_DisruptionPattern_DisruptionAreaDefinition_Double_0;

		// Token: 0x0400B58D RID: 46477
		private static readonly IntPtr NativeMethodInfoPtr_RefreshArea_Public_Void_DisruptionAreaDefinition_Double_0;

		// Token: 0x0400B58E RID: 46478
		private static readonly IntPtr NativeMethodInfoPtr_RefreshAreasIfNeeded_Public_Void_Double_0;

		// Token: 0x0400B58F RID: 46479
		private static readonly IntPtr NativeMethodInfoPtr_DEBUG_GetNextState_Public_ValueTuple_2_Double_DisruptionLevel_DisruptionAreaDefinition_Double_0;

		// Token: 0x0400B590 RID: 46480
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_PrismaDisruptionsV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B591 RID: 46481
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_PrismaDisruptionsV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B592 RID: 46482
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001891 RID: 6289
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019C35 RID: 105525 RVA: 0x000D7215 File Offset: 0x000D5415
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<PrismaDisruptionModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "Participant");
				PrismaDisruptionModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PrismaDisruptionModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.Participant>.NativeClassPtr, 100697666);
				PrismaDisruptionModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PrismaDisruptionModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.Participant>.NativeClassPtr, 100697667);
			}

			// Token: 0x06019C36 RID: 105526 RVA: 0x005FD8BC File Offset: 0x005FBABC
			[CallerCount(0)]
			public unsafe virtual void InitModel(PrismaDisruptionModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PrismaDisruptionModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C37 RID: 105527 RVA: 0x005FD90C File Offset: 0x005FBB0C
			[CallerCount(0)]
			public unsafe virtual void SetModel(PrismaDisruptionModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PrismaDisruptionModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C38 RID: 105528 RVA: 0x000D7253 File Offset: 0x000D5453
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A0F RID: 68111
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PrismaDisruptionModel_0;

			// Token: 0x04010A10 RID: 68112
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PrismaDisruptionModel_0;
		}

		// Token: 0x02001892 RID: 6290
		public class DisruptionAreaData : Object
		{
			// Token: 0x06019C39 RID: 105529 RVA: 0x005FD95C File Offset: 0x005FBB5C
			// Note: this type is marked as 'beforefieldinit'.
			static DisruptionAreaData()
			{
				Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "DisruptionAreaData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr);
				PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_Definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, "Definition");
				PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_Forecast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, "Forecast");
				PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_LastCompletionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, "LastCompletionTime");
				PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_ForecastUnlocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, "ForecastUnlocked");
				PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_NextChangeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, "NextChangeTime");
				PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_CacheChangeTime_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, 100697668);
				PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_DoesLastCompletionTimeExist_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, 100697669);
				PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_GetStateAtTime_Public_DisruptionLevel_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, 100697670);
				PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_GetChangeToCurrentState_Public_ValueTuple_2_Double_DisruptionLevel_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, 100697671);
				PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_GetNextChange_Public_ValueTuple_2_Double_DisruptionLevel_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, 100697672);
				PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr, 100697673);
			}

			// Token: 0x06019C3A RID: 105530 RVA: 0x005FDA64 File Offset: 0x005FBC64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349890, XrefRangeEnd = 349891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CacheChangeTime(double currentTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref currentTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_CacheChangeTime_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C3B RID: 105531 RVA: 0x005FDAA4 File Offset: 0x005FBCA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349891, XrefRangeEnd = 349894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool DoesLastCompletionTimeExist()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_DoesLastCompletionTimeExist_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C3C RID: 105532 RVA: 0x005FDAE0 File Offset: 0x005FBCE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349894, XrefRangeEnd = 349895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DisruptionLevel GetStateAtTime(double time)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_GetStateAtTime_Public_DisruptionLevel_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C3D RID: 105533 RVA: 0x005FDB2C File Offset: 0x005FBD2C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 349911, RefRangeEnd = 349917, XrefRangeStart = 349895, XrefRangeEnd = 349911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<double, DisruptionLevel> GetChangeToCurrentState(double atTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref atTime;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_GetChangeToCurrentState_Public_ValueTuple_2_Double_DisruptionLevel_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<double, DisruptionLevel>(pointer);
			}

			// Token: 0x06019C3E RID: 105534 RVA: 0x005FDB70 File Offset: 0x005FBD70
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 349950, RefRangeEnd = 349956, XrefRangeStart = 349917, XrefRangeEnd = 349950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<double, DisruptionLevel> GetNextChange(double afterTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref afterTime;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr_GetNextChange_Public_ValueTuple_2_Double_DisruptionLevel_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<double, DisruptionLevel>(pointer);
			}

			// Token: 0x06019C3F RID: 105535 RVA: 0x005FDBB4 File Offset: 0x005FBDB4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 349964, RefRangeEnd = 349965, XrefRangeStart = 349956, XrefRangeEnd = 349964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DisruptionAreaData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionModel.DisruptionAreaData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.DisruptionAreaData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C40 RID: 105536 RVA: 0x000D725C File Offset: 0x000D545C
			public DisruptionAreaData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008325 RID: 33573
			// (get) Token: 0x06019C41 RID: 105537 RVA: 0x005FDBF0 File Offset: 0x005FBDF0
			// (set) Token: 0x06019C42 RID: 105538 RVA: 0x000D7265 File Offset: 0x000D5465
			public unsafe DisruptionAreaDefinition Definition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_Definition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DisruptionAreaDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_Definition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008326 RID: 33574
			// (get) Token: 0x06019C43 RID: 105539 RVA: 0x005FDC20 File Offset: 0x005FBE20
			// (set) Token: 0x06019C44 RID: 105540 RVA: 0x000D7284 File Offset: 0x000D5484
			public unsafe List<DisruptionPattern> Forecast
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_Forecast);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DisruptionPattern>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_Forecast), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008327 RID: 33575
			// (get) Token: 0x06019C45 RID: 105541 RVA: 0x005FDC50 File Offset: 0x005FBE50
			// (set) Token: 0x06019C46 RID: 105542 RVA: 0x000D72A3 File Offset: 0x000D54A3
			public unsafe double LastCompletionTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_LastCompletionTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_LastCompletionTime)) = value;
				}
			}

			// Token: 0x17008328 RID: 33576
			// (get) Token: 0x06019C47 RID: 105543 RVA: 0x005FDC78 File Offset: 0x005FBE78
			// (set) Token: 0x06019C48 RID: 105544 RVA: 0x000D72BE File Offset: 0x000D54BE
			public unsafe bool ForecastUnlocked
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_ForecastUnlocked);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_ForecastUnlocked)) = value;
				}
			}

			// Token: 0x17008329 RID: 33577
			// (get) Token: 0x06019C49 RID: 105545 RVA: 0x005FDCA0 File Offset: 0x005FBEA0
			// (set) Token: 0x06019C4A RID: 105546 RVA: 0x000D72D9 File Offset: 0x000D54D9
			public unsafe double NextChangeTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_NextChangeTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.DisruptionAreaData.NativeFieldInfoPtr_NextChangeTime)) = value;
				}
			}

			// Token: 0x04010A11 RID: 68113
			private static readonly IntPtr NativeFieldInfoPtr_Definition;

			// Token: 0x04010A12 RID: 68114
			private static readonly IntPtr NativeFieldInfoPtr_Forecast;

			// Token: 0x04010A13 RID: 68115
			private static readonly IntPtr NativeFieldInfoPtr_LastCompletionTime;

			// Token: 0x04010A14 RID: 68116
			private static readonly IntPtr NativeFieldInfoPtr_ForecastUnlocked;

			// Token: 0x04010A15 RID: 68117
			private static readonly IntPtr NativeFieldInfoPtr_NextChangeTime;

			// Token: 0x04010A16 RID: 68118
			private static readonly IntPtr NativeMethodInfoPtr_CacheChangeTime_Public_Void_Double_0;

			// Token: 0x04010A17 RID: 68119
			private static readonly IntPtr NativeMethodInfoPtr_DoesLastCompletionTimeExist_Private_Boolean_0;

			// Token: 0x04010A18 RID: 68120
			private static readonly IntPtr NativeMethodInfoPtr_GetStateAtTime_Public_DisruptionLevel_Double_0;

			// Token: 0x04010A19 RID: 68121
			private static readonly IntPtr NativeMethodInfoPtr_GetChangeToCurrentState_Public_ValueTuple_2_Double_DisruptionLevel_Double_0;

			// Token: 0x04010A1A RID: 68122
			private static readonly IntPtr NativeMethodInfoPtr_GetNextChange_Public_ValueTuple_2_Double_DisruptionLevel_Double_0;

			// Token: 0x04010A1B RID: 68123
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001893 RID: 6291
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PrismaDisruptionModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019C4B RID: 105547 RVA: 0x005FDCC8 File Offset: 0x005FBEC8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr);
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9");
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9__11_0");
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__23_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9__23_0");
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__23_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9__23_1");
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9__29_1");
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9__29_2");
				PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, "<>9__29_0");
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697675);
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__DoesHistoricDataExist_b__11_0_Internal_Boolean_DisruptionAreaData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697676);
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__ForecastGroups_b__23_0_Internal_DisruptionAreaDefinition_DisruptionAreaReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697677);
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__ForecastGroups_b__23_1_Internal_Single_DisruptionAreaReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697678);
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__Pull_b__29_0_Internal_PrismaDisruptionForecastEntryV01_DisruptionPattern_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697679);
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__Pull_b__29_1_Internal_Double_DisruptionPatternEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697680);
				PrismaDisruptionModel.__c.NativeMethodInfoPtr__Pull_b__29_2_Internal_Int32_DisruptionPatternEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr, 100697681);
			}

			// Token: 0x06019C4C RID: 105548 RVA: 0x005FDE0C File Offset: 0x005FC00C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C4D RID: 105549 RVA: 0x005FDE48 File Offset: 0x005FC048
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349965, XrefRangeEnd = 349966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DoesHistoricDataExist_b__11_0(PrismaDisruptionModel.DisruptionAreaData data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__DoesHistoricDataExist_b__11_0_Internal_Boolean_DisruptionAreaData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C4E RID: 105550 RVA: 0x005FDE98 File Offset: 0x005FC098
			[CallerCount(0)]
			public unsafe DisruptionAreaDefinition _ForecastGroups_b__23_0(DisruptionAreaGroupConfig.DisruptionAreaReference areaRef)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(areaRef));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__ForecastGroups_b__23_0_Internal_DisruptionAreaDefinition_DisruptionAreaReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DisruptionAreaDefinition>(intPtr3) : null;
			}

			// Token: 0x06019C4F RID: 105551 RVA: 0x005FDEF0 File Offset: 0x005FC0F0
			[CallerCount(0)]
			public unsafe float _ForecastGroups_b__23_1(DisruptionAreaGroupConfig.DisruptionAreaReference areaRef)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(areaRef));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__ForecastGroups_b__23_1_Internal_Single_DisruptionAreaReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C50 RID: 105552 RVA: 0x005FDF44 File Offset: 0x005FC144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 349966, XrefRangeEnd = 350013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaDisruptionForecastEntryV01 _Pull_b__29_0(DisruptionPattern pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pattern);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__Pull_b__29_0_Internal_PrismaDisruptionForecastEntryV01_DisruptionPattern_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionForecastEntryV01>(intPtr3) : null;
			}

			// Token: 0x06019C51 RID: 105553 RVA: 0x005FDF94 File Offset: 0x005FC194
			[CallerCount(0)]
			public unsafe double _Pull_b__29_1(DisruptionPatternEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__Pull_b__29_1_Internal_Double_DisruptionPatternEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C52 RID: 105554 RVA: 0x005FDFE4 File Offset: 0x005FC1E4
			[CallerCount(0)]
			public unsafe int _Pull_b__29_2(DisruptionPatternEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c.NativeMethodInfoPtr__Pull_b__29_2_Internal_Int32_DisruptionPatternEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C53 RID: 105555 RVA: 0x000D72F4 File Offset: 0x000D54F4
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700832A RID: 33578
			// (get) Token: 0x06019C54 RID: 105556 RVA: 0x005FE034 File Offset: 0x005FC234
			// (set) Token: 0x06019C55 RID: 105557 RVA: 0x000D72FD File Offset: 0x000D54FD
			public unsafe static PrismaDisruptionModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700832B RID: 33579
			// (get) Token: 0x06019C56 RID: 105558 RVA: 0x005FE05C File Offset: 0x005FC25C
			// (set) Token: 0x06019C57 RID: 105559 RVA: 0x000D730F File Offset: 0x000D550F
			public unsafe static Func<PrismaDisruptionModel.DisruptionAreaData, bool> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PrismaDisruptionModel.DisruptionAreaData, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700832C RID: 33580
			// (get) Token: 0x06019C58 RID: 105560 RVA: 0x005FE084 File Offset: 0x005FC284
			// (set) Token: 0x06019C59 RID: 105561 RVA: 0x000D7321 File Offset: 0x000D5521
			public unsafe static Func<DisruptionAreaGroupConfig.DisruptionAreaReference, DisruptionAreaDefinition> __9__23_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__23_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DisruptionAreaGroupConfig.DisruptionAreaReference, DisruptionAreaDefinition>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__23_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700832D RID: 33581
			// (get) Token: 0x06019C5A RID: 105562 RVA: 0x005FE0AC File Offset: 0x005FC2AC
			// (set) Token: 0x06019C5B RID: 105563 RVA: 0x000D7333 File Offset: 0x000D5533
			public unsafe static Func<DisruptionAreaGroupConfig.DisruptionAreaReference, float> __9__23_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__23_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DisruptionAreaGroupConfig.DisruptionAreaReference, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__23_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700832E RID: 33582
			// (get) Token: 0x06019C5C RID: 105564 RVA: 0x005FE0D4 File Offset: 0x005FC2D4
			// (set) Token: 0x06019C5D RID: 105565 RVA: 0x000D7345 File Offset: 0x000D5545
			public unsafe static Func<DisruptionPatternEntry, double> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DisruptionPatternEntry, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700832F RID: 33583
			// (get) Token: 0x06019C5E RID: 105566 RVA: 0x005FE0FC File Offset: 0x005FC2FC
			// (set) Token: 0x06019C5F RID: 105567 RVA: 0x000D7357 File Offset: 0x000D5557
			public unsafe static Func<DisruptionPatternEntry, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DisruptionPatternEntry, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008330 RID: 33584
			// (get) Token: 0x06019C60 RID: 105568 RVA: 0x005FE124 File Offset: 0x005FC324
			// (set) Token: 0x06019C61 RID: 105569 RVA: 0x000D7369 File Offset: 0x000D5569
			public unsafe static Func<DisruptionPattern, PrismaDisruptionForecastEntryV01> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DisruptionPattern, PrismaDisruptionForecastEntryV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionModel.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A1C RID: 68124
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A1D RID: 68125
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04010A1E RID: 68126
			private static readonly IntPtr NativeFieldInfoPtr___9__23_0;

			// Token: 0x04010A1F RID: 68127
			private static readonly IntPtr NativeFieldInfoPtr___9__23_1;

			// Token: 0x04010A20 RID: 68128
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x04010A21 RID: 68129
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x04010A22 RID: 68130
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x04010A23 RID: 68131
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A24 RID: 68132
			private static readonly IntPtr NativeMethodInfoPtr__DoesHistoricDataExist_b__11_0_Internal_Boolean_DisruptionAreaData_0;

			// Token: 0x04010A25 RID: 68133
			private static readonly IntPtr NativeMethodInfoPtr__ForecastGroups_b__23_0_Internal_DisruptionAreaDefinition_DisruptionAreaReference_0;

			// Token: 0x04010A26 RID: 68134
			private static readonly IntPtr NativeMethodInfoPtr__ForecastGroups_b__23_1_Internal_Single_DisruptionAreaReference_0;

			// Token: 0x04010A27 RID: 68135
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__29_0_Internal_PrismaDisruptionForecastEntryV01_DisruptionPattern_0;

			// Token: 0x04010A28 RID: 68136
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__29_1_Internal_Double_DisruptionPatternEntry_0;

			// Token: 0x04010A29 RID: 68137
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__29_2_Internal_Int32_DisruptionPatternEntry_0;
		}

		// Token: 0x02001894 RID: 6292
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PrismaDisruptionModel+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Object
		{
			// Token: 0x06019C62 RID: 105570 RVA: 0x005FE14C File Offset: 0x005FC34C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass13_0>.NativeClassPtr);
				PrismaDisruptionModel.__c__DisplayClass13_0.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass13_0>.NativeClassPtr, "timestamp");
				PrismaDisruptionModel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass13_0>.NativeClassPtr, 100697682);
				PrismaDisruptionModel.__c__DisplayClass13_0.NativeMethodInfoPtr__HasAnyDisruptionOccured_b__0_Internal_Boolean_DisruptionAreaData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass13_0>.NativeClassPtr, 100697683);
			}

			// Token: 0x06019C63 RID: 105571 RVA: 0x005FE1B4 File Offset: 0x005FC3B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C64 RID: 105572 RVA: 0x005FE1F0 File Offset: 0x005FC3F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350013, XrefRangeEnd = 350014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _HasAnyDisruptionOccured_b__0(PrismaDisruptionModel.DisruptionAreaData data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass13_0.NativeMethodInfoPtr__HasAnyDisruptionOccured_b__0_Internal_Boolean_DisruptionAreaData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C65 RID: 105573 RVA: 0x000D737B File Offset: 0x000D557B
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008331 RID: 33585
			// (get) Token: 0x06019C66 RID: 105574 RVA: 0x005FE240 File Offset: 0x005FC440
			// (set) Token: 0x06019C67 RID: 105575 RVA: 0x000D7384 File Offset: 0x000D5584
			public unsafe double timestamp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass13_0.NativeFieldInfoPtr_timestamp);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass13_0.NativeFieldInfoPtr_timestamp)) = value;
				}
			}

			// Token: 0x04010A2A RID: 68138
			private static readonly IntPtr NativeFieldInfoPtr_timestamp;

			// Token: 0x04010A2B RID: 68139
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A2C RID: 68140
			private static readonly IntPtr NativeMethodInfoPtr__HasAnyDisruptionOccured_b__0_Internal_Boolean_DisruptionAreaData_0;
		}

		// Token: 0x02001895 RID: 6293
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PrismaDisruptionModel+<>c__DisplayClass23_0")]
		public sealed class __c__DisplayClass23_0 : Object
		{
			// Token: 0x06019C68 RID: 105576 RVA: 0x005FE268 File Offset: 0x005FC468
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass23_0()
			{
				Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "<>c__DisplayClass23_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr);
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, "<>4__this");
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr_fromTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, "fromTime");
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, "<>9__2");
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, "<>9__3");
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, "<>9__4");
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, 100697684);
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ForecastGroups_b__2_Internal_DisruptionAreaData_DisruptionAreaReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, 100697685);
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ForecastGroups_b__3_Internal_Boolean_DisruptionAreaData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, 100697686);
				PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ForecastGroups_b__4_Internal_Boolean_DisruptionAreaData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr, 100697687);
			}

			// Token: 0x06019C69 RID: 105577 RVA: 0x005FE348 File Offset: 0x005FC548
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass23_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C6A RID: 105578 RVA: 0x005FE384 File Offset: 0x005FC584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350014, XrefRangeEnd = 350018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaDisruptionModel.DisruptionAreaData _ForecastGroups_b__2(DisruptionAreaGroupConfig.DisruptionAreaReference areaRef)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(areaRef));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ForecastGroups_b__2_Internal_DisruptionAreaData_DisruptionAreaReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionModel.DisruptionAreaData>(intPtr3) : null;
			}

			// Token: 0x06019C6B RID: 105579 RVA: 0x005FE3DC File Offset: 0x005FC5DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350018, XrefRangeEnd = 350019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ForecastGroups_b__3(PrismaDisruptionModel.DisruptionAreaData data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ForecastGroups_b__3_Internal_Boolean_DisruptionAreaData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C6C RID: 105580 RVA: 0x005FE42C File Offset: 0x005FC62C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350019, XrefRangeEnd = 350022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ForecastGroups_b__4(PrismaDisruptionModel.DisruptionAreaData areaData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(areaData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass23_0.NativeMethodInfoPtr__ForecastGroups_b__4_Internal_Boolean_DisruptionAreaData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C6D RID: 105581 RVA: 0x000D739F File Offset: 0x000D559F
			public __c__DisplayClass23_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008332 RID: 33586
			// (get) Token: 0x06019C6E RID: 105582 RVA: 0x005FE47C File Offset: 0x005FC67C
			// (set) Token: 0x06019C6F RID: 105583 RVA: 0x000D73A8 File Offset: 0x000D55A8
			public unsafe PrismaDisruptionModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008333 RID: 33587
			// (get) Token: 0x06019C70 RID: 105584 RVA: 0x005FE4AC File Offset: 0x005FC6AC
			// (set) Token: 0x06019C71 RID: 105585 RVA: 0x000D73C7 File Offset: 0x000D55C7
			public unsafe double fromTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr_fromTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr_fromTime)) = value;
				}
			}

			// Token: 0x17008334 RID: 33588
			// (get) Token: 0x06019C72 RID: 105586 RVA: 0x005FE4D4 File Offset: 0x005FC6D4
			// (set) Token: 0x06019C73 RID: 105587 RVA: 0x000D73E2 File Offset: 0x000D55E2
			public unsafe Func<DisruptionAreaGroupConfig.DisruptionAreaReference, PrismaDisruptionModel.DisruptionAreaData> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DisruptionAreaGroupConfig.DisruptionAreaReference, PrismaDisruptionModel.DisruptionAreaData>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008335 RID: 33589
			// (get) Token: 0x06019C74 RID: 105588 RVA: 0x005FE504 File Offset: 0x005FC704
			// (set) Token: 0x06019C75 RID: 105589 RVA: 0x000D7401 File Offset: 0x000D5601
			public unsafe Func<PrismaDisruptionModel.DisruptionAreaData, bool> __9__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PrismaDisruptionModel.DisruptionAreaData, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008336 RID: 33590
			// (get) Token: 0x06019C76 RID: 105590 RVA: 0x005FE534 File Offset: 0x005FC734
			// (set) Token: 0x06019C77 RID: 105591 RVA: 0x000D7420 File Offset: 0x000D5620
			public unsafe Func<PrismaDisruptionModel.DisruptionAreaData, bool> __9__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PrismaDisruptionModel.DisruptionAreaData, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_0.NativeFieldInfoPtr___9__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A2D RID: 68141
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010A2E RID: 68142
			private static readonly IntPtr NativeFieldInfoPtr_fromTime;

			// Token: 0x04010A2F RID: 68143
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x04010A30 RID: 68144
			private static readonly IntPtr NativeFieldInfoPtr___9__3;

			// Token: 0x04010A31 RID: 68145
			private static readonly IntPtr NativeFieldInfoPtr___9__4;

			// Token: 0x04010A32 RID: 68146
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A33 RID: 68147
			private static readonly IntPtr NativeMethodInfoPtr__ForecastGroups_b__2_Internal_DisruptionAreaData_DisruptionAreaReference_0;

			// Token: 0x04010A34 RID: 68148
			private static readonly IntPtr NativeMethodInfoPtr__ForecastGroups_b__3_Internal_Boolean_DisruptionAreaData_0;

			// Token: 0x04010A35 RID: 68149
			private static readonly IntPtr NativeMethodInfoPtr__ForecastGroups_b__4_Internal_Boolean_DisruptionAreaData_0;
		}

		// Token: 0x02001896 RID: 6294
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.PrismaDisruptionModel+<>c__DisplayClass23_1")]
		public sealed class __c__DisplayClass23_1 : Object
		{
			// Token: 0x06019C78 RID: 105592 RVA: 0x005FE564 File Offset: 0x005FC764
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass23_1()
			{
				Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionModel>.NativeClassPtr, "<>c__DisplayClass23_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_1>.NativeClassPtr);
				PrismaDisruptionModel.__c__DisplayClass23_1.NativeFieldInfoPtr_weights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_1>.NativeClassPtr, "weights");
				PrismaDisruptionModel.__c__DisplayClass23_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_1>.NativeClassPtr, 100697688);
				PrismaDisruptionModel.__c__DisplayClass23_1.NativeMethodInfoPtr__ForecastGroups_b__5_Internal_Single_DisruptionAreaData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_1>.NativeClassPtr, 100697689);
			}

			// Token: 0x06019C79 RID: 105593 RVA: 0x005FE5CC File Offset: 0x005FC7CC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass23_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionModel.__c__DisplayClass23_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass23_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C7A RID: 105594 RVA: 0x005FE608 File Offset: 0x005FC808
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350022, XrefRangeEnd = 350026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _ForecastGroups_b__5(PrismaDisruptionModel.DisruptionAreaData areaData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(areaData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionModel.__c__DisplayClass23_1.NativeMethodInfoPtr__ForecastGroups_b__5_Internal_Single_DisruptionAreaData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C7B RID: 105595 RVA: 0x000D743F File Offset: 0x000D563F
			public __c__DisplayClass23_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008337 RID: 33591
			// (get) Token: 0x06019C7C RID: 105596 RVA: 0x005FE658 File Offset: 0x005FC858
			// (set) Token: 0x06019C7D RID: 105597 RVA: 0x000D7448 File Offset: 0x000D5648
			public unsafe Dictionary<DisruptionAreaDefinition, float> weights
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_1.NativeFieldInfoPtr_weights);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<DisruptionAreaDefinition, float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionModel.__c__DisplayClass23_1.NativeFieldInfoPtr_weights), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A36 RID: 68150
			private static readonly IntPtr NativeFieldInfoPtr_weights;

			// Token: 0x04010A37 RID: 68151
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A38 RID: 68152
			private static readonly IntPtr NativeMethodInfoPtr__ForecastGroups_b__5_Internal_Single_DisruptionAreaData_0;
		}
	}
}
