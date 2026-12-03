using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D4E RID: 3406
	public class UnstableDrainModel : Object
	{
		// Token: 0x0601192C RID: 71980 RVA: 0x0046FDC4 File Offset: 0x0046DFC4
		// Note: this type is marked as 'beforefieldinit'.
		static UnstableDrainModel()
		{
			Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "UnstableDrainModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr);
			UnstableDrainModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "_participant");
			UnstableDrainModel.NativeFieldInfoPtr_DropQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "DropQueue");
			UnstableDrainModel.NativeFieldInfoPtr_CurrState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "CurrState");
			UnstableDrainModel.NativeFieldInfoPtr_HighPrioDropCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "HighPrioDropCount");
			UnstableDrainModel.NativeFieldInfoPtr_LowPrioDropCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "LowPrioDropCount");
			UnstableDrainModel.NativeFieldInfoPtr_DrainStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "DrainStartTime");
			UnstableDrainModel.NativeFieldInfoPtr_NextDropTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "NextDropTime");
			UnstableDrainModel.NativeFieldInfoPtr_SnoozeEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "SnoozeEndTime");
			UnstableDrainModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, 100697938);
			UnstableDrainModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, 100697939);
			UnstableDrainModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, 100697940);
			UnstableDrainModel.NativeMethodInfoPtr_Push_Public_Void_List_1_Int32_DrainState_Int32_Int32_Double_Double_Double_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, 100697941);
			UnstableDrainModel.NativeMethodInfoPtr_Pull_Public_Void_byref_UnstableDrainDataV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, 100697942);
			UnstableDrainModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, 100697943);
		}

		// Token: 0x0601192D RID: 71981 RVA: 0x0046FF0C File Offset: 0x0046E10C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(UnstableDrainModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601192E RID: 71982 RVA: 0x0046FF50 File Offset: 0x0046E150
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352837, RefRangeEnd = 352838, XrefRangeStart = 352834, XrefRangeEnd = 352837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601192F RID: 71983 RVA: 0x0046FF84 File Offset: 0x0046E184
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352841, RefRangeEnd = 352842, XrefRangeStart = 352838, XrefRangeEnd = 352841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011930 RID: 71984 RVA: 0x0046FFB8 File Offset: 0x0046E1B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352859, RefRangeEnd = 352860, XrefRangeStart = 352842, XrefRangeEnd = 352859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(List<int> dropList, UnstableAmmoDrainController.DrainState currState, int highPrioDropCount, int lowPrioDropCount, double drainStartTime, double nextDropTime, double snoozeEndTime, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(dropList);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currState;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highPrioDropCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowPrioDropCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drainStartTime;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextDropTime;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref snoozeEndTime;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainModel.NativeMethodInfoPtr_Push_Public_Void_List_1_Int32_DrainState_Int32_Int32_Double_Double_Double_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011931 RID: 71985 RVA: 0x00470064 File Offset: 0x0046E264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352879, RefRangeEnd = 352880, XrefRangeStart = 352860, XrefRangeEnd = 352879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out UnstableDrainDataV01 drainData, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnstableDrainModel.NativeMethodInfoPtr_Pull_Public_Void_byref_UnstableDrainDataV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			drainData = ((intPtr4 == 0) ? null : new UnstableDrainDataV01(intPtr4));
		}

		// Token: 0x06011932 RID: 71986 RVA: 0x004700C8 File Offset: 0x0046E2C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352888, RefRangeEnd = 352890, XrefRangeStart = 352880, XrefRangeEnd = 352888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnstableDrainModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011933 RID: 71987 RVA: 0x00096500 File Offset: 0x00094700
		public UnstableDrainModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AA4 RID: 23204
		// (get) Token: 0x06011934 RID: 71988 RVA: 0x00470104 File Offset: 0x0046E304
		// (set) Token: 0x06011935 RID: 71989 RVA: 0x00096509 File Offset: 0x00094709
		public unsafe UnstableDrainModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AA5 RID: 23205
		// (get) Token: 0x06011936 RID: 71990 RVA: 0x00470134 File Offset: 0x0046E334
		// (set) Token: 0x06011937 RID: 71991 RVA: 0x00096528 File Offset: 0x00094728
		public unsafe Queue<IdentifiableType> DropQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_DropQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_DropQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AA6 RID: 23206
		// (get) Token: 0x06011938 RID: 71992 RVA: 0x00470164 File Offset: 0x0046E364
		// (set) Token: 0x06011939 RID: 71993 RVA: 0x00096547 File Offset: 0x00094747
		public unsafe UnstableAmmoDrainController.DrainState CurrState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_CurrState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_CurrState)) = value;
			}
		}

		// Token: 0x17005AA7 RID: 23207
		// (get) Token: 0x0601193A RID: 71994 RVA: 0x0047018C File Offset: 0x0046E38C
		// (set) Token: 0x0601193B RID: 71995 RVA: 0x00096562 File Offset: 0x00094762
		public unsafe int HighPrioDropCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_HighPrioDropCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_HighPrioDropCount)) = value;
			}
		}

		// Token: 0x17005AA8 RID: 23208
		// (get) Token: 0x0601193C RID: 71996 RVA: 0x004701B4 File Offset: 0x0046E3B4
		// (set) Token: 0x0601193D RID: 71997 RVA: 0x0009657D File Offset: 0x0009477D
		public unsafe int LowPrioDropCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_LowPrioDropCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_LowPrioDropCount)) = value;
			}
		}

		// Token: 0x17005AA9 RID: 23209
		// (get) Token: 0x0601193E RID: 71998 RVA: 0x004701DC File Offset: 0x0046E3DC
		// (set) Token: 0x0601193F RID: 71999 RVA: 0x00096598 File Offset: 0x00094798
		public unsafe double DrainStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_DrainStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_DrainStartTime)) = value;
			}
		}

		// Token: 0x17005AAA RID: 23210
		// (get) Token: 0x06011940 RID: 72000 RVA: 0x00470204 File Offset: 0x0046E404
		// (set) Token: 0x06011941 RID: 72001 RVA: 0x000965B3 File Offset: 0x000947B3
		public unsafe double NextDropTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_NextDropTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_NextDropTime)) = value;
			}
		}

		// Token: 0x17005AAB RID: 23211
		// (get) Token: 0x06011942 RID: 72002 RVA: 0x0047022C File Offset: 0x0046E42C
		// (set) Token: 0x06011943 RID: 72003 RVA: 0x000965CE File Offset: 0x000947CE
		public unsafe double SnoozeEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_SnoozeEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainModel.NativeFieldInfoPtr_SnoozeEndTime)) = value;
			}
		}

		// Token: 0x0400B6AE RID: 46766
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B6AF RID: 46767
		private static readonly IntPtr NativeFieldInfoPtr_DropQueue;

		// Token: 0x0400B6B0 RID: 46768
		private static readonly IntPtr NativeFieldInfoPtr_CurrState;

		// Token: 0x0400B6B1 RID: 46769
		private static readonly IntPtr NativeFieldInfoPtr_HighPrioDropCount;

		// Token: 0x0400B6B2 RID: 46770
		private static readonly IntPtr NativeFieldInfoPtr_LowPrioDropCount;

		// Token: 0x0400B6B3 RID: 46771
		private static readonly IntPtr NativeFieldInfoPtr_DrainStartTime;

		// Token: 0x0400B6B4 RID: 46772
		private static readonly IntPtr NativeFieldInfoPtr_NextDropTime;

		// Token: 0x0400B6B5 RID: 46773
		private static readonly IntPtr NativeFieldInfoPtr_SnoozeEndTime;

		// Token: 0x0400B6B6 RID: 46774
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B6B7 RID: 46775
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B6B8 RID: 46776
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B6B9 RID: 46777
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_List_1_Int32_DrainState_Int32_Int32_Double_Double_Double_ILoadReferenceTranslation_0;

		// Token: 0x0400B6BA RID: 46778
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_UnstableDrainDataV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B6BB RID: 46779
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020018AE RID: 6318
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019D07 RID: 105735 RVA: 0x000D79B8 File Offset: 0x000D5BB8
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<UnstableDrainModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnstableDrainModel>.NativeClassPtr, "Participant");
				UnstableDrainModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_UnstableDrainModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel.Participant>.NativeClassPtr, 100697944);
				UnstableDrainModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_UnstableDrainModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainModel.Participant>.NativeClassPtr, 100697945);
			}

			// Token: 0x06019D08 RID: 105736 RVA: 0x005FFEEC File Offset: 0x005FE0EC
			[CallerCount(0)]
			public unsafe virtual void InitModel(UnstableDrainModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnstableDrainModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_UnstableDrainModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D09 RID: 105737 RVA: 0x005FFF3C File Offset: 0x005FE13C
			[CallerCount(0)]
			public unsafe virtual void SetModel(UnstableDrainModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnstableDrainModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_UnstableDrainModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D0A RID: 105738 RVA: 0x000D79F6 File Offset: 0x000D5BF6
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A80 RID: 68224
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_UnstableDrainModel_0;

			// Token: 0x04010A81 RID: 68225
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_UnstableDrainModel_0;
		}
	}
}
