using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D22 RID: 3362
	public class MetaGameDirectorModel : Object
	{
		// Token: 0x06011605 RID: 71173 RVA: 0x00463E08 File Offset: 0x00462008
		// Note: this type is marked as 'beforefieldinit'.
		static MetaGameDirectorModel()
		{
			Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "MetaGameDirectorModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr);
			MetaGameDirectorModel.NativeFieldInfoPtr_participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, "participant");
			MetaGameDirectorModel.NativeFieldInfoPtr_FirstTimeLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, "FirstTimeLoaded");
			MetaGameDirectorModel.NativeFieldInfoPtr_ProgressPerAchievement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, "ProgressPerAchievement");
			MetaGameDirectorModel.NativeFieldInfoPtr_MainQuestStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, "MainQuestStatus");
			MetaGameDirectorModel.NativeMethodInfoPtr_SetParticipant_Public_Void_MetaGameDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, 100697439);
			MetaGameDirectorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, 100697440);
			MetaGameDirectorModel.NativeMethodInfoPtr_Pull_Public_Void_MetaGameDirectorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, 100697441);
			MetaGameDirectorModel.NativeMethodInfoPtr_Push_Public_Void_MetaGameDirectorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, 100697442);
			MetaGameDirectorModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr, 100697443);
		}

		// Token: 0x06011606 RID: 71174 RVA: 0x00463EEC File Offset: 0x004620EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(MetaGameDirector participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorModel.NativeMethodInfoPtr_SetParticipant_Public_Void_MetaGameDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011607 RID: 71175 RVA: 0x00463F30 File Offset: 0x00462130
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348334, RefRangeEnd = 348336, XrefRangeStart = 348329, XrefRangeEnd = 348334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011608 RID: 71176 RVA: 0x00463F64 File Offset: 0x00462164
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348342, RefRangeEnd = 348344, XrefRangeStart = 348336, XrefRangeEnd = 348342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(MetaGameDirectorDataV02 metaGameData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(metaGameData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorModel.NativeMethodInfoPtr_Pull_Public_Void_MetaGameDirectorDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011609 RID: 71177 RVA: 0x00463FA8 File Offset: 0x004621A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 348345, RefRangeEnd = 348347, XrefRangeStart = 348344, XrefRangeEnd = 348345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(MetaGameDirectorDataV02 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorModel.NativeMethodInfoPtr_Push_Public_Void_MetaGameDirectorDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601160A RID: 71178 RVA: 0x00463FEC File Offset: 0x004621EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348347, XrefRangeEnd = 348355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaGameDirectorModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaGameDirectorModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601160B RID: 71179 RVA: 0x00094FCD File Offset: 0x000931CD
		public MetaGameDirectorModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059DA RID: 23002
		// (get) Token: 0x0601160C RID: 71180 RVA: 0x00464028 File Offset: 0x00462228
		// (set) Token: 0x0601160D RID: 71181 RVA: 0x00094FD6 File Offset: 0x000931D6
		public unsafe MetaGameDirector participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059DB RID: 23003
		// (get) Token: 0x0601160E RID: 71182 RVA: 0x00464058 File Offset: 0x00462258
		// (set) Token: 0x0601160F RID: 71183 RVA: 0x00094FF5 File Offset: 0x000931F5
		public unsafe bool FirstTimeLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_FirstTimeLoaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_FirstTimeLoaded)) = value;
			}
		}

		// Token: 0x170059DC RID: 23004
		// (get) Token: 0x06011610 RID: 71184 RVA: 0x00464080 File Offset: 0x00462280
		// (set) Token: 0x06011611 RID: 71185 RVA: 0x00095010 File Offset: 0x00093210
		public unsafe List<int> ProgressPerAchievement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_ProgressPerAchievement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_ProgressPerAchievement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059DD RID: 23005
		// (get) Token: 0x06011612 RID: 71186 RVA: 0x004640B0 File Offset: 0x004622B0
		// (set) Token: 0x06011613 RID: 71187 RVA: 0x0009502F File Offset: 0x0009322F
		public unsafe MetaGameDirector.MainQuestStatus MainQuestStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_MainQuestStatus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorModel.NativeFieldInfoPtr_MainQuestStatus)) = value;
			}
		}

		// Token: 0x0400B48A RID: 46218
		private static readonly IntPtr NativeFieldInfoPtr_participant;

		// Token: 0x0400B48B RID: 46219
		private static readonly IntPtr NativeFieldInfoPtr_FirstTimeLoaded;

		// Token: 0x0400B48C RID: 46220
		private static readonly IntPtr NativeFieldInfoPtr_ProgressPerAchievement;

		// Token: 0x0400B48D RID: 46221
		private static readonly IntPtr NativeFieldInfoPtr_MainQuestStatus;

		// Token: 0x0400B48E RID: 46222
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_MetaGameDirector_0;

		// Token: 0x0400B48F RID: 46223
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B490 RID: 46224
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_MetaGameDirectorDataV02_0;

		// Token: 0x0400B491 RID: 46225
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_MetaGameDirectorDataV02_0;

		// Token: 0x0400B492 RID: 46226
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
