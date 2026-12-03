using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D33 RID: 3379
	public class RanchCellModel : Object
	{
		// Token: 0x06011797 RID: 71575 RVA: 0x0046A110 File Offset: 0x00468310
		// Note: this type is marked as 'beforefieldinit'.
		static RanchCellModel()
		{
			Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "RanchCellModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr);
			RanchCellModel.NativeFieldInfoPtr_hibernationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, "hibernationTime");
			RanchCellModel.NativeFieldInfoPtr_sleepingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, "sleepingTime");
			RanchCellModel.NativeFieldInfoPtr_participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, "participant");
			RanchCellModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, 100697707);
			RanchCellModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, 100697708);
			RanchCellModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, 100697709);
			RanchCellModel.NativeMethodInfoPtr_Push_Public_Void_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, 100697710);
			RanchCellModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, 100697711);
			RanchCellModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, 100697712);
		}

		// Token: 0x06011798 RID: 71576 RVA: 0x0046A1F4 File Offset: 0x004683F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(RanchCellModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchCellModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011799 RID: 71577 RVA: 0x0046A238 File Offset: 0x00468438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350712, XrefRangeEnd = 350715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchCellModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601179A RID: 71578 RVA: 0x0046A26C File Offset: 0x0046846C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350715, XrefRangeEnd = 350718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchCellModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601179B RID: 71579 RVA: 0x0046A2A0 File Offset: 0x004684A0
		[CallerCount(0)]
		public unsafe void Push(Nullable<double> hibernationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hibernationTime));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchCellModel.NativeMethodInfoPtr_Push_Public_Void_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601179C RID: 71580 RVA: 0x0046A2E8 File Offset: 0x004684E8
		[CallerCount(0)]
		public unsafe void Pull(out Nullable<double> hibernationTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RanchCellModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			hibernationTime = ((intPtr4 == 0) ? null : new Nullable<double>(intPtr4));
		}

		// Token: 0x0601179D RID: 71581 RVA: 0x0046A33C File Offset: 0x0046853C
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchCellModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchCellModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601179E RID: 71582 RVA: 0x00095971 File Offset: 0x00093B71
		public RanchCellModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A40 RID: 23104
		// (get) Token: 0x0601179F RID: 71583 RVA: 0x0046A378 File Offset: 0x00468578
		// (set) Token: 0x060117A0 RID: 71584 RVA: 0x0009597A File Offset: 0x00093B7A
		public Nullable<double> hibernationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchCellModel.NativeFieldInfoPtr_hibernationTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchCellModel.NativeFieldInfoPtr_hibernationTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005A41 RID: 23105
		// (get) Token: 0x060117A1 RID: 71585 RVA: 0x0046A3A8 File Offset: 0x004685A8
		// (set) Token: 0x060117A2 RID: 71586 RVA: 0x000959A8 File Offset: 0x00093BA8
		public Nullable<double> sleepingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchCellModel.NativeFieldInfoPtr_sleepingTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchCellModel.NativeFieldInfoPtr_sleepingTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005A42 RID: 23106
		// (get) Token: 0x060117A3 RID: 71587 RVA: 0x0046A3D8 File Offset: 0x004685D8
		// (set) Token: 0x060117A4 RID: 71588 RVA: 0x000959D6 File Offset: 0x00093BD6
		public unsafe RanchCellModel.Participant participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchCellModel.NativeFieldInfoPtr_participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchCellModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchCellModel.NativeFieldInfoPtr_participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B5A6 RID: 46502
		private static readonly IntPtr NativeFieldInfoPtr_hibernationTime;

		// Token: 0x0400B5A7 RID: 46503
		private static readonly IntPtr NativeFieldInfoPtr_sleepingTime;

		// Token: 0x0400B5A8 RID: 46504
		private static readonly IntPtr NativeFieldInfoPtr_participant;

		// Token: 0x0400B5A9 RID: 46505
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B5AA RID: 46506
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B5AB RID: 46507
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B5AC RID: 46508
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Nullable_1_Double_0;

		// Token: 0x0400B5AD RID: 46509
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Nullable_1_Double_0;

		// Token: 0x0400B5AE RID: 46510
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001898 RID: 6296
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019C83 RID: 105603 RVA: 0x000D7470 File Offset: 0x000D5670
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<RanchCellModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchCellModel>.NativeClassPtr, "Participant");
				RanchCellModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchCellModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel.Participant>.NativeClassPtr, 100697713);
				RanchCellModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchCellModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchCellModel.Participant>.NativeClassPtr, 100697714);
			}

			// Token: 0x06019C84 RID: 105604 RVA: 0x005FE7C4 File Offset: 0x005FC9C4
			[CallerCount(0)]
			public unsafe virtual void InitModel(RanchCellModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchCellModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchCellModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C85 RID: 105605 RVA: 0x005FE814 File Offset: 0x005FCA14
			[CallerCount(0)]
			public unsafe virtual void SetModel(RanchCellModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchCellModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchCellModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C86 RID: 105606 RVA: 0x000D74AE File Offset: 0x000D56AE
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A3C RID: 68156
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchCellModel_0;

			// Token: 0x04010A3D RID: 68157
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchCellModel_0;
		}
	}
}
