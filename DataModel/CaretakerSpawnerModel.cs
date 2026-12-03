using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D0A RID: 3338
	public class CaretakerSpawnerModel : Object
	{
		// Token: 0x060112B3 RID: 70323 RVA: 0x004565D0 File Offset: 0x004547D0
		// Note: this type is marked as 'beforefieldinit'.
		static CaretakerSpawnerModel()
		{
			Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "CaretakerSpawnerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr);
			CaretakerSpawnerModel.NativeFieldInfoPtr_CARETAKER_NULL_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "CARETAKER_NULL_ID");
			CaretakerSpawnerModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "_participant");
			CaretakerSpawnerModel.NativeFieldInfoPtr_IsFirstCaretakerSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "IsFirstCaretakerSpawn");
			CaretakerSpawnerModel.NativeFieldInfoPtr_IsSecondCaretakerSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "IsSecondCaretakerSpawn");
			CaretakerSpawnerModel.NativeFieldInfoPtr_CurrentSpawnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "CurrentSpawnerId");
			CaretakerSpawnerModel.NativeFieldInfoPtr_CurrentPoseId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "CurrentPoseId");
			CaretakerSpawnerModel.NativeFieldInfoPtr_CurrPoseExpireTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "CurrPoseExpireTime");
			CaretakerSpawnerModel.NativeFieldInfoPtr_CurrCyclePoseSpawnCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "CurrCyclePoseSpawnCounts");
			CaretakerSpawnerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, 100696870);
			CaretakerSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, 100696871);
			CaretakerSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, 100696872);
			CaretakerSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_CaretakerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, 100696873);
			CaretakerSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_CaretakerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, 100696874);
			CaretakerSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, 100696875);
		}

		// Token: 0x060112B4 RID: 70324 RVA: 0x00456718 File Offset: 0x00454918
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(CaretakerSpawnerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerSpawnerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112B5 RID: 70325 RVA: 0x0045675C File Offset: 0x0045495C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342980, RefRangeEnd = 342982, XrefRangeStart = 342977, XrefRangeEnd = 342980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerSpawnerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112B6 RID: 70326 RVA: 0x00456790 File Offset: 0x00454990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342985, RefRangeEnd = 342987, XrefRangeStart = 342982, XrefRangeEnd = 342985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerSpawnerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112B7 RID: 70327 RVA: 0x004567C4 File Offset: 0x004549C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343009, RefRangeEnd = 343011, XrefRangeStart = 342987, XrefRangeEnd = 343009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(CaretakerV02 cartakerData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cartakerData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerSpawnerModel.NativeMethodInfoPtr_Pull_Public_Void_CaretakerV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112B8 RID: 70328 RVA: 0x00456808 File Offset: 0x00454A08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343036, RefRangeEnd = 343038, XrefRangeStart = 343011, XrefRangeEnd = 343036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(CaretakerV02 caretakerData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(caretakerData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerSpawnerModel.NativeMethodInfoPtr_Push_Public_Void_CaretakerV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112B9 RID: 70329 RVA: 0x0045684C File Offset: 0x00454A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343038, XrefRangeEnd = 343053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretakerSpawnerModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112BA RID: 70330 RVA: 0x000938D6 File Offset: 0x00091AD6
		public CaretakerSpawnerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005900 RID: 22784
		// (get) Token: 0x060112BB RID: 70331 RVA: 0x00456888 File Offset: 0x00454A88
		// (set) Token: 0x060112BC RID: 70332 RVA: 0x000938DF File Offset: 0x00091ADF
		public unsafe static string CARETAKER_NULL_ID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaretakerSpawnerModel.NativeFieldInfoPtr_CARETAKER_NULL_ID, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaretakerSpawnerModel.NativeFieldInfoPtr_CARETAKER_NULL_ID, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005901 RID: 22785
		// (get) Token: 0x060112BD RID: 70333 RVA: 0x004568A8 File Offset: 0x00454AA8
		// (set) Token: 0x060112BE RID: 70334 RVA: 0x000938F1 File Offset: 0x00091AF1
		public unsafe CaretakerSpawnerModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerSpawnerModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005902 RID: 22786
		// (get) Token: 0x060112BF RID: 70335 RVA: 0x004568D8 File Offset: 0x00454AD8
		// (set) Token: 0x060112C0 RID: 70336 RVA: 0x00093910 File Offset: 0x00091B10
		public unsafe bool IsFirstCaretakerSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_IsFirstCaretakerSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_IsFirstCaretakerSpawn)) = value;
			}
		}

		// Token: 0x17005903 RID: 22787
		// (get) Token: 0x060112C1 RID: 70337 RVA: 0x00456900 File Offset: 0x00454B00
		// (set) Token: 0x060112C2 RID: 70338 RVA: 0x0009392B File Offset: 0x00091B2B
		public unsafe bool IsSecondCaretakerSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_IsSecondCaretakerSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_IsSecondCaretakerSpawn)) = value;
			}
		}

		// Token: 0x17005904 RID: 22788
		// (get) Token: 0x060112C3 RID: 70339 RVA: 0x00456928 File Offset: 0x00454B28
		// (set) Token: 0x060112C4 RID: 70340 RVA: 0x00093946 File Offset: 0x00091B46
		public unsafe string CurrentSpawnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrentSpawnerId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrentSpawnerId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005905 RID: 22789
		// (get) Token: 0x060112C5 RID: 70341 RVA: 0x00456950 File Offset: 0x00454B50
		// (set) Token: 0x060112C6 RID: 70342 RVA: 0x00093965 File Offset: 0x00091B65
		public unsafe string CurrentPoseId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrentPoseId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrentPoseId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005906 RID: 22790
		// (get) Token: 0x060112C7 RID: 70343 RVA: 0x00456978 File Offset: 0x00454B78
		// (set) Token: 0x060112C8 RID: 70344 RVA: 0x00093984 File Offset: 0x00091B84
		public unsafe double CurrPoseExpireTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrPoseExpireTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrPoseExpireTime)) = value;
			}
		}

		// Token: 0x17005907 RID: 22791
		// (get) Token: 0x060112C9 RID: 70345 RVA: 0x004569A0 File Offset: 0x00454BA0
		// (set) Token: 0x060112CA RID: 70346 RVA: 0x0009399F File Offset: 0x00091B9F
		public unsafe Dictionary<string, int> CurrCyclePoseSpawnCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrCyclePoseSpawnCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerSpawnerModel.NativeFieldInfoPtr_CurrCyclePoseSpawnCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B228 RID: 45608
		private static readonly IntPtr NativeFieldInfoPtr_CARETAKER_NULL_ID;

		// Token: 0x0400B229 RID: 45609
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B22A RID: 45610
		private static readonly IntPtr NativeFieldInfoPtr_IsFirstCaretakerSpawn;

		// Token: 0x0400B22B RID: 45611
		private static readonly IntPtr NativeFieldInfoPtr_IsSecondCaretakerSpawn;

		// Token: 0x0400B22C RID: 45612
		private static readonly IntPtr NativeFieldInfoPtr_CurrentSpawnerId;

		// Token: 0x0400B22D RID: 45613
		private static readonly IntPtr NativeFieldInfoPtr_CurrentPoseId;

		// Token: 0x0400B22E RID: 45614
		private static readonly IntPtr NativeFieldInfoPtr_CurrPoseExpireTime;

		// Token: 0x0400B22F RID: 45615
		private static readonly IntPtr NativeFieldInfoPtr_CurrCyclePoseSpawnCounts;

		// Token: 0x0400B230 RID: 45616
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B231 RID: 45617
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B232 RID: 45618
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B233 RID: 45619
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_CaretakerV02_0;

		// Token: 0x0400B234 RID: 45620
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_CaretakerV02_0;

		// Token: 0x0400B235 RID: 45621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001850 RID: 6224
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A49 RID: 105033 RVA: 0x000D6339 File Offset: 0x000D4539
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<CaretakerSpawnerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaretakerSpawnerModel>.NativeClassPtr, "Participant");
				CaretakerSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_CaretakerSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel.Participant>.NativeClassPtr, 100696877);
				CaretakerSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_CaretakerSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerSpawnerModel.Participant>.NativeClassPtr, 100696878);
			}

			// Token: 0x06019A4A RID: 105034 RVA: 0x005F7B18 File Offset: 0x005F5D18
			[CallerCount(0)]
			public unsafe virtual void InitModel(CaretakerSpawnerModel droneModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerSpawnerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_CaretakerSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A4B RID: 105035 RVA: 0x005F7B68 File Offset: 0x005F5D68
			[CallerCount(0)]
			public unsafe virtual void SetModel(CaretakerSpawnerModel droneModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerSpawnerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_CaretakerSpawnerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A4C RID: 105036 RVA: 0x000D6377 File Offset: 0x000D4577
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010905 RID: 67845
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_CaretakerSpawnerModel_0;

			// Token: 0x04010906 RID: 67846
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_CaretakerSpawnerModel_0;
		}
	}
}
