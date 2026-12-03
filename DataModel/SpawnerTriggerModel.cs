using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D45 RID: 3397
	public class SpawnerTriggerModel : PositionalModel
	{
		// Token: 0x060118B0 RID: 71856 RVA: 0x0046E174 File Offset: 0x0046C374
		// Note: this type is marked as 'beforefieldinit'.
		static SpawnerTriggerModel()
		{
			Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SpawnerTriggerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr);
			SpawnerTriggerModel.NativeFieldInfoPtr_nextTriggerTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, "nextTriggerTime");
			SpawnerTriggerModel.NativeFieldInfoPtr_part = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, "part");
			SpawnerTriggerModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, 100697865);
			SpawnerTriggerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, 100697866);
			SpawnerTriggerModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, 100697867);
			SpawnerTriggerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, 100697868);
			SpawnerTriggerModel.NativeMethodInfoPtr_Push_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, 100697869);
			SpawnerTriggerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, 100697870);
		}

		// Token: 0x060118B1 RID: 71857 RVA: 0x0046E244 File Offset: 0x0046C444
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpawnerTriggerModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnerTriggerModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118B2 RID: 71858 RVA: 0x0046E280 File Offset: 0x0046C480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(SpawnerTriggerModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnerTriggerModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118B3 RID: 71859 RVA: 0x0046E2C4 File Offset: 0x0046C4C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352381, RefRangeEnd = 352382, XrefRangeStart = 352377, XrefRangeEnd = 352381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnerTriggerModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118B4 RID: 71860 RVA: 0x0046E2F8 File Offset: 0x0046C4F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352386, RefRangeEnd = 352387, XrefRangeStart = 352382, XrefRangeEnd = 352386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnerTriggerModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118B5 RID: 71861 RVA: 0x0046E32C File Offset: 0x0046C52C
		[CallerCount(0)]
		public unsafe void Push(double nextTriggerTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref nextTriggerTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnerTriggerModel.NativeMethodInfoPtr_Push_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118B6 RID: 71862 RVA: 0x0046E36C File Offset: 0x0046C56C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343944, RefRangeEnd = 343946, XrefRangeStart = 343944, XrefRangeEnd = 343946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out double nextTriggerTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &nextTriggerTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpawnerTriggerModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060118B7 RID: 71863 RVA: 0x000961EB File Offset: 0x000943EB
		public SpawnerTriggerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A86 RID: 23174
		// (get) Token: 0x060118B8 RID: 71864 RVA: 0x0046E3AC File Offset: 0x0046C5AC
		// (set) Token: 0x060118B9 RID: 71865 RVA: 0x000961F4 File Offset: 0x000943F4
		public unsafe double nextTriggerTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnerTriggerModel.NativeFieldInfoPtr_nextTriggerTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnerTriggerModel.NativeFieldInfoPtr_nextTriggerTime)) = value;
			}
		}

		// Token: 0x17005A87 RID: 23175
		// (get) Token: 0x060118BA RID: 71866 RVA: 0x0046E3D4 File Offset: 0x0046C5D4
		// (set) Token: 0x060118BB RID: 71867 RVA: 0x0009620F File Offset: 0x0009440F
		public unsafe SpawnerTriggerModel.Participant part
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnerTriggerModel.NativeFieldInfoPtr_part);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpawnerTriggerModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpawnerTriggerModel.NativeFieldInfoPtr_part), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B65C RID: 46684
		private static readonly IntPtr NativeFieldInfoPtr_nextTriggerTime;

		// Token: 0x0400B65D RID: 46685
		private static readonly IntPtr NativeFieldInfoPtr_part;

		// Token: 0x0400B65E RID: 46686
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B65F RID: 46687
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B660 RID: 46688
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B661 RID: 46689
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B662 RID: 46690
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Double_0;

		// Token: 0x0400B663 RID: 46691
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0;

		// Token: 0x020018A7 RID: 6311
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019CE3 RID: 105699 RVA: 0x000D77F5 File Offset: 0x000D59F5
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<SpawnerTriggerModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SpawnerTriggerModel>.NativeClassPtr, "Participant");
				SpawnerTriggerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SpawnerTriggerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel.Participant>.NativeClassPtr, 100697871);
				SpawnerTriggerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SpawnerTriggerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpawnerTriggerModel.Participant>.NativeClassPtr, 100697872);
			}

			// Token: 0x06019CE4 RID: 105700 RVA: 0x005FF8F4 File Offset: 0x005FDAF4
			[CallerCount(0)]
			public unsafe virtual void InitModel(SpawnerTriggerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnerTriggerModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SpawnerTriggerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CE5 RID: 105701 RVA: 0x005FF944 File Offset: 0x005FDB44
			[CallerCount(0)]
			public unsafe virtual void SetModel(SpawnerTriggerModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SpawnerTriggerModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SpawnerTriggerModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019CE6 RID: 105702 RVA: 0x000D7833 File Offset: 0x000D5A33
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A6E RID: 68206
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_SpawnerTriggerModel_0;

			// Token: 0x04010A6F RID: 68207
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_SpawnerTriggerModel_0;
		}
	}
}
