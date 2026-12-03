using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D27 RID: 3367
	public class PediaModel : Object
	{
		// Token: 0x06011654 RID: 71252 RVA: 0x00465318 File Offset: 0x00463518
		// Note: this type is marked as 'beforefieldinit'.
		static PediaModel()
		{
			Il2CppClassPointerStore<PediaModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PediaModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PediaModel>.NativeClassPtr);
			PediaModel.NativeFieldInfoPtr_participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, "participant");
			PediaModel.NativeFieldInfoPtr_unlocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, "unlocked");
			PediaModel.NativeFieldInfoPtr_progressGivenForCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, "progressGivenForCount");
			PediaModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697502);
			PediaModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697503);
			PediaModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697504);
			PediaModel.NativeMethodInfoPtr_ResetUnlocked_Public_Void_IEnumerable_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697505);
			PediaModel.NativeMethodInfoPtr_Unlock_Public_Void_Il2CppReferenceArray_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697506);
			PediaModel.NativeMethodInfoPtr_DebugReLock_Public_Void_IEnumerable_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697507);
			PediaModel.NativeMethodInfoPtr_Push_Public_Void_Int32_IEnumerable_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697508);
			PediaModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_IEnumerable_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697509);
			PediaModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, 100697510);
		}

		// Token: 0x06011655 RID: 71253 RVA: 0x00465438 File Offset: 0x00463638
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(PediaModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011656 RID: 71254 RVA: 0x0046547C File Offset: 0x0046367C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348716, RefRangeEnd = 348718, XrefRangeStart = 348713, XrefRangeEnd = 348716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011657 RID: 71255 RVA: 0x004654B0 File Offset: 0x004636B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348721, RefRangeEnd = 348723, XrefRangeStart = 348718, XrefRangeEnd = 348721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011658 RID: 71256 RVA: 0x004654E4 File Offset: 0x004636E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348756, RefRangeEnd = 348758, XrefRangeStart = 348723, XrefRangeEnd = 348756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetUnlocked(IEnumerable<PediaEntry> initUnlocked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(initUnlocked);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_ResetUnlocked_Public_Void_IEnumerable_1_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011659 RID: 71257 RVA: 0x00465528 File Offset: 0x00463728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348765, RefRangeEnd = 348766, XrefRangeStart = 348758, XrefRangeEnd = 348765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unlock([Optional] Il2CppReferenceArray<PediaEntry> ids)
		{
			if (ids == null)
			{
				ids = new Il2CppReferenceArray<PediaEntry>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ids);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_Unlock_Public_Void_Il2CppReferenceArray_1_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601165A RID: 71258 RVA: 0x00465578 File Offset: 0x00463778
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348773, RefRangeEnd = 348774, XrefRangeStart = 348766, XrefRangeEnd = 348773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugReLock(IEnumerable<PediaEntry> ids)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ids);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_DebugReLock_Public_Void_IEnumerable_1_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601165B RID: 71259 RVA: 0x004655BC File Offset: 0x004637BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348794, RefRangeEnd = 348796, XrefRangeStart = 348774, XrefRangeEnd = 348794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(int progressGivenForCount, IEnumerable<PediaEntry> unlocked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref progressGivenForCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unlocked);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_Push_Public_Void_Int32_IEnumerable_1_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601165C RID: 71260 RVA: 0x0046560C File Offset: 0x0046380C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348803, RefRangeEnd = 348804, XrefRangeStart = 348796, XrefRangeEnd = 348803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out int progressGivenForCount, out IEnumerable<PediaEntry> unlocked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &progressGivenForCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_IEnumerable_1_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			unlocked = ((intPtr4 == 0) ? null : new IEnumerable<PediaEntry>(intPtr4));
		}

		// Token: 0x0601165D RID: 71261 RVA: 0x0046566C File Offset: 0x0046386C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348804, XrefRangeEnd = 348812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PediaModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PediaModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PediaModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601165E RID: 71262 RVA: 0x00095105 File Offset: 0x00093305
		public void Unlock(params PediaEntry[] ids)
		{
			this.Unlock(new Il2CppReferenceArray<PediaEntry>(ids));
		}

		// Token: 0x0601165F RID: 71263 RVA: 0x00095113 File Offset: 0x00093313
		public PediaModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059EB RID: 23019
		// (get) Token: 0x06011660 RID: 71264 RVA: 0x004656A8 File Offset: 0x004638A8
		// (set) Token: 0x06011661 RID: 71265 RVA: 0x0009511C File Offset: 0x0009331C
		public unsafe PediaModel.Participant participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaModel.NativeFieldInfoPtr_participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaModel.NativeFieldInfoPtr_participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059EC RID: 23020
		// (get) Token: 0x06011662 RID: 71266 RVA: 0x004656D8 File Offset: 0x004638D8
		// (set) Token: 0x06011663 RID: 71267 RVA: 0x0009513B File Offset: 0x0009333B
		public unsafe HashSet<PediaEntry> unlocked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaModel.NativeFieldInfoPtr_unlocked);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<PediaEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaModel.NativeFieldInfoPtr_unlocked), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059ED RID: 23021
		// (get) Token: 0x06011664 RID: 71268 RVA: 0x00465708 File Offset: 0x00463908
		// (set) Token: 0x06011665 RID: 71269 RVA: 0x0009515A File Offset: 0x0009335A
		public unsafe int progressGivenForCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaModel.NativeFieldInfoPtr_progressGivenForCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PediaModel.NativeFieldInfoPtr_progressGivenForCount)) = value;
			}
		}

		// Token: 0x0400B4C6 RID: 46278
		private static readonly IntPtr NativeFieldInfoPtr_participant;

		// Token: 0x0400B4C7 RID: 46279
		private static readonly IntPtr NativeFieldInfoPtr_unlocked;

		// Token: 0x0400B4C8 RID: 46280
		private static readonly IntPtr NativeFieldInfoPtr_progressGivenForCount;

		// Token: 0x0400B4C9 RID: 46281
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B4CA RID: 46282
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B4CB RID: 46283
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B4CC RID: 46284
		private static readonly IntPtr NativeMethodInfoPtr_ResetUnlocked_Public_Void_IEnumerable_1_PediaEntry_0;

		// Token: 0x0400B4CD RID: 46285
		private static readonly IntPtr NativeMethodInfoPtr_Unlock_Public_Void_Il2CppReferenceArray_1_PediaEntry_0;

		// Token: 0x0400B4CE RID: 46286
		private static readonly IntPtr NativeMethodInfoPtr_DebugReLock_Public_Void_IEnumerable_1_PediaEntry_0;

		// Token: 0x0400B4CF RID: 46287
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Int32_IEnumerable_1_PediaEntry_0;

		// Token: 0x0400B4D0 RID: 46288
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Int32_byref_IEnumerable_1_PediaEntry_0;

		// Token: 0x0400B4D1 RID: 46289
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001887 RID: 6279
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019BEF RID: 105455 RVA: 0x005FCB10 File Offset: 0x005FAD10
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<PediaModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PediaModel>.NativeClassPtr, "Participant");
				PediaModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PediaModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel.Participant>.NativeClassPtr, 100697511);
				PediaModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PediaModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel.Participant>.NativeClassPtr, 100697512);
				PediaModel.Participant.NativeMethodInfoPtr_OnUnlockedChanged_Public_Abstract_Virtual_New_Void_HashSet_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PediaModel.Participant>.NativeClassPtr, 100697513);
			}

			// Token: 0x06019BF0 RID: 105456 RVA: 0x005FCB70 File Offset: 0x005FAD70
			[CallerCount(0)]
			public unsafe virtual void InitModel(PediaModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PediaModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF1 RID: 105457 RVA: 0x005FCBC0 File Offset: 0x005FADC0
			[CallerCount(0)]
			public unsafe virtual void SetModel(PediaModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PediaModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF2 RID: 105458 RVA: 0x005FCC10 File Offset: 0x005FAE10
			[CallerCount(0)]
			public unsafe virtual void OnUnlockedChanged(HashSet<PediaEntry> unlocked)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unlocked);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PediaModel.Participant.NativeMethodInfoPtr_OnUnlockedChanged_Public_Abstract_Virtual_New_Void_HashSet_1_PediaEntry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BF3 RID: 105459 RVA: 0x000D705B File Offset: 0x000D525B
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109EB RID: 68075
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_PediaModel_0;

			// Token: 0x040109EC RID: 68076
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_PediaModel_0;

			// Token: 0x040109ED RID: 68077
			private static readonly IntPtr NativeMethodInfoPtr_OnUnlockedChanged_Public_Abstract_Virtual_New_Void_HashSet_1_PediaEntry_0;
		}
	}
}
