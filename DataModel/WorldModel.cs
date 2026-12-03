using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D54 RID: 3412
	public class WorldModel : Object
	{
		// Token: 0x060119A7 RID: 72103 RVA: 0x00471D34 File Offset: 0x0046FF34
		// Note: this type is marked as 'beforefieldinit'.
		static WorldModel()
		{
			Il2CppClassPointerStore<WorldModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "WorldModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldModel>.NativeClassPtr);
			WorldModel.NativeFieldInfoPtr_econSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "econSeed");
			WorldModel.NativeFieldInfoPtr_marketSaturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "marketSaturation");
			WorldModel.NativeFieldInfoPtr_previousDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "previousDayPlortValues");
			WorldModel.NativeFieldInfoPtr_currentDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "currentDayPlortValues");
			WorldModel.NativeFieldInfoPtr_worldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "worldTime");
			WorldModel.NativeFieldInfoPtr_worldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "worldTimeStart");
			WorldModel.NativeFieldInfoPtr_worldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "worldTimeFastForwarded");
			WorldModel.NativeFieldInfoPtr_fastForwardUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "fastForwardUntil");
			WorldModel.NativeFieldInfoPtr_pauseWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "pauseWorldTime");
			WorldModel.NativeFieldInfoPtr_lastWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "lastWorldTime");
			WorldModel.NativeFieldInfoPtr_nextDailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "nextDailyOfferCreateTime");
			WorldModel.NativeFieldInfoPtr_lastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "lastOfferRancherIds");
			WorldModel.NativeFieldInfoPtr_pendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "pendingOfferRancherIds");
			WorldModel.NativeFieldInfoPtr_currWeather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "currWeather");
			WorldModel.NativeFieldInfoPtr_weatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "weatherUntil");
			WorldModel.NativeFieldInfoPtr_currentGingerPatchIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "currentGingerPatchIds");
			WorldModel.NativeFieldInfoPtr_occupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "occupiedPhaseSites");
			WorldModel.NativeFieldInfoPtr_participants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "participants");
			WorldModel.NativeMethodInfoPtr_RegisterParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698064);
			WorldModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698065);
			WorldModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698066);
			WorldModel.NativeMethodInfoPtr_HasReachedTime_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698067);
			WorldModel.NativeMethodInfoPtr_Push_Public_Void_Single_Dictionary_2_Int32_Single_Dictionary_2_Int32_Single_Dictionary_2_Int32_Single_Double_Double_Double_Double_List_1_String_List_1_String_Weather_Double_List_1_String_Dictionary_2_String_Boolean_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698068);
			WorldModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Single_byref_Dictionary_2_Int32_Single_byref_Dictionary_2_Int32_Single_byref_Dictionary_2_Int32_Single_byref_Double_byref_Double_byref_Double_byref_Double_byref_List_1_String_byref_List_1_String_byref_Weather_byref_Double_byref_List_1_String_byref_Dictionary_2_String_Boolean_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698069);
			WorldModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, 100698070);
		}

		// Token: 0x060119A8 RID: 72104 RVA: 0x00471F58 File Offset: 0x00470158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354155, RefRangeEnd = 354156, XrefRangeStart = 354149, XrefRangeEnd = 354155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterParticipant(WorldModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr_RegisterParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119A9 RID: 72105 RVA: 0x00471F9C File Offset: 0x0047019C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 354174, RefRangeEnd = 354176, XrefRangeStart = 354156, XrefRangeEnd = 354174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119AA RID: 72106 RVA: 0x00471FD0 File Offset: 0x004701D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 354194, RefRangeEnd = 354196, XrefRangeStart = 354176, XrefRangeEnd = 354194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119AB RID: 72107 RVA: 0x00472004 File Offset: 0x00470204
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 354196, RefRangeEnd = 354198, XrefRangeStart = 354196, XrefRangeEnd = 354196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasReachedTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr_HasReachedTime_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060119AC RID: 72108 RVA: 0x00472050 File Offset: 0x00470250
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 354303, RefRangeEnd = 354305, XrefRangeStart = 354198, XrefRangeEnd = 354303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(float econSeed, Dictionary<int, float> saturations, Dictionary<int, float> prevDayPlortValues, Dictionary<int, float> currDayPlortValues, double worldTime, double worldTimeStart, double worldTimeFastForwarded, double dailyOfferCreateTime, List<string> lastOfferRancherIds, List<string> pendingOfferRancherIds, AmbianceDirector.Weather weather, double weatherUntil, List<string> currentGingerPatchIds, Dictionary<string, bool> occupiedPhaseSites, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref econSeed;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saturations);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(prevDayPlortValues);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currDayPlortValues);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTimeStart;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTimeFastForwarded;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dailyOfferCreateTime;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lastOfferRancherIds);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pendingOfferRancherIds);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weather;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref weatherUntil;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentGingerPatchIds);
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(occupiedPhaseSites);
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr_Push_Public_Void_Single_Dictionary_2_Int32_Single_Dictionary_2_Int32_Single_Dictionary_2_Int32_Single_Double_Double_Double_Double_List_1_String_List_1_String_Weather_Double_List_1_String_Dictionary_2_String_Boolean_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119AD RID: 72109 RVA: 0x00472180 File Offset: 0x00470380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354417, RefRangeEnd = 354418, XrefRangeStart = 354305, XrefRangeEnd = 354417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out float econSeed, out Dictionary<int, float> saturations, out Dictionary<int, float> prevDayPlortValues, out Dictionary<int, float> currDayPlortValues, out double worldTime, out double worldTimeStart, out double worldTimeFastForwarded, out double dailyOfferCreateTime, out List<string> lastOfferRancherIds, out List<string> pendingOfferRancherIds, out AmbianceDirector.Weather weather, out double weatherUntil, out List<string> currentGingerPatchIds, out Dictionary<string, bool> occupiedPhaseSites, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &econSeed;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &worldTime;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &worldTimeStart;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &worldTimeFastForwarded;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dailyOfferCreateTime;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr5 = 0;
			ptr6 = &intPtr5;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &weather;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &weatherUntil;
			ref IntPtr ptr7 = ref ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr6 = 0;
			ptr7 = &intPtr6;
			ref IntPtr ptr8 = ref ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr7 = 0;
			ptr8 = &intPtr7;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr9;
			IntPtr intPtr8 = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Single_byref_Dictionary_2_Int32_Single_byref_Dictionary_2_Int32_Single_byref_Dictionary_2_Int32_Single_byref_Double_byref_Double_byref_Double_byref_Double_byref_List_1_String_byref_List_1_String_byref_Weather_byref_Double_byref_List_1_String_byref_Dictionary_2_String_Boolean_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr9);
			Il2CppException.RaiseExceptionIfNecessary(intPtr9);
			IntPtr intPtr10 = intPtr;
			saturations = ((intPtr10 == 0) ? null : new Dictionary<int, float>(intPtr10));
			IntPtr intPtr11 = intPtr2;
			prevDayPlortValues = ((intPtr11 == 0) ? null : new Dictionary<int, float>(intPtr11));
			IntPtr intPtr12 = intPtr3;
			currDayPlortValues = ((intPtr12 == 0) ? null : new Dictionary<int, float>(intPtr12));
			IntPtr intPtr13 = intPtr4;
			lastOfferRancherIds = ((intPtr13 == 0) ? null : new List<string>(intPtr13));
			IntPtr intPtr14 = intPtr5;
			pendingOfferRancherIds = ((intPtr14 == 0) ? null : new List<string>(intPtr14));
			IntPtr intPtr15 = intPtr6;
			currentGingerPatchIds = ((intPtr15 == 0) ? null : new List<string>(intPtr15));
			IntPtr intPtr16 = intPtr7;
			occupiedPhaseSites = ((intPtr16 == 0) ? null : new Dictionary<string, bool>(intPtr16));
		}

		// Token: 0x060119AE RID: 72110 RVA: 0x0047232C File Offset: 0x0047052C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 354473, RefRangeEnd = 354474, XrefRangeStart = 354418, XrefRangeEnd = 354473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060119AF RID: 72111 RVA: 0x00096818 File Offset: 0x00094A18
		public WorldModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005ABB RID: 23227
		// (get) Token: 0x060119B0 RID: 72112 RVA: 0x00472368 File Offset: 0x00470568
		// (set) Token: 0x060119B1 RID: 72113 RVA: 0x00096821 File Offset: 0x00094A21
		public unsafe float econSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_econSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_econSeed)) = value;
			}
		}

		// Token: 0x17005ABC RID: 23228
		// (get) Token: 0x060119B2 RID: 72114 RVA: 0x00472390 File Offset: 0x00470590
		// (set) Token: 0x060119B3 RID: 72115 RVA: 0x0009683C File Offset: 0x00094A3C
		public unsafe Dictionary<IdentifiableType, float> marketSaturation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_marketSaturation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_marketSaturation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005ABD RID: 23229
		// (get) Token: 0x060119B4 RID: 72116 RVA: 0x004723C0 File Offset: 0x004705C0
		// (set) Token: 0x060119B5 RID: 72117 RVA: 0x0009685B File Offset: 0x00094A5B
		public unsafe Dictionary<IdentifiableType, float> previousDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_previousDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_previousDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005ABE RID: 23230
		// (get) Token: 0x060119B6 RID: 72118 RVA: 0x004723F0 File Offset: 0x004705F0
		// (set) Token: 0x060119B7 RID: 72119 RVA: 0x0009687A File Offset: 0x00094A7A
		public unsafe Dictionary<IdentifiableType, float> currentDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_currentDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_currentDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005ABF RID: 23231
		// (get) Token: 0x060119B8 RID: 72120 RVA: 0x00472420 File Offset: 0x00470620
		// (set) Token: 0x060119B9 RID: 72121 RVA: 0x00096899 File Offset: 0x00094A99
		public unsafe double worldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_worldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_worldTime)) = value;
			}
		}

		// Token: 0x17005AC0 RID: 23232
		// (get) Token: 0x060119BA RID: 72122 RVA: 0x00472448 File Offset: 0x00470648
		// (set) Token: 0x060119BB RID: 72123 RVA: 0x000968B4 File Offset: 0x00094AB4
		public unsafe double worldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_worldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_worldTimeStart)) = value;
			}
		}

		// Token: 0x17005AC1 RID: 23233
		// (get) Token: 0x060119BC RID: 72124 RVA: 0x00472470 File Offset: 0x00470670
		// (set) Token: 0x060119BD RID: 72125 RVA: 0x000968CF File Offset: 0x00094ACF
		public unsafe double worldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_worldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_worldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17005AC2 RID: 23234
		// (get) Token: 0x060119BE RID: 72126 RVA: 0x00472498 File Offset: 0x00470698
		// (set) Token: 0x060119BF RID: 72127 RVA: 0x000968EA File Offset: 0x00094AEA
		public Nullable<double> fastForwardUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_fastForwardUntil);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_fastForwardUntil), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005AC3 RID: 23235
		// (get) Token: 0x060119C0 RID: 72128 RVA: 0x004724C8 File Offset: 0x004706C8
		// (set) Token: 0x060119C1 RID: 72129 RVA: 0x00096918 File Offset: 0x00094B18
		public unsafe bool pauseWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_pauseWorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_pauseWorldTime)) = value;
			}
		}

		// Token: 0x17005AC4 RID: 23236
		// (get) Token: 0x060119C2 RID: 72130 RVA: 0x004724F0 File Offset: 0x004706F0
		// (set) Token: 0x060119C3 RID: 72131 RVA: 0x00096933 File Offset: 0x00094B33
		public Nullable<double> lastWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_lastWorldTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_lastWorldTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005AC5 RID: 23237
		// (get) Token: 0x060119C4 RID: 72132 RVA: 0x00472520 File Offset: 0x00470720
		// (set) Token: 0x060119C5 RID: 72133 RVA: 0x00096961 File Offset: 0x00094B61
		public unsafe double nextDailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_nextDailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_nextDailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17005AC6 RID: 23238
		// (get) Token: 0x060119C6 RID: 72134 RVA: 0x00472548 File Offset: 0x00470748
		// (set) Token: 0x060119C7 RID: 72135 RVA: 0x0009697C File Offset: 0x00094B7C
		public unsafe List<string> lastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_lastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_lastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AC7 RID: 23239
		// (get) Token: 0x060119C8 RID: 72136 RVA: 0x00472578 File Offset: 0x00470778
		// (set) Token: 0x060119C9 RID: 72137 RVA: 0x0009699B File Offset: 0x00094B9B
		public unsafe List<string> pendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_pendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_pendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AC8 RID: 23240
		// (get) Token: 0x060119CA RID: 72138 RVA: 0x004725A8 File Offset: 0x004707A8
		// (set) Token: 0x060119CB RID: 72139 RVA: 0x000969BA File Offset: 0x00094BBA
		public unsafe AmbianceDirector.Weather currWeather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_currWeather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_currWeather)) = value;
			}
		}

		// Token: 0x17005AC9 RID: 23241
		// (get) Token: 0x060119CC RID: 72140 RVA: 0x004725D0 File Offset: 0x004707D0
		// (set) Token: 0x060119CD RID: 72141 RVA: 0x000969D5 File Offset: 0x00094BD5
		public unsafe double weatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_weatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_weatherUntil)) = value;
			}
		}

		// Token: 0x17005ACA RID: 23242
		// (get) Token: 0x060119CE RID: 72142 RVA: 0x004725F8 File Offset: 0x004707F8
		// (set) Token: 0x060119CF RID: 72143 RVA: 0x000969F0 File Offset: 0x00094BF0
		public unsafe List<string> currentGingerPatchIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_currentGingerPatchIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_currentGingerPatchIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005ACB RID: 23243
		// (get) Token: 0x060119D0 RID: 72144 RVA: 0x00472628 File Offset: 0x00470828
		// (set) Token: 0x060119D1 RID: 72145 RVA: 0x00096A0F File Offset: 0x00094C0F
		public unsafe HashSet<string> occupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_occupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_occupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005ACC RID: 23244
		// (get) Token: 0x060119D2 RID: 72146 RVA: 0x00472658 File Offset: 0x00470858
		// (set) Token: 0x060119D3 RID: 72147 RVA: 0x00096A2E File Offset: 0x00094C2E
		public unsafe List<WorldModel.Participant> participants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_participants);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WorldModel.Participant>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.NativeFieldInfoPtr_participants), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B706 RID: 46854
		private static readonly IntPtr NativeFieldInfoPtr_econSeed;

		// Token: 0x0400B707 RID: 46855
		private static readonly IntPtr NativeFieldInfoPtr_marketSaturation;

		// Token: 0x0400B708 RID: 46856
		private static readonly IntPtr NativeFieldInfoPtr_previousDayPlortValues;

		// Token: 0x0400B709 RID: 46857
		private static readonly IntPtr NativeFieldInfoPtr_currentDayPlortValues;

		// Token: 0x0400B70A RID: 46858
		private static readonly IntPtr NativeFieldInfoPtr_worldTime;

		// Token: 0x0400B70B RID: 46859
		private static readonly IntPtr NativeFieldInfoPtr_worldTimeStart;

		// Token: 0x0400B70C RID: 46860
		private static readonly IntPtr NativeFieldInfoPtr_worldTimeFastForwarded;

		// Token: 0x0400B70D RID: 46861
		private static readonly IntPtr NativeFieldInfoPtr_fastForwardUntil;

		// Token: 0x0400B70E RID: 46862
		private static readonly IntPtr NativeFieldInfoPtr_pauseWorldTime;

		// Token: 0x0400B70F RID: 46863
		private static readonly IntPtr NativeFieldInfoPtr_lastWorldTime;

		// Token: 0x0400B710 RID: 46864
		private static readonly IntPtr NativeFieldInfoPtr_nextDailyOfferCreateTime;

		// Token: 0x0400B711 RID: 46865
		private static readonly IntPtr NativeFieldInfoPtr_lastOfferRancherIds;

		// Token: 0x0400B712 RID: 46866
		private static readonly IntPtr NativeFieldInfoPtr_pendingOfferRancherIds;

		// Token: 0x0400B713 RID: 46867
		private static readonly IntPtr NativeFieldInfoPtr_currWeather;

		// Token: 0x0400B714 RID: 46868
		private static readonly IntPtr NativeFieldInfoPtr_weatherUntil;

		// Token: 0x0400B715 RID: 46869
		private static readonly IntPtr NativeFieldInfoPtr_currentGingerPatchIds;

		// Token: 0x0400B716 RID: 46870
		private static readonly IntPtr NativeFieldInfoPtr_occupiedPhaseSites;

		// Token: 0x0400B717 RID: 46871
		private static readonly IntPtr NativeFieldInfoPtr_participants;

		// Token: 0x0400B718 RID: 46872
		private static readonly IntPtr NativeMethodInfoPtr_RegisterParticipant_Public_Void_Participant_0;

		// Token: 0x0400B719 RID: 46873
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B71A RID: 46874
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B71B RID: 46875
		private static readonly IntPtr NativeMethodInfoPtr_HasReachedTime_Public_Boolean_Double_0;

		// Token: 0x0400B71C RID: 46876
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Single_Dictionary_2_Int32_Single_Dictionary_2_Int32_Single_Dictionary_2_Int32_Single_Double_Double_Double_Double_List_1_String_List_1_String_Weather_Double_List_1_String_Dictionary_2_String_Boolean_ILoadReferenceTranslation_0;

		// Token: 0x0400B71D RID: 46877
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Single_byref_Dictionary_2_Int32_Single_byref_Dictionary_2_Int32_Single_byref_Dictionary_2_Int32_Single_byref_Double_byref_Double_byref_Double_byref_Double_byref_List_1_String_byref_List_1_String_byref_Weather_byref_Double_byref_List_1_String_byref_Dictionary_2_String_Boolean_ISaveReferenceTranslation_0;

		// Token: 0x0400B71E RID: 46878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018C0 RID: 6336
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019DB0 RID: 105904 RVA: 0x000D7EF2 File Offset: 0x000D60F2
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<WorldModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "Participant");
				WorldModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WorldModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.Participant>.NativeClassPtr, 100698071);
				WorldModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WorldModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.Participant>.NativeClassPtr, 100698072);
			}

			// Token: 0x06019DB1 RID: 105905 RVA: 0x0060225C File Offset: 0x0060045C
			[CallerCount(0)]
			public unsafe virtual void InitModel(WorldModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WorldModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DB2 RID: 105906 RVA: 0x006022AC File Offset: 0x006004AC
			[CallerCount(0)]
			public unsafe virtual void SetModel(WorldModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WorldModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DB3 RID: 105907 RVA: 0x000D7F30 File Offset: 0x000D6130
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010ADB RID: 68315
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_WorldModel_0;

			// Token: 0x04010ADC RID: 68316
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_WorldModel_0;
		}

		// Token: 0x020018C1 RID: 6337
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.WorldModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019DB4 RID: 105908 RVA: 0x006022FC File Offset: 0x006004FC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr);
				WorldModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, "<>9");
				WorldModel.__c.NativeFieldInfoPtr___9__24_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, "<>9__24_1");
				WorldModel.__c.NativeFieldInfoPtr___9__24_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, "<>9__24_3");
				WorldModel.__c.NativeFieldInfoPtr___9__24_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, "<>9__24_5");
				WorldModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, 100698074);
				WorldModel.__c.NativeMethodInfoPtr__Pull_b__24_1_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, 100698075);
				WorldModel.__c.NativeMethodInfoPtr__Pull_b__24_3_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, 100698076);
				WorldModel.__c.NativeMethodInfoPtr__Pull_b__24_5_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr, 100698077);
			}

			// Token: 0x06019DB5 RID: 105909 RVA: 0x006023C8 File Offset: 0x006005C8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DB6 RID: 105910 RVA: 0x00602404 File Offset: 0x00600604
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 354131, XrefRangeEnd = 354132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _Pull_b__24_1(KeyValuePair<IdentifiableType, float> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c.NativeMethodInfoPtr__Pull_b__24_1_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DB7 RID: 105911 RVA: 0x00602458 File Offset: 0x00600658
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 354132, XrefRangeEnd = 354133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _Pull_b__24_3(KeyValuePair<IdentifiableType, float> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c.NativeMethodInfoPtr__Pull_b__24_3_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DB8 RID: 105912 RVA: 0x006024AC File Offset: 0x006006AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 354133, XrefRangeEnd = 354134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _Pull_b__24_5(KeyValuePair<IdentifiableType, float> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c.NativeMethodInfoPtr__Pull_b__24_5_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DB9 RID: 105913 RVA: 0x000D7F39 File Offset: 0x000D6139
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008370 RID: 33648
			// (get) Token: 0x06019DBA RID: 105914 RVA: 0x00602500 File Offset: 0x00600700
			// (set) Token: 0x06019DBB RID: 105915 RVA: 0x000D7F42 File Offset: 0x000D6142
			public unsafe static WorldModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008371 RID: 33649
			// (get) Token: 0x06019DBC RID: 105916 RVA: 0x00602528 File Offset: 0x00600728
			// (set) Token: 0x06019DBD RID: 105917 RVA: 0x000D7F54 File Offset: 0x000D6154
			public unsafe static Func<KeyValuePair<IdentifiableType, float>, float> __9__24_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldModel.__c.NativeFieldInfoPtr___9__24_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, float>, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldModel.__c.NativeFieldInfoPtr___9__24_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008372 RID: 33650
			// (get) Token: 0x06019DBE RID: 105918 RVA: 0x00602550 File Offset: 0x00600750
			// (set) Token: 0x06019DBF RID: 105919 RVA: 0x000D7F66 File Offset: 0x000D6166
			public unsafe static Func<KeyValuePair<IdentifiableType, float>, float> __9__24_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldModel.__c.NativeFieldInfoPtr___9__24_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, float>, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldModel.__c.NativeFieldInfoPtr___9__24_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008373 RID: 33651
			// (get) Token: 0x06019DC0 RID: 105920 RVA: 0x00602578 File Offset: 0x00600778
			// (set) Token: 0x06019DC1 RID: 105921 RVA: 0x000D7F78 File Offset: 0x000D6178
			public unsafe static Func<KeyValuePair<IdentifiableType, float>, float> __9__24_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldModel.__c.NativeFieldInfoPtr___9__24_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, float>, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldModel.__c.NativeFieldInfoPtr___9__24_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010ADD RID: 68317
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010ADE RID: 68318
			private static readonly IntPtr NativeFieldInfoPtr___9__24_1;

			// Token: 0x04010ADF RID: 68319
			private static readonly IntPtr NativeFieldInfoPtr___9__24_3;

			// Token: 0x04010AE0 RID: 68320
			private static readonly IntPtr NativeFieldInfoPtr___9__24_5;

			// Token: 0x04010AE1 RID: 68321
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AE2 RID: 68322
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__24_1_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0;

			// Token: 0x04010AE3 RID: 68323
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__24_3_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0;

			// Token: 0x04010AE4 RID: 68324
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__24_5_Internal_Single_KeyValuePair_2_IdentifiableType_Single_0;
		}

		// Token: 0x020018C2 RID: 6338
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.WorldModel+<>c__DisplayClass24_0")]
		public sealed class __c__DisplayClass24_0 : Object
		{
			// Token: 0x06019DC2 RID: 105922 RVA: 0x006025A0 File Offset: 0x006007A0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass24_0()
			{
				Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldModel>.NativeClassPtr, "<>c__DisplayClass24_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr);
				WorldModel.__c__DisplayClass24_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr, "lookups");
				WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr, 100698078);
				WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr, 100698079);
				WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr, 100698080);
				WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__Pull_b__4_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr, 100698081);
			}

			// Token: 0x06019DC3 RID: 105923 RVA: 0x00602630 File Offset: 0x00600830
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass24_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldModel.__c__DisplayClass24_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019DC4 RID: 105924 RVA: 0x0060266C File Offset: 0x0060086C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 354134, XrefRangeEnd = 354139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__0(KeyValuePair<IdentifiableType, float> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DC5 RID: 105925 RVA: 0x006026C0 File Offset: 0x006008C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 354139, XrefRangeEnd = 354144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__2(KeyValuePair<IdentifiableType, float> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DC6 RID: 105926 RVA: 0x00602714 File Offset: 0x00600914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 354144, XrefRangeEnd = 354149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__4(KeyValuePair<IdentifiableType, float> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldModel.__c__DisplayClass24_0.NativeMethodInfoPtr__Pull_b__4_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019DC7 RID: 105927 RVA: 0x000D7F8A File Offset: 0x000D618A
			public __c__DisplayClass24_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008374 RID: 33652
			// (get) Token: 0x06019DC8 RID: 105928 RVA: 0x00602768 File Offset: 0x00600968
			// (set) Token: 0x06019DC9 RID: 105929 RVA: 0x000D7F93 File Offset: 0x000D6193
			public unsafe ISaveReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.__c__DisplayClass24_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldModel.__c__DisplayClass24_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AE5 RID: 68325
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x04010AE6 RID: 68326
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AE7 RID: 68327
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0;

			// Token: 0x04010AE8 RID: 68328
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0;

			// Token: 0x04010AE9 RID: 68329
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__4_Internal_Int32_KeyValuePair_2_IdentifiableType_Single_0;
		}
	}
}
